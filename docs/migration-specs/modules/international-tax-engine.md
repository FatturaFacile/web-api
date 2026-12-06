# Modulo: INTERNATIONAL TAX ENGINE

Totale endpoint: **19**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/tax-engine/cross-border/summary` | `tax-engine.cross-border.summary` | `Modules\InternationalTaxEngine\Http\Controllers\CrossBorderController@summary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine` |
| `POST` | `/api/v1/tax-engine/determine` | `tax-engine.determine` | `Modules\InternationalTaxEngine\Http\Controllers\TaxDeterminationController@determine` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine,read` |
| `GET|HEAD` | `/api/v1/tax-engine/dictionary` | `tax-engine.dictionary` | `Modules\InternationalTaxEngine\Http\Controllers\DictionaryController@dictionary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine` |
| `POST` | `/api/v1/tax-engine/exchange-rates` | `tax-engine.exchange-rates.store` | `Modules\InternationalTaxEngine\Http\Controllers\CrossBorderController@importRates` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine` |
| `GET|HEAD` | `/api/v1/tax-engine/oss-returns` | `tax-engine.oss-returns.index` | `Modules\InternationalTaxEngine\Http\Controllers\OssReturnController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine` |
| `POST` | `/api/v1/tax-engine/oss-returns/compile` | `tax-engine.oss-returns.compile` | `Modules\InternationalTaxEngine\Http\Controllers\OssReturnController@compile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine` |
| `GET|HEAD` | `/api/v1/tax-engine/oss-returns/{id}` | `tax-engine.oss-returns.show` | `Modules\InternationalTaxEngine\Http\Controllers\OssReturnController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine` |
| `POST` | `/api/v1/tax-engine/oss-returns/{id}/export-xml` | `tax-engine.oss-returns.export-xml` | `Modules\InternationalTaxEngine\Http\Controllers\OssReturnController@exportXml` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine` |
| `POST` | `/api/v1/tax-engine/oss-returns/{id}/submit` | `tax-engine.oss-returns.submit` | `Modules\InternationalTaxEngine\Http\Controllers\OssReturnController@submit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine` |
| `GET|HEAD` | `/api/v1/tax-engine/oss-returns/{id}/xml` | `tax-engine.oss-returns.xml` | `Modules\InternationalTaxEngine\Http\Controllers\OssReturnController@downloadXml` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine` |
| `POST` | `/api/v1/tax-engine/pro-rata` | `tax-engine.pro-rata` | `Modules\InternationalTaxEngine\Http\Controllers\TaxDeterminationController@proRata` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine,read` |
| `GET|HEAD` | `/api/v1/tax-engine/rules` | `tax-engine.rules.index` | `Modules\InternationalTaxEngine\Http\Controllers\TaxDeterminationController@rules` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine` |
| `GET|HEAD` | `/api/v1/tax-engine/settings` | `tax-engine.settings.show` | `Modules\InternationalTaxEngine\Http\Controllers\CrossBorderController@settings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine` |
| `PUT` | `/api/v1/tax-engine/settings` | `tax-engine.settings.update` | `Modules\InternationalTaxEngine\Http\Controllers\CrossBorderController@updateSettings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine` |
| `POST` | `/api/v1/tax-engine/transactions` | `tax-engine.transactions.store` | `Modules\InternationalTaxEngine\Http\Controllers\TaxDeterminationController@record` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine` |
| `GET|HEAD` | `/api/v1/tax-engine/vat-rates` | `tax-engine.vat-rates.index` | `Modules\InternationalTaxEngine\Http\Controllers\VatRateController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine` |
| `DELETE` | `/api/v1/tax-engine/vat-rates/intervals/{intervalId}` | `tax-engine.vat-rates.intervals.destroy` | `Modules\InternationalTaxEngine\Http\Controllers\VatRateController@destroyInterval` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine` |
| `POST` | `/api/v1/tax-engine/vat-rates/{id}/intervals` | `tax-engine.vat-rates.intervals.store` | `Modules\InternationalTaxEngine\Http\Controllers\VatRateController@storeInterval` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine` |
| `PUT` | `/api/v1/tax-engine/vat-rates/{id}/intervals/{intervalId}` | `tax-engine.vat-rates.intervals.update` | `Modules\InternationalTaxEngine\Http\Controllers\VatRateController@updateInterval` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/tax-engine/cross-border/summary`

- **Route Name**: `tax-engine.cross-border.summary`
- **Action**: `Modules\InternationalTaxEngine\Http\Controllers\CrossBorderController@summary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `year`
  - `quarter`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\InternationalTaxEngine\Http\Requests\CrossBorderSummaryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['nullable', 'integer', 'min:2000', 'max:2100']`
    - `quarter`: `['nullable', 'integer', 'min:1', 'max:4']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new GetCrossBorderSalesMapSummaryQuery($year, $quarter)), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tax-engine/determine`

- **Route Name**: `tax-engine.determine`
- **Action**: `Modules\InternationalTaxEngine\Http\Controllers\TaxDeterminationController@determine`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\InternationalTaxEngine\Http\Requests\DetermineTaxRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return $this->determinationRules();`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new DetermineLineTaxTreatmentCommand($request->toInput($this->locale()))), $this->message('determined'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/tax-engine/dictionary`

- **Route Name**: `tax-engine.dictionary`
- **Action**: `Modules\InternationalTaxEngine\Http\Controllers\DictionaryController@dictionary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($handler->handle(new GetTaxEngineDictionaryQuery($this->locale())), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tax-engine/exchange-rates`

- **Route Name**: `tax-engine.exchange-rates.store`
- **Action**: `Modules\InternationalTaxEngine\Http\Controllers\CrossBorderController@importRates`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\InternationalTaxEngine\Http\Requests\ImportExchangeRatesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `rates`: `['required', 'array', 'min:1', 'max:1000']`
    - `rates.*.rate_date`: `['required', 'date_format:Y-m-d']`
    - `rates.*.currency`: `['required', 'string', 'size:3', 'alpha']`
    - `rates.*.rate_per_eur`: `['required', 'numeric', 'gt:0']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `successResponse(['stored' => $handler->handle(new ImportExchangeRatesCommand($rates, $this->userId()))], $this->message('rates_stored'), 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/tax-engine/oss-returns`

- **Route Name**: `tax-engine.oss-returns.index`
- **Action**: `Modules\InternationalTaxEngine\Http\Controllers\OssReturnController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\InternationalTaxEngine\Http\Resources\OssReturnResource`
  - `id`: `(string) $this->id`
  - `regime_type`: `$this->regime_type->value`
  - `quarter_period`: `$this->quarter_period`
  - `period_start_date`: `$this->period_start_date->toDateString()`
  - `period_end_date`: `$this->period_end_date->toDateString()`
  - `member_state_of_identification`: `$this->member_state_of_identification`
  - `status`: `$this->status->value`
  - `total_taxable_base_eur`: `(string) $this->total_taxable_base_eur`
  - `total_oss_vat_payable_eur`: `(string) $this->total_oss_vat_payable_eur`
  - `transaction_count`: `$this->transaction_count`
  - `exported_xml_file_id`: `$this->exported_xml_file_id`
  - `lipe_excluded`: `true`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(OssReturnLine $line): array => ['id' => (string) $line->id, 'country_iso2' => $line->country_iso2, 'tax_category' => $line->tax_category, 'vat_rate_applied' => (string) $line->vat_rate_applied, 'taxable_base_eur' => (string) $line->taxable_base_eur, 'vat_amount_eur' => (string) $line->vat_amount_eur, 'invoice_count' => $line->invoice_count])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tax-engine/oss-returns/compile`

- **Route Name**: `tax-engine.oss-returns.compile`
- **Action**: `Modules\InternationalTaxEngine\Http\Controllers\OssReturnController@compile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `regime_type`
  - `quarter_period`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\InternationalTaxEngine\Http\Requests\CompileOssReturnRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `regime_type`: `['required', Rule::enum(OssRegimeType::class)]`
    - `quarter_period`: `['required', 'string', 'regex:/^\d{4}-Q[1-4]$/']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\InternationalTaxEngine\Http\Resources\OssReturnResource`
  - `id`: `(string) $this->id`
  - `regime_type`: `$this->regime_type->value`
  - `quarter_period`: `$this->quarter_period`
  - `period_start_date`: `$this->period_start_date->toDateString()`
  - `period_end_date`: `$this->period_end_date->toDateString()`
  - `member_state_of_identification`: `$this->member_state_of_identification`
  - `status`: `$this->status->value`
  - `total_taxable_base_eur`: `(string) $this->total_taxable_base_eur`
  - `total_oss_vat_payable_eur`: `(string) $this->total_oss_vat_payable_eur`
  - `transaction_count`: `$this->transaction_count`
  - `exported_xml_file_id`: `$this->exported_xml_file_id`
  - `lipe_excluded`: `true`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(OssReturnLine $line): array => ['id' => (string) $line->id, 'country_iso2' => $line->country_iso2, 'tax_category' => $line->tax_category, 'vat_rate_applied' => (string) $line->vat_rate_applied, 'taxable_base_eur' => (string) $line->taxable_base_eur, 'vat_amount_eur' => (string) $line->vat_amount_eur, 'invoice_count' => $line->invoice_count])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/tax-engine/oss-returns/{id}`

- **Route Name**: `tax-engine.oss-returns.show`
- **Action**: `Modules\InternationalTaxEngine\Http\Controllers\OssReturnController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\InternationalTaxEngine\Http\Resources\OssReturnResource`
  - `id`: `(string) $this->id`
  - `regime_type`: `$this->regime_type->value`
  - `quarter_period`: `$this->quarter_period`
  - `period_start_date`: `$this->period_start_date->toDateString()`
  - `period_end_date`: `$this->period_end_date->toDateString()`
  - `member_state_of_identification`: `$this->member_state_of_identification`
  - `status`: `$this->status->value`
  - `total_taxable_base_eur`: `(string) $this->total_taxable_base_eur`
  - `total_oss_vat_payable_eur`: `(string) $this->total_oss_vat_payable_eur`
  - `transaction_count`: `$this->transaction_count`
  - `exported_xml_file_id`: `$this->exported_xml_file_id`
  - `lipe_excluded`: `true`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(OssReturnLine $line): array => ['id' => (string) $line->id, 'country_iso2' => $line->country_iso2, 'tax_category' => $line->tax_category, 'vat_rate_applied' => (string) $line->vat_rate_applied, 'taxable_base_eur' => (string) $line->taxable_base_eur, 'vat_amount_eur' => (string) $line->vat_amount_eur, 'invoice_count' => $line->invoice_count])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tax-engine/oss-returns/{id}/export-xml`

- **Route Name**: `tax-engine.oss-returns.export-xml`
- **Action**: `Modules\InternationalTaxEngine\Http\Controllers\OssReturnController@exportXml`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(['file_id' => (string) $file->id, 'file_name' => $file->file_name, 'schema_version' => $file->schema_version, 'sha256_checksum' => $file->sha256_checksum, 'xsd_valid' => $file->xsd_valid, 'download_url' => url('/api/v1/tax-engine/oss-returns/' . $id . '/xml')], $this->message('xml_exported'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tax-engine/oss-returns/{id}/submit`

- **Route Name**: `tax-engine.oss-returns.submit`
- **Action**: `Modules\InternationalTaxEngine\Http\Controllers\OssReturnController@submit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\InternationalTaxEngine\Http\Resources\OssReturnResource`
  - `id`: `(string) $this->id`
  - `regime_type`: `$this->regime_type->value`
  - `quarter_period`: `$this->quarter_period`
  - `period_start_date`: `$this->period_start_date->toDateString()`
  - `period_end_date`: `$this->period_end_date->toDateString()`
  - `member_state_of_identification`: `$this->member_state_of_identification`
  - `status`: `$this->status->value`
  - `total_taxable_base_eur`: `(string) $this->total_taxable_base_eur`
  - `total_oss_vat_payable_eur`: `(string) $this->total_oss_vat_payable_eur`
  - `transaction_count`: `$this->transaction_count`
  - `exported_xml_file_id`: `$this->exported_xml_file_id`
  - `lipe_excluded`: `true`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(OssReturnLine $line): array => ['id' => (string) $line->id, 'country_iso2' => $line->country_iso2, 'tax_category' => $line->tax_category, 'vat_rate_applied' => (string) $line->vat_rate_applied, 'taxable_base_eur' => (string) $line->taxable_base_eur, 'vat_amount_eur' => (string) $line->vat_amount_eur, 'invoice_count' => $line->invoice_count])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/tax-engine/oss-returns/{id}/xml`

- **Route Name**: `tax-engine.oss-returns.xml`
- **Action**: `Modules\InternationalTaxEngine\Http\Controllers\OssReturnController@downloadXml`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($file === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tax-engine/pro-rata`

- **Route Name**: `tax-engine.pro-rata`
- **Action**: `Modules\InternationalTaxEngine\Http\Controllers\TaxDeterminationController@proRata`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `vat_code`
  - `service_period_start_date`
  - `service_period_end_date`
  - `net_amount`
  - `currency`
  - `allocation_method`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\InternationalTaxEngine\Http\Requests\ProRataSplitRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `vat_code`: `['required', 'string', 'max:40']`
    - `service_period_start_date`: `['required', 'date_format:Y-m-d']`
    - `service_period_end_date`: `['required', 'date_format:Y-m-d', 'after_or_equal:service_period_start_date']`
    - `net_amount`: `['required', 'numeric', 'min:0', 'max:999999999999']`
    - `currency`: `['required', 'string', 'size:3', 'alpha']`
    - `allocation_method`: `['nullable', Rule::enum(AllocationMethod::class)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle($command), $this->message('split_calculated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/tax-engine/rules`

- **Route Name**: `tax-engine.rules.index`
- **Action**: `Modules\InternationalTaxEngine\Http\Controllers\TaxDeterminationController@rules`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($handler->handle(new GetTaxDeterminationRulesQuery($this->locale())), $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/tax-engine/settings`

- **Route Name**: `tax-engine.settings.show`
- **Action**: `Modules\InternationalTaxEngine\Http\Controllers\CrossBorderController@settings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\InternationalTaxEngine\Http\Resources\CompanyTaxSettingResource`
  - `fiscal_country`: `$this->fiscal_country`
  - `vies_active`: `$this->vies_active`
  - `vat_identification_number`: `$this->vat_identification_number`
  - `oss_voluntary_opt_in`: `$this->oss_voluntary_opt_in`
  - `ioss_registered`: `$this->ioss_registered`
  - `ioss_number`: `$this->ioss_number`
  - `ch_mail_order_opt_in`: `$this->ch_mail_order_opt_in`
  - `ch_mail_order_registered_at`: `$this->ch_mail_order_registered_at?->toDateString()`
  - `eu_b2c_volume_eur_ytd`: `(string) $this->eu_b2c_volume_eur_ytd`
  - `ch_mail_order_volume_chf_ytd`: `(string) $this->ch_mail_order_volume_chf_ytd`
  - `volume_year`: `$this->volume_year`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/tax-engine/settings`

- **Route Name**: `tax-engine.settings.update`
- **Action**: `Modules\InternationalTaxEngine\Http\Controllers\CrossBorderController@updateSettings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\InternationalTaxEngine\Http\Requests\SaveCompanyTaxSettingsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `fiscal_country`: `['sometimes', 'string', Rule::in(['CH', 'IT'])]`
    - `vies_active`: `['sometimes', 'boolean']`
    - `vat_identification_number`: `['sometimes', 'nullable', 'string', 'max:30']`
    - `oss_voluntary_opt_in`: `['sometimes', 'boolean']`
    - `ioss_registered`: `['sometimes', 'boolean']`
    - `ioss_number`: `['sometimes', 'nullable', 'string', 'max:20']`
    - `ch_mail_order_opt_in`: `['sometimes', 'boolean']`
    - `ch_mail_order_registered_at`: `['sometimes', 'nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\InternationalTaxEngine\Http\Resources\CompanyTaxSettingResource`
  - `fiscal_country`: `$this->fiscal_country`
  - `vies_active`: `$this->vies_active`
  - `vat_identification_number`: `$this->vat_identification_number`
  - `oss_voluntary_opt_in`: `$this->oss_voluntary_opt_in`
  - `ioss_registered`: `$this->ioss_registered`
  - `ioss_number`: `$this->ioss_number`
  - `ch_mail_order_opt_in`: `$this->ch_mail_order_opt_in`
  - `ch_mail_order_registered_at`: `$this->ch_mail_order_registered_at?->toDateString()`
  - `eu_b2c_volume_eur_ytd`: `(string) $this->eu_b2c_volume_eur_ytd`
  - `ch_mail_order_volume_chf_ytd`: `(string) $this->ch_mail_order_volume_chf_ytd`
  - `volume_year`: `$this->volume_year`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tax-engine/transactions`

- **Route Name**: `tax-engine.transactions.store`
- **Action**: `Modules\InternationalTaxEngine\Http\Controllers\TaxDeterminationController@record`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `document_number`
  - `document_type`
  - `invoice_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\InternationalTaxEngine\Http\Requests\RecordTransactionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return $this->determinationRules() + ['document_number' => ['required', 'string', 'max:60'], 'document_type' => ['nullable', Rule::in(['invoice', 'credit_note'])], 'invoice_id' => ['nullable', 'uuid']];`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle($command), $this->message('transaction_recorded'), 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/tax-engine/vat-rates`

- **Route Name**: `tax-engine.vat-rates.index`
- **Action**: `Modules\InternationalTaxEngine\Http\Controllers\VatRateController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `country`
  - `category`
  - `on_date`
  - `search`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\InternationalTaxEngine\Http\Requests\VatRatesFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `country`: `['nullable', 'string', 'max:5']`
    - `category`: `['nullable', Rule::enum(TaxCategory::class)]`
    - `on_date`: `['nullable', 'date_format:Y-m-d']`
    - `search`: `['nullable', 'string', 'max:80']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle($query), $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/tax-engine/vat-rates/intervals/{intervalId}`

- **Route Name**: `tax-engine.vat-rates.intervals.destroy`
- **Action**: `Modules\InternationalTaxEngine\Http\Controllers\VatRateController@destroyInterval`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine`

#### Parametri di Route e Query String
- **Route Params**: `intervalId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('interval_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tax-engine/vat-rates/{id}/intervals`

- **Route Name**: `tax-engine.vat-rates.intervals.store`
- **Action**: `Modules\InternationalTaxEngine\Http\Controllers\VatRateController@storeInterval`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\InternationalTaxEngine\Http\Requests\SaveVatRateIntervalRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `valid_from_date`: `['required', 'date_format:Y-m-d']`
    - `valid_to_date`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:valid_from_date']`
    - `percentage_rate`: `['required', 'numeric', 'min:0', 'max:100']`
    - `estv_form_code_ch`: `['nullable', 'string', Rule::in(TaxEngineDictionary::ESTV_CODES)]`
    - `sdi_natura_code_it`: `['nullable', 'string', Rule::in(TaxEngineDictionary::NATURA_CODES)]`
    - `close_previous`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->present($code), $this->message('interval_saved'), 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/tax-engine/vat-rates/{id}/intervals/{intervalId}`

- **Route Name**: `tax-engine.vat-rates.intervals.update`
- **Action**: `Modules\InternationalTaxEngine\Http\Controllers\VatRateController@updateInterval`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine`

#### Parametri di Route e Query String
- **Route Params**: `id`, `intervalId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\InternationalTaxEngine\Http\Requests\SaveVatRateIntervalRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `valid_from_date`: `['required', 'date_format:Y-m-d']`
    - `valid_to_date`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:valid_from_date']`
    - `percentage_rate`: `['required', 'numeric', 'min:0', 'max:100']`
    - `estv_form_code_ch`: `['nullable', 'string', Rule::in(TaxEngineDictionary::ESTV_CODES)]`
    - `sdi_natura_code_it`: `['nullable', 'string', Rule::in(TaxEngineDictionary::NATURA_CODES)]`
    - `close_previous`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->present($code), $this->message('interval_saved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

