# Modulo: DEBT COLLECTION

Totale endpoint: **45**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/debt-collection/batches` | `debt-collection.batches.index` | `Modules\DebtCollection\Http\Controllers\NoticeController@batches` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection` |
| `POST` | `/api/v1/debt-collection/batches` | `debt-collection.batches.store` | `Modules\DebtCollection\Http\Controllers\NoticeController@storeBatch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection` |
| `GET|HEAD` | `/api/v1/debt-collection/batches/{id}` | `debt-collection.batches.show` | `Modules\DebtCollection\Http\Controllers\NoticeController@showBatch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection` |
| `POST` | `/api/v1/debt-collection/batches/{id}/retry` | `debt-collection.batches.retry` | `Modules\DebtCollection\Http\Controllers\NoticeController@retryBatch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection` |
| `POST` | `/api/v1/debt-collection/calculate` | `debt-collection.calculate` | `Modules\DebtCollection\Http\Controllers\ProposalController@calculate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection` |
| `GET|HEAD` | `/api/v1/debt-collection/customers/{customerId}/history` | `debt-collection.customers.history` | `Modules\DebtCollection\Http\Controllers\DossierController@customerHistory` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection` |
| `GET|HEAD` | `/api/v1/debt-collection/dashboard` | `debt-collection.dashboard` | `Modules\DebtCollection\Http\Controllers\ProposalController@dashboard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection` |
| `GET|HEAD` | `/api/v1/debt-collection/dossiers` | `debt-collection.dossiers.index` | `Modules\DebtCollection\Http\Controllers\DossierController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection` |
| `POST` | `/api/v1/debt-collection/dossiers` | `debt-collection.dossiers.store` | `Modules\DebtCollection\Http\Controllers\DossierController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection` |
| `GET|HEAD` | `/api/v1/debt-collection/dossiers/{id}` | `debt-collection.dossiers.show` | `Modules\DebtCollection\Http\Controllers\DossierController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection` |
| `GET|HEAD` | `/api/v1/debt-collection/dossiers/{id}/bundle` | `debt-collection.dossiers.bundle` | `Modules\DebtCollection\Http\Controllers\DossierController@bundle` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection` |
| `GET|HEAD` | `/api/v1/debt-collection/dossiers/{id}/pdf` | `debt-collection.dossiers.pdf` | `Modules\DebtCollection\Http\Controllers\DossierController@pdf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection` |
| `POST` | `/api/v1/debt-collection/dossiers/{id}/submit` | `debt-collection.dossiers.submit` | `Modules\DebtCollection\Http\Controllers\DossierController@submit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection` |
| `GET|HEAD` | `/api/v1/debt-collection/enforcement-offices` | `debt-collection.offices.index` | `Modules\DebtCollection\Http\Controllers\ConfigurationController@offices` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection` |
| `POST` | `/api/v1/debt-collection/enforcement-offices` | `debt-collection.offices.store` | `Modules\DebtCollection\Http\Controllers\ConfigurationController@storeOffice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection` |
| `PUT` | `/api/v1/debt-collection/enforcement-offices/{id}` | `debt-collection.offices.update` | `Modules\DebtCollection\Http\Controllers\ConfigurationController@updateOffice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection` |
| `DELETE` | `/api/v1/debt-collection/enforcement-offices/{id}` | `debt-collection.offices.destroy` | `Modules\DebtCollection\Http\Controllers\ConfigurationController@destroyOffice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection` |
| `GET|HEAD` | `/api/v1/debt-collection/exclusions` | `debt-collection.exclusions.index` | `Modules\DebtCollection\Http\Controllers\ExclusionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection` |
| `POST` | `/api/v1/debt-collection/exclusions` | `debt-collection.exclusions.store` | `Modules\DebtCollection\Http\Controllers\ExclusionController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection` |
| `POST` | `/api/v1/debt-collection/exclusions/{id}/release` | `debt-collection.exclusions.release` | `Modules\DebtCollection\Http\Controllers\ExclusionController@release` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection` |
| `GET|HEAD` | `/api/v1/debt-collection/interest-rates` | `debt-collection.rates.index` | `Modules\DebtCollection\Http\Controllers\ConfigurationController@rates` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection` |
| `POST` | `/api/v1/debt-collection/interest-rates` | `debt-collection.rates.store` | `Modules\DebtCollection\Http\Controllers\ConfigurationController@storeRate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection` |
| `PUT` | `/api/v1/debt-collection/interest-rates/{id}` | `debt-collection.rates.update` | `Modules\DebtCollection\Http\Controllers\ConfigurationController@updateRate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection` |
| `DELETE` | `/api/v1/debt-collection/interest-rates/{id}` | `debt-collection.rates.destroy` | `Modules\DebtCollection\Http\Controllers\ConfigurationController@destroyRate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection` |
| `GET|HEAD` | `/api/v1/debt-collection/lookups` | `debt-collection.lookups` | `Modules\DebtCollection\Http\Controllers\ProposalController@lookups` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection` |
| `POST` | `/api/v1/debt-collection/messa-in-mora` | `debt-collection.messa-in-mora` | `Modules\DebtCollection\Http\Controllers\DossierController@messaInMora` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection` |
| `GET|HEAD` | `/api/v1/debt-collection/notices` | `debt-collection.notices.index` | `Modules\DebtCollection\Http\Controllers\NoticeController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection` |
| `GET|HEAD` | `/api/v1/debt-collection/notices/{id}` | `debt-collection.notices.show` | `Modules\DebtCollection\Http\Controllers\NoticeController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection` |
| `POST` | `/api/v1/debt-collection/notices/{id}/cancel` | `debt-collection.notices.cancel` | `Modules\DebtCollection\Http\Controllers\NoticeController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection` |
| `GET|HEAD` | `/api/v1/debt-collection/notices/{id}/export` | `debt-collection.notices.export` | `Modules\DebtCollection\Http\Controllers\NoticeController@exportPackage` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection` |
| `GET|HEAD` | `/api/v1/debt-collection/notices/{id}/pdf` | `debt-collection.notices.pdf` | `Modules\DebtCollection\Http\Controllers\NoticeController@pdf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection` |
| `POST` | `/api/v1/debt-collection/notices/{id}/pec-receipts` | `debt-collection.notices.receipts` | `Modules\DebtCollection\Http\Controllers\NoticeController@recordReceipt` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection` |
| `POST` | `/api/v1/debt-collection/notices/{id}/send` | `debt-collection.notices.send` | `Modules\DebtCollection\Http\Controllers\NoticeController@send` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection` |
| `GET|HEAD` | `/api/v1/debt-collection/payment-plans` | `debt-collection.plans.index` | `Modules\DebtCollection\Http\Controllers\ExclusionController@plans` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection` |
| `POST` | `/api/v1/debt-collection/payment-plans` | `debt-collection.plans.store` | `Modules\DebtCollection\Http\Controllers\ExclusionController@storePlan` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection` |
| `POST` | `/api/v1/debt-collection/payment-plans/{id}/{transition}` | `debt-collection.plans.transition` | `Modules\DebtCollection\Http\Controllers\ExclusionController@transition` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection` |
| `GET|HEAD` | `/api/v1/debt-collection/policies` | `debt-collection.policies.index` | `Modules\DebtCollection\Http\Controllers\ConfigurationController@policies` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection` |
| `POST` | `/api/v1/debt-collection/policies` | `debt-collection.policies.store` | `Modules\DebtCollection\Http\Controllers\ConfigurationController@storePolicy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection` |
| `GET|HEAD` | `/api/v1/debt-collection/policies/{id}` | `debt-collection.policies.show` | `Modules\DebtCollection\Http\Controllers\ConfigurationController@showPolicy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection` |
| `PUT` | `/api/v1/debt-collection/policies/{id}` | `debt-collection.policies.update` | `Modules\DebtCollection\Http\Controllers\ConfigurationController@updatePolicy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection` |
| `DELETE` | `/api/v1/debt-collection/policies/{id}` | `debt-collection.policies.destroy` | `Modules\DebtCollection\Http\Controllers\ConfigurationController@destroyPolicy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection` |
| `GET|HEAD` | `/api/v1/debt-collection/proposals` | `debt-collection.proposals.index` | `Modules\DebtCollection\Http\Controllers\ProposalController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection` |
| `POST` | `/api/v1/debt-collection/proposals/generate` | `debt-collection.proposals.generate` | `Modules\DebtCollection\Http\Controllers\ProposalController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection` |
| `GET|HEAD` | `/api/v1/debt-collection/templates` | `debt-collection.templates.index` | `Modules\DebtCollection\Http\Controllers\ConfigurationController@templates` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection` |
| `PUT` | `/api/v1/debt-collection/templates/{id}` | `debt-collection.templates.update` | `Modules\DebtCollection\Http\Controllers\ConfigurationController@updateTemplate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/debt-collection/batches`

- **Route Name**: `debt-collection.batches.index`
- **Action**: `Modules\DebtCollection\Http\Controllers\NoticeController@batches`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtCollection\Http\Requests\NoticeIndexRequest`
  - `authorize()`: `return Gate::allows('viewAny', Notice::class);`
  - **Regole**:
    - `customer_id`: `['nullable', 'uuid']`
    - `status`: `['nullable', Rule::in(['draft', 'queued', 'sent', 'delivered', 'failed', 'cancelled'])]`
    - `level`: `['nullable', 'integer', 'between:0,3']`
    - `kind`: `['nullable', Rule::in(['reminder', 'messa_in_mora'])]`
    - `batch_id`: `['nullable', 'uuid']`
    - `per_page`: `['nullable', 'integer', 'between:1,100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\DebtCollection\Http\Resources\BatchResource`
  - `id`: `$this->id`
  - `channel`: `$this->channel`
  - `status`: `$this->status`
  - `total`: `(int) $this->total`
  - `sent`: `(int) $this->sent`
  - `failed`: `(int) $this->failed`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `notices`: `NoticeResource::collection($this->whenLoaded('notices'))`
  - **Nested Resource `Modules\DebtCollection\Http\Resources\NoticeResource`**:
    - `id`: `$this->id`
    - `number`: `$this->number`
    - `kind`: `$this->kind`
    - `level`: `(int) $this->level`
    - `customer_id`: `$this->customer_id`
    - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer === null ? null : (trim((string) $this->customer->company_name) !== '' ? (string) $this->customer->company_name : trim($this->customer->first_name . ' ' . $this->customer->last_name)))`
    - `jurisdiction`: `$this->jurisdiction`
    - `currency`: `$this->currency`
    - `principal`: `(string) $this->principal`
    - `interest`: `(string) $this->interest`
    - `fee`: `(string) $this->fee`
    - `total`: `(string) $this->total`
    - `new_due_date`: `$this->new_due_date?->toDateString()`
    - `issued_on`: `$this->issued_on->toDateString()`
    - `channel`: `$this->channel`
    - `status`: `$this->status`
    - `locale`: `$this->locale`
    - `subject`: `$this->subject`
    - `body`: `$this->body`
    - `batch_id`: `$this->batch_id`
    - `pec_message_id`: `$this->pec_message_id`
    - `sent_at`: `$this->sent_at?->toIso8601String()`
    - `error`: `$this->error`
    - `attempts`: `(int) $this->attempts`
    - `charge_receivable_item_id`: `$this->charge_receivable_item_id`
    - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn($line): array => ['receivable_item_id' => $line->receivable_item_id, 'document_number' => $line->document_number, 'due_date' => $line->due_date->toDateString(), 'principal' => (string) $line->principal, 'interest' => (string) $line->interest, 'interest_days' => (int) $line->interest_days, 'rate_percent' => (string) $line->rate_percent])->all())`
    - `receipts`: `$this->whenLoaded('receipts', fn(): array => $this->receipts->map(static fn($receipt): array => ['id' => $receipt->id, 'kind' => $receipt->kind, 'message_id' => $receipt->message_id, 'received_at' => $receipt->received_at->toIso8601String(), 'notes' => $receipt->notes])->all())`
    - `has_pdf`: `true`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->listing->batches()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/debt-collection/batches`

- **Route Name**: `debt-collection.batches.store`
- **Action**: `Modules\DebtCollection\Http\Controllers\NoticeController@storeBatch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtCollection\Http\Requests\CreateBatchRequest`
  - `authorize()`: `return Gate::allows('manage', Notice::class);`
  - **Regole**:
    - `notice_ids`: `['required', 'array', 'min:1', 'max:1000']`
    - `notice_ids.*`: `['uuid']`
    - `channel`: `['required', Rule::in(['email', 'sms', 'whatsapp', 'pec', 'registered_mail'])]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\DebtCollection\Http\Resources\BatchResource`
  - `id`: `$this->id`
  - `channel`: `$this->channel`
  - `status`: `$this->status`
  - `total`: `(int) $this->total`
  - `sent`: `(int) $this->sent`
  - `failed`: `(int) $this->failed`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `notices`: `NoticeResource::collection($this->whenLoaded('notices'))`
  - **Nested Resource `Modules\DebtCollection\Http\Resources\NoticeResource`**:
    - `id`: `$this->id`
    - `number`: `$this->number`
    - `kind`: `$this->kind`
    - `level`: `(int) $this->level`
    - `customer_id`: `$this->customer_id`
    - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer === null ? null : (trim((string) $this->customer->company_name) !== '' ? (string) $this->customer->company_name : trim($this->customer->first_name . ' ' . $this->customer->last_name)))`
    - `jurisdiction`: `$this->jurisdiction`
    - `currency`: `$this->currency`
    - `principal`: `(string) $this->principal`
    - `interest`: `(string) $this->interest`
    - `fee`: `(string) $this->fee`
    - `total`: `(string) $this->total`
    - `new_due_date`: `$this->new_due_date?->toDateString()`
    - `issued_on`: `$this->issued_on->toDateString()`
    - `channel`: `$this->channel`
    - `status`: `$this->status`
    - `locale`: `$this->locale`
    - `subject`: `$this->subject`
    - `body`: `$this->body`
    - `batch_id`: `$this->batch_id`
    - `pec_message_id`: `$this->pec_message_id`
    - `sent_at`: `$this->sent_at?->toIso8601String()`
    - `error`: `$this->error`
    - `attempts`: `(int) $this->attempts`
    - `charge_receivable_item_id`: `$this->charge_receivable_item_id`
    - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn($line): array => ['receivable_item_id' => $line->receivable_item_id, 'document_number' => $line->document_number, 'due_date' => $line->due_date->toDateString(), 'principal' => (string) $line->principal, 'interest' => (string) $line->interest, 'interest_days' => (int) $line->interest_days, 'rate_percent' => (string) $line->rate_percent])->all())`
    - `receipts`: `$this->whenLoaded('receipts', fn(): array => $this->receipts->map(static fn($receipt): array => ['id' => $receipt->id, 'kind' => $receipt->kind, 'message_id' => $receipt->message_id, 'received_at' => $receipt->received_at->toIso8601String(), 'notes' => $receipt->notes])->all())`
    - `has_pdf`: `true`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->createBatch->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/debt-collection/batches/{id}`

- **Route Name**: `debt-collection.batches.show`
- **Action**: `Modules\DebtCollection\Http\Controllers\NoticeController@showBatch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\DebtCollection\Http\Resources\BatchResource`
  - `id`: `$this->id`
  - `channel`: `$this->channel`
  - `status`: `$this->status`
  - `total`: `(int) $this->total`
  - `sent`: `(int) $this->sent`
  - `failed`: `(int) $this->failed`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `notices`: `NoticeResource::collection($this->whenLoaded('notices'))`
  - **Nested Resource `Modules\DebtCollection\Http\Resources\NoticeResource`**:
    - `id`: `$this->id`
    - `number`: `$this->number`
    - `kind`: `$this->kind`
    - `level`: `(int) $this->level`
    - `customer_id`: `$this->customer_id`
    - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer === null ? null : (trim((string) $this->customer->company_name) !== '' ? (string) $this->customer->company_name : trim($this->customer->first_name . ' ' . $this->customer->last_name)))`
    - `jurisdiction`: `$this->jurisdiction`
    - `currency`: `$this->currency`
    - `principal`: `(string) $this->principal`
    - `interest`: `(string) $this->interest`
    - `fee`: `(string) $this->fee`
    - `total`: `(string) $this->total`
    - `new_due_date`: `$this->new_due_date?->toDateString()`
    - `issued_on`: `$this->issued_on->toDateString()`
    - `channel`: `$this->channel`
    - `status`: `$this->status`
    - `locale`: `$this->locale`
    - `subject`: `$this->subject`
    - `body`: `$this->body`
    - `batch_id`: `$this->batch_id`
    - `pec_message_id`: `$this->pec_message_id`
    - `sent_at`: `$this->sent_at?->toIso8601String()`
    - `error`: `$this->error`
    - `attempts`: `(int) $this->attempts`
    - `charge_receivable_item_id`: `$this->charge_receivable_item_id`
    - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn($line): array => ['receivable_item_id' => $line->receivable_item_id, 'document_number' => $line->document_number, 'due_date' => $line->due_date->toDateString(), 'principal' => (string) $line->principal, 'interest' => (string) $line->interest, 'interest_days' => (int) $line->interest_days, 'rate_percent' => (string) $line->rate_percent])->all())`
    - `receipts`: `$this->whenLoaded('receipts', fn(): array => $this->receipts->map(static fn($receipt): array => ['id' => $receipt->id, 'kind' => $receipt->kind, 'message_id' => $receipt->message_id, 'received_at' => $receipt->received_at->toIso8601String(), 'notes' => $receipt->notes])->all())`
    - `has_pdf`: `true`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'notices.customer'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/debt-collection/batches/{id}/retry`

- **Route Name**: `debt-collection.batches.retry`
- **Action**: `Modules\DebtCollection\Http\Controllers\NoticeController@retryBatch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtCollection\Http\Requests\SendNoticeRequest`
  - `authorize()`: `return Gate::allows('manage', Notice::class);`
  - **Regole**:
    - `channel`: `['nullable', Rule::in(['email', 'sms', 'whatsapp', 'pec', 'registered_mail'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DebtCollection\Http\Resources\BatchResource`
  - `id`: `$this->id`
  - `channel`: `$this->channel`
  - `status`: `$this->status`
  - `total`: `(int) $this->total`
  - `sent`: `(int) $this->sent`
  - `failed`: `(int) $this->failed`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `notices`: `NoticeResource::collection($this->whenLoaded('notices'))`
  - **Nested Resource `Modules\DebtCollection\Http\Resources\NoticeResource`**:
    - `id`: `$this->id`
    - `number`: `$this->number`
    - `kind`: `$this->kind`
    - `level`: `(int) $this->level`
    - `customer_id`: `$this->customer_id`
    - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer === null ? null : (trim((string) $this->customer->company_name) !== '' ? (string) $this->customer->company_name : trim($this->customer->first_name . ' ' . $this->customer->last_name)))`
    - `jurisdiction`: `$this->jurisdiction`
    - `currency`: `$this->currency`
    - `principal`: `(string) $this->principal`
    - `interest`: `(string) $this->interest`
    - `fee`: `(string) $this->fee`
    - `total`: `(string) $this->total`
    - `new_due_date`: `$this->new_due_date?->toDateString()`
    - `issued_on`: `$this->issued_on->toDateString()`
    - `channel`: `$this->channel`
    - `status`: `$this->status`
    - `locale`: `$this->locale`
    - `subject`: `$this->subject`
    - `body`: `$this->body`
    - `batch_id`: `$this->batch_id`
    - `pec_message_id`: `$this->pec_message_id`
    - `sent_at`: `$this->sent_at?->toIso8601String()`
    - `error`: `$this->error`
    - `attempts`: `(int) $this->attempts`
    - `charge_receivable_item_id`: `$this->charge_receivable_item_id`
    - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn($line): array => ['receivable_item_id' => $line->receivable_item_id, 'document_number' => $line->document_number, 'due_date' => $line->due_date->toDateString(), 'principal' => (string) $line->principal, 'interest' => (string) $line->interest, 'interest_days' => (int) $line->interest_days, 'rate_percent' => (string) $line->rate_percent])->all())`
    - `receipts`: `$this->whenLoaded('receipts', fn(): array => $this->receipts->map(static fn($receipt): array => ['id' => $receipt->id, 'kind' => $receipt->kind, 'message_id' => $receipt->message_id, 'received_at' => $receipt->received_at->toIso8601String(), 'notes' => $receipt->notes])->all())`
    - `has_pdf`: `true`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->retryBatch->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/debt-collection/calculate`

- **Route Name**: `debt-collection.calculate`
- **Action**: `Modules\DebtCollection\Http\Controllers\ProposalController@calculate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtCollection\Http\Requests\CalculateInterestRequest`
  - `authorize()`: `return Gate::allows('viewAny', Notice::class);`
  - **Regole**:
    - `receivable_item_id`: `['nullable', 'uuid', 'required_without:amount']`
    - `amount`: `['nullable', 'numeric', 'gt:0', 'required_without:receivable_item_id']`
    - `due_date`: `['nullable', 'date_format:Y-m-d', 'required_without:receivable_item_id']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `jurisdiction`: `['nullable', Rule::in(['CH', 'IT'])]`
    - `as_of`: `['nullable', 'date_format:Y-m-d']`
    - `level`: `['nullable', 'integer', 'between:0,3']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->calculation->calculate($this->tenantId(), $input, Carbon::parse($this->asOf($input['as_of'] ?? null))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->calculation->calculate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/debt-collection/customers/{customerId}/history`

- **Route Name**: `debt-collection.customers.history`
- **Action**: `Modules\DebtCollection\Http\Controllers\DossierController@customerHistory`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection`

#### Parametri di Route e Query String
- **Route Params**: `customerId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\DebtCollection\Http\Resources\NoticeResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `kind`: `$this->kind`
  - `level`: `(int) $this->level`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer === null ? null : (trim((string) $this->customer->company_name) !== '' ? (string) $this->customer->company_name : trim($this->customer->first_name . ' ' . $this->customer->last_name)))`
  - `jurisdiction`: `$this->jurisdiction`
  - `currency`: `$this->currency`
  - `principal`: `(string) $this->principal`
  - `interest`: `(string) $this->interest`
  - `fee`: `(string) $this->fee`
  - `total`: `(string) $this->total`
  - `new_due_date`: `$this->new_due_date?->toDateString()`
  - `issued_on`: `$this->issued_on->toDateString()`
  - `channel`: `$this->channel`
  - `status`: `$this->status`
  - `locale`: `$this->locale`
  - `subject`: `$this->subject`
  - `body`: `$this->body`
  - `batch_id`: `$this->batch_id`
  - `pec_message_id`: `$this->pec_message_id`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `error`: `$this->error`
  - `attempts`: `(int) $this->attempts`
  - `charge_receivable_item_id`: `$this->charge_receivable_item_id`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn($line): array => ['receivable_item_id' => $line->receivable_item_id, 'document_number' => $line->document_number, 'due_date' => $line->due_date->toDateString(), 'principal' => (string) $line->principal, 'interest' => (string) $line->interest, 'interest_days' => (int) $line->interest_days, 'rate_percent' => (string) $line->rate_percent])->all())`
  - `receipts`: `$this->whenLoaded('receipts', fn(): array => $this->receipts->map(static fn($receipt): array => ['id' => $receipt->id, 'kind' => $receipt->kind, 'message_id' => $receipt->message_id, 'received_at' => $receipt->received_at->toIso8601String(), 'notes' => $receipt->notes])->all())`
  - `has_pdf`: `true`
- **JsonResource**: `Modules\DebtCollection\Http\Resources\DossierResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer === null ? null : (trim((string) $this->customer->company_name) !== '' ? (string) $this->customer->company_name : trim($this->customer->first_name . ' ' . $this->customer->last_name)))`
  - `currency`: `$this->currency`
  - `principal`: `(string) $this->principal`
  - `interest`: `(string) $this->interest`
  - `fee`: `(string) $this->fee`
  - `total`: `(string) $this->total`
  - `status`: `$this->status`
  - `office`: `$this->office_snapshot`
  - `receivable_item_ids`: `$this->receivable_item_ids`
  - `locale`: `$this->locale`
  - `generated_at`: `$this->generated_at?->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `has_bundle`: `$this->bundle_path !== null`
- **JsonResource**: `Modules\DebtCollection\Http\Resources\ExclusionResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer === null ? null : (trim((string) $this->customer->company_name) !== '' ? (string) $this->customer->company_name : trim($this->customer->first_name . ' ' . $this->customer->last_name)))`
  - `receivable_item_id`: `$this->receivable_item_id`
  - `type`: `$this->type`
  - `reason`: `$this->reason`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `released_at`: `$this->released_at?->toIso8601String()`
  - `release_note`: `$this->release_note`
- **JsonResource**: `Modules\DebtCollection\Http\Resources\PaymentPlanResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer === null ? null : (trim((string) $this->customer->company_name) !== '' ? (string) $this->customer->company_name : trim($this->customer->first_name . ' ' . $this->customer->last_name)))`
  - `currency`: `$this->currency`
  - `total_amount`: `(string) $this->total_amount`
  - `start_date`: `$this->start_date->toDateString()`
  - `end_date`: `$this->end_date->toDateString()`
  - `status`: `$this->status`
  - `receivable_item_ids`: `$this->receivable_item_ids ?? []`
  - `installments`: `$this->installments ?? []`
  - `notes`: `$this->notes`
- **JsonResource**: `Modules\DebtCollection\Http\Resources\EventResource`
  - `id`: `$this->id`
  - `event`: `$this->event`
  - `occurred_at`: `$this->occurred_at->toIso8601String()`
  - `level`: `$this->level`
  - `amount`: `$this->amount === null ? null : (string) $this->amount`
  - `currency`: `$this->currency`
  - `subject_type`: `$this->subject_type`
  - `subject_id`: `$this->subject_id`
  - `payload`: `$this->payload ?? []`
  - `actor_id`: `$this->actor_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->history->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/debt-collection/dashboard`

- **Route Name**: `debt-collection.dashboard`
- **Action**: `Modules\DebtCollection\Http\Controllers\ProposalController@dashboard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->dashboard->handle(new GetDashboardQuery($this->tenantId(), $this->asOf(null))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->dashboard->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/debt-collection/dossiers`

- **Route Name**: `debt-collection.dossiers.index`
- **Action**: `Modules\DebtCollection\Http\Controllers\DossierController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `customer_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\DebtCollection\Http\Resources\DossierResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer === null ? null : (trim((string) $this->customer->company_name) !== '' ? (string) $this->customer->company_name : trim($this->customer->first_name . ' ' . $this->customer->last_name)))`
  - `currency`: `$this->currency`
  - `principal`: `(string) $this->principal`
  - `interest`: `(string) $this->interest`
  - `fee`: `(string) $this->fee`
  - `total`: `(string) $this->total`
  - `status`: `$this->status`
  - `office`: `$this->office_snapshot`
  - `receivable_item_ids`: `$this->receivable_item_ids`
  - `locale`: `$this->locale`
  - `generated_at`: `$this->generated_at?->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `has_bundle`: `$this->bundle_path !== null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->listing->dossiers()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/debt-collection/dossiers`

- **Route Name**: `debt-collection.dossiers.store`
- **Action**: `Modules\DebtCollection\Http\Controllers\DossierController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtCollection\Http\Requests\DossierRequest`
  - `authorize()`: `return Gate::allows('escalate', Notice::class);`
  - **Regole**:
    - `customer_id`: `['required', 'uuid']`
    - `receivable_item_ids`: `['required', 'array', 'min:1']`
    - `receivable_item_ids.*`: `['uuid']`
    - `office_id`: `['nullable', 'uuid']`
    - `locale`: `['nullable', Rule::in(['it', 'en', 'de', 'fr'])]`
    - `as_of`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\DebtCollection\Http\Resources\DossierResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer === null ? null : (trim((string) $this->customer->company_name) !== '' ? (string) $this->customer->company_name : trim($this->customer->first_name . ' ' . $this->customer->last_name)))`
  - `currency`: `$this->currency`
  - `principal`: `(string) $this->principal`
  - `interest`: `(string) $this->interest`
  - `fee`: `(string) $this->fee`
  - `total`: `(string) $this->total`
  - `status`: `$this->status`
  - `office`: `$this->office_snapshot`
  - `receivable_item_ids`: `$this->receivable_item_ids`
  - `locale`: `$this->locale`
  - `generated_at`: `$this->generated_at?->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `has_bundle`: `$this->bundle_path !== null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'customer'`
- **Service / Action Calls**: `$this->generate->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/debt-collection/dossiers/{id}`

- **Route Name**: `debt-collection.dossiers.show`
- **Action**: `Modules\DebtCollection\Http\Controllers\DossierController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\DebtCollection\Http\Resources\DossierResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer === null ? null : (trim((string) $this->customer->company_name) !== '' ? (string) $this->customer->company_name : trim($this->customer->first_name . ' ' . $this->customer->last_name)))`
  - `currency`: `$this->currency`
  - `principal`: `(string) $this->principal`
  - `interest`: `(string) $this->interest`
  - `fee`: `(string) $this->fee`
  - `total`: `(string) $this->total`
  - `status`: `$this->status`
  - `office`: `$this->office_snapshot`
  - `receivable_item_ids`: `$this->receivable_item_ids`
  - `locale`: `$this->locale`
  - `generated_at`: `$this->generated_at?->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `has_bundle`: `$this->bundle_path !== null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'customer'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/debt-collection/dossiers/{id}/bundle`

- **Route Name**: `debt-collection.dossiers.bundle`
- **Action**: `Modules\DebtCollection\Http\Controllers\DossierController@bundle`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection`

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

### `GET|HEAD /api/v1/debt-collection/dossiers/{id}/pdf`

- **Route Name**: `debt-collection.dossiers.pdf`
- **Action**: `Modules\DebtCollection\Http\Controllers\DossierController@pdf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection`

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

### `POST /api/v1/debt-collection/dossiers/{id}/submit`

- **Route Name**: `debt-collection.dossiers.submit`
- **Action**: `Modules\DebtCollection\Http\Controllers\DossierController@submit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\DebtCollection\Http\Resources\DossierResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer === null ? null : (trim((string) $this->customer->company_name) !== '' ? (string) $this->customer->company_name : trim($this->customer->first_name . ' ' . $this->customer->last_name)))`
  - `currency`: `$this->currency`
  - `principal`: `(string) $this->principal`
  - `interest`: `(string) $this->interest`
  - `fee`: `(string) $this->fee`
  - `total`: `(string) $this->total`
  - `status`: `$this->status`
  - `office`: `$this->office_snapshot`
  - `receivable_item_ids`: `$this->receivable_item_ids`
  - `locale`: `$this->locale`
  - `generated_at`: `$this->generated_at?->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `has_bundle`: `$this->bundle_path !== null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'customer'`
- **Service / Action Calls**: `$this->dossiers->submit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/debt-collection/enforcement-offices`

- **Route Name**: `debt-collection.offices.index`
- **Action**: `Modules\DebtCollection\Http\Controllers\ConfigurationController@offices`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\DebtCollection\Http\Resources\EnforcementOfficeResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `postal_code_from`: `$this->postal_code_from`
  - `postal_code_to`: `$this->postal_code_to`
  - `address`: `$this->address`
  - `postal_code`: `$this->postal_code`
  - `city`: `$this->city`
  - `canton`: `$this->canton`
  - `email`: `$this->email`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->configuration->offices()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/debt-collection/enforcement-offices`

- **Route Name**: `debt-collection.offices.store`
- **Action**: `Modules\DebtCollection\Http\Controllers\ConfigurationController@storeOffice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtCollection\Http\Requests\OfficeRequest`
  - `authorize()`: `return Gate::allows('manage', Notice::class);`
  - **Regole**:
    - `name`: `['required', 'string', 'max:200']`
    - `postal_code_from`: `['nullable', 'string', 'max:10']`
    - `postal_code_to`: `['nullable', 'string', 'max:10']`
    - `address`: `['nullable', 'string', 'max:255']`
    - `postal_code`: `['nullable', 'string', 'max:10']`
    - `city`: `['nullable', 'string', 'max:120']`
    - `canton`: `['nullable', 'string', 'size:2']`
    - `email`: `['nullable', 'email', 'max:255']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\DebtCollection\Http\Resources\EnforcementOfficeResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `postal_code_from`: `$this->postal_code_from`
  - `postal_code_to`: `$this->postal_code_to`
  - `address`: `$this->address`
  - `postal_code`: `$this->postal_code`
  - `city`: `$this->city`
  - `canton`: `$this->canton`
  - `email`: `$this->email`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->configuration->saveOffice()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/debt-collection/enforcement-offices/{id}`

- **Route Name**: `debt-collection.offices.update`
- **Action**: `Modules\DebtCollection\Http\Controllers\ConfigurationController@updateOffice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtCollection\Http\Requests\OfficeRequest`
  - `authorize()`: `return Gate::allows('manage', Notice::class);`
  - **Regole**:
    - `name`: `['required', 'string', 'max:200']`
    - `postal_code_from`: `['nullable', 'string', 'max:10']`
    - `postal_code_to`: `['nullable', 'string', 'max:10']`
    - `address`: `['nullable', 'string', 'max:255']`
    - `postal_code`: `['nullable', 'string', 'max:10']`
    - `city`: `['nullable', 'string', 'max:120']`
    - `canton`: `['nullable', 'string', 'size:2']`
    - `email`: `['nullable', 'email', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DebtCollection\Http\Resources\EnforcementOfficeResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `postal_code_from`: `$this->postal_code_from`
  - `postal_code_to`: `$this->postal_code_to`
  - `address`: `$this->address`
  - `postal_code`: `$this->postal_code`
  - `city`: `$this->city`
  - `canton`: `$this->canton`
  - `email`: `$this->email`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->configuration->saveOffice()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/debt-collection/enforcement-offices/{id}`

- **Route Name**: `debt-collection.offices.destroy`
- **Action**: `Modules\DebtCollection\Http\Controllers\ConfigurationController@destroyOffice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Office deleted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/debt-collection/exclusions`

- **Route Name**: `debt-collection.exclusions.index`
- **Action**: `Modules\DebtCollection\Http\Controllers\ExclusionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `customer_id`
  - `active`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\DebtCollection\Http\Resources\ExclusionResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer === null ? null : (trim((string) $this->customer->company_name) !== '' ? (string) $this->customer->company_name : trim($this->customer->first_name . ' ' . $this->customer->last_name)))`
  - `receivable_item_id`: `$this->receivable_item_id`
  - `type`: `$this->type`
  - `reason`: `$this->reason`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `released_at`: `$this->released_at?->toIso8601String()`
  - `release_note`: `$this->release_note`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->listing->exclusions()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/debt-collection/exclusions`

- **Route Name**: `debt-collection.exclusions.store`
- **Action**: `Modules\DebtCollection\Http\Controllers\ExclusionController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtCollection\Http\Requests\ExclusionRequest`
  - `authorize()`: `return Gate::allows('manage', Notice::class);`
  - **Regole**:
    - `customer_id`: `['required', 'uuid']`
    - `receivable_item_id`: `['nullable', 'uuid']`
    - `type`: `['required', Rule::in(['manual', 'dispute', 'legal_hold'])]`
    - `reason`: `['required', 'string', 'max:500']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\DebtCollection\Http\Resources\ExclusionResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer === null ? null : (trim((string) $this->customer->company_name) !== '' ? (string) $this->customer->company_name : trim($this->customer->first_name . ' ' . $this->customer->last_name)))`
  - `receivable_item_id`: `$this->receivable_item_id`
  - `type`: `$this->type`
  - `reason`: `$this->reason`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `released_at`: `$this->released_at?->toIso8601String()`
  - `release_note`: `$this->release_note`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'customer'`
- **Service / Action Calls**: `$this->exclusions->exclude()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/debt-collection/exclusions/{id}/release`

- **Route Name**: `debt-collection.exclusions.release`
- **Action**: `Modules\DebtCollection\Http\Controllers\ExclusionController@release`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtCollection\Http\Requests\ReleaseExclusionRequest`
  - `authorize()`: `return Gate::allows('escalate', Notice::class);`
  - **Regole**:
    - `note`: `['required', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DebtCollection\Http\Resources\ExclusionResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer === null ? null : (trim((string) $this->customer->company_name) !== '' ? (string) $this->customer->company_name : trim($this->customer->first_name . ' ' . $this->customer->last_name)))`
  - `receivable_item_id`: `$this->receivable_item_id`
  - `type`: `$this->type`
  - `reason`: `$this->reason`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `released_at`: `$this->released_at?->toIso8601String()`
  - `release_note`: `$this->release_note`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'customer'`
- **Service / Action Calls**: `$this->exclusions->release()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/debt-collection/interest-rates`

- **Route Name**: `debt-collection.rates.index`
- **Action**: `Modules\DebtCollection\Http\Controllers\ConfigurationController@rates`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `jurisdiction`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\DebtCollection\Http\Resources\InterestRateResource`
  - `id`: `$this->id`
  - `jurisdiction`: `$this->jurisdiction`
  - `kind`: `$this->kind`
  - `base_rate_percent`: `(string) $this->base_rate_percent`
  - `markup_percent`: `(string) $this->markup_percent`
  - `effective_from`: `$this->effective_from->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `is_global`: `$this->tenant_id === null`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->configuration->rates()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/debt-collection/interest-rates`

- **Route Name**: `debt-collection.rates.store`
- **Action**: `Modules\DebtCollection\Http\Controllers\ConfigurationController@storeRate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtCollection\Http\Requests\InterestRateRequest`
  - `authorize()`: `return Gate::allows('manage', Notice::class);`
  - **Regole**:
    - `jurisdiction`: `['required', Rule::in(['CH', 'IT'])]`
    - `kind`: `['nullable', Rule::in(['statutory_ch', 'ecb_it'])]`
    - `base_rate_percent`: `['required', 'numeric', 'between:-5,100']`
    - `markup_percent`: `['nullable', 'numeric', 'between:0,100']`
    - `effective_from`: `['required', 'date_format:Y-m-d']`
    - `effective_to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:effective_from']`
    - `notes`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\DebtCollection\Http\Resources\InterestRateResource`
  - `id`: `$this->id`
  - `jurisdiction`: `$this->jurisdiction`
  - `kind`: `$this->kind`
  - `base_rate_percent`: `(string) $this->base_rate_percent`
  - `markup_percent`: `(string) $this->markup_percent`
  - `effective_from`: `$this->effective_from->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `is_global`: `$this->tenant_id === null`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->configuration->saveRate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/debt-collection/interest-rates/{id}`

- **Route Name**: `debt-collection.rates.update`
- **Action**: `Modules\DebtCollection\Http\Controllers\ConfigurationController@updateRate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtCollection\Http\Requests\InterestRateRequest`
  - `authorize()`: `return Gate::allows('manage', Notice::class);`
  - **Regole**:
    - `jurisdiction`: `['required', Rule::in(['CH', 'IT'])]`
    - `kind`: `['nullable', Rule::in(['statutory_ch', 'ecb_it'])]`
    - `base_rate_percent`: `['required', 'numeric', 'between:-5,100']`
    - `markup_percent`: `['nullable', 'numeric', 'between:0,100']`
    - `effective_from`: `['required', 'date_format:Y-m-d']`
    - `effective_to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:effective_from']`
    - `notes`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DebtCollection\Http\Resources\InterestRateResource`
  - `id`: `$this->id`
  - `jurisdiction`: `$this->jurisdiction`
  - `kind`: `$this->kind`
  - `base_rate_percent`: `(string) $this->base_rate_percent`
  - `markup_percent`: `(string) $this->markup_percent`
  - `effective_from`: `$this->effective_from->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `is_global`: `$this->tenant_id === null`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->configuration->saveRate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/debt-collection/interest-rates/{id}`

- **Route Name**: `debt-collection.rates.destroy`
- **Action**: `Modules\DebtCollection\Http\Controllers\ConfigurationController@destroyRate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Rate deleted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->configuration->deleteRate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/debt-collection/lookups`

- **Route Name**: `debt-collection.lookups`
- **Action**: `Modules\DebtCollection\Http\Controllers\ProposalController@lookups`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['levels' => [0, 1, 2, 3], 'channels' => DispatchService::Channels, 'jurisdictions' => ['CH', 'IT'], 'exclusion_types' => ExclusionService::Types, 'notice_kinds' => ['reminder', 'messa_in_mora'], 'notice_statuses' => ['draft', 'queued', 'sent', 'delivered', 'failed', 'cancelled'], 'receipt_kinds' => ReceiptService::Kinds, 'interest_bases' => InterestCalculator::Bases, 'interest_kinds' => ['statutory_ch', 'ecb_it', 'contractual'], 'currencies' => ['CHF', 'EUR'], 'plan_statuses' => ExclusionService::PlanStatuses, 'template_codes' => ['level_0', 'level_1', 'level_2', 'level_3', 'messa_in_mora']])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/debt-collection/messa-in-mora`

- **Route Name**: `debt-collection.messa-in-mora`
- **Action**: `Modules\DebtCollection\Http\Controllers\DossierController@messaInMora`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtCollection\Http\Requests\MessaInMoraRequest`
  - `authorize()`: `return Gate::allows('escalate', Notice::class);`
  - **Regole**:
    - `customer_id`: `['required', 'uuid']`
    - `receivable_item_ids`: `['required', 'array', 'min:1']`
    - `receivable_item_ids.*`: `['uuid']`
    - `send_pec`: `['nullable', 'boolean']`
    - `locale`: `['nullable', Rule::in(['it', 'en', 'de', 'fr'])]`
    - `as_of`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\DebtCollection\Http\Resources\NoticeResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `kind`: `$this->kind`
  - `level`: `(int) $this->level`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer === null ? null : (trim((string) $this->customer->company_name) !== '' ? (string) $this->customer->company_name : trim($this->customer->first_name . ' ' . $this->customer->last_name)))`
  - `jurisdiction`: `$this->jurisdiction`
  - `currency`: `$this->currency`
  - `principal`: `(string) $this->principal`
  - `interest`: `(string) $this->interest`
  - `fee`: `(string) $this->fee`
  - `total`: `(string) $this->total`
  - `new_due_date`: `$this->new_due_date?->toDateString()`
  - `issued_on`: `$this->issued_on->toDateString()`
  - `channel`: `$this->channel`
  - `status`: `$this->status`
  - `locale`: `$this->locale`
  - `subject`: `$this->subject`
  - `body`: `$this->body`
  - `batch_id`: `$this->batch_id`
  - `pec_message_id`: `$this->pec_message_id`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `error`: `$this->error`
  - `attempts`: `(int) $this->attempts`
  - `charge_receivable_item_id`: `$this->charge_receivable_item_id`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn($line): array => ['receivable_item_id' => $line->receivable_item_id, 'document_number' => $line->document_number, 'due_date' => $line->due_date->toDateString(), 'principal' => (string) $line->principal, 'interest' => (string) $line->interest, 'interest_days' => (int) $line->interest_days, 'rate_percent' => (string) $line->rate_percent])->all())`
  - `receipts`: `$this->whenLoaded('receipts', fn(): array => $this->receipts->map(static fn($receipt): array => ['id' => $receipt->id, 'kind' => $receipt->kind, 'message_id' => $receipt->message_id, 'received_at' => $receipt->received_at->toIso8601String(), 'notes' => $receipt->notes])->all())`
  - `has_pdf`: `true`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'customer'`
- **Service / Action Calls**: `$this->messaInMora->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/debt-collection/notices`

- **Route Name**: `debt-collection.notices.index`
- **Action**: `Modules\DebtCollection\Http\Controllers\NoticeController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtCollection\Http\Requests\NoticeIndexRequest`
  - `authorize()`: `return Gate::allows('viewAny', Notice::class);`
  - **Regole**:
    - `customer_id`: `['nullable', 'uuid']`
    - `status`: `['nullable', Rule::in(['draft', 'queued', 'sent', 'delivered', 'failed', 'cancelled'])]`
    - `level`: `['nullable', 'integer', 'between:0,3']`
    - `kind`: `['nullable', Rule::in(['reminder', 'messa_in_mora'])]`
    - `batch_id`: `['nullable', 'uuid']`
    - `per_page`: `['nullable', 'integer', 'between:1,100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\DebtCollection\Http\Resources\NoticeResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `kind`: `$this->kind`
  - `level`: `(int) $this->level`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer === null ? null : (trim((string) $this->customer->company_name) !== '' ? (string) $this->customer->company_name : trim($this->customer->first_name . ' ' . $this->customer->last_name)))`
  - `jurisdiction`: `$this->jurisdiction`
  - `currency`: `$this->currency`
  - `principal`: `(string) $this->principal`
  - `interest`: `(string) $this->interest`
  - `fee`: `(string) $this->fee`
  - `total`: `(string) $this->total`
  - `new_due_date`: `$this->new_due_date?->toDateString()`
  - `issued_on`: `$this->issued_on->toDateString()`
  - `channel`: `$this->channel`
  - `status`: `$this->status`
  - `locale`: `$this->locale`
  - `subject`: `$this->subject`
  - `body`: `$this->body`
  - `batch_id`: `$this->batch_id`
  - `pec_message_id`: `$this->pec_message_id`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `error`: `$this->error`
  - `attempts`: `(int) $this->attempts`
  - `charge_receivable_item_id`: `$this->charge_receivable_item_id`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn($line): array => ['receivable_item_id' => $line->receivable_item_id, 'document_number' => $line->document_number, 'due_date' => $line->due_date->toDateString(), 'principal' => (string) $line->principal, 'interest' => (string) $line->interest, 'interest_days' => (int) $line->interest_days, 'rate_percent' => (string) $line->rate_percent])->all())`
  - `receipts`: `$this->whenLoaded('receipts', fn(): array => $this->receipts->map(static fn($receipt): array => ['id' => $receipt->id, 'kind' => $receipt->kind, 'message_id' => $receipt->message_id, 'received_at' => $receipt->received_at->toIso8601String(), 'notes' => $receipt->notes])->all())`
  - `has_pdf`: `true`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->listing->notices()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/debt-collection/notices/{id}`

- **Route Name**: `debt-collection.notices.show`
- **Action**: `Modules\DebtCollection\Http\Controllers\NoticeController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\DebtCollection\Http\Resources\NoticeResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `kind`: `$this->kind`
  - `level`: `(int) $this->level`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer === null ? null : (trim((string) $this->customer->company_name) !== '' ? (string) $this->customer->company_name : trim($this->customer->first_name . ' ' . $this->customer->last_name)))`
  - `jurisdiction`: `$this->jurisdiction`
  - `currency`: `$this->currency`
  - `principal`: `(string) $this->principal`
  - `interest`: `(string) $this->interest`
  - `fee`: `(string) $this->fee`
  - `total`: `(string) $this->total`
  - `new_due_date`: `$this->new_due_date?->toDateString()`
  - `issued_on`: `$this->issued_on->toDateString()`
  - `channel`: `$this->channel`
  - `status`: `$this->status`
  - `locale`: `$this->locale`
  - `subject`: `$this->subject`
  - `body`: `$this->body`
  - `batch_id`: `$this->batch_id`
  - `pec_message_id`: `$this->pec_message_id`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `error`: `$this->error`
  - `attempts`: `(int) $this->attempts`
  - `charge_receivable_item_id`: `$this->charge_receivable_item_id`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn($line): array => ['receivable_item_id' => $line->receivable_item_id, 'document_number' => $line->document_number, 'due_date' => $line->due_date->toDateString(), 'principal' => (string) $line->principal, 'interest' => (string) $line->interest, 'interest_days' => (int) $line->interest_days, 'rate_percent' => (string) $line->rate_percent])->all())`
  - `receipts`: `$this->whenLoaded('receipts', fn(): array => $this->receipts->map(static fn($receipt): array => ['id' => $receipt->id, 'kind' => $receipt->kind, 'message_id' => $receipt->message_id, 'received_at' => $receipt->received_at->toIso8601String(), 'notes' => $receipt->notes])->all())`
  - `has_pdf`: `true`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['customer', 'lines', 'receipts']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/debt-collection/notices/{id}/cancel`

- **Route Name**: `debt-collection.notices.cancel`
- **Action**: `Modules\DebtCollection\Http\Controllers\NoticeController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtCollection\Http\Requests\SendNoticeRequest`
  - `authorize()`: `return Gate::allows('manage', Notice::class);`
  - **Regole**:
    - `channel`: `['nullable', Rule::in(['email', 'sms', 'whatsapp', 'pec', 'registered_mail'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DebtCollection\Http\Resources\NoticeResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `kind`: `$this->kind`
  - `level`: `(int) $this->level`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer === null ? null : (trim((string) $this->customer->company_name) !== '' ? (string) $this->customer->company_name : trim($this->customer->first_name . ' ' . $this->customer->last_name)))`
  - `jurisdiction`: `$this->jurisdiction`
  - `currency`: `$this->currency`
  - `principal`: `(string) $this->principal`
  - `interest`: `(string) $this->interest`
  - `fee`: `(string) $this->fee`
  - `total`: `(string) $this->total`
  - `new_due_date`: `$this->new_due_date?->toDateString()`
  - `issued_on`: `$this->issued_on->toDateString()`
  - `channel`: `$this->channel`
  - `status`: `$this->status`
  - `locale`: `$this->locale`
  - `subject`: `$this->subject`
  - `body`: `$this->body`
  - `batch_id`: `$this->batch_id`
  - `pec_message_id`: `$this->pec_message_id`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `error`: `$this->error`
  - `attempts`: `(int) $this->attempts`
  - `charge_receivable_item_id`: `$this->charge_receivable_item_id`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn($line): array => ['receivable_item_id' => $line->receivable_item_id, 'document_number' => $line->document_number, 'due_date' => $line->due_date->toDateString(), 'principal' => (string) $line->principal, 'interest' => (string) $line->interest, 'interest_days' => (int) $line->interest_days, 'rate_percent' => (string) $line->rate_percent])->all())`
  - `receipts`: `$this->whenLoaded('receipts', fn(): array => $this->receipts->map(static fn($receipt): array => ['id' => $receipt->id, 'kind' => $receipt->kind, 'message_id' => $receipt->message_id, 'received_at' => $receipt->received_at->toIso8601String(), 'notes' => $receipt->notes])->all())`
  - `has_pdf`: `true`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'customer'`
- **Service / Action Calls**: `$this->cancel->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/debt-collection/notices/{id}/export`

- **Route Name**: `debt-collection.notices.export`
- **Action**: `Modules\DebtCollection\Http\Controllers\NoticeController@exportPackage`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->export->package()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/debt-collection/notices/{id}/pdf`

- **Route Name**: `debt-collection.notices.pdf`
- **Action**: `Modules\DebtCollection\Http\Controllers\NoticeController@pdf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Service / Action Calls**: `$this->renderer->pdf()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/debt-collection/notices/{id}/pec-receipts`

- **Route Name**: `debt-collection.notices.receipts`
- **Action**: `Modules\DebtCollection\Http\Controllers\NoticeController@recordReceipt`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtCollection\Http\Requests\ReceiptRequest`
  - `authorize()`: `return Gate::allows('manage', Notice::class);`
  - **Regole**:
    - `kind`: `['required', Rule::in(['accettazione', 'consegna', 'mancata_consegna', 'non_accettazione'])]`
    - `message_id`: `['nullable', 'string', 'max:255']`
    - `received_at`: `['nullable', 'date']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\DebtCollection\Http\Resources\NoticeResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `kind`: `$this->kind`
  - `level`: `(int) $this->level`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer === null ? null : (trim((string) $this->customer->company_name) !== '' ? (string) $this->customer->company_name : trim($this->customer->first_name . ' ' . $this->customer->last_name)))`
  - `jurisdiction`: `$this->jurisdiction`
  - `currency`: `$this->currency`
  - `principal`: `(string) $this->principal`
  - `interest`: `(string) $this->interest`
  - `fee`: `(string) $this->fee`
  - `total`: `(string) $this->total`
  - `new_due_date`: `$this->new_due_date?->toDateString()`
  - `issued_on`: `$this->issued_on->toDateString()`
  - `channel`: `$this->channel`
  - `status`: `$this->status`
  - `locale`: `$this->locale`
  - `subject`: `$this->subject`
  - `body`: `$this->body`
  - `batch_id`: `$this->batch_id`
  - `pec_message_id`: `$this->pec_message_id`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `error`: `$this->error`
  - `attempts`: `(int) $this->attempts`
  - `charge_receivable_item_id`: `$this->charge_receivable_item_id`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn($line): array => ['receivable_item_id' => $line->receivable_item_id, 'document_number' => $line->document_number, 'due_date' => $line->due_date->toDateString(), 'principal' => (string) $line->principal, 'interest' => (string) $line->interest, 'interest_days' => (int) $line->interest_days, 'rate_percent' => (string) $line->rate_percent])->all())`
  - `receipts`: `$this->whenLoaded('receipts', fn(): array => $this->receipts->map(static fn($receipt): array => ['id' => $receipt->id, 'kind' => $receipt->kind, 'message_id' => $receipt->message_id, 'received_at' => $receipt->received_at->toIso8601String(), 'notes' => $receipt->notes])->all())`
  - `has_pdf`: `true`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['customer', 'lines', 'receipts']`
- **Service / Action Calls**: `$this->receipt->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/debt-collection/notices/{id}/send`

- **Route Name**: `debt-collection.notices.send`
- **Action**: `Modules\DebtCollection\Http\Controllers\NoticeController@send`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtCollection\Http\Requests\SendNoticeRequest`
  - `authorize()`: `return Gate::allows('manage', Notice::class);`
  - **Regole**:
    - `channel`: `['nullable', Rule::in(['email', 'sms', 'whatsapp', 'pec', 'registered_mail'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DebtCollection\Http\Resources\NoticeResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `kind`: `$this->kind`
  - `level`: `(int) $this->level`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer === null ? null : (trim((string) $this->customer->company_name) !== '' ? (string) $this->customer->company_name : trim($this->customer->first_name . ' ' . $this->customer->last_name)))`
  - `jurisdiction`: `$this->jurisdiction`
  - `currency`: `$this->currency`
  - `principal`: `(string) $this->principal`
  - `interest`: `(string) $this->interest`
  - `fee`: `(string) $this->fee`
  - `total`: `(string) $this->total`
  - `new_due_date`: `$this->new_due_date?->toDateString()`
  - `issued_on`: `$this->issued_on->toDateString()`
  - `channel`: `$this->channel`
  - `status`: `$this->status`
  - `locale`: `$this->locale`
  - `subject`: `$this->subject`
  - `body`: `$this->body`
  - `batch_id`: `$this->batch_id`
  - `pec_message_id`: `$this->pec_message_id`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `error`: `$this->error`
  - `attempts`: `(int) $this->attempts`
  - `charge_receivable_item_id`: `$this->charge_receivable_item_id`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn($line): array => ['receivable_item_id' => $line->receivable_item_id, 'document_number' => $line->document_number, 'due_date' => $line->due_date->toDateString(), 'principal' => (string) $line->principal, 'interest' => (string) $line->interest, 'interest_days' => (int) $line->interest_days, 'rate_percent' => (string) $line->rate_percent])->all())`
  - `receipts`: `$this->whenLoaded('receipts', fn(): array => $this->receipts->map(static fn($receipt): array => ['id' => $receipt->id, 'kind' => $receipt->kind, 'message_id' => $receipt->message_id, 'received_at' => $receipt->received_at->toIso8601String(), 'notes' => $receipt->notes])->all())`
  - `has_pdf`: `true`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'customer'`
- **Service / Action Calls**: `$this->send->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/debt-collection/payment-plans`

- **Route Name**: `debt-collection.plans.index`
- **Action**: `Modules\DebtCollection\Http\Controllers\ExclusionController@plans`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `customer_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\DebtCollection\Http\Resources\PaymentPlanResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer === null ? null : (trim((string) $this->customer->company_name) !== '' ? (string) $this->customer->company_name : trim($this->customer->first_name . ' ' . $this->customer->last_name)))`
  - `currency`: `$this->currency`
  - `total_amount`: `(string) $this->total_amount`
  - `start_date`: `$this->start_date->toDateString()`
  - `end_date`: `$this->end_date->toDateString()`
  - `status`: `$this->status`
  - `receivable_item_ids`: `$this->receivable_item_ids ?? []`
  - `installments`: `$this->installments ?? []`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->listing->plans()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/debt-collection/payment-plans`

- **Route Name**: `debt-collection.plans.store`
- **Action**: `Modules\DebtCollection\Http\Controllers\ExclusionController@storePlan`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtCollection\Http\Requests\PaymentPlanRequest`
  - `authorize()`: `return Gate::allows('manage', Notice::class);`
  - **Regole**:
    - `customer_id`: `['required', 'uuid']`
    - `currency`: `['required', 'string', 'size:3']`
    - `total_amount`: `['required', 'numeric', 'gt:0']`
    - `start_date`: `['required', 'date_format:Y-m-d']`
    - `end_date`: `['required', 'date_format:Y-m-d', 'after_or_equal:start_date']`
    - `receivable_item_ids`: `['nullable', 'array']`
    - `receivable_item_ids.*`: `['uuid']`
    - `installments`: `['nullable', 'array', 'max:120']`
    - `installments.*.due_date`: `['required', 'date_format:Y-m-d']`
    - `installments.*.amount`: `['required', 'numeric', 'gt:0']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\DebtCollection\Http\Resources\PaymentPlanResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer === null ? null : (trim((string) $this->customer->company_name) !== '' ? (string) $this->customer->company_name : trim($this->customer->first_name . ' ' . $this->customer->last_name)))`
  - `currency`: `$this->currency`
  - `total_amount`: `(string) $this->total_amount`
  - `start_date`: `$this->start_date->toDateString()`
  - `end_date`: `$this->end_date->toDateString()`
  - `status`: `$this->status`
  - `receivable_item_ids`: `$this->receivable_item_ids ?? []`
  - `installments`: `$this->installments ?? []`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'customer'`
- **Service / Action Calls**: `$this->exclusions->createPlan()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/debt-collection/payment-plans/{id}/{transition}`

- **Route Name**: `debt-collection.plans.transition`
- **Action**: `Modules\DebtCollection\Http\Controllers\ExclusionController@transition`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection`

#### Parametri di Route e Query String
- **Route Params**: `id`, `transition`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\DebtCollection\Http\Resources\PaymentPlanResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer === null ? null : (trim((string) $this->customer->company_name) !== '' ? (string) $this->customer->company_name : trim($this->customer->first_name . ' ' . $this->customer->last_name)))`
  - `currency`: `$this->currency`
  - `total_amount`: `(string) $this->total_amount`
  - `start_date`: `$this->start_date->toDateString()`
  - `end_date`: `$this->end_date->toDateString()`
  - `status`: `$this->status`
  - `receivable_item_ids`: `$this->receivable_item_ids ?? []`
  - `installments`: `$this->installments ?? []`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'customer'`
- **Service / Action Calls**: `$this->exclusions->transitionPlan()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/debt-collection/policies`

- **Route Name**: `debt-collection.policies.index`
- **Action**: `Modules\DebtCollection\Http\Controllers\ConfigurationController@policies`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\DebtCollection\Http\Resources\PolicyResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `jurisdiction`: `$this->jurisdiction`
  - `currency`: `$this->currency`
  - `customer_id`: `$this->customer_id`
  - `is_default`: `(bool) $this->is_default`
  - `is_active`: `(bool) $this->is_active`
  - `min_overdue_amount`: `(string) $this->min_overdue_amount`
  - `interest_basis`: `$this->interest_basis`
  - `contractual_rate_percent`: `$this->contractual_rate_percent === null ? null : (string) $this->contractual_rate_percent`
  - `levels`: `$this->whenLoaded('levels', fn(): array => $this->levels->map(static fn($level): array => ['id' => $level->id, 'level' => (int) $level->level, 'min_days_overdue' => (int) $level->min_days_overdue, 'wait_days' => (int) $level->wait_days, 'deadline_days' => (int) $level->deadline_days, 'fee_amount' => (string) $level->fee_amount, 'charge_interest' => (bool) $level->charge_interest, 'channels' => $level->channels ?? [], 'legal_warning' => (bool) $level->legal_warning, 'is_active' => (bool) $level->is_active])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->configuration->policies()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/debt-collection/policies`

- **Route Name**: `debt-collection.policies.store`
- **Action**: `Modules\DebtCollection\Http\Controllers\ConfigurationController@storePolicy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtCollection\Http\Requests\PolicyRequest`
  - `authorize()`: `return Gate::allows('manage', Notice::class);`
  - **Regole**:
    - `name`: `['required', 'string', 'max:150']`
    - `jurisdiction`: `['required', Rule::in(['CH', 'IT'])]`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `customer_id`: `['nullable', 'uuid']`
    - `is_default`: `['nullable', 'boolean']`
    - `is_active`: `['nullable', 'boolean']`
    - `min_overdue_amount`: `['nullable', 'numeric', 'min:0']`
    - `interest_basis`: `['nullable', Rule::in(['actual_365', 'actual_360', 'actual_actual'])]`
    - `contractual_rate_percent`: `['nullable', 'numeric', 'between:0,100']`
    - `levels`: `['required', 'array', 'min:1', 'max:4']`
    - `levels.*.level`: `['required', 'integer', 'between:0,3', 'distinct']`
    - `levels.*.min_days_overdue`: `['required', 'integer', 'between:-365,3650']`
    - `levels.*.wait_days`: `['nullable', 'integer', 'between:0,365']`
    - `levels.*.deadline_days`: `['nullable', 'integer', 'between:0,365']`
    - `levels.*.fee_amount`: `['nullable', 'numeric', 'min:0']`
    - `levels.*.charge_interest`: `['nullable', 'boolean']`
    - `levels.*.channels`: `['nullable', 'array']`
    - `levels.*.channels.*`: `[Rule::in(['email', 'sms', 'whatsapp', 'pec', 'registered_mail'])]`
    - `levels.*.legal_warning`: `['nullable', 'boolean']`
    - `levels.*.is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\DebtCollection\Http\Resources\PolicyResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `jurisdiction`: `$this->jurisdiction`
  - `currency`: `$this->currency`
  - `customer_id`: `$this->customer_id`
  - `is_default`: `(bool) $this->is_default`
  - `is_active`: `(bool) $this->is_active`
  - `min_overdue_amount`: `(string) $this->min_overdue_amount`
  - `interest_basis`: `$this->interest_basis`
  - `contractual_rate_percent`: `$this->contractual_rate_percent === null ? null : (string) $this->contractual_rate_percent`
  - `levels`: `$this->whenLoaded('levels', fn(): array => $this->levels->map(static fn($level): array => ['id' => $level->id, 'level' => (int) $level->level, 'min_days_overdue' => (int) $level->min_days_overdue, 'wait_days' => (int) $level->wait_days, 'deadline_days' => (int) $level->deadline_days, 'fee_amount' => (string) $level->fee_amount, 'charge_interest' => (bool) $level->charge_interest, 'channels' => $level->channels ?? [], 'legal_warning' => (bool) $level->legal_warning, 'is_active' => (bool) $level->is_active])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->configuration->savePolicy()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/debt-collection/policies/{id}`

- **Route Name**: `debt-collection.policies.show`
- **Action**: `Modules\DebtCollection\Http\Controllers\ConfigurationController@showPolicy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\DebtCollection\Http\Resources\PolicyResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `jurisdiction`: `$this->jurisdiction`
  - `currency`: `$this->currency`
  - `customer_id`: `$this->customer_id`
  - `is_default`: `(bool) $this->is_default`
  - `is_active`: `(bool) $this->is_active`
  - `min_overdue_amount`: `(string) $this->min_overdue_amount`
  - `interest_basis`: `$this->interest_basis`
  - `contractual_rate_percent`: `$this->contractual_rate_percent === null ? null : (string) $this->contractual_rate_percent`
  - `levels`: `$this->whenLoaded('levels', fn(): array => $this->levels->map(static fn($level): array => ['id' => $level->id, 'level' => (int) $level->level, 'min_days_overdue' => (int) $level->min_days_overdue, 'wait_days' => (int) $level->wait_days, 'deadline_days' => (int) $level->deadline_days, 'fee_amount' => (string) $level->fee_amount, 'charge_interest' => (bool) $level->charge_interest, 'channels' => $level->channels ?? [], 'legal_warning' => (bool) $level->legal_warning, 'is_active' => (bool) $level->is_active])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'levels'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/debt-collection/policies/{id}`

- **Route Name**: `debt-collection.policies.update`
- **Action**: `Modules\DebtCollection\Http\Controllers\ConfigurationController@updatePolicy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtCollection\Http\Requests\PolicyRequest`
  - `authorize()`: `return Gate::allows('manage', Notice::class);`
  - **Regole**:
    - `name`: `['required', 'string', 'max:150']`
    - `jurisdiction`: `['required', Rule::in(['CH', 'IT'])]`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `customer_id`: `['nullable', 'uuid']`
    - `is_default`: `['nullable', 'boolean']`
    - `is_active`: `['nullable', 'boolean']`
    - `min_overdue_amount`: `['nullable', 'numeric', 'min:0']`
    - `interest_basis`: `['nullable', Rule::in(['actual_365', 'actual_360', 'actual_actual'])]`
    - `contractual_rate_percent`: `['nullable', 'numeric', 'between:0,100']`
    - `levels`: `['required', 'array', 'min:1', 'max:4']`
    - `levels.*.level`: `['required', 'integer', 'between:0,3', 'distinct']`
    - `levels.*.min_days_overdue`: `['required', 'integer', 'between:-365,3650']`
    - `levels.*.wait_days`: `['nullable', 'integer', 'between:0,365']`
    - `levels.*.deadline_days`: `['nullable', 'integer', 'between:0,365']`
    - `levels.*.fee_amount`: `['nullable', 'numeric', 'min:0']`
    - `levels.*.charge_interest`: `['nullable', 'boolean']`
    - `levels.*.channels`: `['nullable', 'array']`
    - `levels.*.channels.*`: `[Rule::in(['email', 'sms', 'whatsapp', 'pec', 'registered_mail'])]`
    - `levels.*.legal_warning`: `['nullable', 'boolean']`
    - `levels.*.is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DebtCollection\Http\Resources\PolicyResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `jurisdiction`: `$this->jurisdiction`
  - `currency`: `$this->currency`
  - `customer_id`: `$this->customer_id`
  - `is_default`: `(bool) $this->is_default`
  - `is_active`: `(bool) $this->is_active`
  - `min_overdue_amount`: `(string) $this->min_overdue_amount`
  - `interest_basis`: `$this->interest_basis`
  - `contractual_rate_percent`: `$this->contractual_rate_percent === null ? null : (string) $this->contractual_rate_percent`
  - `levels`: `$this->whenLoaded('levels', fn(): array => $this->levels->map(static fn($level): array => ['id' => $level->id, 'level' => (int) $level->level, 'min_days_overdue' => (int) $level->min_days_overdue, 'wait_days' => (int) $level->wait_days, 'deadline_days' => (int) $level->deadline_days, 'fee_amount' => (string) $level->fee_amount, 'charge_interest' => (bool) $level->charge_interest, 'channels' => $level->channels ?? [], 'legal_warning' => (bool) $level->legal_warning, 'is_active' => (bool) $level->is_active])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->configuration->savePolicy()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/debt-collection/policies/{id}`

- **Route Name**: `debt-collection.policies.destroy`
- **Action**: `Modules\DebtCollection\Http\Controllers\ConfigurationController@destroyPolicy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Policy deleted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->configuration->deletePolicy()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/debt-collection/proposals`

- **Route Name**: `debt-collection.proposals.index`
- **Action**: `Modules\DebtCollection\Http\Controllers\ProposalController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtCollection\Http\Requests\ProposalIndexRequest`
  - `authorize()`: `return Gate::allows('viewAny', Notice::class);`
  - **Regole**:
    - `as_of`: `['nullable', 'date_format:Y-m-d']`
    - `jurisdiction`: `['nullable', Rule::in(['CH', 'IT'])]`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `customer_id`: `['nullable', 'uuid']`
    - `level`: `['nullable', 'integer', 'between:0,3']`
    - `include_excluded`: `['nullable', 'boolean']`
    - `search`: `['nullable', 'string', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->proposals->handle(new ListProposalsQuery($this->tenantId(), $filters, $this->asOf($request->validated('as_of')))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->proposals->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/debt-collection/proposals/generate`

- **Route Name**: `debt-collection.proposals.generate`
- **Action**: `Modules\DebtCollection\Http\Controllers\ProposalController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtCollection\Http\Requests\GenerateNoticesRequest`
  - `authorize()`: `return Gate::allows('manage', Notice::class);`
  - **Regole**:
    - `groups`: `['required', 'array', 'min:1', 'max:500']`
    - `groups.*.customer_id`: `['required', 'uuid']`
    - `groups.*.currency`: `['required', 'string', 'size:3']`
    - `groups.*.level`: `['required', 'integer', 'between:0,3']`
    - `groups.*.receivable_item_ids`: `['required', 'array', 'min:1']`
    - `groups.*.receivable_item_ids.*`: `['uuid']`
    - `as_of`: `['nullable', 'date_format:Y-m-d']`
    - `channel`: `['required', Rule::in(['email', 'sms', 'whatsapp', 'pec', 'registered_mail'])]`
    - `locale`: `['nullable', Rule::in(['it', 'en', 'de', 'fr'])]`
    - `post_charges`: `['nullable', 'boolean']`
    - `dispatch`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\DebtCollection\Http\Resources\NoticeResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `kind`: `$this->kind`
  - `level`: `(int) $this->level`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer === null ? null : (trim((string) $this->customer->company_name) !== '' ? (string) $this->customer->company_name : trim($this->customer->first_name . ' ' . $this->customer->last_name)))`
  - `jurisdiction`: `$this->jurisdiction`
  - `currency`: `$this->currency`
  - `principal`: `(string) $this->principal`
  - `interest`: `(string) $this->interest`
  - `fee`: `(string) $this->fee`
  - `total`: `(string) $this->total`
  - `new_due_date`: `$this->new_due_date?->toDateString()`
  - `issued_on`: `$this->issued_on->toDateString()`
  - `channel`: `$this->channel`
  - `status`: `$this->status`
  - `locale`: `$this->locale`
  - `subject`: `$this->subject`
  - `body`: `$this->body`
  - `batch_id`: `$this->batch_id`
  - `pec_message_id`: `$this->pec_message_id`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `error`: `$this->error`
  - `attempts`: `(int) $this->attempts`
  - `charge_receivable_item_id`: `$this->charge_receivable_item_id`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn($line): array => ['receivable_item_id' => $line->receivable_item_id, 'document_number' => $line->document_number, 'due_date' => $line->due_date->toDateString(), 'principal' => (string) $line->principal, 'interest' => (string) $line->interest, 'interest_days' => (int) $line->interest_days, 'rate_percent' => (string) $line->rate_percent])->all())`
  - `receipts`: `$this->whenLoaded('receipts', fn(): array => $this->receipts->map(static fn($receipt): array => ['id' => $receipt->id, 'kind' => $receipt->kind, 'message_id' => $receipt->message_id, 'received_at' => $receipt->received_at->toIso8601String(), 'notes' => $receipt->notes])->all())`
  - `has_pdf`: `true`
- **JsonResource**: `Modules\DebtCollection\Http\Resources\BatchResource`
  - `id`: `$this->id`
  - `channel`: `$this->channel`
  - `status`: `$this->status`
  - `total`: `(int) $this->total`
  - `sent`: `(int) $this->sent`
  - `failed`: `(int) $this->failed`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `notices`: `NoticeResource::collection($this->whenLoaded('notices'))`
  - **Nested Resource `Modules\DebtCollection\Http\Resources\NoticeResource`**:
    - `id`: `$this->id`
    - `number`: `$this->number`
    - `kind`: `$this->kind`
    - `level`: `(int) $this->level`
    - `customer_id`: `$this->customer_id`
    - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer === null ? null : (trim((string) $this->customer->company_name) !== '' ? (string) $this->customer->company_name : trim($this->customer->first_name . ' ' . $this->customer->last_name)))`
    - `jurisdiction`: `$this->jurisdiction`
    - `currency`: `$this->currency`
    - `principal`: `(string) $this->principal`
    - `interest`: `(string) $this->interest`
    - `fee`: `(string) $this->fee`
    - `total`: `(string) $this->total`
    - `new_due_date`: `$this->new_due_date?->toDateString()`
    - `issued_on`: `$this->issued_on->toDateString()`
    - `channel`: `$this->channel`
    - `status`: `$this->status`
    - `locale`: `$this->locale`
    - `subject`: `$this->subject`
    - `body`: `$this->body`
    - `batch_id`: `$this->batch_id`
    - `pec_message_id`: `$this->pec_message_id`
    - `sent_at`: `$this->sent_at?->toIso8601String()`
    - `error`: `$this->error`
    - `attempts`: `(int) $this->attempts`
    - `charge_receivable_item_id`: `$this->charge_receivable_item_id`
    - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn($line): array => ['receivable_item_id' => $line->receivable_item_id, 'document_number' => $line->document_number, 'due_date' => $line->due_date->toDateString(), 'principal' => (string) $line->principal, 'interest' => (string) $line->interest, 'interest_days' => (int) $line->interest_days, 'rate_percent' => (string) $line->rate_percent])->all())`
    - `receipts`: `$this->whenLoaded('receipts', fn(): array => $this->receipts->map(static fn($receipt): array => ['id' => $receipt->id, 'kind' => $receipt->kind, 'message_id' => $receipt->message_id, 'received_at' => $receipt->received_at->toIso8601String(), 'notes' => $receipt->notes])->all())`
    - `has_pdf`: `true`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->generate->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/debt-collection/templates`

- **Route Name**: `debt-collection.templates.index`
- **Action**: `Modules\DebtCollection\Http\Controllers\ConfigurationController@templates`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `code`
  - `locale`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\DebtCollection\Http\Resources\TemplateResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `locale`: `$this->locale`
  - `jurisdiction`: `$this->jurisdiction`
  - `subject`: `$this->subject`
  - `body`: `$this->body`
  - `is_global`: `$this->tenant_id === null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->configuration->templates()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/debt-collection/templates/{id}`

- **Route Name**: `debt-collection.templates.update`
- **Action**: `Modules\DebtCollection\Http\Controllers\ConfigurationController@updateTemplate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_collection`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtCollection\Http\Requests\TemplateRequest`
  - `authorize()`: `return Gate::allows('manage', Notice::class);`
  - **Regole**:
    - `subject`: `['nullable', 'string', 'max:255']`
    - `body`: `['required', 'string', 'max:20000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DebtCollection\Http\Resources\TemplateResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `locale`: `$this->locale`
  - `jurisdiction`: `$this->jurisdiction`
  - `subject`: `$this->subject`
  - `body`: `$this->body`
  - `is_global`: `$this->tenant_id === null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->configuration->saveTemplate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

