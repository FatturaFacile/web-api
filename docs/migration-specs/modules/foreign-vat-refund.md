# Modulo: FOREIGN VAT REFUND

Totale endpoint: **36**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/foreign-vat-refund/claims` | `foreign-vat-refund.claims.index` | `Modules\ForeignVatRefund\Http\Controllers\ClaimController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund` |
| `POST` | `/api/v1/foreign-vat-refund/claims` | `foreign-vat-refund.claims.store` | `Modules\ForeignVatRefund\Http\Controllers\ClaimController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund` |
| `POST` | `/api/v1/foreign-vat-refund/claims/preview` | `foreign-vat-refund.claims.preview` | `Modules\ForeignVatRefund\Http\Controllers\ClaimController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund` |
| `GET|HEAD` | `/api/v1/foreign-vat-refund/claims/{id}` | `foreign-vat-refund.claims.show` | `Modules\ForeignVatRefund\Http\Controllers\ClaimController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund` |
| `DELETE` | `/api/v1/foreign-vat-refund/claims/{id}` | `foreign-vat-refund.claims.destroy` | `Modules\ForeignVatRefund\Http\Controllers\ClaimController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund` |
| `POST` | `/api/v1/foreign-vat-refund/claims/{id}/decide` | `foreign-vat-refund.claims.decide` | `Modules\ForeignVatRefund\Http\Controllers\ClaimController@decide` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund` |
| `POST` | `/api/v1/foreign-vat-refund/claims/{id}/draft` | `foreign-vat-refund.claims.draft` | `Modules\ForeignVatRefund\Http\Controllers\ClaimController@draft` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund` |
| `GET|HEAD` | `/api/v1/foreign-vat-refund/claims/{id}/exports/{type}` | `foreign-vat-refund.claims.export` | `Modules\ForeignVatRefund\Http\Controllers\ClaimController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund` |
| `POST` | `/api/v1/foreign-vat-refund/claims/{id}/ready` | `foreign-vat-refund.claims.ready` | `Modules\ForeignVatRefund\Http\Controllers\ClaimController@ready` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund` |
| `POST` | `/api/v1/foreign-vat-refund/claims/{id}/reconcile` | `foreign-vat-refund.claims.reconcile` | `Modules\ForeignVatRefund\Http\Controllers\ClaimController@reconcile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund` |
| `POST` | `/api/v1/foreign-vat-refund/claims/{id}/request-information` | `foreign-vat-refund.claims.request-information` | `Modules\ForeignVatRefund\Http\Controllers\ClaimController@requestInformation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund` |
| `POST` | `/api/v1/foreign-vat-refund/claims/{id}/submit` | `foreign-vat-refund.claims.submit` | `Modules\ForeignVatRefund\Http\Controllers\ClaimController@submit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund` |
| `GET|HEAD` | `/api/v1/foreign-vat-refund/dashboard` | `foreign-vat-refund.dashboard` | `Modules\ForeignVatRefund\Http\Controllers\DashboardController@dashboard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund` |
| `GET|HEAD` | `/api/v1/foreign-vat-refund/ledger` | `foreign-vat-refund.ledger.index` | `Modules\ForeignVatRefund\Http\Controllers\LedgerController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund` |
| `POST` | `/api/v1/foreign-vat-refund/ledger` | `foreign-vat-refund.ledger.store` | `Modules\ForeignVatRefund\Http\Controllers\LedgerController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund` |
| `GET|HEAD` | `/api/v1/foreign-vat-refund/ledger/{id}` | `foreign-vat-refund.ledger.show` | `Modules\ForeignVatRefund\Http\Controllers\LedgerController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund` |
| `PATCH` | `/api/v1/foreign-vat-refund/ledger/{id}` | `foreign-vat-refund.ledger.update` | `Modules\ForeignVatRefund\Http\Controllers\LedgerController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund` |
| `DELETE` | `/api/v1/foreign-vat-refund/ledger/{id}` | `foreign-vat-refund.ledger.destroy` | `Modules\ForeignVatRefund\Http\Controllers\LedgerController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund` |
| `POST` | `/api/v1/foreign-vat-refund/ledger/{id}/attachment` | `foreign-vat-refund.ledger.attachment.upload` | `Modules\ForeignVatRefund\Http\Controllers\LedgerController@uploadAttachment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund` |
| `GET|HEAD` | `/api/v1/foreign-vat-refund/ledger/{id}/attachment` | `foreign-vat-refund.ledger.attachment.download` | `Modules\ForeignVatRefund\Http\Controllers\LedgerController@downloadAttachment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund` |
| `POST` | `/api/v1/foreign-vat-refund/ledger/{id}/recalculate` | `foreign-vat-refund.ledger.recalculate` | `Modules\ForeignVatRefund\Http\Controllers\LedgerController@recalculate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund` |
| `GET|HEAD` | `/api/v1/foreign-vat-refund/mandates` | `foreign-vat-refund.mandates.index` | `Modules\ForeignVatRefund\Http\Controllers\MandateController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund` |
| `POST` | `/api/v1/foreign-vat-refund/mandates` | `foreign-vat-refund.mandates.store` | `Modules\ForeignVatRefund\Http\Controllers\MandateController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund` |
| `GET|HEAD` | `/api/v1/foreign-vat-refund/mandates/{id}` | `foreign-vat-refund.mandates.show` | `Modules\ForeignVatRefund\Http\Controllers\MandateController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund` |
| `PUT` | `/api/v1/foreign-vat-refund/mandates/{id}` | `foreign-vat-refund.mandates.update` | `Modules\ForeignVatRefund\Http\Controllers\MandateController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund` |
| `DELETE` | `/api/v1/foreign-vat-refund/mandates/{id}` | `foreign-vat-refund.mandates.destroy` | `Modules\ForeignVatRefund\Http\Controllers\MandateController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund` |
| `POST` | `/api/v1/foreign-vat-refund/mandates/{id}/documents` | `foreign-vat-refund.mandates.documents.upload` | `Modules\ForeignVatRefund\Http\Controllers\MandateController@uploadDocument` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund` |
| `GET|HEAD` | `/api/v1/foreign-vat-refund/mandates/{id}/documents/{type}` | `foreign-vat-refund.mandates.documents.download` | `Modules\ForeignVatRefund\Http\Controllers\MandateController@downloadDocument` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund` |
| `POST` | `/api/v1/foreign-vat-refund/preview-split` | `foreign-vat-refund.preview-split` | `Modules\ForeignVatRefund\Http\Controllers\DashboardController@previewSplit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund` |
| `GET|HEAD` | `/api/v1/foreign-vat-refund/reference` | `foreign-vat-refund.reference` | `Modules\ForeignVatRefund\Http\Controllers\DashboardController@reference` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund` |
| `GET|HEAD` | `/api/v1/foreign-vat-refund/rules` | `foreign-vat-refund.rules.index` | `Modules\ForeignVatRefund\Http\Controllers\RuleController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund` |
| `POST` | `/api/v1/foreign-vat-refund/rules` | `foreign-vat-refund.rules.store` | `Modules\ForeignVatRefund\Http\Controllers\RuleController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund` |
| `PUT` | `/api/v1/foreign-vat-refund/rules/{id}` | `foreign-vat-refund.rules.update` | `Modules\ForeignVatRefund\Http\Controllers\RuleController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund` |
| `DELETE` | `/api/v1/foreign-vat-refund/rules/{id}` | `foreign-vat-refund.rules.destroy` | `Modules\ForeignVatRefund\Http\Controllers\RuleController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund` |
| `GET|HEAD` | `/api/v1/foreign-vat-refund/settings` | `foreign-vat-refund.settings.show` | `Modules\ForeignVatRefund\Http\Controllers\DashboardController@showSettings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund` |
| `PUT` | `/api/v1/foreign-vat-refund/settings` | `foreign-vat-refund.settings.update` | `Modules\ForeignVatRefund\Http\Controllers\DashboardController@updateSettings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/foreign-vat-refund/claims`

- **Route Name**: `foreign-vat-refund.claims.index`
- **Action**: `Modules\ForeignVatRefund\Http\Controllers\ClaimController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `status`
  - `country`
  - `fiscal_year`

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

### `POST /api/v1/foreign-vat-refund/claims`

- **Route Name**: `foreign-vat-refund.claims.store`
- **Action**: `Modules\ForeignVatRefund\Http\Controllers\ClaimController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ForeignVatRefund\Http\Requests\CreateClaimRequest`
  - **Regole**:
    - `__raw__`: `return parent::rules() + ['notes' => ['nullable', 'string', 'max:2000']];`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\ForeignVatRefund\Http\Resources\ClaimResource`
  - `id`: `$this->id`
  - `claim_number`: `$this->claim_number`
  - `home_country_code`: `$this->home_country_code`
  - `target_country_code`: `$this->target_country_code`
  - `regime_type`: `$this->regime_type->value`
  - `period_type`: `$this->period_type->value`
  - `fiscal_year`: `$this->fiscal_year`
  - `period_start_date`: `$this->period_start_date->format('Y-m-d')`
  - `period_end_date`: `$this->period_end_date->format('Y-m-d')`
  - `statutory_deadline_date`: `$this->statutory_deadline_date->format('Y-m-d')`
  - `currency_code`: `$this->currency_code`
  - `total_requested_amount`: `(string) $this->total_requested_amount`
  - `total_approved_amount`: `(string) $this->total_approved_amount`
  - `total_rejected_amount`: `(string) $this->total_rejected_amount`
  - `total_refunded_amount`: `(string) $this->total_refunded_amount`
  - `carried_base_amount`: `(string) $this->carried_base_amount`
  - `refund_exchange_rate`: `$this->refund_exchange_rate === null ? null : (string) $this->refund_exchange_rate`
  - `fiscal_representative_mandate_id`: `$this->fiscal_representative_mandate_id`
  - `status`: `$this->status->value`
  - `allowed_transitions`: `array_map(static fn($status): string => $status->value, $this->status->next())`
  - `locked`: `$this->status->locksItems()`
  - `submission_date`: `$this->submission_date?->toIso8601String()`
  - `protocol_number`: `$this->protocol_number`
  - `has_xml`: `$this->generated_xml_path !== null`
  - `has_pdf_dossier`: `$this->generated_pdf_dossier_path !== null`
  - `has_zip_bundle`: `$this->zip_bundle_path !== null`
  - `bank_account_id`: `$this->bank_account_id`
  - `rejection_journal_entry_id`: `$this->rejection_journal_entry_id`
  - `reconciliation_journal_entry_id`: `$this->reconciliation_journal_entry_id`
  - `refunded_on`: `$this->refunded_on?->format('Y-m-d')`
  - `notes`: `$this->notes`
  - `items_count`: `$this->whenCounted('items')`
  - `items`: `$this->whenLoaded('items', fn() => LedgerEntryResource::collection($this->items))`
  - `events`: `$this->whenLoaded('events', fn() => $this->events->map(static fn($event): array => ['id' => $event->id, 'event' => $event->event, 'from_status' => $event->from_status, 'to_status' => $event->to_status, 'note' => $event->note, 'payload' => $event->payload, 'user_id' => $event->user_id, 'created_at' => $event->created_at?->toIso8601String()])->values()->all())`
  - **Nested Resource `Modules\ForeignVatRefund\Http\Resources\LedgerEntryResource`**:
    - `id`: `$this->id`
    - `source_type`: `$this->source_type->value`
    - `source_id`: `$this->source_id`
    - `document_number`: `$this->document_number`
    - `document_date`: `$this->document_date->format('Y-m-d')`
    - `supplier_name`: `$this->supplier_name`
    - `supplier_vat_number`: `$this->supplier_vat_number`
    - `supplier_country_code`: `$this->supplier_country_code`
    - `expense_category_code`: `$this->expense_category_code`
    - `net_amount`: `(string) $this->net_amount`
    - `foreign_vat_rate`: `(string) $this->foreign_vat_rate`
    - `foreign_vat_amount`: `(string) $this->foreign_vat_amount`
    - `currency_code`: `$this->currency_code`
    - `exchange_rate_to_base`: `(string) $this->exchange_rate_to_base`
    - `base_currency_foreign_vat_amount`: `(string) $this->base_currency_foreign_vat_amount`
    - `eligible_percentage`: `(string) $this->eligible_percentage`
    - `recoverable_vat_amount`: `(string) $this->recoverable_vat_amount`
    - `non_recoverable_vat_amount`: `(string) $this->non_recoverable_vat_amount`
    - `base_recoverable_vat_amount`: `(string) $this->base_recoverable_vat_amount`
    - `status`: `$this->status->value`
    - `vat_refund_claim_id`: `$this->vat_refund_claim_id`
    - `claim_number`: `$this->relationLoaded('claim') ? $this->claim?->claim_number : null`
    - `fiscal_year`: `$this->fiscal_year`
    - `fiscal_quarter`: `$this->fiscal_quarter`
    - `has_attachment`: `$this->attachment_path !== null && $this->attachment_path !== ''`
    - `journal_entry_id`: `$this->journal_entry_id`
    - `posting_error`: `$this->posting_error`
    - `editable`: `$this->status->isOpen() || $this->status->value === 'NON_RECOVERABLE_EXPENSED'`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/foreign-vat-refund/claims/preview`

- **Route Name**: `foreign-vat-refund.claims.preview`
- **Action**: `Modules\ForeignVatRefund\Http\Controllers\ClaimController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ForeignVatRefund\Http\Requests\PreviewClaimRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `if (is_string($this->input('target_country_code'))) {
    $this->merge(['target_country_code' => strtoupper($this->input('target_country_code'))]);
}`
  - **Regole**:
    - `target_country_code`: `['required', 'string', 'size:2', 'alpha']`
    - `fiscal_year`: `['required', 'integer', 'between:2000,2100']`
    - `period_type`: `['required', Rule::enum(PeriodType::class)]`
    - `quarter`: `['nullable', 'required_if:period_type,QUARTERLY', 'integer', 'between:1,4']`
    - `ledger_ids`: `['sometimes', 'array', 'max:2000']`
    - `ledger_ids.*`: `['uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($claims->preview($this->tenantId(), $data['target_country_code'], (int) $data['fiscal_year'], PeriodType::from($data['period_type']), $data['quarter'] ?? null, $data['ledger_ids'] ?? null), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/foreign-vat-refund/claims/{id}`

- **Route Name**: `foreign-vat-refund.claims.show`
- **Action**: `Modules\ForeignVatRefund\Http\Controllers\ClaimController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ForeignVatRefund\Http\Resources\ClaimResource`
  - `id`: `$this->id`
  - `claim_number`: `$this->claim_number`
  - `home_country_code`: `$this->home_country_code`
  - `target_country_code`: `$this->target_country_code`
  - `regime_type`: `$this->regime_type->value`
  - `period_type`: `$this->period_type->value`
  - `fiscal_year`: `$this->fiscal_year`
  - `period_start_date`: `$this->period_start_date->format('Y-m-d')`
  - `period_end_date`: `$this->period_end_date->format('Y-m-d')`
  - `statutory_deadline_date`: `$this->statutory_deadline_date->format('Y-m-d')`
  - `currency_code`: `$this->currency_code`
  - `total_requested_amount`: `(string) $this->total_requested_amount`
  - `total_approved_amount`: `(string) $this->total_approved_amount`
  - `total_rejected_amount`: `(string) $this->total_rejected_amount`
  - `total_refunded_amount`: `(string) $this->total_refunded_amount`
  - `carried_base_amount`: `(string) $this->carried_base_amount`
  - `refund_exchange_rate`: `$this->refund_exchange_rate === null ? null : (string) $this->refund_exchange_rate`
  - `fiscal_representative_mandate_id`: `$this->fiscal_representative_mandate_id`
  - `status`: `$this->status->value`
  - `allowed_transitions`: `array_map(static fn($status): string => $status->value, $this->status->next())`
  - `locked`: `$this->status->locksItems()`
  - `submission_date`: `$this->submission_date?->toIso8601String()`
  - `protocol_number`: `$this->protocol_number`
  - `has_xml`: `$this->generated_xml_path !== null`
  - `has_pdf_dossier`: `$this->generated_pdf_dossier_path !== null`
  - `has_zip_bundle`: `$this->zip_bundle_path !== null`
  - `bank_account_id`: `$this->bank_account_id`
  - `rejection_journal_entry_id`: `$this->rejection_journal_entry_id`
  - `reconciliation_journal_entry_id`: `$this->reconciliation_journal_entry_id`
  - `refunded_on`: `$this->refunded_on?->format('Y-m-d')`
  - `notes`: `$this->notes`
  - `items_count`: `$this->whenCounted('items')`
  - `items`: `$this->whenLoaded('items', fn() => LedgerEntryResource::collection($this->items))`
  - `events`: `$this->whenLoaded('events', fn() => $this->events->map(static fn($event): array => ['id' => $event->id, 'event' => $event->event, 'from_status' => $event->from_status, 'to_status' => $event->to_status, 'note' => $event->note, 'payload' => $event->payload, 'user_id' => $event->user_id, 'created_at' => $event->created_at?->toIso8601String()])->values()->all())`
  - **Nested Resource `Modules\ForeignVatRefund\Http\Resources\LedgerEntryResource`**:
    - `id`: `$this->id`
    - `source_type`: `$this->source_type->value`
    - `source_id`: `$this->source_id`
    - `document_number`: `$this->document_number`
    - `document_date`: `$this->document_date->format('Y-m-d')`
    - `supplier_name`: `$this->supplier_name`
    - `supplier_vat_number`: `$this->supplier_vat_number`
    - `supplier_country_code`: `$this->supplier_country_code`
    - `expense_category_code`: `$this->expense_category_code`
    - `net_amount`: `(string) $this->net_amount`
    - `foreign_vat_rate`: `(string) $this->foreign_vat_rate`
    - `foreign_vat_amount`: `(string) $this->foreign_vat_amount`
    - `currency_code`: `$this->currency_code`
    - `exchange_rate_to_base`: `(string) $this->exchange_rate_to_base`
    - `base_currency_foreign_vat_amount`: `(string) $this->base_currency_foreign_vat_amount`
    - `eligible_percentage`: `(string) $this->eligible_percentage`
    - `recoverable_vat_amount`: `(string) $this->recoverable_vat_amount`
    - `non_recoverable_vat_amount`: `(string) $this->non_recoverable_vat_amount`
    - `base_recoverable_vat_amount`: `(string) $this->base_recoverable_vat_amount`
    - `status`: `$this->status->value`
    - `vat_refund_claim_id`: `$this->vat_refund_claim_id`
    - `claim_number`: `$this->relationLoaded('claim') ? $this->claim?->claim_number : null`
    - `fiscal_year`: `$this->fiscal_year`
    - `fiscal_quarter`: `$this->fiscal_quarter`
    - `has_attachment`: `$this->attachment_path !== null && $this->attachment_path !== ''`
    - `journal_entry_id`: `$this->journal_entry_id`
    - `posting_error`: `$this->posting_error`
    - `editable`: `$this->status->isOpen() || $this->status->value === 'NON_RECOVERABLE_EXPENSED'`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['items.claim:id,claim_number', 'events']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/foreign-vat-refund/claims/{id}`

- **Route Name**: `foreign-vat-refund.claims.destroy`
- **Action**: `Modules\ForeignVatRefund\Http\Controllers\ClaimController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('claim_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/foreign-vat-refund/claims/{id}/decide`

- **Route Name**: `foreign-vat-refund.claims.decide`
- **Action**: `Modules\ForeignVatRefund\Http\Controllers\ClaimController@decide`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ForeignVatRefund\Http\Requests\DecideClaimRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `approved_amount`: `['required', 'numeric', 'min:0', 'max:999999999999']`
    - `note`: `['nullable', 'string', 'max:2000']`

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

### `POST /api/v1/foreign-vat-refund/claims/{id}/draft`

- **Route Name**: `foreign-vat-refund.claims.draft`
- **Action**: `Modules\ForeignVatRefund\Http\Controllers\ClaimController@draft`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ForeignVatRefund\Http\Requests\NoInputRequest`
  - `authorize()`: `return true;`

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

### `GET|HEAD /api/v1/foreign-vat-refund/claims/{id}/exports/{type}`

- **Route Name**: `foreign-vat-refund.claims.export`
- **Action**: `Modules\ForeignVatRefund\Http\Controllers\ClaimController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund`

#### Parametri di Route e Query String
- **Route Params**: `id`, `type`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/foreign-vat-refund/claims/{id}/ready`

- **Route Name**: `foreign-vat-refund.claims.ready`
- **Action**: `Modules\ForeignVatRefund\Http\Controllers\ClaimController@ready`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ForeignVatRefund\Http\Requests\NoInputRequest`
  - `authorize()`: `return true;`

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

### `POST /api/v1/foreign-vat-refund/claims/{id}/reconcile`

- **Route Name**: `foreign-vat-refund.claims.reconcile`
- **Action**: `Modules\ForeignVatRefund\Http\Controllers\ClaimController@reconcile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ForeignVatRefund\Http\Requests\ReconcileClaimRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `refunded_amount`: `['required', 'numeric', 'gt:0', 'max:999999999999']`
    - `bank_account_id`: `['required', 'uuid', Rule::exists('bank_accounts', 'id')->where('tenant_id', $tenantId)]`
    - `exchange_rate`: `['nullable', 'numeric', 'gt:0']`
    - `received_on`: `['nullable', 'date']`
    - `note`: `['nullable', 'string', 'max:2000']`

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

### `POST /api/v1/foreign-vat-refund/claims/{id}/request-information`

- **Route Name**: `foreign-vat-refund.claims.request-information`
- **Action**: `Modules\ForeignVatRefund\Http\Controllers\ClaimController@requestInformation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ForeignVatRefund\Http\Requests\RequestInformationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `note`: `['required', 'string', 'max:2000']`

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

### `POST /api/v1/foreign-vat-refund/claims/{id}/submit`

- **Route Name**: `foreign-vat-refund.claims.submit`
- **Action**: `Modules\ForeignVatRefund\Http\Controllers\ClaimController@submit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ForeignVatRefund\Http\Requests\SubmitClaimRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `protocol_number`: `['nullable', 'string', 'max:80']`
    - `submitted_on`: `['nullable', 'date']`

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

### `GET|HEAD /api/v1/foreign-vat-refund/dashboard`

- **Route Name**: `foreign-vat-refund.dashboard`
- **Action**: `Modules\ForeignVatRefund\Http\Controllers\DashboardController@dashboard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($monitor->dashboard($this->tenantId()), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/foreign-vat-refund/ledger`

- **Route Name**: `foreign-vat-refund.ledger.index`
- **Action**: `Modules\ForeignVatRefund\Http\Controllers\LedgerController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund`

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

### `POST /api/v1/foreign-vat-refund/ledger`

- **Route Name**: `foreign-vat-refund.ledger.store`
- **Action**: `Modules\ForeignVatRefund\Http\Controllers\LedgerController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `post_to_ledger` (default: `true`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ForeignVatRefund\Http\Requests\SaveLedgerEntryRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `$upper = [];
foreach (['supplier_country_code', 'currency_code'] as $field) {
    if (is_string($this->input($field))) {
        $upper[$field] = strtoupper($this->input($field));
    }
}
$this->merge($upper);`
  - **Regole**:
    - `document_number`: `['required', 'string', 'max:80']`
    - `document_date`: `['required', 'date']`
    - `supplier_name`: `['nullable', 'string', 'max:190']`
    - `supplier_vat_number`: `['nullable', 'string', 'max:40']`
    - `supplier_country_code`: `['required', 'string', 'size:2', 'alpha']`
    - `expense_category_code`: `['required', 'integer', Rule::in(ExpenseCategory::codes())]`
    - `net_amount`: `['required', 'numeric', 'min:0', 'max:999999999999']`
    - `foreign_vat_rate`: `['required', 'numeric', 'min:0', 'max:100']`
    - `foreign_vat_amount`: `['required', 'numeric', 'gt:0', 'max:999999999999']`
    - `currency_code`: `['required', 'string', 'size:3', 'alpha']`
    - `exchange_rate_to_base`: `['nullable', 'numeric', 'gt:0']`
    - `vat_booked_on`: `['nullable', Rule::in(['input_vat', 'expense'])]`
    - `post_to_ledger`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\ForeignVatRefund\Http\Resources\LedgerEntryResource`
  - `id`: `$this->id`
  - `source_type`: `$this->source_type->value`
  - `source_id`: `$this->source_id`
  - `document_number`: `$this->document_number`
  - `document_date`: `$this->document_date->format('Y-m-d')`
  - `supplier_name`: `$this->supplier_name`
  - `supplier_vat_number`: `$this->supplier_vat_number`
  - `supplier_country_code`: `$this->supplier_country_code`
  - `expense_category_code`: `$this->expense_category_code`
  - `net_amount`: `(string) $this->net_amount`
  - `foreign_vat_rate`: `(string) $this->foreign_vat_rate`
  - `foreign_vat_amount`: `(string) $this->foreign_vat_amount`
  - `currency_code`: `$this->currency_code`
  - `exchange_rate_to_base`: `(string) $this->exchange_rate_to_base`
  - `base_currency_foreign_vat_amount`: `(string) $this->base_currency_foreign_vat_amount`
  - `eligible_percentage`: `(string) $this->eligible_percentage`
  - `recoverable_vat_amount`: `(string) $this->recoverable_vat_amount`
  - `non_recoverable_vat_amount`: `(string) $this->non_recoverable_vat_amount`
  - `base_recoverable_vat_amount`: `(string) $this->base_recoverable_vat_amount`
  - `status`: `$this->status->value`
  - `vat_refund_claim_id`: `$this->vat_refund_claim_id`
  - `claim_number`: `$this->relationLoaded('claim') ? $this->claim?->claim_number : null`
  - `fiscal_year`: `$this->fiscal_year`
  - `fiscal_quarter`: `$this->fiscal_quarter`
  - `has_attachment`: `$this->attachment_path !== null && $this->attachment_path !== ''`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `posting_error`: `$this->posting_error`
  - `editable`: `$this->status->isOpen() || $this->status->value === 'NON_RECOVERABLE_EXPENSED'`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/foreign-vat-refund/ledger/{id}`

- **Route Name**: `foreign-vat-refund.ledger.show`
- **Action**: `Modules\ForeignVatRefund\Http\Controllers\LedgerController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ForeignVatRefund\Http\Resources\LedgerEntryResource`
  - `id`: `$this->id`
  - `source_type`: `$this->source_type->value`
  - `source_id`: `$this->source_id`
  - `document_number`: `$this->document_number`
  - `document_date`: `$this->document_date->format('Y-m-d')`
  - `supplier_name`: `$this->supplier_name`
  - `supplier_vat_number`: `$this->supplier_vat_number`
  - `supplier_country_code`: `$this->supplier_country_code`
  - `expense_category_code`: `$this->expense_category_code`
  - `net_amount`: `(string) $this->net_amount`
  - `foreign_vat_rate`: `(string) $this->foreign_vat_rate`
  - `foreign_vat_amount`: `(string) $this->foreign_vat_amount`
  - `currency_code`: `$this->currency_code`
  - `exchange_rate_to_base`: `(string) $this->exchange_rate_to_base`
  - `base_currency_foreign_vat_amount`: `(string) $this->base_currency_foreign_vat_amount`
  - `eligible_percentage`: `(string) $this->eligible_percentage`
  - `recoverable_vat_amount`: `(string) $this->recoverable_vat_amount`
  - `non_recoverable_vat_amount`: `(string) $this->non_recoverable_vat_amount`
  - `base_recoverable_vat_amount`: `(string) $this->base_recoverable_vat_amount`
  - `status`: `$this->status->value`
  - `vat_refund_claim_id`: `$this->vat_refund_claim_id`
  - `claim_number`: `$this->relationLoaded('claim') ? $this->claim?->claim_number : null`
  - `fiscal_year`: `$this->fiscal_year`
  - `fiscal_quarter`: `$this->fiscal_quarter`
  - `has_attachment`: `$this->attachment_path !== null && $this->attachment_path !== ''`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `posting_error`: `$this->posting_error`
  - `editable`: `$this->status->isOpen() || $this->status->value === 'NON_RECOVERABLE_EXPENSED'`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'claim:id,claim_number'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/foreign-vat-refund/ledger/{id}`

- **Route Name**: `foreign-vat-refund.ledger.update`
- **Action**: `Modules\ForeignVatRefund\Http\Controllers\LedgerController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ForeignVatRefund\Http\Requests\UpdateLedgerEntryRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `if (is_string($this->input('supplier_country_code'))) {
    $this->merge(['supplier_country_code' => strtoupper($this->input('supplier_country_code'))]);
}`
  - **Regole**:
    - `expense_category_code`: `['sometimes', 'integer', Rule::in(ExpenseCategory::codes())]`
    - `supplier_country_code`: `['sometimes', 'string', 'size:2', 'alpha']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ForeignVatRefund\Http\Resources\LedgerEntryResource`
  - `id`: `$this->id`
  - `source_type`: `$this->source_type->value`
  - `source_id`: `$this->source_id`
  - `document_number`: `$this->document_number`
  - `document_date`: `$this->document_date->format('Y-m-d')`
  - `supplier_name`: `$this->supplier_name`
  - `supplier_vat_number`: `$this->supplier_vat_number`
  - `supplier_country_code`: `$this->supplier_country_code`
  - `expense_category_code`: `$this->expense_category_code`
  - `net_amount`: `(string) $this->net_amount`
  - `foreign_vat_rate`: `(string) $this->foreign_vat_rate`
  - `foreign_vat_amount`: `(string) $this->foreign_vat_amount`
  - `currency_code`: `$this->currency_code`
  - `exchange_rate_to_base`: `(string) $this->exchange_rate_to_base`
  - `base_currency_foreign_vat_amount`: `(string) $this->base_currency_foreign_vat_amount`
  - `eligible_percentage`: `(string) $this->eligible_percentage`
  - `recoverable_vat_amount`: `(string) $this->recoverable_vat_amount`
  - `non_recoverable_vat_amount`: `(string) $this->non_recoverable_vat_amount`
  - `base_recoverable_vat_amount`: `(string) $this->base_recoverable_vat_amount`
  - `status`: `$this->status->value`
  - `vat_refund_claim_id`: `$this->vat_refund_claim_id`
  - `claim_number`: `$this->relationLoaded('claim') ? $this->claim?->claim_number : null`
  - `fiscal_year`: `$this->fiscal_year`
  - `fiscal_quarter`: `$this->fiscal_quarter`
  - `has_attachment`: `$this->attachment_path !== null && $this->attachment_path !== ''`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `posting_error`: `$this->posting_error`
  - `editable`: `$this->status->isOpen() || $this->status->value === 'NON_RECOVERABLE_EXPENSED'`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/foreign-vat-refund/ledger/{id}`

- **Route Name**: `foreign-vat-refund.ledger.destroy`
- **Action**: `Modules\ForeignVatRefund\Http\Controllers\LedgerController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('entry_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($entry->source_type !== SourceType::Manual || $entry->status !== LedgerStatus::PendingReview || $entry->journal_entry_id !== null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/foreign-vat-refund/ledger/{id}/attachment`

- **Route Name**: `foreign-vat-refund.ledger.attachment.upload`
- **Action**: `Modules\ForeignVatRefund\Http\Controllers\LedgerController@uploadAttachment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ForeignVatRefund\Http\Requests\UploadAttachmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `file`: `['required', 'file', 'mimes:pdf,jpg,jpeg,png,webp,tif,tiff', 'max:' . (int) config('foreign_vat_refund.max_upload_kb', 10240)]`
    - `type`: `['sometimes', 'in:power_of_attorney,certificate']`
    - `certificate_expiry_date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ForeignVatRefund\Http\Resources\LedgerEntryResource`
  - `id`: `$this->id`
  - `source_type`: `$this->source_type->value`
  - `source_id`: `$this->source_id`
  - `document_number`: `$this->document_number`
  - `document_date`: `$this->document_date->format('Y-m-d')`
  - `supplier_name`: `$this->supplier_name`
  - `supplier_vat_number`: `$this->supplier_vat_number`
  - `supplier_country_code`: `$this->supplier_country_code`
  - `expense_category_code`: `$this->expense_category_code`
  - `net_amount`: `(string) $this->net_amount`
  - `foreign_vat_rate`: `(string) $this->foreign_vat_rate`
  - `foreign_vat_amount`: `(string) $this->foreign_vat_amount`
  - `currency_code`: `$this->currency_code`
  - `exchange_rate_to_base`: `(string) $this->exchange_rate_to_base`
  - `base_currency_foreign_vat_amount`: `(string) $this->base_currency_foreign_vat_amount`
  - `eligible_percentage`: `(string) $this->eligible_percentage`
  - `recoverable_vat_amount`: `(string) $this->recoverable_vat_amount`
  - `non_recoverable_vat_amount`: `(string) $this->non_recoverable_vat_amount`
  - `base_recoverable_vat_amount`: `(string) $this->base_recoverable_vat_amount`
  - `status`: `$this->status->value`
  - `vat_refund_claim_id`: `$this->vat_refund_claim_id`
  - `claim_number`: `$this->relationLoaded('claim') ? $this->claim?->claim_number : null`
  - `fiscal_year`: `$this->fiscal_year`
  - `fiscal_quarter`: `$this->fiscal_quarter`
  - `has_attachment`: `$this->attachment_path !== null && $this->attachment_path !== ''`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `posting_error`: `$this->posting_error`
  - `editable`: `$this->status->isOpen() || $this->status->value === 'NON_RECOVERABLE_EXPENSED'`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($entry->status->value === 'REFUNDED')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/foreign-vat-refund/ledger/{id}/attachment`

- **Route Name**: `foreign-vat-refund.ledger.attachment.download`
- **Action**: `Modules\ForeignVatRefund\Http\Controllers\LedgerController@downloadAttachment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/foreign-vat-refund/ledger/{id}/recalculate`

- **Route Name**: `foreign-vat-refund.ledger.recalculate`
- **Action**: `Modules\ForeignVatRefund\Http\Controllers\LedgerController@recalculate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ForeignVatRefund\Http\Requests\NoInputRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ForeignVatRefund\Http\Resources\LedgerEntryResource`
  - `id`: `$this->id`
  - `source_type`: `$this->source_type->value`
  - `source_id`: `$this->source_id`
  - `document_number`: `$this->document_number`
  - `document_date`: `$this->document_date->format('Y-m-d')`
  - `supplier_name`: `$this->supplier_name`
  - `supplier_vat_number`: `$this->supplier_vat_number`
  - `supplier_country_code`: `$this->supplier_country_code`
  - `expense_category_code`: `$this->expense_category_code`
  - `net_amount`: `(string) $this->net_amount`
  - `foreign_vat_rate`: `(string) $this->foreign_vat_rate`
  - `foreign_vat_amount`: `(string) $this->foreign_vat_amount`
  - `currency_code`: `$this->currency_code`
  - `exchange_rate_to_base`: `(string) $this->exchange_rate_to_base`
  - `base_currency_foreign_vat_amount`: `(string) $this->base_currency_foreign_vat_amount`
  - `eligible_percentage`: `(string) $this->eligible_percentage`
  - `recoverable_vat_amount`: `(string) $this->recoverable_vat_amount`
  - `non_recoverable_vat_amount`: `(string) $this->non_recoverable_vat_amount`
  - `base_recoverable_vat_amount`: `(string) $this->base_recoverable_vat_amount`
  - `status`: `$this->status->value`
  - `vat_refund_claim_id`: `$this->vat_refund_claim_id`
  - `claim_number`: `$this->relationLoaded('claim') ? $this->claim?->claim_number : null`
  - `fiscal_year`: `$this->fiscal_year`
  - `fiscal_quarter`: `$this->fiscal_quarter`
  - `has_attachment`: `$this->attachment_path !== null && $this->attachment_path !== ''`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `posting_error`: `$this->posting_error`
  - `editable`: `$this->status->isOpen() || $this->status->value === 'NON_RECOVERABLE_EXPENSED'`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/foreign-vat-refund/mandates`

- **Route Name**: `foreign-vat-refund.mandates.index`
- **Action**: `Modules\ForeignVatRefund\Http\Controllers\MandateController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund`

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

### `POST /api/v1/foreign-vat-refund/mandates`

- **Route Name**: `foreign-vat-refund.mandates.store`
- **Action**: `Modules\ForeignVatRefund\Http\Controllers\MandateController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ForeignVatRefund\Http\Requests\SaveMandateRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `if (is_string($this->input('country_code'))) {
    $this->merge(['country_code' => strtoupper($this->input('country_code'))]);
}`
  - **Regole**:
    - `country_code`: `['required', 'string', 'size:2', 'alpha']`
    - `representative_name`: `['required', 'string', 'max:190']`
    - `representative_tax_id`: `['nullable', 'string', 'max:60']`
    - `address`: `['nullable', 'string', 'max:255']`
    - `postal_code`: `['nullable', 'string', 'max:20']`
    - `city`: `['nullable', 'string', 'max:120']`
    - `email`: `['nullable', 'email', 'max:190']`
    - `phone`: `['nullable', 'string', 'max:60']`
    - `mandate_start_date`: `['required', 'date']`
    - `mandate_end_date`: `['nullable', 'date', 'after_or_equal:mandate_start_date']`
    - `certificate_expiry_date`: `['nullable', 'date']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\ForeignVatRefund\Http\Resources\MandateResource`
  - `id`: `$this->id`
  - `country_code`: `$this->country_code`
  - `representative_name`: `$this->representative_name`
  - `representative_tax_id`: `$this->representative_tax_id`
  - `address`: `$this->address`
  - `postal_code`: `$this->postal_code`
  - `city`: `$this->city`
  - `email`: `$this->email`
  - `phone`: `$this->phone`
  - `mandate_start_date`: `$this->mandate_start_date->format('Y-m-d')`
  - `mandate_end_date`: `$this->mandate_end_date?->format('Y-m-d')`
  - `has_power_of_attorney`: `$this->power_of_attorney_document_path !== null && $this->power_of_attorney_document_path !== ''`
  - `has_certificate`: `$this->certificate_of_taxable_status_path !== null && $this->certificate_of_taxable_status_path !== ''`
  - `certificate_expiry_date`: `$this->certificate_expiry_date?->format('Y-m-d')`
  - `certificate_valid`: `$this->hasValidCertificate(now())`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/foreign-vat-refund/mandates/{id}`

- **Route Name**: `foreign-vat-refund.mandates.show`
- **Action**: `Modules\ForeignVatRefund\Http\Controllers\MandateController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ForeignVatRefund\Http\Resources\MandateResource`
  - `id`: `$this->id`
  - `country_code`: `$this->country_code`
  - `representative_name`: `$this->representative_name`
  - `representative_tax_id`: `$this->representative_tax_id`
  - `address`: `$this->address`
  - `postal_code`: `$this->postal_code`
  - `city`: `$this->city`
  - `email`: `$this->email`
  - `phone`: `$this->phone`
  - `mandate_start_date`: `$this->mandate_start_date->format('Y-m-d')`
  - `mandate_end_date`: `$this->mandate_end_date?->format('Y-m-d')`
  - `has_power_of_attorney`: `$this->power_of_attorney_document_path !== null && $this->power_of_attorney_document_path !== ''`
  - `has_certificate`: `$this->certificate_of_taxable_status_path !== null && $this->certificate_of_taxable_status_path !== ''`
  - `certificate_expiry_date`: `$this->certificate_expiry_date?->format('Y-m-d')`
  - `certificate_valid`: `$this->hasValidCertificate(now())`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/foreign-vat-refund/mandates/{id}`

- **Route Name**: `foreign-vat-refund.mandates.update`
- **Action**: `Modules\ForeignVatRefund\Http\Controllers\MandateController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ForeignVatRefund\Http\Requests\SaveMandateRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `if (is_string($this->input('country_code'))) {
    $this->merge(['country_code' => strtoupper($this->input('country_code'))]);
}`
  - **Regole**:
    - `country_code`: `['required', 'string', 'size:2', 'alpha']`
    - `representative_name`: `['required', 'string', 'max:190']`
    - `representative_tax_id`: `['nullable', 'string', 'max:60']`
    - `address`: `['nullable', 'string', 'max:255']`
    - `postal_code`: `['nullable', 'string', 'max:20']`
    - `city`: `['nullable', 'string', 'max:120']`
    - `email`: `['nullable', 'email', 'max:190']`
    - `phone`: `['nullable', 'string', 'max:60']`
    - `mandate_start_date`: `['required', 'date']`
    - `mandate_end_date`: `['nullable', 'date', 'after_or_equal:mandate_start_date']`
    - `certificate_expiry_date`: `['nullable', 'date']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ForeignVatRefund\Http\Resources\MandateResource`
  - `id`: `$this->id`
  - `country_code`: `$this->country_code`
  - `representative_name`: `$this->representative_name`
  - `representative_tax_id`: `$this->representative_tax_id`
  - `address`: `$this->address`
  - `postal_code`: `$this->postal_code`
  - `city`: `$this->city`
  - `email`: `$this->email`
  - `phone`: `$this->phone`
  - `mandate_start_date`: `$this->mandate_start_date->format('Y-m-d')`
  - `mandate_end_date`: `$this->mandate_end_date?->format('Y-m-d')`
  - `has_power_of_attorney`: `$this->power_of_attorney_document_path !== null && $this->power_of_attorney_document_path !== ''`
  - `has_certificate`: `$this->certificate_of_taxable_status_path !== null && $this->certificate_of_taxable_status_path !== ''`
  - `certificate_expiry_date`: `$this->certificate_expiry_date?->format('Y-m-d')`
  - `certificate_valid`: `$this->hasValidCertificate(now())`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/foreign-vat-refund/mandates/{id}`

- **Route Name**: `foreign-vat-refund.mandates.destroy`
- **Action**: `Modules\ForeignVatRefund\Http\Controllers\MandateController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('mandate_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/foreign-vat-refund/mandates/{id}/documents`

- **Route Name**: `foreign-vat-refund.mandates.documents.upload`
- **Action**: `Modules\ForeignVatRefund\Http\Controllers\MandateController@uploadDocument`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ForeignVatRefund\Http\Requests\UploadAttachmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `file`: `['required', 'file', 'mimes:pdf,jpg,jpeg,png,webp,tif,tiff', 'max:' . (int) config('foreign_vat_refund.max_upload_kb', 10240)]`
    - `type`: `['sometimes', 'in:power_of_attorney,certificate']`
    - `certificate_expiry_date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ForeignVatRefund\Http\Resources\MandateResource`
  - `id`: `$this->id`
  - `country_code`: `$this->country_code`
  - `representative_name`: `$this->representative_name`
  - `representative_tax_id`: `$this->representative_tax_id`
  - `address`: `$this->address`
  - `postal_code`: `$this->postal_code`
  - `city`: `$this->city`
  - `email`: `$this->email`
  - `phone`: `$this->phone`
  - `mandate_start_date`: `$this->mandate_start_date->format('Y-m-d')`
  - `mandate_end_date`: `$this->mandate_end_date?->format('Y-m-d')`
  - `has_power_of_attorney`: `$this->power_of_attorney_document_path !== null && $this->power_of_attorney_document_path !== ''`
  - `has_certificate`: `$this->certificate_of_taxable_status_path !== null && $this->certificate_of_taxable_status_path !== ''`
  - `certificate_expiry_date`: `$this->certificate_expiry_date?->format('Y-m-d')`
  - `certificate_valid`: `$this->hasValidCertificate(now())`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($type === 'power_of_attorney')`
  - Branch: `else (ramo negativo di `$type === 'power_of_attorney'`)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/foreign-vat-refund/mandates/{id}/documents/{type}`

- **Route Name**: `foreign-vat-refund.mandates.documents.download`
- **Action**: `Modules\ForeignVatRefund\Http\Controllers\MandateController@downloadDocument`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund`

#### Parametri di Route e Query String
- **Route Params**: `id`, `type`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `match ($type) => 'power_of_attorney'`
  - Branch: `match ($type) => 'certificate'`
  - Branch: `match ($type) => default`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/foreign-vat-refund/preview-split`

- **Route Name**: `foreign-vat-refund.preview-split`
- **Action**: `Modules\ForeignVatRefund\Http\Controllers\DashboardController@previewSplit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ForeignVatRefund\Http\Requests\PreviewSplitRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `country`: `['required', 'string', 'size:2', 'alpha']`
    - `expense_category_code`: `['nullable', 'integer', Rule::in(ExpenseCategory::codes())]`
    - `description`: `['nullable', 'string', 'max:500']`
    - `vat_amount`: `['required', 'numeric', 'min:0', 'max:999999999999']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($interceptor->preview($this->tenantId(), (string) $data['country'], $category, (string) $data['vat_amount']), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/foreign-vat-refund/reference`

- **Route Name**: `foreign-vat-refund.reference`
- **Action**: `Modules\ForeignVatRefund\Http\Controllers\DashboardController@reference`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['home_country' => $home, 'refund_countries' => $rules->refundCountries($this->tenantId(), $home), 'countries' => $countries, 'expense_categories' => ExpenseCategory::codes(), 'regimes' => array_map(static fn(RegimeType $case): string => $case->value, RegimeType::cases()), 'ledger_statuses' => array_map(static fn(LedgerStatus $case): string => $case->value, LedgerStatus::cases()), 'claim_statuses' => array_map(static fn(ClaimStatus $case): string => $case->value, ClaimStatus::cases()), 'period_types' => array_map(static fn(PeriodType $case): string => $case->value, PeriodType::cases())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/foreign-vat-refund/rules`

- **Route Name**: `foreign-vat-refund.rules.index`
- **Action**: `Modules\ForeignVatRefund\Http\Controllers\RuleController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `home_country` (default: `$rules->homeCountry($tenantId`)
  - `country`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\ForeignVatRefund\Http\Resources\RuleResource`
  - `id`: `$this->id`
  - `is_global`: `$this->tenant_id === null`
  - `home_country_code`: `$this->home_country_code`
  - `refund_country_code`: `$this->refund_country_code`
  - `regime_type`: `$this->regime_type->value`
  - `has_reciprocity`: `$this->has_reciprocity`
  - `expense_category_code`: `$this->expense_category_code`
  - `sub_code`: `$this->sub_code`
  - `deductible_percentage`: `(string) $this->deductible_percentage`
  - `min_annual_amount`: `$this->min_annual_amount === null ? null : (string) $this->min_annual_amount`
  - `min_quarterly_amount`: `$this->min_quarterly_amount === null ? null : (string) $this->min_quarterly_amount`
  - `currency_code`: `$this->currency_code`
  - `filing_deadline_month`: `$this->filing_deadline_month`
  - `filing_deadline_day`: `$this->filing_deadline_day`
  - `vat_rates`: `$this->vat_rates`
  - `requires_fiscal_representative`: `$this->requires_fiscal_representative`
  - `requires_taxable_status_certificate`: `$this->requires_taxable_status_certificate`
  - `notes_key`: `$this->notes_key`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/foreign-vat-refund/rules`

- **Route Name**: `foreign-vat-refund.rules.store`
- **Action**: `Modules\ForeignVatRefund\Http\Controllers\RuleController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ForeignVatRefund\Http\Requests\SaveRuleRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `$upper = [];
foreach (['home_country_code', 'refund_country_code', 'currency_code'] as $field) {
    if (is_string($this->input($field))) {
        $upper[$field] = strtoupper($this->input($field));
    }
}
$this->merge($upper);`
  - **Regole**:
    - `home_country_code`: `['required', 'string', 'size:2', 'alpha']`
    - `refund_country_code`: `['required', 'string', 'size:2', 'alpha', 'different:home_country_code']`
    - `regime_type`: `['required', Rule::enum(RegimeType::class)]`
    - `has_reciprocity`: `['required', 'boolean']`
    - `expense_category_code`: `['required', 'integer', Rule::in(ExpenseCategory::codes())]`
    - `sub_code`: `['nullable', 'string', 'max:20']`
    - `deductible_percentage`: `['required', 'numeric', 'between:0,100']`
    - `min_annual_amount`: `['nullable', 'numeric', 'min:0']`
    - `min_quarterly_amount`: `['nullable', 'numeric', 'min:0']`
    - `currency_code`: `['required', 'string', 'size:3', 'alpha']`
    - `filing_deadline_month`: `['required', 'integer', 'between:1,12']`
    - `filing_deadline_day`: `['required', 'integer', 'between:1,31']`
    - `vat_rates`: `['nullable', 'array', 'max:12']`
    - `vat_rates.*`: `['numeric', 'between:0,100']`
    - `requires_fiscal_representative`: `['sometimes', 'boolean']`
    - `requires_taxable_status_certificate`: `['sometimes', 'boolean']`
    - `notes_key`: `['nullable', 'string', 'max:120']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\ForeignVatRefund\Http\Resources\RuleResource`
  - `id`: `$this->id`
  - `is_global`: `$this->tenant_id === null`
  - `home_country_code`: `$this->home_country_code`
  - `refund_country_code`: `$this->refund_country_code`
  - `regime_type`: `$this->regime_type->value`
  - `has_reciprocity`: `$this->has_reciprocity`
  - `expense_category_code`: `$this->expense_category_code`
  - `sub_code`: `$this->sub_code`
  - `deductible_percentage`: `(string) $this->deductible_percentage`
  - `min_annual_amount`: `$this->min_annual_amount === null ? null : (string) $this->min_annual_amount`
  - `min_quarterly_amount`: `$this->min_quarterly_amount === null ? null : (string) $this->min_quarterly_amount`
  - `currency_code`: `$this->currency_code`
  - `filing_deadline_month`: `$this->filing_deadline_month`
  - `filing_deadline_day`: `$this->filing_deadline_day`
  - `vat_rates`: `$this->vat_rates`
  - `requires_fiscal_representative`: `$this->requires_fiscal_representative`
  - `requires_taxable_status_certificate`: `$this->requires_taxable_status_certificate`
  - `notes_key`: `$this->notes_key`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/foreign-vat-refund/rules/{id}`

- **Route Name**: `foreign-vat-refund.rules.update`
- **Action**: `Modules\ForeignVatRefund\Http\Controllers\RuleController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ForeignVatRefund\Http\Requests\SaveRuleRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `$upper = [];
foreach (['home_country_code', 'refund_country_code', 'currency_code'] as $field) {
    if (is_string($this->input($field))) {
        $upper[$field] = strtoupper($this->input($field));
    }
}
$this->merge($upper);`
  - **Regole**:
    - `home_country_code`: `['required', 'string', 'size:2', 'alpha']`
    - `refund_country_code`: `['required', 'string', 'size:2', 'alpha', 'different:home_country_code']`
    - `regime_type`: `['required', Rule::enum(RegimeType::class)]`
    - `has_reciprocity`: `['required', 'boolean']`
    - `expense_category_code`: `['required', 'integer', Rule::in(ExpenseCategory::codes())]`
    - `sub_code`: `['nullable', 'string', 'max:20']`
    - `deductible_percentage`: `['required', 'numeric', 'between:0,100']`
    - `min_annual_amount`: `['nullable', 'numeric', 'min:0']`
    - `min_quarterly_amount`: `['nullable', 'numeric', 'min:0']`
    - `currency_code`: `['required', 'string', 'size:3', 'alpha']`
    - `filing_deadline_month`: `['required', 'integer', 'between:1,12']`
    - `filing_deadline_day`: `['required', 'integer', 'between:1,31']`
    - `vat_rates`: `['nullable', 'array', 'max:12']`
    - `vat_rates.*`: `['numeric', 'between:0,100']`
    - `requires_fiscal_representative`: `['sometimes', 'boolean']`
    - `requires_taxable_status_certificate`: `['sometimes', 'boolean']`
    - `notes_key`: `['nullable', 'string', 'max:120']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ForeignVatRefund\Http\Resources\RuleResource`
  - `id`: `$this->id`
  - `is_global`: `$this->tenant_id === null`
  - `home_country_code`: `$this->home_country_code`
  - `refund_country_code`: `$this->refund_country_code`
  - `regime_type`: `$this->regime_type->value`
  - `has_reciprocity`: `$this->has_reciprocity`
  - `expense_category_code`: `$this->expense_category_code`
  - `sub_code`: `$this->sub_code`
  - `deductible_percentage`: `(string) $this->deductible_percentage`
  - `min_annual_amount`: `$this->min_annual_amount === null ? null : (string) $this->min_annual_amount`
  - `min_quarterly_amount`: `$this->min_quarterly_amount === null ? null : (string) $this->min_quarterly_amount`
  - `currency_code`: `$this->currency_code`
  - `filing_deadline_month`: `$this->filing_deadline_month`
  - `filing_deadline_day`: `$this->filing_deadline_day`
  - `vat_rates`: `$this->vat_rates`
  - `requires_fiscal_representative`: `$this->requires_fiscal_representative`
  - `requires_taxable_status_certificate`: `$this->requires_taxable_status_certificate`
  - `notes_key`: `$this->notes_key`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/foreign-vat-refund/rules/{id}`

- **Route Name**: `foreign-vat-refund.rules.destroy`
- **Action**: `Modules\ForeignVatRefund\Http\Controllers\RuleController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('rule_reverted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/foreign-vat-refund/settings`

- **Route Name**: `foreign-vat-refund.settings.show`
- **Action**: `Modules\ForeignVatRefund\Http\Controllers\DashboardController@showSettings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->settingsPayload($accounts), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/foreign-vat-refund/settings`

- **Route Name**: `foreign-vat-refund.settings.update`
- **Action**: `Modules\ForeignVatRefund\Http\Controllers\DashboardController@updateSettings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:foreign_vat_refund`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ForeignVatRefund\Http\Requests\SaveSettingsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `auto_intercept`: `['sometimes', 'boolean']`
    - `receivable_account_id`: `$account`
    - `non_recoverable_expense_account_id`: `$account`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->settingsPayload($accounts), $this->message('saved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

