# Modulo: TENDER MANAGEMENT

Totale endpoint: **40**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/tender-management/alerts` | `tender-management.alerts.index` | `Modules\TenderManagement\Http\Controllers\AlertController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management` |
| `POST` | `/api/v1/tender-management/alerts/{id}/acknowledge` | `tender-management.alerts.acknowledge` | `Modules\TenderManagement\Http\Controllers\AlertController@acknowledge` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management` |
| `GET|HEAD` | `/api/v1/tender-management/benchmarks` | `tender-management.benchmarks.index` | `Modules\TenderManagement\Http\Controllers\BenchmarkController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management` |
| `POST` | `/api/v1/tender-management/benchmarks` | `tender-management.benchmarks.store` | `Modules\TenderManagement\Http\Controllers\BenchmarkController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management` |
| `GET|HEAD` | `/api/v1/tender-management/benchmarks/statistics` | `tender-management.benchmarks.statistics` | `Modules\TenderManagement\Http\Controllers\BenchmarkController@statistics` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management` |
| `PUT` | `/api/v1/tender-management/benchmarks/{id}` | `tender-management.benchmarks.update` | `Modules\TenderManagement\Http\Controllers\BenchmarkController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management` |
| `DELETE` | `/api/v1/tender-management/benchmarks/{id}` | `tender-management.benchmarks.destroy` | `Modules\TenderManagement\Http\Controllers\BenchmarkController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management` |
| `GET|HEAD` | `/api/v1/tender-management/dashboard` | `tender-management.dashboard` | `Modules\TenderManagement\Http\Controllers\LookupController@dashboard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management` |
| `GET|HEAD` | `/api/v1/tender-management/lookups` | `tender-management.lookups` | `Modules\TenderManagement\Http\Controllers\LookupController@lookups` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management` |
| `GET|HEAD` | `/api/v1/tender-management/notices` | `tender-management.notices.index` | `Modules\TenderManagement\Http\Controllers\NoticeController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management` |
| `POST` | `/api/v1/tender-management/notices` | `tender-management.notices.store` | `Modules\TenderManagement\Http\Controllers\NoticeController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management` |
| `POST` | `/api/v1/tender-management/notices/ingest-simap` | `tender-management.notices.ingest-simap` | `Modules\TenderManagement\Http\Controllers\NoticeController@ingestSimap` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management` |
| `GET|HEAD` | `/api/v1/tender-management/notices/{id}` | `tender-management.notices.show` | `Modules\TenderManagement\Http\Controllers\NoticeController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management` |
| `PUT` | `/api/v1/tender-management/notices/{id}` | `tender-management.notices.update` | `Modules\TenderManagement\Http\Controllers\NoticeController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management` |
| `DELETE` | `/api/v1/tender-management/notices/{id}` | `tender-management.notices.destroy` | `Modules\TenderManagement\Http\Controllers\NoticeController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management` |
| `GET|HEAD` | `/api/v1/tender-management/participations` | `tender-management.participations.index` | `Modules\TenderManagement\Http\Controllers\ParticipationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management` |
| `POST` | `/api/v1/tender-management/participations` | `tender-management.participations.store` | `Modules\TenderManagement\Http\Controllers\ParticipationController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management` |
| `GET|HEAD` | `/api/v1/tender-management/participations/{id}` | `tender-management.participations.show` | `Modules\TenderManagement\Http\Controllers\ParticipationController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management` |
| `PUT` | `/api/v1/tender-management/participations/{id}` | `tender-management.participations.update` | `Modules\TenderManagement\Http\Controllers\ParticipationController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management` |
| `DELETE` | `/api/v1/tender-management/participations/{id}` | `tender-management.participations.destroy` | `Modules\TenderManagement\Http\Controllers\ParticipationController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management` |
| `POST` | `/api/v1/tender-management/participations/{id}/convert` | `tender-management.participations.convert` | `Modules\TenderManagement\Http\Controllers\ParticipationController@convert` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management` |
| `POST` | `/api/v1/tender-management/participations/{id}/economic-offer` | `tender-management.participations.economic-offer` | `Modules\TenderManagement\Http\Controllers\ParticipationController@economicOffer` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management` |
| `GET|HEAD` | `/api/v1/tender-management/participations/{id}/edgue` | `tender-management.participations.edgue` | `Modules\TenderManagement\Http\Controllers\ParticipationController@edgue` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management` |
| `GET|HEAD` | `/api/v1/tender-management/participations/{id}/edgue/download` | `tender-management.participations.edgue-download` | `Modules\TenderManagement\Http\Controllers\ParticipationController@edgueDownload` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management` |
| `PUT` | `/api/v1/tender-management/participations/{id}/envelopes/{envelope}` | `tender-management.envelopes.define` | `Modules\TenderManagement\Http\Controllers\EnvelopeController@define` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management` |
| `POST` | `/api/v1/tender-management/participations/{id}/envelopes/{envelope}/documents` | `tender-management.envelopes.upload` | `Modules\TenderManagement\Http\Controllers\EnvelopeController@upload` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management` |
| `DELETE` | `/api/v1/tender-management/participations/{id}/envelopes/{envelope}/documents/{docKey}` | `tender-management.envelopes.remove` | `Modules\TenderManagement\Http\Controllers\EnvelopeController@remove` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management` |
| `POST` | `/api/v1/tender-management/participations/{id}/envelopes/{envelope}/seed` | `tender-management.envelopes.seed` | `Modules\TenderManagement\Http\Controllers\EnvelopeController@seed` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management` |
| `POST` | `/api/v1/tender-management/participations/{id}/evaluate-eligibility` | `tender-management.participations.evaluate` | `Modules\TenderManagement\Http\Controllers\ParticipationController@evaluate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management` |
| `GET|HEAD` | `/api/v1/tender-management/participations/{id}/readiness` | `tender-management.participations.readiness` | `Modules\TenderManagement\Http\Controllers\ParticipationController@readiness` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management` |
| `POST` | `/api/v1/tender-management/participations/{id}/submit` | `tender-management.participations.submit` | `Modules\TenderManagement\Http\Controllers\ParticipationController@submit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management` |
| `POST` | `/api/v1/tender-management/participations/{id}/transition` | `tender-management.participations.transition` | `Modules\TenderManagement\Http\Controllers\ParticipationController@transition` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management` |
| `GET|HEAD` | `/api/v1/tender-management/vault/documents` | `tender-management.vault.index` | `Modules\TenderManagement\Http\Controllers\VaultController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management` |
| `POST` | `/api/v1/tender-management/vault/documents` | `tender-management.vault.store` | `Modules\TenderManagement\Http\Controllers\VaultController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management` |
| `GET|HEAD` | `/api/v1/tender-management/vault/documents/{id}` | `tender-management.vault.show` | `Modules\TenderManagement\Http\Controllers\VaultController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management` |
| `PUT` | `/api/v1/tender-management/vault/documents/{id}` | `tender-management.vault.update` | `Modules\TenderManagement\Http\Controllers\VaultController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management` |
| `DELETE` | `/api/v1/tender-management/vault/documents/{id}` | `tender-management.vault.destroy` | `Modules\TenderManagement\Http\Controllers\VaultController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management` |
| `POST` | `/api/v1/tender-management/vault/documents/{id}/renew` | `tender-management.vault.renew` | `Modules\TenderManagement\Http\Controllers\VaultController@renew` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management` |
| `POST` | `/api/v1/tender-management/vault/documents/{id}/sync-fvoe` | `tender-management.vault.sync-fvoe` | `Modules\TenderManagement\Http\Controllers\VaultController@syncFvoe` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management` |
| `GET|HEAD` | `/api/v1/tender-management/vault/overview` | `tender-management.vault.overview` | `Modules\TenderManagement\Http\Controllers\VaultController@overview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/tender-management/alerts`

- **Route Name**: `tender-management.alerts.index`
- **Action**: `Modules\TenderManagement\Http\Controllers\AlertController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `acknowledged`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TenderManagement\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['nullable', 'string', 'max:100']`
    - `status`: `['nullable', 'string', 'max:30']`
    - `jurisdiction`: `['nullable', 'string', Rule::in([...Jurisdiction::values(), 'IT', 'CH'])]`
    - `participation_status`: `['nullable', Rule::in(array_map(static fn(ParticipationStatus $status): string => $status->value, ParticipationStatus::cases()))]`
    - `doc_type`: `['nullable', Rule::in(VaultDocType::values())]`
    - `verification_status`: `['nullable', Rule::in(VerificationStatus::values())]`
    - `contracting_authority_name`: `['nullable', 'string', 'max:200']`
    - `cpv_code`: `['nullable', 'string', 'max:12']`
    - `winners_only`: `['nullable', 'boolean']`
    - `acknowledged`: `['nullable', 'boolean']`
    - `deadline_within_days`: `['nullable', 'integer', 'min:1', 'max:365']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tender-management/alerts/{id}/acknowledge`

- **Route Name**: `tender-management.alerts.acknowledge`
- **Action**: `Modules\TenderManagement\Http\Controllers\AlertController@acknowledge`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\TenderManagement\Http\Resources\AlertResource`
  - `id`: `$this->id`
  - `subject_type`: `$this->subject_type`
  - `subject_id`: `$this->subject_id`
  - `alert_type`: `$this->alert_type`
  - `milestone`: `$this->milestone`
  - `severity`: `$this->severity->value`
  - `message_key`: `$this->message_key`
  - `message_params`: `$this->message_params ?? []`
  - `due_at`: `$this->due_at?->toIso8601String()`
  - `raised_at`: `$this->raised_at->toIso8601String()`
  - `acknowledged_at`: `$this->acknowledged_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/tender-management/benchmarks`

- **Route Name**: `tender-management.benchmarks.index`
- **Action**: `Modules\TenderManagement\Http\Controllers\BenchmarkController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `q`
  - `contracting_authority_name`
  - `cpv_code`
  - `jurisdiction`
  - `winners_only`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TenderManagement\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['nullable', 'string', 'max:100']`
    - `status`: `['nullable', 'string', 'max:30']`
    - `jurisdiction`: `['nullable', 'string', Rule::in([...Jurisdiction::values(), 'IT', 'CH'])]`
    - `participation_status`: `['nullable', Rule::in(array_map(static fn(ParticipationStatus $status): string => $status->value, ParticipationStatus::cases()))]`
    - `doc_type`: `['nullable', Rule::in(VaultDocType::values())]`
    - `verification_status`: `['nullable', Rule::in(VerificationStatus::values())]`
    - `contracting_authority_name`: `['nullable', 'string', 'max:200']`
    - `cpv_code`: `['nullable', 'string', 'max:12']`
    - `winners_only`: `['nullable', 'boolean']`
    - `acknowledged`: `['nullable', 'boolean']`
    - `deadline_within_days`: `['nullable', 'integer', 'min:1', 'max:365']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tender-management/benchmarks`

- **Route Name**: `tender-management.benchmarks.store`
- **Action**: `Modules\TenderManagement\Http\Controllers\BenchmarkController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TenderManagement\Http\Requests\SaveBenchmarkRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `competitor_name`: `[$partial, 'string', 'max:200']`
    - `contracting_authority_name`: `[$partial, 'string', 'max:200']`
    - `tender_id`: `['nullable', 'uuid']`
    - `cpv_code`: `['nullable', 'string', 'regex:/^\d{8}(-\d)?$/']`
    - `jurisdiction`: `['nullable', Rule::in(Jurisdiction::values())]`
    - `award_date`: `['nullable', 'date']`
    - `base_auction_amount`: `['nullable', 'numeric', 'min:0']`
    - `awarded_amount`: `['nullable', 'numeric', 'min:0']`
    - `offered_discount_percentage`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `technical_score`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `economic_score`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `total_score`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `is_winner`: `['sometimes', 'boolean']`
    - `source`: `['nullable', 'string', 'max:120']`
    - `notes`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\TenderManagement\Http\Resources\BenchmarkResource`
  - `id`: `$this->id`
  - `tender_id`: `$this->tender_id`
  - `competitor_name`: `$this->competitor_name`
  - `contracting_authority_name`: `$this->contracting_authority_name`
  - `cpv_code`: `$this->cpv_code`
  - `jurisdiction`: `$this->jurisdiction`
  - `award_date`: `$this->award_date?->toDateString()`
  - `base_auction_amount`: `$this->base_auction_amount`
  - `awarded_amount`: `$this->awarded_amount`
  - `offered_discount_percentage`: `$this->offered_discount_percentage`
  - `technical_score`: `$this->technical_score`
  - `economic_score`: `$this->economic_score`
  - `total_score`: `$this->total_score`
  - `is_winner`: `$this->is_winner`
  - `source`: `$this->source`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/tender-management/benchmarks/statistics`

- **Route Name**: `tender-management.benchmarks.statistics`
- **Action**: `Modules\TenderManagement\Http\Controllers\BenchmarkController@statistics`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `contracting_authority_name`
  - `cpv_code`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TenderManagement\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['nullable', 'string', 'max:100']`
    - `status`: `['nullable', 'string', 'max:30']`
    - `jurisdiction`: `['nullable', 'string', Rule::in([...Jurisdiction::values(), 'IT', 'CH'])]`
    - `participation_status`: `['nullable', Rule::in(array_map(static fn(ParticipationStatus $status): string => $status->value, ParticipationStatus::cases()))]`
    - `doc_type`: `['nullable', Rule::in(VaultDocType::values())]`
    - `verification_status`: `['nullable', Rule::in(VerificationStatus::values())]`
    - `contracting_authority_name`: `['nullable', 'string', 'max:200']`
    - `cpv_code`: `['nullable', 'string', 'max:12']`
    - `winners_only`: `['nullable', 'boolean']`
    - `acknowledged`: `['nullable', 'boolean']`
    - `deadline_within_days`: `['nullable', 'integer', 'min:1', 'max:365']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($benchmarks->statistics($request->input('contracting_authority_name'), $request->input('cpv_code')))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/tender-management/benchmarks/{id}`

- **Route Name**: `tender-management.benchmarks.update`
- **Action**: `Modules\TenderManagement\Http\Controllers\BenchmarkController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TenderManagement\Http\Requests\SaveBenchmarkRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `competitor_name`: `[$partial, 'string', 'max:200']`
    - `contracting_authority_name`: `[$partial, 'string', 'max:200']`
    - `tender_id`: `['nullable', 'uuid']`
    - `cpv_code`: `['nullable', 'string', 'regex:/^\d{8}(-\d)?$/']`
    - `jurisdiction`: `['nullable', Rule::in(Jurisdiction::values())]`
    - `award_date`: `['nullable', 'date']`
    - `base_auction_amount`: `['nullable', 'numeric', 'min:0']`
    - `awarded_amount`: `['nullable', 'numeric', 'min:0']`
    - `offered_discount_percentage`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `technical_score`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `economic_score`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `total_score`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `is_winner`: `['sometimes', 'boolean']`
    - `source`: `['nullable', 'string', 'max:120']`
    - `notes`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TenderManagement\Http\Resources\BenchmarkResource`
  - `id`: `$this->id`
  - `tender_id`: `$this->tender_id`
  - `competitor_name`: `$this->competitor_name`
  - `contracting_authority_name`: `$this->contracting_authority_name`
  - `cpv_code`: `$this->cpv_code`
  - `jurisdiction`: `$this->jurisdiction`
  - `award_date`: `$this->award_date?->toDateString()`
  - `base_auction_amount`: `$this->base_auction_amount`
  - `awarded_amount`: `$this->awarded_amount`
  - `offered_discount_percentage`: `$this->offered_discount_percentage`
  - `technical_score`: `$this->technical_score`
  - `economic_score`: `$this->economic_score`
  - `total_score`: `$this->total_score`
  - `is_winner`: `$this->is_winner`
  - `source`: `$this->source`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/tender-management/benchmarks/{id}`

- **Route Name**: `tender-management.benchmarks.destroy`
- **Action**: `Modules\TenderManagement\Http\Controllers\BenchmarkController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/tender-management/dashboard`

- **Route Name**: `tender-management.dashboard`
- **Action**: `Modules\TenderManagement\Http\Controllers\LookupController@dashboard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['pipeline_counts' => $counts, 'upcoming_deadlines' => array_slice($deadlines, 0, 10), 'vault' => $health, 'open_alerts' => TenderAlert::query()->whereNull('acknowledged_at')->count(), 'won_value' => Dec::money($sum(ParticipationStatus::AwardedWon)), 'submitted_value' => Dec::money($sum(ParticipationStatus::Submitted))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'notice'`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!in_array($participation->status, [ParticipationStatus::Scouting, ParticipationStatus::GoApproved, ParticipationStatus::PreparingEnvelopes], true))`
  - Branch: `if ($at !== null && $at->isFuture())`
  - Branch: `match ($status) => VerificationStatus::Expired`
  - Branch: `match ($status) => VerificationStatus::ExpiringSoon, VerificationStatus::PendingRenewal`
  - Branch: `match ($status) => default`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/tender-management/lookups`

- **Route Name**: `tender-management.lookups`
- **Action**: `Modules\TenderManagement\Http\Controllers\LookupController@lookups`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['jurisdictions' => Jurisdiction::values(), 'procedure_types' => ProcedureType::values(), 'award_criteria' => AwardCriterion::values(), 'formula_types' => FormulaType::values(), 'participation_modes' => ParticipationMode::values(), 'participation_statuses' => array_map(static fn(ParticipationStatus $status): string => $status->value, ParticipationStatus::cases()), 'verification_statuses' => VerificationStatus::values(), 'vault_doc_types' => array_map(static fn(VaultDocType $type): array => ['value' => $type->value, 'jurisdiction' => $type->isItalian()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/tender-management/notices`

- **Route Name**: `tender-management.notices.index`
- **Action**: `Modules\TenderManagement\Http\Controllers\NoticeController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `jurisdiction`
  - `status`
  - `q`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TenderManagement\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['nullable', 'string', 'max:100']`
    - `status`: `['nullable', 'string', 'max:30']`
    - `jurisdiction`: `['nullable', 'string', Rule::in([...Jurisdiction::values(), 'IT', 'CH'])]`
    - `participation_status`: `['nullable', Rule::in(array_map(static fn(ParticipationStatus $status): string => $status->value, ParticipationStatus::cases()))]`
    - `doc_type`: `['nullable', Rule::in(VaultDocType::values())]`
    - `verification_status`: `['nullable', Rule::in(VerificationStatus::values())]`
    - `contracting_authority_name`: `['nullable', 'string', 'max:200']`
    - `cpv_code`: `['nullable', 'string', 'max:12']`
    - `winners_only`: `['nullable', 'boolean']`
    - `acknowledged`: `['nullable', 'boolean']`
    - `deadline_within_days`: `['nullable', 'integer', 'min:1', 'max:365']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tender-management/notices`

- **Route Name**: `tender-management.notices.store`
- **Action**: `Modules\TenderManagement\Http\Controllers\NoticeController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TenderManagement\Http\Requests\SaveNoticeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `[$partial, 'string', 'max:240']`
    - `description`: `['nullable', 'string', 'max:10000']`
    - `jurisdiction`: `[$partial, Rule::in(Jurisdiction::values())]`
    - `procedure_type`: `['sometimes', Rule::in(ProcedureType::values())]`
    - `contracting_authority_name`: `[$partial, 'string', 'max:200']`
    - `contracting_authority_contact_id`: `['nullable', 'uuid', Rule::exists('contacts', 'id')->where('tenant_id', $tenantId)]`
    - `simap_project_number`: `['nullable', 'string', 'max:60']`
    - `cig_code_it`: `['nullable', 'string', 'regex:/^[A-Z0-9]{10}$/']`
    - `cup_code_it`: `['nullable', 'string', 'regex:/^[A-Z0-9]{15}$/']`
    - `rup_name`: `['nullable', 'string', 'max:160']`
    - `dedicated_bank_account_it`: `['nullable', 'string', 'max:34', 'regex:/^[A-Z]{2}[0-9]{2}[A-Z0-9]{1,30}$/']`
    - `cpv_category_codes`: `['nullable', 'array', 'max:50']`
    - `cpv_category_codes.*`: `['string', 'regex:/^\d{8}(-\d)?$/']`
    - `award_criterion`: `['sometimes', Rule::in(AwardCriterion::values())]`
    - `formula_type`: `['nullable', Rule::in(FormulaType::values())]`
    - `currency`: `['sometimes', 'string', 'size:3']`
    - `base_auction_amount`: `['sometimes', 'numeric', 'min:0']`
    - `non_subject_safety_costs_amount`: `['sometimes', 'numeric', 'min:0']`
    - `estimated_labor_cost_amount`: `['sometimes', 'numeric', 'min:0']`
    - `technical_max_score`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `economic_max_score`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `required_soa_categories`: `['nullable', 'array', 'max:40']`
    - `required_soa_categories.*.category`: `['required_with:required_soa_categories', 'string', Rule::in(SoaClassification::categories())]`
    - `required_soa_categories.*.classification`: `['required_with:required_soa_categories', 'string', Rule::in(SoaClassification::Order)]`
    - `required_min_turnover`: `['nullable', 'numeric', 'min:0']`
    - `turnover_reference_years`: `['sometimes', 'integer', 'min:1', 'max:10']`
    - `required_similar_projects_count`: `['sometimes', 'integer', 'min:0', 'max:100']`
    - `required_similar_projects_amount`: `['nullable', 'numeric', 'min:0']`
    - `required_certifications`: `['nullable', 'array', 'max:30']`
    - `required_certifications.*`: `['string', Rule::in(VaultDocType::values())]`
    - `publication_date`: `['nullable', 'date']`
    - `clarification_deadline_at`: `['nullable', 'date']`
    - `submission_peremptory_deadline_at`: `array_filter(['nullable', 'date', $this->filled('clarification_deadline_at') ? 'after_or_equal:clarification_deadline_at' : null])`
    - `status`: `['sometimes', Rule::in(NoticeStatus::values())]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\TenderManagement\Http\Resources\NoticeResource`
  - `id`: `$this->id`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `procedure_type`: `$this->procedure_type->value`
  - `contracting_authority_name`: `$this->contracting_authority_name`
  - `contracting_authority_contact_id`: `$this->contracting_authority_contact_id`
  - `simap_project_number`: `$this->simap_project_number`
  - `cig_code_it`: `$this->cig_code_it`
  - `cup_code_it`: `$this->cup_code_it`
  - `rup_name`: `$this->rup_name`
  - `dedicated_bank_account_it`: `$this->dedicated_bank_account_it`
  - `cpv_category_codes`: `$this->cpv_category_codes ?? []`
  - `award_criterion`: `$this->award_criterion->value`
  - `formula_type`: `$this->formula_type?->value`
  - `currency`: `$this->currency`
  - `base_auction_amount`: `$this->base_auction_amount`
  - `non_subject_safety_costs_amount`: `$this->non_subject_safety_costs_amount`
  - `estimated_labor_cost_amount`: `$this->estimated_labor_cost_amount`
  - `technical_max_score`: `$this->technical_max_score`
  - `economic_max_score`: `$this->economic_max_score`
  - `required_soa_categories`: `$this->required_soa_categories ?? []`
  - `required_min_turnover`: `$this->required_min_turnover`
  - `turnover_reference_years`: `$this->turnover_reference_years`
  - `required_similar_projects_count`: `$this->required_similar_projects_count`
  - `required_similar_projects_amount`: `$this->required_similar_projects_amount`
  - `required_certifications`: `$this->required_certifications ?? []`
  - `publication_date`: `$this->publication_date?->toDateString()`
  - `clarification_deadline_at`: `$this->clarification_deadline_at?->toIso8601String()`
  - `submission_peremptory_deadline_at`: `$this->submission_peremptory_deadline_at?->toIso8601String()`
  - `status`: `$this->status->value`
  - `participations_count`: `$this->whenCounted('participations')`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tender-management/notices/ingest-simap`

- **Route Name**: `tender-management.notices.ingest-simap`
- **Action**: `Modules\TenderManagement\Http\Controllers\NoticeController@ingestSimap`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `payload`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TenderManagement\Http\Requests\IngestSimapRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `payload`: `['required', 'array']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\TenderManagement\Http\Resources\NoticeResource`
  - `id`: `$this->id`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `procedure_type`: `$this->procedure_type->value`
  - `contracting_authority_name`: `$this->contracting_authority_name`
  - `contracting_authority_contact_id`: `$this->contracting_authority_contact_id`
  - `simap_project_number`: `$this->simap_project_number`
  - `cig_code_it`: `$this->cig_code_it`
  - `cup_code_it`: `$this->cup_code_it`
  - `rup_name`: `$this->rup_name`
  - `dedicated_bank_account_it`: `$this->dedicated_bank_account_it`
  - `cpv_category_codes`: `$this->cpv_category_codes ?? []`
  - `award_criterion`: `$this->award_criterion->value`
  - `formula_type`: `$this->formula_type?->value`
  - `currency`: `$this->currency`
  - `base_auction_amount`: `$this->base_auction_amount`
  - `non_subject_safety_costs_amount`: `$this->non_subject_safety_costs_amount`
  - `estimated_labor_cost_amount`: `$this->estimated_labor_cost_amount`
  - `technical_max_score`: `$this->technical_max_score`
  - `economic_max_score`: `$this->economic_max_score`
  - `required_soa_categories`: `$this->required_soa_categories ?? []`
  - `required_min_turnover`: `$this->required_min_turnover`
  - `turnover_reference_years`: `$this->turnover_reference_years`
  - `required_similar_projects_count`: `$this->required_similar_projects_count`
  - `required_similar_projects_amount`: `$this->required_similar_projects_amount`
  - `required_certifications`: `$this->required_certifications ?? []`
  - `publication_date`: `$this->publication_date?->toDateString()`
  - `clarification_deadline_at`: `$this->clarification_deadline_at?->toIso8601String()`
  - `submission_peremptory_deadline_at`: `$this->submission_peremptory_deadline_at?->toIso8601String()`
  - `status`: `$this->status->value`
  - `participations_count`: `$this->whenCounted('participations')`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/tender-management/notices/{id}`

- **Route Name**: `tender-management.notices.show`
- **Action**: `Modules\TenderManagement\Http\Controllers\NoticeController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\TenderManagement\Http\Resources\NoticeResource`
  - `id`: `$this->id`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `procedure_type`: `$this->procedure_type->value`
  - `contracting_authority_name`: `$this->contracting_authority_name`
  - `contracting_authority_contact_id`: `$this->contracting_authority_contact_id`
  - `simap_project_number`: `$this->simap_project_number`
  - `cig_code_it`: `$this->cig_code_it`
  - `cup_code_it`: `$this->cup_code_it`
  - `rup_name`: `$this->rup_name`
  - `dedicated_bank_account_it`: `$this->dedicated_bank_account_it`
  - `cpv_category_codes`: `$this->cpv_category_codes ?? []`
  - `award_criterion`: `$this->award_criterion->value`
  - `formula_type`: `$this->formula_type?->value`
  - `currency`: `$this->currency`
  - `base_auction_amount`: `$this->base_auction_amount`
  - `non_subject_safety_costs_amount`: `$this->non_subject_safety_costs_amount`
  - `estimated_labor_cost_amount`: `$this->estimated_labor_cost_amount`
  - `technical_max_score`: `$this->technical_max_score`
  - `economic_max_score`: `$this->economic_max_score`
  - `required_soa_categories`: `$this->required_soa_categories ?? []`
  - `required_min_turnover`: `$this->required_min_turnover`
  - `turnover_reference_years`: `$this->turnover_reference_years`
  - `required_similar_projects_count`: `$this->required_similar_projects_count`
  - `required_similar_projects_amount`: `$this->required_similar_projects_amount`
  - `required_certifications`: `$this->required_certifications ?? []`
  - `publication_date`: `$this->publication_date?->toDateString()`
  - `clarification_deadline_at`: `$this->clarification_deadline_at?->toIso8601String()`
  - `submission_peremptory_deadline_at`: `$this->submission_peremptory_deadline_at?->toIso8601String()`
  - `status`: `$this->status->value`
  - `participations_count`: `$this->whenCounted('participations')`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/tender-management/notices/{id}`

- **Route Name**: `tender-management.notices.update`
- **Action**: `Modules\TenderManagement\Http\Controllers\NoticeController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TenderManagement\Http\Requests\SaveNoticeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `[$partial, 'string', 'max:240']`
    - `description`: `['nullable', 'string', 'max:10000']`
    - `jurisdiction`: `[$partial, Rule::in(Jurisdiction::values())]`
    - `procedure_type`: `['sometimes', Rule::in(ProcedureType::values())]`
    - `contracting_authority_name`: `[$partial, 'string', 'max:200']`
    - `contracting_authority_contact_id`: `['nullable', 'uuid', Rule::exists('contacts', 'id')->where('tenant_id', $tenantId)]`
    - `simap_project_number`: `['nullable', 'string', 'max:60']`
    - `cig_code_it`: `['nullable', 'string', 'regex:/^[A-Z0-9]{10}$/']`
    - `cup_code_it`: `['nullable', 'string', 'regex:/^[A-Z0-9]{15}$/']`
    - `rup_name`: `['nullable', 'string', 'max:160']`
    - `dedicated_bank_account_it`: `['nullable', 'string', 'max:34', 'regex:/^[A-Z]{2}[0-9]{2}[A-Z0-9]{1,30}$/']`
    - `cpv_category_codes`: `['nullable', 'array', 'max:50']`
    - `cpv_category_codes.*`: `['string', 'regex:/^\d{8}(-\d)?$/']`
    - `award_criterion`: `['sometimes', Rule::in(AwardCriterion::values())]`
    - `formula_type`: `['nullable', Rule::in(FormulaType::values())]`
    - `currency`: `['sometimes', 'string', 'size:3']`
    - `base_auction_amount`: `['sometimes', 'numeric', 'min:0']`
    - `non_subject_safety_costs_amount`: `['sometimes', 'numeric', 'min:0']`
    - `estimated_labor_cost_amount`: `['sometimes', 'numeric', 'min:0']`
    - `technical_max_score`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `economic_max_score`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `required_soa_categories`: `['nullable', 'array', 'max:40']`
    - `required_soa_categories.*.category`: `['required_with:required_soa_categories', 'string', Rule::in(SoaClassification::categories())]`
    - `required_soa_categories.*.classification`: `['required_with:required_soa_categories', 'string', Rule::in(SoaClassification::Order)]`
    - `required_min_turnover`: `['nullable', 'numeric', 'min:0']`
    - `turnover_reference_years`: `['sometimes', 'integer', 'min:1', 'max:10']`
    - `required_similar_projects_count`: `['sometimes', 'integer', 'min:0', 'max:100']`
    - `required_similar_projects_amount`: `['nullable', 'numeric', 'min:0']`
    - `required_certifications`: `['nullable', 'array', 'max:30']`
    - `required_certifications.*`: `['string', Rule::in(VaultDocType::values())]`
    - `publication_date`: `['nullable', 'date']`
    - `clarification_deadline_at`: `['nullable', 'date']`
    - `submission_peremptory_deadline_at`: `array_filter(['nullable', 'date', $this->filled('clarification_deadline_at') ? 'after_or_equal:clarification_deadline_at' : null])`
    - `status`: `['sometimes', Rule::in(NoticeStatus::values())]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TenderManagement\Http\Resources\NoticeResource`
  - `id`: `$this->id`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `procedure_type`: `$this->procedure_type->value`
  - `contracting_authority_name`: `$this->contracting_authority_name`
  - `contracting_authority_contact_id`: `$this->contracting_authority_contact_id`
  - `simap_project_number`: `$this->simap_project_number`
  - `cig_code_it`: `$this->cig_code_it`
  - `cup_code_it`: `$this->cup_code_it`
  - `rup_name`: `$this->rup_name`
  - `dedicated_bank_account_it`: `$this->dedicated_bank_account_it`
  - `cpv_category_codes`: `$this->cpv_category_codes ?? []`
  - `award_criterion`: `$this->award_criterion->value`
  - `formula_type`: `$this->formula_type?->value`
  - `currency`: `$this->currency`
  - `base_auction_amount`: `$this->base_auction_amount`
  - `non_subject_safety_costs_amount`: `$this->non_subject_safety_costs_amount`
  - `estimated_labor_cost_amount`: `$this->estimated_labor_cost_amount`
  - `technical_max_score`: `$this->technical_max_score`
  - `economic_max_score`: `$this->economic_max_score`
  - `required_soa_categories`: `$this->required_soa_categories ?? []`
  - `required_min_turnover`: `$this->required_min_turnover`
  - `turnover_reference_years`: `$this->turnover_reference_years`
  - `required_similar_projects_count`: `$this->required_similar_projects_count`
  - `required_similar_projects_amount`: `$this->required_similar_projects_amount`
  - `required_certifications`: `$this->required_certifications ?? []`
  - `publication_date`: `$this->publication_date?->toDateString()`
  - `clarification_deadline_at`: `$this->clarification_deadline_at?->toIso8601String()`
  - `submission_peremptory_deadline_at`: `$this->submission_peremptory_deadline_at?->toIso8601String()`
  - `status`: `$this->status->value`
  - `participations_count`: `$this->whenCounted('participations')`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/tender-management/notices/{id}`

- **Route Name**: `tender-management.notices.destroy`
- **Action**: `Modules\TenderManagement\Http\Controllers\NoticeController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/tender-management/participations`

- **Route Name**: `tender-management.participations.index`
- **Action**: `Modules\TenderManagement\Http\Controllers\ParticipationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `status`
  - `jurisdiction`
  - `deadline_within_days`
  - `q`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TenderManagement\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['nullable', 'string', 'max:100']`
    - `status`: `['nullable', 'string', 'max:30']`
    - `jurisdiction`: `['nullable', 'string', Rule::in([...Jurisdiction::values(), 'IT', 'CH'])]`
    - `participation_status`: `['nullable', Rule::in(array_map(static fn(ParticipationStatus $status): string => $status->value, ParticipationStatus::cases()))]`
    - `doc_type`: `['nullable', Rule::in(VaultDocType::values())]`
    - `verification_status`: `['nullable', Rule::in(VerificationStatus::values())]`
    - `contracting_authority_name`: `['nullable', 'string', 'max:200']`
    - `cpv_code`: `['nullable', 'string', 'max:12']`
    - `winners_only`: `['nullable', 'boolean']`
    - `acknowledged`: `['nullable', 'boolean']`
    - `deadline_within_days`: `['nullable', 'integer', 'min:1', 'max:365']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'notice'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tender-management/participations`

- **Route Name**: `tender-management.participations.store`
- **Action**: `Modules\TenderManagement\Http\Controllers\ParticipationController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TenderManagement\Http\Requests\SaveParticipationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `tender_id`: `[$this->isMethod('POST') ? 'required' : 'prohibited', 'uuid', Rule::exists('tnd_notices', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `participation_mode`: `['sometimes', Rule::in(ParticipationMode::values())]`
    - `rti_quota_percentage`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `partner_companies`: `['nullable', 'array', 'max:20']`
    - `partner_companies.*.name`: `['required_with:partner_companies', 'string', 'max:200']`
    - `partner_companies.*.vat_number`: `['nullable', 'string', 'max:30']`
    - `partner_companies.*.role`: `['required_with:partner_companies', Rule::in(['mandataria', 'mandante', 'ausiliaria'])]`
    - `partner_companies.*.quota_percentage`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `partner_companies.*.soa_categories`: `['nullable', 'array']`
    - `partner_companies.*.soa_categories.*`: `['string', Rule::in(SoaClassification::categories())]`
    - `notes`: `['nullable', 'string', 'max:5000']`
    - `provisional_bid_bond_id`: `['nullable', 'uuid']`
    - `anac_contribution_receipt_id`: `['nullable', 'string', 'max:80']`
    - `technical_envelope_score_target`: `['nullable', 'numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\TenderManagement\Http\Resources\ParticipationResource`
  - `id`: `$this->id`
  - `tender_id`: `$this->tender_id`
  - `participation_mode`: `$this->participation_mode->value`
  - `rti_quota_percentage`: `$this->rti_quota_percentage`
  - `partner_companies`: `$this->partner_companies ?? []`
  - `go_no_go_score`: `$this->go_no_go_score`
  - `provisional_bid_bond_id`: `$this->provisional_bid_bond_id`
  - `bid_bond_base_percentage`: `$this->bid_bond_base_percentage`
  - `bid_bond_applied_reductions`: `$this->bid_bond_applied_reductions ?? []`
  - `bid_bond_final_amount`: `$this->bid_bond_final_amount`
  - `anac_contribution_receipt_id`: `$this->anac_contribution_receipt_id`
  - `anac_contribution_amount`: `$this->anac_contribution_amount`
  - `administrative_envelope_docs`: `$this->publicDocs('administrative')`
  - `technical_envelope_docs`: `$this->publicDocs('technical')`
  - `technical_envelope_score_target`: `$this->technical_envelope_score_target`
  - `economic_envelope_docs`: `$this->publicDocs('economic')`
  - `economic_discount_percentage_offered`: `$this->economic_discount_percentage_offered`
  - `offered_amount`: `$this->offered_amount`
  - `estimated_total_cost`: `$this->estimated_total_cost`
  - `net_margin_amount`: `$this->net_margin_amount`
  - `company_safety_costs_declared`: `$this->company_safety_costs_declared`
  - `company_labor_costs_declared`: `$this->company_labor_costs_declared`
  - `offer_simulation`: `$this->offer_simulation`
  - `has_edgue`: `$this->edgue_data !== null`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `status`: `$this->status->value`
  - `allowed_transitions`: `array_map(static fn($status): string => $status->value, $this->status->transitions())`
  - `converted_contract_id`: `$this->converted_contract_id`
  - `converted_project_job_id`: `$this->converted_project_job_id`
  - `converted_at`: `$this->converted_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `notice`: `$notice === null ? null : ($detailed ? (new NoticeResource($notice))->toArray($request) : ['id' => $notice->id, 'title' => $notice->title, 'jurisdiction' => $notice->jurisdiction->value, 'contracting_authority_name' => $notice->contracting_authority_name, 'base_auction_amount' => $notice->base_auction_amount, 'currency' => $notice->currency, 'submission_peremptory_deadline_at' => $notice->submission_peremptory_deadline_at?->toIso8601String(), 'clarification_deadline_at' => $notice->clarification_deadline_at?->toIso8601String(), 'cig_code_it' => $notice->cig_code_it, 'simap_project_number' => $notice->simap_project_number, 'award_criterion' => $notice->award_criterion->value, 'formula_type' => $notice->formula_type?->value])`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\TenderManagement\Http\Resources\NoticeResource`**:
    - `id`: `$this->id`
    - `title`: `$this->title`
    - `description`: `$this->description`
    - `jurisdiction`: `$this->jurisdiction->value`
    - `procedure_type`: `$this->procedure_type->value`
    - `contracting_authority_name`: `$this->contracting_authority_name`
    - `contracting_authority_contact_id`: `$this->contracting_authority_contact_id`
    - `simap_project_number`: `$this->simap_project_number`
    - `cig_code_it`: `$this->cig_code_it`
    - `cup_code_it`: `$this->cup_code_it`
    - `rup_name`: `$this->rup_name`
    - `dedicated_bank_account_it`: `$this->dedicated_bank_account_it`
    - `cpv_category_codes`: `$this->cpv_category_codes ?? []`
    - `award_criterion`: `$this->award_criterion->value`
    - `formula_type`: `$this->formula_type?->value`
    - `currency`: `$this->currency`
    - `base_auction_amount`: `$this->base_auction_amount`
    - `non_subject_safety_costs_amount`: `$this->non_subject_safety_costs_amount`
    - `estimated_labor_cost_amount`: `$this->estimated_labor_cost_amount`
    - `technical_max_score`: `$this->technical_max_score`
    - `economic_max_score`: `$this->economic_max_score`
    - `required_soa_categories`: `$this->required_soa_categories ?? []`
    - `required_min_turnover`: `$this->required_min_turnover`
    - `turnover_reference_years`: `$this->turnover_reference_years`
    - `required_similar_projects_count`: `$this->required_similar_projects_count`
    - `required_similar_projects_amount`: `$this->required_similar_projects_amount`
    - `required_certifications`: `$this->required_certifications ?? []`
    - `publication_date`: `$this->publication_date?->toDateString()`
    - `clarification_deadline_at`: `$this->clarification_deadline_at?->toIso8601String()`
    - `submission_peremptory_deadline_at`: `$this->submission_peremptory_deadline_at?->toIso8601String()`
    - `status`: `$this->status->value`
    - `participations_count`: `$this->whenCounted('participations')`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'notice'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/tender-management/participations/{id}`

- **Route Name**: `tender-management.participations.show`
- **Action**: `Modules\TenderManagement\Http\Controllers\ParticipationController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\TenderManagement\Http\Resources\ParticipationResource`
  - `id`: `$this->id`
  - `tender_id`: `$this->tender_id`
  - `participation_mode`: `$this->participation_mode->value`
  - `rti_quota_percentage`: `$this->rti_quota_percentage`
  - `partner_companies`: `$this->partner_companies ?? []`
  - `go_no_go_score`: `$this->go_no_go_score`
  - `provisional_bid_bond_id`: `$this->provisional_bid_bond_id`
  - `bid_bond_base_percentage`: `$this->bid_bond_base_percentage`
  - `bid_bond_applied_reductions`: `$this->bid_bond_applied_reductions ?? []`
  - `bid_bond_final_amount`: `$this->bid_bond_final_amount`
  - `anac_contribution_receipt_id`: `$this->anac_contribution_receipt_id`
  - `anac_contribution_amount`: `$this->anac_contribution_amount`
  - `administrative_envelope_docs`: `$this->publicDocs('administrative')`
  - `technical_envelope_docs`: `$this->publicDocs('technical')`
  - `technical_envelope_score_target`: `$this->technical_envelope_score_target`
  - `economic_envelope_docs`: `$this->publicDocs('economic')`
  - `economic_discount_percentage_offered`: `$this->economic_discount_percentage_offered`
  - `offered_amount`: `$this->offered_amount`
  - `estimated_total_cost`: `$this->estimated_total_cost`
  - `net_margin_amount`: `$this->net_margin_amount`
  - `company_safety_costs_declared`: `$this->company_safety_costs_declared`
  - `company_labor_costs_declared`: `$this->company_labor_costs_declared`
  - `offer_simulation`: `$this->offer_simulation`
  - `has_edgue`: `$this->edgue_data !== null`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `status`: `$this->status->value`
  - `allowed_transitions`: `array_map(static fn($status): string => $status->value, $this->status->transitions())`
  - `converted_contract_id`: `$this->converted_contract_id`
  - `converted_project_job_id`: `$this->converted_project_job_id`
  - `converted_at`: `$this->converted_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `notice`: `$notice === null ? null : ($detailed ? (new NoticeResource($notice))->toArray($request) : ['id' => $notice->id, 'title' => $notice->title, 'jurisdiction' => $notice->jurisdiction->value, 'contracting_authority_name' => $notice->contracting_authority_name, 'base_auction_amount' => $notice->base_auction_amount, 'currency' => $notice->currency, 'submission_peremptory_deadline_at' => $notice->submission_peremptory_deadline_at?->toIso8601String(), 'clarification_deadline_at' => $notice->clarification_deadline_at?->toIso8601String(), 'cig_code_it' => $notice->cig_code_it, 'simap_project_number' => $notice->simap_project_number, 'award_criterion' => $notice->award_criterion->value, 'formula_type' => $notice->formula_type?->value])`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\TenderManagement\Http\Resources\NoticeResource`**:
    - `id`: `$this->id`
    - `title`: `$this->title`
    - `description`: `$this->description`
    - `jurisdiction`: `$this->jurisdiction->value`
    - `procedure_type`: `$this->procedure_type->value`
    - `contracting_authority_name`: `$this->contracting_authority_name`
    - `contracting_authority_contact_id`: `$this->contracting_authority_contact_id`
    - `simap_project_number`: `$this->simap_project_number`
    - `cig_code_it`: `$this->cig_code_it`
    - `cup_code_it`: `$this->cup_code_it`
    - `rup_name`: `$this->rup_name`
    - `dedicated_bank_account_it`: `$this->dedicated_bank_account_it`
    - `cpv_category_codes`: `$this->cpv_category_codes ?? []`
    - `award_criterion`: `$this->award_criterion->value`
    - `formula_type`: `$this->formula_type?->value`
    - `currency`: `$this->currency`
    - `base_auction_amount`: `$this->base_auction_amount`
    - `non_subject_safety_costs_amount`: `$this->non_subject_safety_costs_amount`
    - `estimated_labor_cost_amount`: `$this->estimated_labor_cost_amount`
    - `technical_max_score`: `$this->technical_max_score`
    - `economic_max_score`: `$this->economic_max_score`
    - `required_soa_categories`: `$this->required_soa_categories ?? []`
    - `required_min_turnover`: `$this->required_min_turnover`
    - `turnover_reference_years`: `$this->turnover_reference_years`
    - `required_similar_projects_count`: `$this->required_similar_projects_count`
    - `required_similar_projects_amount`: `$this->required_similar_projects_amount`
    - `required_certifications`: `$this->required_certifications ?? []`
    - `publication_date`: `$this->publication_date?->toDateString()`
    - `clarification_deadline_at`: `$this->clarification_deadline_at?->toIso8601String()`
    - `submission_peremptory_deadline_at`: `$this->submission_peremptory_deadline_at?->toIso8601String()`
    - `status`: `$this->status->value`
    - `participations_count`: `$this->whenCounted('participations')`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/tender-management/participations/{id}`

- **Route Name**: `tender-management.participations.update`
- **Action**: `Modules\TenderManagement\Http\Controllers\ParticipationController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TenderManagement\Http\Requests\SaveParticipationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `tender_id`: `[$this->isMethod('POST') ? 'required' : 'prohibited', 'uuid', Rule::exists('tnd_notices', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `participation_mode`: `['sometimes', Rule::in(ParticipationMode::values())]`
    - `rti_quota_percentage`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `partner_companies`: `['nullable', 'array', 'max:20']`
    - `partner_companies.*.name`: `['required_with:partner_companies', 'string', 'max:200']`
    - `partner_companies.*.vat_number`: `['nullable', 'string', 'max:30']`
    - `partner_companies.*.role`: `['required_with:partner_companies', Rule::in(['mandataria', 'mandante', 'ausiliaria'])]`
    - `partner_companies.*.quota_percentage`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `partner_companies.*.soa_categories`: `['nullable', 'array']`
    - `partner_companies.*.soa_categories.*`: `['string', Rule::in(SoaClassification::categories())]`
    - `notes`: `['nullable', 'string', 'max:5000']`
    - `provisional_bid_bond_id`: `['nullable', 'uuid']`
    - `anac_contribution_receipt_id`: `['nullable', 'string', 'max:80']`
    - `technical_envelope_score_target`: `['nullable', 'numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TenderManagement\Http\Resources\ParticipationResource`
  - `id`: `$this->id`
  - `tender_id`: `$this->tender_id`
  - `participation_mode`: `$this->participation_mode->value`
  - `rti_quota_percentage`: `$this->rti_quota_percentage`
  - `partner_companies`: `$this->partner_companies ?? []`
  - `go_no_go_score`: `$this->go_no_go_score`
  - `provisional_bid_bond_id`: `$this->provisional_bid_bond_id`
  - `bid_bond_base_percentage`: `$this->bid_bond_base_percentage`
  - `bid_bond_applied_reductions`: `$this->bid_bond_applied_reductions ?? []`
  - `bid_bond_final_amount`: `$this->bid_bond_final_amount`
  - `anac_contribution_receipt_id`: `$this->anac_contribution_receipt_id`
  - `anac_contribution_amount`: `$this->anac_contribution_amount`
  - `administrative_envelope_docs`: `$this->publicDocs('administrative')`
  - `technical_envelope_docs`: `$this->publicDocs('technical')`
  - `technical_envelope_score_target`: `$this->technical_envelope_score_target`
  - `economic_envelope_docs`: `$this->publicDocs('economic')`
  - `economic_discount_percentage_offered`: `$this->economic_discount_percentage_offered`
  - `offered_amount`: `$this->offered_amount`
  - `estimated_total_cost`: `$this->estimated_total_cost`
  - `net_margin_amount`: `$this->net_margin_amount`
  - `company_safety_costs_declared`: `$this->company_safety_costs_declared`
  - `company_labor_costs_declared`: `$this->company_labor_costs_declared`
  - `offer_simulation`: `$this->offer_simulation`
  - `has_edgue`: `$this->edgue_data !== null`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `status`: `$this->status->value`
  - `allowed_transitions`: `array_map(static fn($status): string => $status->value, $this->status->transitions())`
  - `converted_contract_id`: `$this->converted_contract_id`
  - `converted_project_job_id`: `$this->converted_project_job_id`
  - `converted_at`: `$this->converted_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `notice`: `$notice === null ? null : ($detailed ? (new NoticeResource($notice))->toArray($request) : ['id' => $notice->id, 'title' => $notice->title, 'jurisdiction' => $notice->jurisdiction->value, 'contracting_authority_name' => $notice->contracting_authority_name, 'base_auction_amount' => $notice->base_auction_amount, 'currency' => $notice->currency, 'submission_peremptory_deadline_at' => $notice->submission_peremptory_deadline_at?->toIso8601String(), 'clarification_deadline_at' => $notice->clarification_deadline_at?->toIso8601String(), 'cig_code_it' => $notice->cig_code_it, 'simap_project_number' => $notice->simap_project_number, 'award_criterion' => $notice->award_criterion->value, 'formula_type' => $notice->formula_type?->value])`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\TenderManagement\Http\Resources\NoticeResource`**:
    - `id`: `$this->id`
    - `title`: `$this->title`
    - `description`: `$this->description`
    - `jurisdiction`: `$this->jurisdiction->value`
    - `procedure_type`: `$this->procedure_type->value`
    - `contracting_authority_name`: `$this->contracting_authority_name`
    - `contracting_authority_contact_id`: `$this->contracting_authority_contact_id`
    - `simap_project_number`: `$this->simap_project_number`
    - `cig_code_it`: `$this->cig_code_it`
    - `cup_code_it`: `$this->cup_code_it`
    - `rup_name`: `$this->rup_name`
    - `dedicated_bank_account_it`: `$this->dedicated_bank_account_it`
    - `cpv_category_codes`: `$this->cpv_category_codes ?? []`
    - `award_criterion`: `$this->award_criterion->value`
    - `formula_type`: `$this->formula_type?->value`
    - `currency`: `$this->currency`
    - `base_auction_amount`: `$this->base_auction_amount`
    - `non_subject_safety_costs_amount`: `$this->non_subject_safety_costs_amount`
    - `estimated_labor_cost_amount`: `$this->estimated_labor_cost_amount`
    - `technical_max_score`: `$this->technical_max_score`
    - `economic_max_score`: `$this->economic_max_score`
    - `required_soa_categories`: `$this->required_soa_categories ?? []`
    - `required_min_turnover`: `$this->required_min_turnover`
    - `turnover_reference_years`: `$this->turnover_reference_years`
    - `required_similar_projects_count`: `$this->required_similar_projects_count`
    - `required_similar_projects_amount`: `$this->required_similar_projects_amount`
    - `required_certifications`: `$this->required_certifications ?? []`
    - `publication_date`: `$this->publication_date?->toDateString()`
    - `clarification_deadline_at`: `$this->clarification_deadline_at?->toIso8601String()`
    - `submission_peremptory_deadline_at`: `$this->submission_peremptory_deadline_at?->toIso8601String()`
    - `status`: `$this->status->value`
    - `participations_count`: `$this->whenCounted('participations')`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'notice'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/tender-management/participations/{id}`

- **Route Name**: `tender-management.participations.destroy`
- **Action**: `Modules\TenderManagement\Http\Controllers\ParticipationController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(null, $this->message('deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!in_array($participation->status, [ParticipationStatus::Scouting, ParticipationStatus::GoApproved, ParticipationStatus::PreparingEnvelopes], true))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tender-management/participations/{id}/convert`

- **Route Name**: `tender-management.participations.convert`
- **Action**: `Modules\TenderManagement\Http\Controllers\ParticipationController@convert`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `contact_id`
  - `project_manager_user_id`
  - `planned_start_date`
  - `planned_end_date`
  - `contract_title`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TenderManagement\Http\Requests\ConvertAwardRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `['nullable', 'uuid', Rule::exists('contacts', 'id')->where('tenant_id', $tenantId)]`
    - `project_manager_user_id`: `['nullable', 'uuid', Rule::exists('users', 'id')]`
    - `planned_start_date`: `['nullable', 'date']`
    - `planned_end_date`: `['nullable', 'date', 'after_or_equal:planned_start_date']`
    - `contract_title`: `['nullable', 'string', 'max:240']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\TenderManagement\Http\Resources\ParticipationResource`
  - `id`: `$this->id`
  - `tender_id`: `$this->tender_id`
  - `participation_mode`: `$this->participation_mode->value`
  - `rti_quota_percentage`: `$this->rti_quota_percentage`
  - `partner_companies`: `$this->partner_companies ?? []`
  - `go_no_go_score`: `$this->go_no_go_score`
  - `provisional_bid_bond_id`: `$this->provisional_bid_bond_id`
  - `bid_bond_base_percentage`: `$this->bid_bond_base_percentage`
  - `bid_bond_applied_reductions`: `$this->bid_bond_applied_reductions ?? []`
  - `bid_bond_final_amount`: `$this->bid_bond_final_amount`
  - `anac_contribution_receipt_id`: `$this->anac_contribution_receipt_id`
  - `anac_contribution_amount`: `$this->anac_contribution_amount`
  - `administrative_envelope_docs`: `$this->publicDocs('administrative')`
  - `technical_envelope_docs`: `$this->publicDocs('technical')`
  - `technical_envelope_score_target`: `$this->technical_envelope_score_target`
  - `economic_envelope_docs`: `$this->publicDocs('economic')`
  - `economic_discount_percentage_offered`: `$this->economic_discount_percentage_offered`
  - `offered_amount`: `$this->offered_amount`
  - `estimated_total_cost`: `$this->estimated_total_cost`
  - `net_margin_amount`: `$this->net_margin_amount`
  - `company_safety_costs_declared`: `$this->company_safety_costs_declared`
  - `company_labor_costs_declared`: `$this->company_labor_costs_declared`
  - `offer_simulation`: `$this->offer_simulation`
  - `has_edgue`: `$this->edgue_data !== null`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `status`: `$this->status->value`
  - `allowed_transitions`: `array_map(static fn($status): string => $status->value, $this->status->transitions())`
  - `converted_contract_id`: `$this->converted_contract_id`
  - `converted_project_job_id`: `$this->converted_project_job_id`
  - `converted_at`: `$this->converted_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `notice`: `$notice === null ? null : ($detailed ? (new NoticeResource($notice))->toArray($request) : ['id' => $notice->id, 'title' => $notice->title, 'jurisdiction' => $notice->jurisdiction->value, 'contracting_authority_name' => $notice->contracting_authority_name, 'base_auction_amount' => $notice->base_auction_amount, 'currency' => $notice->currency, 'submission_peremptory_deadline_at' => $notice->submission_peremptory_deadline_at?->toIso8601String(), 'clarification_deadline_at' => $notice->clarification_deadline_at?->toIso8601String(), 'cig_code_it' => $notice->cig_code_it, 'simap_project_number' => $notice->simap_project_number, 'award_criterion' => $notice->award_criterion->value, 'formula_type' => $notice->formula_type?->value])`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\TenderManagement\Http\Resources\NoticeResource`**:
    - `id`: `$this->id`
    - `title`: `$this->title`
    - `description`: `$this->description`
    - `jurisdiction`: `$this->jurisdiction->value`
    - `procedure_type`: `$this->procedure_type->value`
    - `contracting_authority_name`: `$this->contracting_authority_name`
    - `contracting_authority_contact_id`: `$this->contracting_authority_contact_id`
    - `simap_project_number`: `$this->simap_project_number`
    - `cig_code_it`: `$this->cig_code_it`
    - `cup_code_it`: `$this->cup_code_it`
    - `rup_name`: `$this->rup_name`
    - `dedicated_bank_account_it`: `$this->dedicated_bank_account_it`
    - `cpv_category_codes`: `$this->cpv_category_codes ?? []`
    - `award_criterion`: `$this->award_criterion->value`
    - `formula_type`: `$this->formula_type?->value`
    - `currency`: `$this->currency`
    - `base_auction_amount`: `$this->base_auction_amount`
    - `non_subject_safety_costs_amount`: `$this->non_subject_safety_costs_amount`
    - `estimated_labor_cost_amount`: `$this->estimated_labor_cost_amount`
    - `technical_max_score`: `$this->technical_max_score`
    - `economic_max_score`: `$this->economic_max_score`
    - `required_soa_categories`: `$this->required_soa_categories ?? []`
    - `required_min_turnover`: `$this->required_min_turnover`
    - `turnover_reference_years`: `$this->turnover_reference_years`
    - `required_similar_projects_count`: `$this->required_similar_projects_count`
    - `required_similar_projects_amount`: `$this->required_similar_projects_amount`
    - `required_certifications`: `$this->required_certifications ?? []`
    - `publication_date`: `$this->publication_date?->toDateString()`
    - `clarification_deadline_at`: `$this->clarification_deadline_at?->toIso8601String()`
    - `submission_peremptory_deadline_at`: `$this->submission_peremptory_deadline_at?->toIso8601String()`
    - `status`: `$this->status->value`
    - `participations_count`: `$this->whenCounted('participations')`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'notice'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tender-management/participations/{id}/economic-offer`

- **Route Name**: `tender-management.participations.economic-offer`
- **Action**: `Modules\TenderManagement\Http\Controllers\ParticipationController@economicOffer`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `persist`
  - `discount_percentage`
  - `estimated_total_cost`
  - `other_direct_costs` (default: `'0'`)
  - `company_safety_costs_declared`
  - `company_labor_costs_declared`
  - `bid_base_percentage`
  - `technical_score_estimate`
  - `best_competitor_discount`
  - `competitor_discounts` (default: `[]`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TenderManagement\Http\Requests\EconomicOfferRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `discount_percentage`: `['required', 'numeric', 'min:0', 'max:100']`
    - `estimated_total_cost`: `['nullable', 'numeric', 'min:0']`
    - `other_direct_costs`: `['nullable', 'numeric', 'min:0']`
    - `company_safety_costs_declared`: `['nullable', 'numeric', 'min:0']`
    - `company_labor_costs_declared`: `['nullable', 'numeric', 'min:0']`
    - `bid_base_percentage`: `['required', 'numeric']`
    - `technical_score_estimate`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `best_competitor_discount`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `competitor_discounts`: `['nullable', 'array', 'max:200']`
    - `competitor_discounts.*`: `['numeric', 'min:0', 'max:100']`
    - `persist`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($result, $this->message('simulated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/tender-management/participations/{id}/edgue`

- **Route Name**: `tender-management.participations.edgue`
- **Action**: `Modules\TenderManagement\Http\Controllers\ParticipationController@edgue`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($handler->handle(new ExportEdgueQuery($id)), $this->message('edgue_generated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/tender-management/participations/{id}/edgue/download`

- **Route Name**: `tender-management.participations.edgue-download`
- **Action**: `Modules\TenderManagement\Http\Controllers\ParticipationController@edgueDownload`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `format`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TenderManagement\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['nullable', 'string', 'max:100']`
    - `status`: `['nullable', 'string', 'max:30']`
    - `jurisdiction`: `['nullable', 'string', Rule::in([...Jurisdiction::values(), 'IT', 'CH'])]`
    - `participation_status`: `['nullable', Rule::in(array_map(static fn(ParticipationStatus $status): string => $status->value, ParticipationStatus::cases()))]`
    - `doc_type`: `['nullable', Rule::in(VaultDocType::values())]`
    - `verification_status`: `['nullable', Rule::in(VerificationStatus::values())]`
    - `contracting_authority_name`: `['nullable', 'string', 'max:200']`
    - `cpv_code`: `['nullable', 'string', 'max:12']`
    - `winners_only`: `['nullable', 'boolean']`
    - `acknowledged`: `['nullable', 'boolean']`
    - `deadline_within_days`: `['nullable', 'integer', 'min:1', 'max:365']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`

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

### `PUT /api/v1/tender-management/participations/{id}/envelopes/{envelope}`

- **Route Name**: `tender-management.envelopes.define`
- **Action**: `Modules\TenderManagement\Http\Controllers\EnvelopeController@define`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management`

#### Parametri di Route e Query String
- **Route Params**: `id`, `envelope`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TenderManagement\Http\Requests\SaveChecklistRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `items`: `['required', 'array', 'max:60']`
    - `items.*.key`: `['required', 'string', 'max:60', 'regex:/^[a-z0-9_]+$/', 'distinct']`
    - `items.*.label`: `['nullable', 'string', 'max:160']`
    - `items.*.required`: `['sometimes', 'boolean']`
    - `items.*.signature_required`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TenderManagement\Http\Resources\ParticipationResource`
  - `id`: `$this->id`
  - `tender_id`: `$this->tender_id`
  - `participation_mode`: `$this->participation_mode->value`
  - `rti_quota_percentage`: `$this->rti_quota_percentage`
  - `partner_companies`: `$this->partner_companies ?? []`
  - `go_no_go_score`: `$this->go_no_go_score`
  - `provisional_bid_bond_id`: `$this->provisional_bid_bond_id`
  - `bid_bond_base_percentage`: `$this->bid_bond_base_percentage`
  - `bid_bond_applied_reductions`: `$this->bid_bond_applied_reductions ?? []`
  - `bid_bond_final_amount`: `$this->bid_bond_final_amount`
  - `anac_contribution_receipt_id`: `$this->anac_contribution_receipt_id`
  - `anac_contribution_amount`: `$this->anac_contribution_amount`
  - `administrative_envelope_docs`: `$this->publicDocs('administrative')`
  - `technical_envelope_docs`: `$this->publicDocs('technical')`
  - `technical_envelope_score_target`: `$this->technical_envelope_score_target`
  - `economic_envelope_docs`: `$this->publicDocs('economic')`
  - `economic_discount_percentage_offered`: `$this->economic_discount_percentage_offered`
  - `offered_amount`: `$this->offered_amount`
  - `estimated_total_cost`: `$this->estimated_total_cost`
  - `net_margin_amount`: `$this->net_margin_amount`
  - `company_safety_costs_declared`: `$this->company_safety_costs_declared`
  - `company_labor_costs_declared`: `$this->company_labor_costs_declared`
  - `offer_simulation`: `$this->offer_simulation`
  - `has_edgue`: `$this->edgue_data !== null`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `status`: `$this->status->value`
  - `allowed_transitions`: `array_map(static fn($status): string => $status->value, $this->status->transitions())`
  - `converted_contract_id`: `$this->converted_contract_id`
  - `converted_project_job_id`: `$this->converted_project_job_id`
  - `converted_at`: `$this->converted_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `notice`: `$notice === null ? null : ($detailed ? (new NoticeResource($notice))->toArray($request) : ['id' => $notice->id, 'title' => $notice->title, 'jurisdiction' => $notice->jurisdiction->value, 'contracting_authority_name' => $notice->contracting_authority_name, 'base_auction_amount' => $notice->base_auction_amount, 'currency' => $notice->currency, 'submission_peremptory_deadline_at' => $notice->submission_peremptory_deadline_at?->toIso8601String(), 'clarification_deadline_at' => $notice->clarification_deadline_at?->toIso8601String(), 'cig_code_it' => $notice->cig_code_it, 'simap_project_number' => $notice->simap_project_number, 'award_criterion' => $notice->award_criterion->value, 'formula_type' => $notice->formula_type?->value])`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\TenderManagement\Http\Resources\NoticeResource`**:
    - `id`: `$this->id`
    - `title`: `$this->title`
    - `description`: `$this->description`
    - `jurisdiction`: `$this->jurisdiction->value`
    - `procedure_type`: `$this->procedure_type->value`
    - `contracting_authority_name`: `$this->contracting_authority_name`
    - `contracting_authority_contact_id`: `$this->contracting_authority_contact_id`
    - `simap_project_number`: `$this->simap_project_number`
    - `cig_code_it`: `$this->cig_code_it`
    - `cup_code_it`: `$this->cup_code_it`
    - `rup_name`: `$this->rup_name`
    - `dedicated_bank_account_it`: `$this->dedicated_bank_account_it`
    - `cpv_category_codes`: `$this->cpv_category_codes ?? []`
    - `award_criterion`: `$this->award_criterion->value`
    - `formula_type`: `$this->formula_type?->value`
    - `currency`: `$this->currency`
    - `base_auction_amount`: `$this->base_auction_amount`
    - `non_subject_safety_costs_amount`: `$this->non_subject_safety_costs_amount`
    - `estimated_labor_cost_amount`: `$this->estimated_labor_cost_amount`
    - `technical_max_score`: `$this->technical_max_score`
    - `economic_max_score`: `$this->economic_max_score`
    - `required_soa_categories`: `$this->required_soa_categories ?? []`
    - `required_min_turnover`: `$this->required_min_turnover`
    - `turnover_reference_years`: `$this->turnover_reference_years`
    - `required_similar_projects_count`: `$this->required_similar_projects_count`
    - `required_similar_projects_amount`: `$this->required_similar_projects_amount`
    - `required_certifications`: `$this->required_certifications ?? []`
    - `publication_date`: `$this->publication_date?->toDateString()`
    - `clarification_deadline_at`: `$this->clarification_deadline_at?->toIso8601String()`
    - `submission_peremptory_deadline_at`: `$this->submission_peremptory_deadline_at?->toIso8601String()`
    - `status`: `$this->status->value`
    - `participations_count`: `$this->whenCounted('participations')`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'notice'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tender-management/participations/{id}/envelopes/{envelope}/documents`

- **Route Name**: `tender-management.envelopes.upload`
- **Action**: `Modules\TenderManagement\Http\Controllers\EnvelopeController@upload`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management`

#### Parametri di Route e Query String
- **Route Params**: `id`, `envelope`
- **Query/Input Estratti**:
  - `doc_key`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TenderManagement\Http\Requests\UploadEnvelopeDocumentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `doc_key`: `['required', 'string', 'max:60']`
    - `file`: `['required', 'file', 'max:' . (int) config('tender_management.uploads.max_kilobytes', 20480)]`
    - `label`: `['nullable', 'string', 'max:160']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `successResponse($item, $this->message('uploaded'), 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/tender-management/participations/{id}/envelopes/{envelope}/documents/{docKey}`

- **Route Name**: `tender-management.envelopes.remove`
- **Action**: `Modules\TenderManagement\Http\Controllers\EnvelopeController@remove`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management`

#### Parametri di Route e Query String
- **Route Params**: `id`, `envelope`, `docKey`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tender-management/participations/{id}/envelopes/{envelope}/seed`

- **Route Name**: `tender-management.envelopes.seed`
- **Action**: `Modules\TenderManagement\Http\Controllers\EnvelopeController@seed`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management`

#### Parametri di Route e Query String
- **Route Params**: `id`, `envelope`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\TenderManagement\Http\Resources\ParticipationResource`
  - `id`: `$this->id`
  - `tender_id`: `$this->tender_id`
  - `participation_mode`: `$this->participation_mode->value`
  - `rti_quota_percentage`: `$this->rti_quota_percentage`
  - `partner_companies`: `$this->partner_companies ?? []`
  - `go_no_go_score`: `$this->go_no_go_score`
  - `provisional_bid_bond_id`: `$this->provisional_bid_bond_id`
  - `bid_bond_base_percentage`: `$this->bid_bond_base_percentage`
  - `bid_bond_applied_reductions`: `$this->bid_bond_applied_reductions ?? []`
  - `bid_bond_final_amount`: `$this->bid_bond_final_amount`
  - `anac_contribution_receipt_id`: `$this->anac_contribution_receipt_id`
  - `anac_contribution_amount`: `$this->anac_contribution_amount`
  - `administrative_envelope_docs`: `$this->publicDocs('administrative')`
  - `technical_envelope_docs`: `$this->publicDocs('technical')`
  - `technical_envelope_score_target`: `$this->technical_envelope_score_target`
  - `economic_envelope_docs`: `$this->publicDocs('economic')`
  - `economic_discount_percentage_offered`: `$this->economic_discount_percentage_offered`
  - `offered_amount`: `$this->offered_amount`
  - `estimated_total_cost`: `$this->estimated_total_cost`
  - `net_margin_amount`: `$this->net_margin_amount`
  - `company_safety_costs_declared`: `$this->company_safety_costs_declared`
  - `company_labor_costs_declared`: `$this->company_labor_costs_declared`
  - `offer_simulation`: `$this->offer_simulation`
  - `has_edgue`: `$this->edgue_data !== null`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `status`: `$this->status->value`
  - `allowed_transitions`: `array_map(static fn($status): string => $status->value, $this->status->transitions())`
  - `converted_contract_id`: `$this->converted_contract_id`
  - `converted_project_job_id`: `$this->converted_project_job_id`
  - `converted_at`: `$this->converted_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `notice`: `$notice === null ? null : ($detailed ? (new NoticeResource($notice))->toArray($request) : ['id' => $notice->id, 'title' => $notice->title, 'jurisdiction' => $notice->jurisdiction->value, 'contracting_authority_name' => $notice->contracting_authority_name, 'base_auction_amount' => $notice->base_auction_amount, 'currency' => $notice->currency, 'submission_peremptory_deadline_at' => $notice->submission_peremptory_deadline_at?->toIso8601String(), 'clarification_deadline_at' => $notice->clarification_deadline_at?->toIso8601String(), 'cig_code_it' => $notice->cig_code_it, 'simap_project_number' => $notice->simap_project_number, 'award_criterion' => $notice->award_criterion->value, 'formula_type' => $notice->formula_type?->value])`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\TenderManagement\Http\Resources\NoticeResource`**:
    - `id`: `$this->id`
    - `title`: `$this->title`
    - `description`: `$this->description`
    - `jurisdiction`: `$this->jurisdiction->value`
    - `procedure_type`: `$this->procedure_type->value`
    - `contracting_authority_name`: `$this->contracting_authority_name`
    - `contracting_authority_contact_id`: `$this->contracting_authority_contact_id`
    - `simap_project_number`: `$this->simap_project_number`
    - `cig_code_it`: `$this->cig_code_it`
    - `cup_code_it`: `$this->cup_code_it`
    - `rup_name`: `$this->rup_name`
    - `dedicated_bank_account_it`: `$this->dedicated_bank_account_it`
    - `cpv_category_codes`: `$this->cpv_category_codes ?? []`
    - `award_criterion`: `$this->award_criterion->value`
    - `formula_type`: `$this->formula_type?->value`
    - `currency`: `$this->currency`
    - `base_auction_amount`: `$this->base_auction_amount`
    - `non_subject_safety_costs_amount`: `$this->non_subject_safety_costs_amount`
    - `estimated_labor_cost_amount`: `$this->estimated_labor_cost_amount`
    - `technical_max_score`: `$this->technical_max_score`
    - `economic_max_score`: `$this->economic_max_score`
    - `required_soa_categories`: `$this->required_soa_categories ?? []`
    - `required_min_turnover`: `$this->required_min_turnover`
    - `turnover_reference_years`: `$this->turnover_reference_years`
    - `required_similar_projects_count`: `$this->required_similar_projects_count`
    - `required_similar_projects_amount`: `$this->required_similar_projects_amount`
    - `required_certifications`: `$this->required_certifications ?? []`
    - `publication_date`: `$this->publication_date?->toDateString()`
    - `clarification_deadline_at`: `$this->clarification_deadline_at?->toIso8601String()`
    - `submission_peremptory_deadline_at`: `$this->submission_peremptory_deadline_at?->toIso8601String()`
    - `status`: `$this->status->value`
    - `participations_count`: `$this->whenCounted('participations')`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'notice'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tender-management/participations/{id}/evaluate-eligibility`

- **Route Name**: `tender-management.participations.evaluate`
- **Action**: `Modules\TenderManagement\Http\Controllers\ParticipationController@evaluate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($handler->handle(new EvaluateTenderEligibilityAndGoNoGoQuery($id)), $this->message('evaluated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/tender-management/participations/{id}/readiness`

- **Route Name**: `tender-management.participations.readiness`
- **Action**: `Modules\TenderManagement\Http\Controllers\ParticipationController@readiness`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($handler->handle(new GetSubmissionReadinessQuery($id)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tender-management/participations/{id}/submit`

- **Route Name**: `tender-management.participations.submit`
- **Action**: `Modules\TenderManagement\Http\Controllers\ParticipationController@submit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\TenderManagement\Http\Resources\ParticipationResource`
  - `id`: `$this->id`
  - `tender_id`: `$this->tender_id`
  - `participation_mode`: `$this->participation_mode->value`
  - `rti_quota_percentage`: `$this->rti_quota_percentage`
  - `partner_companies`: `$this->partner_companies ?? []`
  - `go_no_go_score`: `$this->go_no_go_score`
  - `provisional_bid_bond_id`: `$this->provisional_bid_bond_id`
  - `bid_bond_base_percentage`: `$this->bid_bond_base_percentage`
  - `bid_bond_applied_reductions`: `$this->bid_bond_applied_reductions ?? []`
  - `bid_bond_final_amount`: `$this->bid_bond_final_amount`
  - `anac_contribution_receipt_id`: `$this->anac_contribution_receipt_id`
  - `anac_contribution_amount`: `$this->anac_contribution_amount`
  - `administrative_envelope_docs`: `$this->publicDocs('administrative')`
  - `technical_envelope_docs`: `$this->publicDocs('technical')`
  - `technical_envelope_score_target`: `$this->technical_envelope_score_target`
  - `economic_envelope_docs`: `$this->publicDocs('economic')`
  - `economic_discount_percentage_offered`: `$this->economic_discount_percentage_offered`
  - `offered_amount`: `$this->offered_amount`
  - `estimated_total_cost`: `$this->estimated_total_cost`
  - `net_margin_amount`: `$this->net_margin_amount`
  - `company_safety_costs_declared`: `$this->company_safety_costs_declared`
  - `company_labor_costs_declared`: `$this->company_labor_costs_declared`
  - `offer_simulation`: `$this->offer_simulation`
  - `has_edgue`: `$this->edgue_data !== null`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `status`: `$this->status->value`
  - `allowed_transitions`: `array_map(static fn($status): string => $status->value, $this->status->transitions())`
  - `converted_contract_id`: `$this->converted_contract_id`
  - `converted_project_job_id`: `$this->converted_project_job_id`
  - `converted_at`: `$this->converted_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `notice`: `$notice === null ? null : ($detailed ? (new NoticeResource($notice))->toArray($request) : ['id' => $notice->id, 'title' => $notice->title, 'jurisdiction' => $notice->jurisdiction->value, 'contracting_authority_name' => $notice->contracting_authority_name, 'base_auction_amount' => $notice->base_auction_amount, 'currency' => $notice->currency, 'submission_peremptory_deadline_at' => $notice->submission_peremptory_deadline_at?->toIso8601String(), 'clarification_deadline_at' => $notice->clarification_deadline_at?->toIso8601String(), 'cig_code_it' => $notice->cig_code_it, 'simap_project_number' => $notice->simap_project_number, 'award_criterion' => $notice->award_criterion->value, 'formula_type' => $notice->formula_type?->value])`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\TenderManagement\Http\Resources\NoticeResource`**:
    - `id`: `$this->id`
    - `title`: `$this->title`
    - `description`: `$this->description`
    - `jurisdiction`: `$this->jurisdiction->value`
    - `procedure_type`: `$this->procedure_type->value`
    - `contracting_authority_name`: `$this->contracting_authority_name`
    - `contracting_authority_contact_id`: `$this->contracting_authority_contact_id`
    - `simap_project_number`: `$this->simap_project_number`
    - `cig_code_it`: `$this->cig_code_it`
    - `cup_code_it`: `$this->cup_code_it`
    - `rup_name`: `$this->rup_name`
    - `dedicated_bank_account_it`: `$this->dedicated_bank_account_it`
    - `cpv_category_codes`: `$this->cpv_category_codes ?? []`
    - `award_criterion`: `$this->award_criterion->value`
    - `formula_type`: `$this->formula_type?->value`
    - `currency`: `$this->currency`
    - `base_auction_amount`: `$this->base_auction_amount`
    - `non_subject_safety_costs_amount`: `$this->non_subject_safety_costs_amount`
    - `estimated_labor_cost_amount`: `$this->estimated_labor_cost_amount`
    - `technical_max_score`: `$this->technical_max_score`
    - `economic_max_score`: `$this->economic_max_score`
    - `required_soa_categories`: `$this->required_soa_categories ?? []`
    - `required_min_turnover`: `$this->required_min_turnover`
    - `turnover_reference_years`: `$this->turnover_reference_years`
    - `required_similar_projects_count`: `$this->required_similar_projects_count`
    - `required_similar_projects_amount`: `$this->required_similar_projects_amount`
    - `required_certifications`: `$this->required_certifications ?? []`
    - `publication_date`: `$this->publication_date?->toDateString()`
    - `clarification_deadline_at`: `$this->clarification_deadline_at?->toIso8601String()`
    - `submission_peremptory_deadline_at`: `$this->submission_peremptory_deadline_at?->toIso8601String()`
    - `status`: `$this->status->value`
    - `participations_count`: `$this->whenCounted('participations')`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'notice'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tender-management/participations/{id}/transition`

- **Route Name**: `tender-management.participations.transition`
- **Action**: `Modules\TenderManagement\Http\Controllers\ParticipationController@transition`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TenderManagement\Http\Requests\TransitionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['required', Rule::in(array_map(static fn(ParticipationStatus $status): string => $status->value, ParticipationStatus::cases()))]`
    - `reason`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TenderManagement\Http\Resources\ParticipationResource`
  - `id`: `$this->id`
  - `tender_id`: `$this->tender_id`
  - `participation_mode`: `$this->participation_mode->value`
  - `rti_quota_percentage`: `$this->rti_quota_percentage`
  - `partner_companies`: `$this->partner_companies ?? []`
  - `go_no_go_score`: `$this->go_no_go_score`
  - `provisional_bid_bond_id`: `$this->provisional_bid_bond_id`
  - `bid_bond_base_percentage`: `$this->bid_bond_base_percentage`
  - `bid_bond_applied_reductions`: `$this->bid_bond_applied_reductions ?? []`
  - `bid_bond_final_amount`: `$this->bid_bond_final_amount`
  - `anac_contribution_receipt_id`: `$this->anac_contribution_receipt_id`
  - `anac_contribution_amount`: `$this->anac_contribution_amount`
  - `administrative_envelope_docs`: `$this->publicDocs('administrative')`
  - `technical_envelope_docs`: `$this->publicDocs('technical')`
  - `technical_envelope_score_target`: `$this->technical_envelope_score_target`
  - `economic_envelope_docs`: `$this->publicDocs('economic')`
  - `economic_discount_percentage_offered`: `$this->economic_discount_percentage_offered`
  - `offered_amount`: `$this->offered_amount`
  - `estimated_total_cost`: `$this->estimated_total_cost`
  - `net_margin_amount`: `$this->net_margin_amount`
  - `company_safety_costs_declared`: `$this->company_safety_costs_declared`
  - `company_labor_costs_declared`: `$this->company_labor_costs_declared`
  - `offer_simulation`: `$this->offer_simulation`
  - `has_edgue`: `$this->edgue_data !== null`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `status`: `$this->status->value`
  - `allowed_transitions`: `array_map(static fn($status): string => $status->value, $this->status->transitions())`
  - `converted_contract_id`: `$this->converted_contract_id`
  - `converted_project_job_id`: `$this->converted_project_job_id`
  - `converted_at`: `$this->converted_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `notice`: `$notice === null ? null : ($detailed ? (new NoticeResource($notice))->toArray($request) : ['id' => $notice->id, 'title' => $notice->title, 'jurisdiction' => $notice->jurisdiction->value, 'contracting_authority_name' => $notice->contracting_authority_name, 'base_auction_amount' => $notice->base_auction_amount, 'currency' => $notice->currency, 'submission_peremptory_deadline_at' => $notice->submission_peremptory_deadline_at?->toIso8601String(), 'clarification_deadline_at' => $notice->clarification_deadline_at?->toIso8601String(), 'cig_code_it' => $notice->cig_code_it, 'simap_project_number' => $notice->simap_project_number, 'award_criterion' => $notice->award_criterion->value, 'formula_type' => $notice->formula_type?->value])`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\TenderManagement\Http\Resources\NoticeResource`**:
    - `id`: `$this->id`
    - `title`: `$this->title`
    - `description`: `$this->description`
    - `jurisdiction`: `$this->jurisdiction->value`
    - `procedure_type`: `$this->procedure_type->value`
    - `contracting_authority_name`: `$this->contracting_authority_name`
    - `contracting_authority_contact_id`: `$this->contracting_authority_contact_id`
    - `simap_project_number`: `$this->simap_project_number`
    - `cig_code_it`: `$this->cig_code_it`
    - `cup_code_it`: `$this->cup_code_it`
    - `rup_name`: `$this->rup_name`
    - `dedicated_bank_account_it`: `$this->dedicated_bank_account_it`
    - `cpv_category_codes`: `$this->cpv_category_codes ?? []`
    - `award_criterion`: `$this->award_criterion->value`
    - `formula_type`: `$this->formula_type?->value`
    - `currency`: `$this->currency`
    - `base_auction_amount`: `$this->base_auction_amount`
    - `non_subject_safety_costs_amount`: `$this->non_subject_safety_costs_amount`
    - `estimated_labor_cost_amount`: `$this->estimated_labor_cost_amount`
    - `technical_max_score`: `$this->technical_max_score`
    - `economic_max_score`: `$this->economic_max_score`
    - `required_soa_categories`: `$this->required_soa_categories ?? []`
    - `required_min_turnover`: `$this->required_min_turnover`
    - `turnover_reference_years`: `$this->turnover_reference_years`
    - `required_similar_projects_count`: `$this->required_similar_projects_count`
    - `required_similar_projects_amount`: `$this->required_similar_projects_amount`
    - `required_certifications`: `$this->required_certifications ?? []`
    - `publication_date`: `$this->publication_date?->toDateString()`
    - `clarification_deadline_at`: `$this->clarification_deadline_at?->toIso8601String()`
    - `submission_peremptory_deadline_at`: `$this->submission_peremptory_deadline_at?->toIso8601String()`
    - `status`: `$this->status->value`
    - `participations_count`: `$this->whenCounted('participations')`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'notice'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/tender-management/vault/documents`

- **Route Name**: `tender-management.vault.index`
- **Action**: `Modules\TenderManagement\Http\Controllers\VaultController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `jurisdiction`
  - `doc_type`
  - `verification_status`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TenderManagement\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['nullable', 'string', 'max:100']`
    - `status`: `['nullable', 'string', 'max:30']`
    - `jurisdiction`: `['nullable', 'string', Rule::in([...Jurisdiction::values(), 'IT', 'CH'])]`
    - `participation_status`: `['nullable', Rule::in(array_map(static fn(ParticipationStatus $status): string => $status->value, ParticipationStatus::cases()))]`
    - `doc_type`: `['nullable', Rule::in(VaultDocType::values())]`
    - `verification_status`: `['nullable', Rule::in(VerificationStatus::values())]`
    - `contracting_authority_name`: `['nullable', 'string', 'max:200']`
    - `cpv_code`: `['nullable', 'string', 'max:12']`
    - `winners_only`: `['nullable', 'boolean']`
    - `acknowledged`: `['nullable', 'boolean']`
    - `deadline_within_days`: `['nullable', 'integer', 'min:1', 'max:365']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\TenderManagement\Http\Resources\VaultDocumentResource`
  - `id`: `$this->id`
  - `doc_type`: `$this->doc_type->value`
  - `jurisdiction`: `$this->doc_type->isItalian() ? 'IT' : 'CH'`
  - `title`: `$this->title`
  - `document_number`: `$this->document_number`
  - `issuing_body`: `$this->issuing_body`
  - `soa_categories_classifications`: `$this->soa_categories_classifications ?? []`
  - `issue_date`: `$this->issue_date?->toDateString()`
  - `expiry_date`: `$this->expiry_date?->toDateString()`
  - `intermediate_triennial_check_date`: `$this->intermediate_triennial_check_date?->toDateString()`
  - `fvoe20_synced`: `$this->fvoe20_synced`
  - `fvoe20_synced_at`: `$this->fvoe20_synced_at?->toIso8601String()`
  - `numeric_value`: `$this->numeric_value`
  - `file_name`: `$this->file_name`
  - `has_file`: `$this->file_path !== null`
  - `verification_status`: `$resolver->statusAt($this->resource, $today)->value`
  - `days_to_expiry`: `$resolver->daysToExpiry($this->resource, $today)`
  - `effective_expiry_date`: `$resolver->effectiveExpiry($this->resource)?->toDateString()`
  - `renewed_from_id`: `$this->renewed_from_id`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('verification_status'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tender-management/vault/documents`

- **Route Name**: `tender-management.vault.store`
- **Action**: `Modules\TenderManagement\Http\Controllers\VaultController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TenderManagement\Http\Requests\SaveVaultDocumentRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `$soa = $this->input('soa_categories_classifications');
if (is_string($soa)) {
    $this->merge(['soa_categories_classifications' => json_decode($soa, true) ?: null]);
}`
  - **Regole**:
    - `doc_type`: `[$creating ? 'required' : 'sometimes', Rule::in(VaultDocType::values())]`
    - `title`: `['nullable', 'string', 'max:200']`
    - `document_number`: `['nullable', 'string', 'max:80']`
    - `issuing_body`: `['nullable', 'string', 'max:160']`
    - `soa_categories_classifications`: `['nullable', 'array', 'max:40']`
    - `soa_categories_classifications.*.category`: `['required_with:soa_categories_classifications', 'string', Rule::in(SoaClassification::categories())]`
    - `soa_categories_classifications.*.classification`: `['required_with:soa_categories_classifications', 'string', Rule::in(SoaClassification::Order)]`
    - `issue_date`: `['nullable', 'date']`
    - `expiry_date`: `['nullable', 'date', 'after_or_equal:issue_date']`
    - `intermediate_triennial_check_date`: `['nullable', 'date']`
    - `numeric_value`: `['nullable', 'numeric', 'min:0']`
    - `verification_status`: `['sometimes', Rule::in([VerificationStatus::PendingRenewal->value, VerificationStatus::Valid->value])]`
    - `notes`: `['nullable', 'string', 'max:5000']`
    - `file`: `['nullable', 'file', 'max:' . (int) config('tender_management.uploads.max_kilobytes', 20480)]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\TenderManagement\Http\Resources\VaultDocumentResource`
  - `id`: `$this->id`
  - `doc_type`: `$this->doc_type->value`
  - `jurisdiction`: `$this->doc_type->isItalian() ? 'IT' : 'CH'`
  - `title`: `$this->title`
  - `document_number`: `$this->document_number`
  - `issuing_body`: `$this->issuing_body`
  - `soa_categories_classifications`: `$this->soa_categories_classifications ?? []`
  - `issue_date`: `$this->issue_date?->toDateString()`
  - `expiry_date`: `$this->expiry_date?->toDateString()`
  - `intermediate_triennial_check_date`: `$this->intermediate_triennial_check_date?->toDateString()`
  - `fvoe20_synced`: `$this->fvoe20_synced`
  - `fvoe20_synced_at`: `$this->fvoe20_synced_at?->toIso8601String()`
  - `numeric_value`: `$this->numeric_value`
  - `file_name`: `$this->file_name`
  - `has_file`: `$this->file_path !== null`
  - `verification_status`: `$resolver->statusAt($this->resource, $today)->value`
  - `days_to_expiry`: `$resolver->daysToExpiry($this->resource, $today)`
  - `effective_expiry_date`: `$resolver->effectiveExpiry($this->resource)?->toDateString()`
  - `renewed_from_id`: `$this->renewed_from_id`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/tender-management/vault/documents/{id}`

- **Route Name**: `tender-management.vault.show`
- **Action**: `Modules\TenderManagement\Http\Controllers\VaultController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\TenderManagement\Http\Resources\VaultDocumentResource`
  - `id`: `$this->id`
  - `doc_type`: `$this->doc_type->value`
  - `jurisdiction`: `$this->doc_type->isItalian() ? 'IT' : 'CH'`
  - `title`: `$this->title`
  - `document_number`: `$this->document_number`
  - `issuing_body`: `$this->issuing_body`
  - `soa_categories_classifications`: `$this->soa_categories_classifications ?? []`
  - `issue_date`: `$this->issue_date?->toDateString()`
  - `expiry_date`: `$this->expiry_date?->toDateString()`
  - `intermediate_triennial_check_date`: `$this->intermediate_triennial_check_date?->toDateString()`
  - `fvoe20_synced`: `$this->fvoe20_synced`
  - `fvoe20_synced_at`: `$this->fvoe20_synced_at?->toIso8601String()`
  - `numeric_value`: `$this->numeric_value`
  - `file_name`: `$this->file_name`
  - `has_file`: `$this->file_path !== null`
  - `verification_status`: `$resolver->statusAt($this->resource, $today)->value`
  - `days_to_expiry`: `$resolver->daysToExpiry($this->resource, $today)`
  - `effective_expiry_date`: `$resolver->effectiveExpiry($this->resource)?->toDateString()`
  - `renewed_from_id`: `$this->renewed_from_id`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/tender-management/vault/documents/{id}`

- **Route Name**: `tender-management.vault.update`
- **Action**: `Modules\TenderManagement\Http\Controllers\VaultController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TenderManagement\Http\Requests\SaveVaultDocumentRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `$soa = $this->input('soa_categories_classifications');
if (is_string($soa)) {
    $this->merge(['soa_categories_classifications' => json_decode($soa, true) ?: null]);
}`
  - **Regole**:
    - `doc_type`: `[$creating ? 'required' : 'sometimes', Rule::in(VaultDocType::values())]`
    - `title`: `['nullable', 'string', 'max:200']`
    - `document_number`: `['nullable', 'string', 'max:80']`
    - `issuing_body`: `['nullable', 'string', 'max:160']`
    - `soa_categories_classifications`: `['nullable', 'array', 'max:40']`
    - `soa_categories_classifications.*.category`: `['required_with:soa_categories_classifications', 'string', Rule::in(SoaClassification::categories())]`
    - `soa_categories_classifications.*.classification`: `['required_with:soa_categories_classifications', 'string', Rule::in(SoaClassification::Order)]`
    - `issue_date`: `['nullable', 'date']`
    - `expiry_date`: `['nullable', 'date', 'after_or_equal:issue_date']`
    - `intermediate_triennial_check_date`: `['nullable', 'date']`
    - `numeric_value`: `['nullable', 'numeric', 'min:0']`
    - `verification_status`: `['sometimes', Rule::in([VerificationStatus::PendingRenewal->value, VerificationStatus::Valid->value])]`
    - `notes`: `['nullable', 'string', 'max:5000']`
    - `file`: `['nullable', 'file', 'max:' . (int) config('tender_management.uploads.max_kilobytes', 20480)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TenderManagement\Http\Resources\VaultDocumentResource`
  - `id`: `$this->id`
  - `doc_type`: `$this->doc_type->value`
  - `jurisdiction`: `$this->doc_type->isItalian() ? 'IT' : 'CH'`
  - `title`: `$this->title`
  - `document_number`: `$this->document_number`
  - `issuing_body`: `$this->issuing_body`
  - `soa_categories_classifications`: `$this->soa_categories_classifications ?? []`
  - `issue_date`: `$this->issue_date?->toDateString()`
  - `expiry_date`: `$this->expiry_date?->toDateString()`
  - `intermediate_triennial_check_date`: `$this->intermediate_triennial_check_date?->toDateString()`
  - `fvoe20_synced`: `$this->fvoe20_synced`
  - `fvoe20_synced_at`: `$this->fvoe20_synced_at?->toIso8601String()`
  - `numeric_value`: `$this->numeric_value`
  - `file_name`: `$this->file_name`
  - `has_file`: `$this->file_path !== null`
  - `verification_status`: `$resolver->statusAt($this->resource, $today)->value`
  - `days_to_expiry`: `$resolver->daysToExpiry($this->resource, $today)`
  - `effective_expiry_date`: `$resolver->effectiveExpiry($this->resource)?->toDateString()`
  - `renewed_from_id`: `$this->renewed_from_id`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/tender-management/vault/documents/{id}`

- **Route Name**: `tender-management.vault.destroy`
- **Action**: `Modules\TenderManagement\Http\Controllers\VaultController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tender-management/vault/documents/{id}/renew`

- **Route Name**: `tender-management.vault.renew`
- **Action**: `Modules\TenderManagement\Http\Controllers\VaultController@renew`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TenderManagement\Http\Requests\SaveVaultDocumentRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `$soa = $this->input('soa_categories_classifications');
if (is_string($soa)) {
    $this->merge(['soa_categories_classifications' => json_decode($soa, true) ?: null]);
}`
  - **Regole**:
    - `doc_type`: `[$creating ? 'required' : 'sometimes', Rule::in(VaultDocType::values())]`
    - `title`: `['nullable', 'string', 'max:200']`
    - `document_number`: `['nullable', 'string', 'max:80']`
    - `issuing_body`: `['nullable', 'string', 'max:160']`
    - `soa_categories_classifications`: `['nullable', 'array', 'max:40']`
    - `soa_categories_classifications.*.category`: `['required_with:soa_categories_classifications', 'string', Rule::in(SoaClassification::categories())]`
    - `soa_categories_classifications.*.classification`: `['required_with:soa_categories_classifications', 'string', Rule::in(SoaClassification::Order)]`
    - `issue_date`: `['nullable', 'date']`
    - `expiry_date`: `['nullable', 'date', 'after_or_equal:issue_date']`
    - `intermediate_triennial_check_date`: `['nullable', 'date']`
    - `numeric_value`: `['nullable', 'numeric', 'min:0']`
    - `verification_status`: `['sometimes', Rule::in([VerificationStatus::PendingRenewal->value, VerificationStatus::Valid->value])]`
    - `notes`: `['nullable', 'string', 'max:5000']`
    - `file`: `['nullable', 'file', 'max:' . (int) config('tender_management.uploads.max_kilobytes', 20480)]`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\TenderManagement\Http\Resources\VaultDocumentResource`
  - `id`: `$this->id`
  - `doc_type`: `$this->doc_type->value`
  - `jurisdiction`: `$this->doc_type->isItalian() ? 'IT' : 'CH'`
  - `title`: `$this->title`
  - `document_number`: `$this->document_number`
  - `issuing_body`: `$this->issuing_body`
  - `soa_categories_classifications`: `$this->soa_categories_classifications ?? []`
  - `issue_date`: `$this->issue_date?->toDateString()`
  - `expiry_date`: `$this->expiry_date?->toDateString()`
  - `intermediate_triennial_check_date`: `$this->intermediate_triennial_check_date?->toDateString()`
  - `fvoe20_synced`: `$this->fvoe20_synced`
  - `fvoe20_synced_at`: `$this->fvoe20_synced_at?->toIso8601String()`
  - `numeric_value`: `$this->numeric_value`
  - `file_name`: `$this->file_name`
  - `has_file`: `$this->file_path !== null`
  - `verification_status`: `$resolver->statusAt($this->resource, $today)->value`
  - `days_to_expiry`: `$resolver->daysToExpiry($this->resource, $today)`
  - `effective_expiry_date`: `$resolver->effectiveExpiry($this->resource)?->toDateString()`
  - `renewed_from_id`: `$this->renewed_from_id`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tender-management/vault/documents/{id}/sync-fvoe`

- **Route Name**: `tender-management.vault.sync-fvoe`
- **Action**: `Modules\TenderManagement\Http\Controllers\VaultController@syncFvoe`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\TenderManagement\Http\Resources\VaultDocumentResource`
  - `id`: `$this->id`
  - `doc_type`: `$this->doc_type->value`
  - `jurisdiction`: `$this->doc_type->isItalian() ? 'IT' : 'CH'`
  - `title`: `$this->title`
  - `document_number`: `$this->document_number`
  - `issuing_body`: `$this->issuing_body`
  - `soa_categories_classifications`: `$this->soa_categories_classifications ?? []`
  - `issue_date`: `$this->issue_date?->toDateString()`
  - `expiry_date`: `$this->expiry_date?->toDateString()`
  - `intermediate_triennial_check_date`: `$this->intermediate_triennial_check_date?->toDateString()`
  - `fvoe20_synced`: `$this->fvoe20_synced`
  - `fvoe20_synced_at`: `$this->fvoe20_synced_at?->toIso8601String()`
  - `numeric_value`: `$this->numeric_value`
  - `file_name`: `$this->file_name`
  - `has_file`: `$this->file_path !== null`
  - `verification_status`: `$resolver->statusAt($this->resource, $today)->value`
  - `days_to_expiry`: `$resolver->daysToExpiry($this->resource, $today)`
  - `effective_expiry_date`: `$resolver->effectiveExpiry($this->resource)?->toDateString()`
  - `renewed_from_id`: `$this->renewed_from_id`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/tender-management/vault/overview`

- **Route Name**: `tender-management.vault.overview`
- **Action**: `Modules\TenderManagement\Http\Controllers\VaultController@overview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tender_management`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\TenderManagement\Http\Resources\VaultDocumentResource`
  - `id`: `$this->id`
  - `doc_type`: `$this->doc_type->value`
  - `jurisdiction`: `$this->doc_type->isItalian() ? 'IT' : 'CH'`
  - `title`: `$this->title`
  - `document_number`: `$this->document_number`
  - `issuing_body`: `$this->issuing_body`
  - `soa_categories_classifications`: `$this->soa_categories_classifications ?? []`
  - `issue_date`: `$this->issue_date?->toDateString()`
  - `expiry_date`: `$this->expiry_date?->toDateString()`
  - `intermediate_triennial_check_date`: `$this->intermediate_triennial_check_date?->toDateString()`
  - `fvoe20_synced`: `$this->fvoe20_synced`
  - `fvoe20_synced_at`: `$this->fvoe20_synced_at?->toIso8601String()`
  - `numeric_value`: `$this->numeric_value`
  - `file_name`: `$this->file_name`
  - `has_file`: `$this->file_path !== null`
  - `verification_status`: `$resolver->statusAt($this->resource, $today)->value`
  - `days_to_expiry`: `$resolver->daysToExpiry($this->resource, $today)`
  - `effective_expiry_date`: `$resolver->effectiveExpiry($this->resource)?->toDateString()`
  - `renewed_from_id`: `$this->renewed_from_id`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

