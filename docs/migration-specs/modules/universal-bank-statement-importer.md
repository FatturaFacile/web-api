# Modulo: UNIVERSAL BANK STATEMENT IMPORTER

Totale endpoint: **22**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/treasury/bank-import-batches` | `treasury.bank-import-batches.index` | `Modules\UniversalBankStatementImporter\Http\Controllers\BatchController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/bank-import-batches/{id}` | `treasury.bank-import-batches.show` | `Modules\UniversalBankStatementImporter\Http\Controllers\BatchController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/bank-import-batches/{id}/lines` | `treasury.bank-import-batches.lines` | `Modules\UniversalBankStatementImporter\Http\Controllers\BatchController@lines` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/bank-import-profiles` | `treasury.bank-import-profiles.index` | `Modules\UniversalBankStatementImporter\Http\Controllers\ProfileController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/bank-import-profiles` | `treasury.bank-import-profiles.store` | `Modules\UniversalBankStatementImporter\Http\Controllers\ProfileController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/bank-import-profiles/import` | `treasury.bank-import-profiles.import` | `Modules\UniversalBankStatementImporter\Http\Controllers\ProfileController@import` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/bank-import-profiles/{id}` | `treasury.bank-import-profiles.show` | `Modules\UniversalBankStatementImporter\Http\Controllers\ProfileController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `PUT` | `/api/v1/treasury/bank-import-profiles/{id}` | `treasury.bank-import-profiles.update` | `Modules\UniversalBankStatementImporter\Http\Controllers\ProfileController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `DELETE` | `/api/v1/treasury/bank-import-profiles/{id}` | `treasury.bank-import-profiles.destroy` | `Modules\UniversalBankStatementImporter\Http\Controllers\ProfileController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/bank-import-profiles/{id}/clone` | `treasury.bank-import-profiles.clone` | `Modules\UniversalBankStatementImporter\Http\Controllers\ProfileController@clone` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/bank-import-profiles/{id}/export` | `treasury.bank-import-profiles.export` | `Modules\UniversalBankStatementImporter\Http\Controllers\ProfileController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/bank-regex-rules` | `treasury.bank-regex-rules.index` | `Modules\UniversalBankStatementImporter\Http\Controllers\RuleController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/bank-regex-rules` | `treasury.bank-regex-rules.store` | `Modules\UniversalBankStatementImporter\Http\Controllers\RuleController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/bank-regex-rules/learn` | `treasury.bank-regex-rules.learn` | `Modules\UniversalBankStatementImporter\Http\Controllers\RuleController@learn` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/bank-regex-rules/reorder` | `treasury.bank-regex-rules.reorder` | `Modules\UniversalBankStatementImporter\Http\Controllers\RuleController@reorder` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/bank-regex-rules/test` | `treasury.bank-regex-rules.test` | `Modules\UniversalBankStatementImporter\Http\Controllers\RuleController@test` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `PUT` | `/api/v1/treasury/bank-regex-rules/{id}` | `treasury.bank-regex-rules.update` | `Modules\UniversalBankStatementImporter\Http\Controllers\RuleController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `DELETE` | `/api/v1/treasury/bank-regex-rules/{id}` | `treasury.bank-regex-rules.destroy` | `Modules\UniversalBankStatementImporter\Http\Controllers\RuleController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/bank-statements/commit` | `treasury.bank-statements.commit` | `Modules\UniversalBankStatementImporter\Http\Controllers\ImportController@commit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/bank-statements/inspect` | `treasury.bank-statements.inspect` | `Modules\UniversalBankStatementImporter\Http\Controllers\ImportController@inspect` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/bank-statements/meta` | `treasury.bank-statements.meta` | `Modules\UniversalBankStatementImporter\Http\Controllers\ImportController@meta` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/bank-statements/preview` | `treasury.bank-statements.preview` | `Modules\UniversalBankStatementImporter\Http\Controllers\ImportController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/treasury/bank-import-batches`

- **Route Name**: `treasury.bank-import-batches.index`
- **Action**: `Modules\UniversalBankStatementImporter\Http\Controllers\BatchController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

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

### `GET|HEAD /api/v1/treasury/bank-import-batches/{id}`

- **Route Name**: `treasury.bank-import-batches.show`
- **Action**: `Modules\UniversalBankStatementImporter\Http\Controllers\BatchController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\UniversalBankStatementImporter\Http\Resources\BatchResource`
  - `id`: `$this->id`
  - `bank_account_id`: `$this->bank_account_id`
  - `bank_account`: `$this->whenLoaded('bankAccount', fn(): array => ['id' => (string) $this->bankAccount->id, 'bank_name' => $this->bankAccount->bank_name, 'iban' => $this->bankAccount->iban])`
  - `bank_import_profile_id`: `$this->bank_import_profile_id`
  - `profile`: `$this->whenLoaded('profile', fn(): ?array => $this->profile === null ? null : ['id' => (string) $this->profile->id, 'name' => $this->profile->name, 'code' => $this->profile->code])`
  - `bank_statement_id`: `$this->bank_statement_id`
  - `file_name`: `$this->file_name`
  - `file_hash_sha256`: `$this->file_hash_sha256`
  - `file_format`: `$this->file_format->value`
  - `statement_number`: `$this->statement_number`
  - `period_from`: `$this->period_from?->toDateString()`
  - `period_to`: `$this->period_to?->toDateString()`
  - `opening_balance`: `$this->opening_balance`
  - `closing_balance`: `$this->closing_balance`
  - `calculated_closing_balance`: `$this->calculated_closing_balance`
  - `balance_verified`: `$this->balance_verified`
  - `balance_discrepancy`: `$this->balance_discrepancy`
  - `currency`: `$this->currency`
  - `total_lines`: `$this->total_lines`
  - `imported_lines_count`: `$this->imported_lines_count`
  - `duplicate_lines_count`: `$this->duplicate_lines_count`
  - `error_lines_count`: `$this->error_lines_count`
  - `status`: `$this->status->value`
  - `warnings`: `$this->warnings ?? []`
  - `imported_by`: `$this->imported_by`
  - `imported_at`: `$this->imported_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/bank-import-batches/{id}/lines`

- **Route Name**: `treasury.bank-import-batches.lines`
- **Action**: `Modules\UniversalBankStatementImporter\Http\Controllers\BatchController@lines`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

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

### `GET|HEAD /api/v1/treasury/bank-import-profiles`

- **Route Name**: `treasury.bank-import-profiles.index`
- **Action**: `Modules\UniversalBankStatementImporter\Http\Controllers\ProfileController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\UniversalBankStatementImporter\Http\Resources\ProfileResource`
  - `id`: `$this->id`
  - `bank_account_id`: `$this->bank_account_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `provider_type`: `$this->provider_type->value`
  - `file_format`: `$this->file_format->value`
  - `is_system_preset`: `$this->is_system_preset`
  - `is_active`: `$this->is_active`
  - `parser_config`: `$this->config()->toArray()`
  - `rules_count`: `$this->whenCounted('rules')`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/bank-import-profiles`

- **Route Name**: `treasury.bank-import-profiles.store`
- **Action**: `Modules\UniversalBankStatementImporter\Http\Controllers\ProfileController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversalBankStatementImporter\Http\Requests\SaveProfileRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:60', 'regex:/^[A-Za-z0-9_.-]+$/']`
    - `name`: `[$required, 'string', 'max:160']`
    - `description`: `['nullable', 'string', 'max:2000']`
    - `provider_type`: `[$required, Rule::enum(ProviderType::class)]`
    - `file_format`: `[$required, Rule::enum(FileFormat::class)]`
    - `bank_account_id`: `['nullable', 'uuid', $this->inTenant('bank_accounts')]`
    - `is_active`: `['nullable', 'boolean']`
    - `parser_config`: `[$required, 'array']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\UniversalBankStatementImporter\Http\Resources\ProfileResource`
  - `id`: `$this->id`
  - `bank_account_id`: `$this->bank_account_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `provider_type`: `$this->provider_type->value`
  - `file_format`: `$this->file_format->value`
  - `is_system_preset`: `$this->is_system_preset`
  - `is_active`: `$this->is_active`
  - `parser_config`: `$this->config()->toArray()`
  - `rules_count`: `$this->whenCounted('rules')`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/treasury/bank-import-profiles/import`

- **Route Name**: `treasury.bank-import-profiles.import`
- **Action**: `Modules\UniversalBankStatementImporter\Http\Controllers\ProfileController@import`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversalBankStatementImporter\Http\Requests\ImportProfileDocumentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `version`: `['required', 'integer', 'in:1']`
    - `profile`: `['required', 'array']`
    - `profile.code`: `['nullable', 'string', 'max:60', 'regex:/^[A-Za-z0-9_.-]+$/']`
    - `profile.name`: `['required', 'string', 'max:160']`
    - `profile.description`: `['nullable', 'string', 'max:2000']`
    - `profile.provider_type`: `['required', Rule::enum(ProviderType::class)]`
    - `profile.file_format`: `['required', Rule::enum(FileFormat::class)]`
    - `profile.parser_config`: `['required', 'array']`
    - `rules`: `['nullable', 'array', 'max:500']`
    - `rules.*.name`: `['required', 'string', 'max:160']`
    - `rules.*.priority`: `['nullable', 'integer', 'min:0', 'max:100000']`
    - `rules.*.is_active`: `['nullable', 'boolean']`
    - `rules.*.stop_on_match`: `['nullable', 'boolean']`
    - `rules.*.match_field`: `['required', Rule::enum(MatchField::class)]`
    - `rules.*.pattern`: `['required', 'string', 'max:500']`
    - `rules.*.conditions`: `['nullable', 'array']`
    - `rules.*.action_type`: `['required', Rule::enum(RuleActionType::class)]`
    - `rules.*.extraction_group`: `['nullable', 'string', 'max:60']`
    - `rules.*.booking_template`: `['nullable', 'array']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\UniversalBankStatementImporter\Http\Resources\ProfileResource`
  - `id`: `$this->id`
  - `bank_account_id`: `$this->bank_account_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `provider_type`: `$this->provider_type->value`
  - `file_format`: `$this->file_format->value`
  - `is_system_preset`: `$this->is_system_preset`
  - `is_active`: `$this->is_active`
  - `parser_config`: `$this->config()->toArray()`
  - `rules_count`: `$this->whenCounted('rules')`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/bank-import-profiles/{id}`

- **Route Name**: `treasury.bank-import-profiles.show`
- **Action**: `Modules\UniversalBankStatementImporter\Http\Controllers\ProfileController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\UniversalBankStatementImporter\Http\Resources\ProfileResource`
  - `id`: `$this->id`
  - `bank_account_id`: `$this->bank_account_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `provider_type`: `$this->provider_type->value`
  - `file_format`: `$this->file_format->value`
  - `is_system_preset`: `$this->is_system_preset`
  - `is_active`: `$this->is_active`
  - `parser_config`: `$this->config()->toArray()`
  - `rules_count`: `$this->whenCounted('rules')`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/treasury/bank-import-profiles/{id}`

- **Route Name**: `treasury.bank-import-profiles.update`
- **Action**: `Modules\UniversalBankStatementImporter\Http\Controllers\ProfileController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversalBankStatementImporter\Http\Requests\SaveProfileRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:60', 'regex:/^[A-Za-z0-9_.-]+$/']`
    - `name`: `[$required, 'string', 'max:160']`
    - `description`: `['nullable', 'string', 'max:2000']`
    - `provider_type`: `[$required, Rule::enum(ProviderType::class)]`
    - `file_format`: `[$required, Rule::enum(FileFormat::class)]`
    - `bank_account_id`: `['nullable', 'uuid', $this->inTenant('bank_accounts')]`
    - `is_active`: `['nullable', 'boolean']`
    - `parser_config`: `[$required, 'array']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\UniversalBankStatementImporter\Http\Resources\ProfileResource`
  - `id`: `$this->id`
  - `bank_account_id`: `$this->bank_account_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `provider_type`: `$this->provider_type->value`
  - `file_format`: `$this->file_format->value`
  - `is_system_preset`: `$this->is_system_preset`
  - `is_active`: `$this->is_active`
  - `parser_config`: `$this->config()->toArray()`
  - `rules_count`: `$this->whenCounted('rules')`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/treasury/bank-import-profiles/{id}`

- **Route Name**: `treasury.bank-import-profiles.destroy`
- **Action**: `Modules\UniversalBankStatementImporter\Http\Controllers\ProfileController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('profile_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/bank-import-profiles/{id}/clone`

- **Route Name**: `treasury.bank-import-profiles.clone`
- **Action**: `Modules\UniversalBankStatementImporter\Http\Controllers\ProfileController@clone`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversalBankStatementImporter\Http\Requests\CloneProfileRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['nullable', 'string', 'max:160']`
    - `bank_account_id`: `['nullable', 'uuid', $this->inTenant('bank_accounts')]`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\UniversalBankStatementImporter\Http\Resources\ProfileResource`
  - `id`: `$this->id`
  - `bank_account_id`: `$this->bank_account_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `provider_type`: `$this->provider_type->value`
  - `file_format`: `$this->file_format->value`
  - `is_system_preset`: `$this->is_system_preset`
  - `is_active`: `$this->is_active`
  - `parser_config`: `$this->config()->toArray()`
  - `rules_count`: `$this->whenCounted('rules')`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/bank-import-profiles/{id}/export`

- **Route Name**: `treasury.bank-import-profiles.export`
- **Action**: `Modules\UniversalBankStatementImporter\Http\Controllers\ProfileController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($service->export($id), $this->message('profile_exported'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/bank-regex-rules`

- **Route Name**: `treasury.bank-regex-rules.index`
- **Action**: `Modules\UniversalBankStatementImporter\Http\Controllers\RuleController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\UniversalBankStatementImporter\Http\Resources\RuleResource`
  - `id`: `$this->id`
  - `bank_import_profile_id`: `$this->bank_import_profile_id`
  - `priority`: `$this->priority`
  - `name`: `$this->name`
  - `is_active`: `$this->is_active`
  - `stop_on_match`: `$this->stop_on_match`
  - `match_field`: `$this->match_field->value`
  - `pattern`: `$this->pattern`
  - `conditions`: `$this->conditions`
  - `action_type`: `$this->action_type->value`
  - `extraction_group`: `$this->extraction_group`
  - `target_gl_account_id`: `$this->target_gl_account_id`
  - `tax_code_id`: `$this->tax_code_id`
  - `booking_template`: `$this->booking_template`
  - `learned_from_count`: `$this->learned_from_count`
  - `is_learned`: `$this->is_learned`
  - `is_system`: `$this->tenant_id === null`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/bank-regex-rules`

- **Route Name**: `treasury.bank-regex-rules.store`
- **Action**: `Modules\UniversalBankStatementImporter\Http\Controllers\RuleController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversalBankStatementImporter\Http\Requests\SaveRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `bank_import_profile_id`: `['nullable', 'uuid', $this->inTenant('bank_import_profiles')]`
    - `priority`: `['nullable', 'integer', 'min:0', 'max:100000']`
    - `name`: `[$required, 'string', 'max:160']`
    - `is_active`: `['nullable', 'boolean']`
    - `stop_on_match`: `['nullable', 'boolean']`
    - `match_field`: `[$required, Rule::enum(MatchField::class)]`
    - `pattern`: `[$required, 'string', 'max:' . SafeRegex::MAX_PATTERN_LENGTH, static function (string $attribute, mixed $value, Closure $fail): void {
    if (is_string($value) && !SafeRegex::isValid($value)) {
        $fail(__('bank_statement_import.errors.regex_invalid'));
    }
}]`
    - `conditions`: `['nullable', 'array']`
    - `conditions.direction`: `['nullable', Rule::in(['credit', 'debit', 'any'])]`
    - `conditions.min_amount`: `['nullable', 'numeric', 'min:0']`
    - `conditions.max_amount`: `['nullable', 'numeric', 'min:0']`
    - `conditions.currency`: `['nullable', 'string', 'size:3']`
    - `action_type`: `[$required, Rule::enum(RuleActionType::class)]`
    - `extraction_group`: `['nullable', 'string', 'max:60', 'regex:/^[A-Za-z0-9_]+$/']`
    - `target_gl_account_id`: `['nullable', 'uuid', $this->ledgerAccount()]`
    - `tax_code_id`: `['nullable', 'uuid', Rule::exists('vat_codes', 'id')]`
    - `booking_template`: `['nullable', 'array']`
    - `booking_template.category`: `['nullable', Rule::in(['bank_expense'])]`
    - `booking_template.description`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\UniversalBankStatementImporter\Http\Resources\RuleResource`
  - `id`: `$this->id`
  - `bank_import_profile_id`: `$this->bank_import_profile_id`
  - `priority`: `$this->priority`
  - `name`: `$this->name`
  - `is_active`: `$this->is_active`
  - `stop_on_match`: `$this->stop_on_match`
  - `match_field`: `$this->match_field->value`
  - `pattern`: `$this->pattern`
  - `conditions`: `$this->conditions`
  - `action_type`: `$this->action_type->value`
  - `extraction_group`: `$this->extraction_group`
  - `target_gl_account_id`: `$this->target_gl_account_id`
  - `tax_code_id`: `$this->tax_code_id`
  - `booking_template`: `$this->booking_template`
  - `learned_from_count`: `$this->learned_from_count`
  - `is_learned`: `$this->is_learned`
  - `is_system`: `$this->tenant_id === null`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/treasury/bank-regex-rules/learn`

- **Route Name**: `treasury.bank-regex-rules.learn`
- **Action**: `Modules\UniversalBankStatementImporter\Http\Controllers\RuleController@learn`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversalBankStatementImporter\Http\Requests\LearnRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `line_id`: `['required', 'uuid', $this->inTenant('imported_statement_lines')]`
    - `profile_id`: `['nullable', 'uuid', $this->profileRef()]`
    - `posting_mode`: `['nullable', Rule::enum(PostingMode::class)]`
    - `target_gl_account_id`: `['nullable', 'uuid', $this->ledgerAccount()]`
    - `rule`: `['nullable', 'array']`
    - `rule.name`: `['nullable', 'string', 'max:160']`
    - `rule.match_field`: `['required_with:rule', Rule::enum(MatchField::class)]`
    - `rule.pattern`: `['required_with:rule', 'string', 'max:500']`
    - `rule.action_type`: `['required_with:rule', Rule::enum(RuleActionType::class)]`
    - `rule.extraction_group`: `['nullable', 'string', 'max:60']`
    - `rule.target_gl_account_id`: `['nullable', 'uuid', $this->ledgerAccount()]`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\UniversalBankStatementImporter\Http\Resources\RuleResource`
  - `id`: `$this->id`
  - `bank_import_profile_id`: `$this->bank_import_profile_id`
  - `priority`: `$this->priority`
  - `name`: `$this->name`
  - `is_active`: `$this->is_active`
  - `stop_on_match`: `$this->stop_on_match`
  - `match_field`: `$this->match_field->value`
  - `pattern`: `$this->pattern`
  - `conditions`: `$this->conditions`
  - `action_type`: `$this->action_type->value`
  - `extraction_group`: `$this->extraction_group`
  - `target_gl_account_id`: `$this->target_gl_account_id`
  - `tax_code_id`: `$this->tax_code_id`
  - `booking_template`: `$this->booking_template`
  - `learned_from_count`: `$this->learned_from_count`
  - `is_learned`: `$this->is_learned`
  - `is_system`: `$this->tenant_id === null`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/treasury/bank-regex-rules/reorder`

- **Route Name**: `treasury.bank-regex-rules.reorder`
- **Action**: `Modules\UniversalBankStatementImporter\Http\Controllers\RuleController@reorder`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversalBankStatementImporter\Http\Requests\ReorderRulesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `ids`: `['required', 'array', 'min:1', 'max:500']`
    - `ids.*`: `['required', 'uuid', 'distinct', $this->inTenant('bank_regex_rules')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\UniversalBankStatementImporter\Http\Resources\RuleResource`
  - `id`: `$this->id`
  - `bank_import_profile_id`: `$this->bank_import_profile_id`
  - `priority`: `$this->priority`
  - `name`: `$this->name`
  - `is_active`: `$this->is_active`
  - `stop_on_match`: `$this->stop_on_match`
  - `match_field`: `$this->match_field->value`
  - `pattern`: `$this->pattern`
  - `conditions`: `$this->conditions`
  - `action_type`: `$this->action_type->value`
  - `extraction_group`: `$this->extraction_group`
  - `target_gl_account_id`: `$this->target_gl_account_id`
  - `tax_code_id`: `$this->tax_code_id`
  - `booking_template`: `$this->booking_template`
  - `learned_from_count`: `$this->learned_from_count`
  - `is_learned`: `$this->is_learned`
  - `is_system`: `$this->tenant_id === null`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/bank-regex-rules/test`

- **Route Name**: `treasury.bank-regex-rules.test`
- **Action**: `Modules\UniversalBankStatementImporter\Http\Controllers\RuleController@test`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversalBankStatementImporter\Http\Requests\TestRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `rule`: `['required', 'array']`
    - `rule.match_field`: `['required', Rule::enum(MatchField::class)]`
    - `rule.pattern`: `['required', 'string', 'max:2000']`
    - `rule.action_type`: `['required', Rule::enum(RuleActionType::class)]`
    - `rule.extraction_group`: `['nullable', 'string', 'max:60']`
    - `rule.conditions`: `['nullable', 'array']`
    - `rule.target_gl_account_id`: `['nullable', 'uuid', $this->ledgerAccount()]`
    - `rule.booking_template`: `['nullable', 'array']`
    - `samples`: `['required', 'array', 'min:1', 'max:' . RegexTesterService::MAX_SAMPLES]`
    - `samples.*.index`: `['nullable', 'integer', 'min:0']`
    - `samples.*.description`: `['nullable', 'string', 'max:4000']`
    - `samples.*.reference`: `['nullable', 'string', 'max:500']`
    - `samples.*.counterparty_name`: `['nullable', 'string', 'max:255']`
    - `samples.*.counterparty_iban`: `['nullable', 'string', 'max:34']`
    - `samples.*.amount`: `['nullable', 'numeric']`
    - `samples.*.currency`: `['nullable', 'string', 'size:3']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($tester->test($request->validated('rule'), $request->validated('samples')), $this->message('rule_tested'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/treasury/bank-regex-rules/{id}`

- **Route Name**: `treasury.bank-regex-rules.update`
- **Action**: `Modules\UniversalBankStatementImporter\Http\Controllers\RuleController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversalBankStatementImporter\Http\Requests\SaveRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `bank_import_profile_id`: `['nullable', 'uuid', $this->inTenant('bank_import_profiles')]`
    - `priority`: `['nullable', 'integer', 'min:0', 'max:100000']`
    - `name`: `[$required, 'string', 'max:160']`
    - `is_active`: `['nullable', 'boolean']`
    - `stop_on_match`: `['nullable', 'boolean']`
    - `match_field`: `[$required, Rule::enum(MatchField::class)]`
    - `pattern`: `[$required, 'string', 'max:' . SafeRegex::MAX_PATTERN_LENGTH, static function (string $attribute, mixed $value, Closure $fail): void {
    if (is_string($value) && !SafeRegex::isValid($value)) {
        $fail(__('bank_statement_import.errors.regex_invalid'));
    }
}]`
    - `conditions`: `['nullable', 'array']`
    - `conditions.direction`: `['nullable', Rule::in(['credit', 'debit', 'any'])]`
    - `conditions.min_amount`: `['nullable', 'numeric', 'min:0']`
    - `conditions.max_amount`: `['nullable', 'numeric', 'min:0']`
    - `conditions.currency`: `['nullable', 'string', 'size:3']`
    - `action_type`: `[$required, Rule::enum(RuleActionType::class)]`
    - `extraction_group`: `['nullable', 'string', 'max:60', 'regex:/^[A-Za-z0-9_]+$/']`
    - `target_gl_account_id`: `['nullable', 'uuid', $this->ledgerAccount()]`
    - `tax_code_id`: `['nullable', 'uuid', Rule::exists('vat_codes', 'id')]`
    - `booking_template`: `['nullable', 'array']`
    - `booking_template.category`: `['nullable', Rule::in(['bank_expense'])]`
    - `booking_template.description`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\UniversalBankStatementImporter\Http\Resources\RuleResource`
  - `id`: `$this->id`
  - `bank_import_profile_id`: `$this->bank_import_profile_id`
  - `priority`: `$this->priority`
  - `name`: `$this->name`
  - `is_active`: `$this->is_active`
  - `stop_on_match`: `$this->stop_on_match`
  - `match_field`: `$this->match_field->value`
  - `pattern`: `$this->pattern`
  - `conditions`: `$this->conditions`
  - `action_type`: `$this->action_type->value`
  - `extraction_group`: `$this->extraction_group`
  - `target_gl_account_id`: `$this->target_gl_account_id`
  - `tax_code_id`: `$this->tax_code_id`
  - `booking_template`: `$this->booking_template`
  - `learned_from_count`: `$this->learned_from_count`
  - `is_learned`: `$this->is_learned`
  - `is_system`: `$this->tenant_id === null`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/treasury/bank-regex-rules/{id}`

- **Route Name**: `treasury.bank-regex-rules.destroy`
- **Action**: `Modules\UniversalBankStatementImporter\Http\Controllers\RuleController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('rule_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/bank-statements/commit`

- **Route Name**: `treasury.bank-statements.commit`
- **Action**: `Modules\UniversalBankStatementImporter\Http\Controllers\ImportController@commit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `bank_account_id`
  - `profile_id`
  - `allow_balance_discrepancy`
  - `allow_account_mismatch`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversalBankStatementImporter\Http\Requests\ImportStatementRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `$this->decodeJsonFields(['parser_config', 'overrides']);`
  - **Regole**:
    - `file`: `['required', 'file', 'max:20480', 'extensions:mt940,sta,940,swi,mt942,bai,bai2,ofx,qfx,qif,csv,tsv,txt,xlsx,xls,ods']`
    - `bank_account_id`: `['required', 'uuid', $this->inTenant('bank_accounts')]`
    - `profile_id`: `['nullable', 'uuid', $this->profileRef()]`
    - `format`: `['nullable', Rule::in(['auto', ...FileFormat::values()])]`
    - `parser_config`: `['nullable', 'array']`
    - `balance_tolerance`: `['nullable', 'numeric', 'min:0', 'max:1000']`
    - `allow_balance_discrepancy`: `['nullable', 'boolean']`
    - `allow_account_mismatch`: `['nullable', 'boolean']`
    - `overrides`: `['nullable', 'array', 'max:20000']`
    - `overrides.*.line_number`: `['required_with:overrides', 'integer', 'min:1']`
    - `overrides.*.posting_mode`: `['nullable', Rule::enum(PostingMode::class)]`
    - `overrides.*.target_gl_account_id`: `['nullable', 'uuid', $this->ledgerAccount()]`
    - `overrides.*.remember`: `['nullable', 'boolean']`
    - `overrides.*.rule`: `['nullable', 'array']`
    - `overrides.*.rule.name`: `['nullable', 'string', 'max:160']`
    - `overrides.*.rule.match_field`: `['required_with:overrides.*.rule', Rule::enum(MatchField::class)]`
    - `overrides.*.rule.pattern`: `['required_with:overrides.*.rule', 'string', 'max:500']`
    - `overrides.*.rule.action_type`: `['required_with:overrides.*.rule', Rule::enum(RuleActionType::class)]`
    - `overrides.*.rule.extraction_group`: `['nullable', 'string', 'max:60']`
    - `overrides.*.rule.target_gl_account_id`: `['nullable', 'uuid', $this->ledgerAccount()]`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\UniversalBankStatementImporter\Http\Resources\BatchResource`
  - `id`: `$this->id`
  - `bank_account_id`: `$this->bank_account_id`
  - `bank_account`: `$this->whenLoaded('bankAccount', fn(): array => ['id' => (string) $this->bankAccount->id, 'bank_name' => $this->bankAccount->bank_name, 'iban' => $this->bankAccount->iban])`
  - `bank_import_profile_id`: `$this->bank_import_profile_id`
  - `profile`: `$this->whenLoaded('profile', fn(): ?array => $this->profile === null ? null : ['id' => (string) $this->profile->id, 'name' => $this->profile->name, 'code' => $this->profile->code])`
  - `bank_statement_id`: `$this->bank_statement_id`
  - `file_name`: `$this->file_name`
  - `file_hash_sha256`: `$this->file_hash_sha256`
  - `file_format`: `$this->file_format->value`
  - `statement_number`: `$this->statement_number`
  - `period_from`: `$this->period_from?->toDateString()`
  - `period_to`: `$this->period_to?->toDateString()`
  - `opening_balance`: `$this->opening_balance`
  - `closing_balance`: `$this->closing_balance`
  - `calculated_closing_balance`: `$this->calculated_closing_balance`
  - `balance_verified`: `$this->balance_verified`
  - `balance_discrepancy`: `$this->balance_discrepancy`
  - `currency`: `$this->currency`
  - `total_lines`: `$this->total_lines`
  - `imported_lines_count`: `$this->imported_lines_count`
  - `duplicate_lines_count`: `$this->duplicate_lines_count`
  - `error_lines_count`: `$this->error_lines_count`
  - `status`: `$this->status->value`
  - `warnings`: `$this->warnings ?? []`
  - `imported_by`: `$this->imported_by`
  - `imported_at`: `$this->imported_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['bankAccount', 'profile']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/treasury/bank-statements/inspect`

- **Route Name**: `treasury.bank-statements.inspect`
- **Action**: `Modules\UniversalBankStatementImporter\Http\Controllers\ImportController@inspect`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversalBankStatementImporter\Http\Requests\InspectStatementRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `$this->decodeJsonFields(['parser_config']);`
  - **Regole**:
    - `file`: `['required', 'file', 'max:20480', 'extensions:mt940,sta,940,swi,mt942,bai,bai2,ofx,qfx,qif,csv,tsv,txt,xlsx,xls,ods']`
    - `parser_config`: `['nullable', 'array']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($inspector->inspect($content, $name, $request->parserConfig()), $this->message('inspected'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/bank-statements/meta`

- **Route Name**: `treasury.bank-statements.meta`
- **Action**: `Modules\UniversalBankStatementImporter\Http\Controllers\ImportController@meta`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['file_formats' => FileFormat::values(), 'provider_types' => ProviderType::values(), 'amount_modes' => AmountMode::values(), 'match_fields' => MatchField::values(), 'action_types' => RuleActionType::values(), 'posting_modes' => PostingMode::values(), 'reconciliation_statuses' => LineReconciliationStatus::values(), 'batch_statuses' => BatchStatus::values(), 'balance_statuses' => BalanceStatus::values()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/bank-statements/preview`

- **Route Name**: `treasury.bank-statements.preview`
- **Action**: `Modules\UniversalBankStatementImporter\Http\Controllers\ImportController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `bank_account_id`
  - `profile_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversalBankStatementImporter\Http\Requests\ImportStatementRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `$this->decodeJsonFields(['parser_config', 'overrides']);`
  - **Regole**:
    - `file`: `['required', 'file', 'max:20480', 'extensions:mt940,sta,940,swi,mt942,bai,bai2,ofx,qfx,qif,csv,tsv,txt,xlsx,xls,ods']`
    - `bank_account_id`: `['required', 'uuid', $this->inTenant('bank_accounts')]`
    - `profile_id`: `['nullable', 'uuid', $this->profileRef()]`
    - `format`: `['nullable', Rule::in(['auto', ...FileFormat::values()])]`
    - `parser_config`: `['nullable', 'array']`
    - `balance_tolerance`: `['nullable', 'numeric', 'min:0', 'max:1000']`
    - `allow_balance_discrepancy`: `['nullable', 'boolean']`
    - `allow_account_mismatch`: `['nullable', 'boolean']`
    - `overrides`: `['nullable', 'array', 'max:20000']`
    - `overrides.*.line_number`: `['required_with:overrides', 'integer', 'min:1']`
    - `overrides.*.posting_mode`: `['nullable', Rule::enum(PostingMode::class)]`
    - `overrides.*.target_gl_account_id`: `['nullable', 'uuid', $this->ledgerAccount()]`
    - `overrides.*.remember`: `['nullable', 'boolean']`
    - `overrides.*.rule`: `['nullable', 'array']`
    - `overrides.*.rule.name`: `['nullable', 'string', 'max:160']`
    - `overrides.*.rule.match_field`: `['required_with:overrides.*.rule', Rule::enum(MatchField::class)]`
    - `overrides.*.rule.pattern`: `['required_with:overrides.*.rule', 'string', 'max:500']`
    - `overrides.*.rule.action_type`: `['required_with:overrides.*.rule', Rule::enum(RuleActionType::class)]`
    - `overrides.*.rule.extraction_group`: `['nullable', 'string', 'max:60']`
    - `overrides.*.rule.target_gl_account_id`: `['nullable', 'uuid', $this->ledgerAccount()]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($presenter->present($analysis), $this->message('previewed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

