# Modulo: MULTI COUNTRY TAX ENGINE

Totale endpoint: **9**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/tax-engine/jurisdictions` | `-` | `Modules\MultiCountryTaxEngine\Http\Controllers\TaxEngineController@jurisdictions` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine,read` |
| `POST` | `/api/v1/tax-engine/peppol-xml` | `-` | `Modules\MultiCountryTaxEngine\Http\Controllers\TaxEngineController@generatePeppolXml` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine,read` |
| `GET|HEAD` | `/api/v1/tax-engine/periodic-summary` | `-` | `Modules\MultiCountryTaxEngine\Http\Controllers\TaxEngineController@periodicSummary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine,read` |
| `POST` | `/api/v1/tax-engine/rate-versions` | `-` | `Modules\MultiCountryTaxEngine\Http\Controllers\TaxEngineController@storeRateVersion` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine` |
| `POST` | `/api/v1/tax-engine/resolve` | `-` | `Modules\MultiCountryTaxEngine\Http\Controllers\TaxEngineController@resolve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine,read` |
| `GET|HEAD` | `/api/v1/tax-engine/rules-matrix` | `-` | `Modules\MultiCountryTaxEngine\Http\Controllers\TaxEngineController@rulesMatrix` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine,read` |
| `POST` | `/api/v1/tax-engine/rules-matrix` | `-` | `Modules\MultiCountryTaxEngine\Http\Controllers\TaxEngineController@storeRuleMatrix` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine` |
| `POST` | `/api/v1/tax-engine/validate-vat` | `-` | `Modules\MultiCountryTaxEngine\Http\Controllers\TaxEngineController@validateVat` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine,read` |
| `POST` | `/api/v1/tax-engine/vida-drr` | `-` | `Modules\MultiCountryTaxEngine\Http\Controllers\TaxEngineController@submitVidaDrr` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/tax-engine/jurisdictions`

- **Route Name**: `-`
- **Action**: `Modules\MultiCountryTaxEngine\Http\Controllers\TaxEngineController@jurisdictions`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['success' => true, 'message' => 'Tax jurisdictions retrieved', 'data' => $items, 'meta' => ['count' => $items->count()]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['rateVersions' => fn($q) => $q->where('is_active', true)->orderBy('valid_from', 'desc')]`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tax-engine/peppol-xml`

- **Route Name**: `-`
- **Action**: `Modules\MultiCountryTaxEngine\Http\Controllers\TaxEngineController@generatePeppolXml`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiCountryTaxEngine\Http\Requests\ResolveTaxRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `seller_country`: `['required', 'string', 'size:2']`
    - `buyer_country`: `['required', 'string', 'size:2']`
    - `buyer_type`: `['required', 'string', 'in:B2B,B2C,PA']`
    - `product_category`: `['required', 'string', 'in:GOODS,DIGITAL_SERVICES,PHYSICAL_SERVICES,TRIANGULATION']`
    - `supply_date`: `['required', 'date']`
    - `net_amount`: `['required', 'numeric', 'min:0']`
    - `rate_type`: `['sometimes', 'string', 'max:30']`
    - `buyer_vat_number`: `['nullable', 'string', 'max:40']`
    - `eu_distance_sales_ytd_eur`: `['sometimes', 'numeric', 'min:0']`
    - `ch_mail_order_sales_ytd_chf`: `['sometimes', 'numeric', 'min:0']`
    - `oss_registered`: `['sometimes', 'boolean']`
    - `ioss_registered`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['success' => true, 'message' => 'Peppol BIS 3.0 XML generated', 'data' => $peppol, 'meta' => []])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->resolverService->resolve()`, `$this->peppolGenerator->generate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/tax-engine/periodic-summary`

- **Route Name**: `-`
- **Action**: `Modules\MultiCountryTaxEngine\Http\Controllers\TaxEngineController@periodicSummary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['success' => true, 'message' => 'Periodic tax & ViDA DRR summary retrieved', 'data' => ['oss_country_breakdown' => $ossBreakdown, 'vida_drr_submissions' => $submissions, 'totals' => ['taxable_amount' => round((float) $submissions->sum('taxable_amount'), 2), 'tax_amount' => round((float) $submissions->sum('tax_amount'), 2), 'submission_count' => $submissions->count()]], 'meta' => []])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($tenantId !== null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tax-engine/rate-versions`

- **Route Name**: `-`
- **Action**: `Modules\MultiCountryTaxEngine\Http\Controllers\TaxEngineController@storeRateVersion`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiCountryTaxEngine\Http\Requests\StoreTaxRateVersionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `jurisdiction_id`: `['required', 'uuid', 'exists:tax_jurisdictions,id']`
    - `rate_type`: `['required', 'string', 'max:30']`
    - `rate_percentage`: `['required', 'numeric', 'min:0', 'max:100']`
    - `uncl5305_category_code`: `['required', 'string', 'in:S,Z,E,AE,K,G,O']`
    - `natura_iva_code`: `['nullable', 'string', 'max:10']`
    - `vatex_code`: `['nullable', 'string', 'max:30']`
    - `valid_from`: `['required', 'date']`
    - `valid_to`: `['nullable', 'date', 'after_or_equal:valid_from']`
    - `description_key`: `['required', 'string', 'max:150']`
    - `legal_reference`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['success' => true, 'message' => 'Tax rate version created', 'data' => $rate, 'meta' => []], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tax-engine/resolve`

- **Route Name**: `-`
- **Action**: `Modules\MultiCountryTaxEngine\Http\Controllers\TaxEngineController@resolve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiCountryTaxEngine\Http\Requests\ResolveTaxRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `seller_country`: `['required', 'string', 'size:2']`
    - `buyer_country`: `['required', 'string', 'size:2']`
    - `buyer_type`: `['required', 'string', 'in:B2B,B2C,PA']`
    - `product_category`: `['required', 'string', 'in:GOODS,DIGITAL_SERVICES,PHYSICAL_SERVICES,TRIANGULATION']`
    - `supply_date`: `['required', 'date']`
    - `net_amount`: `['required', 'numeric', 'min:0']`
    - `rate_type`: `['sometimes', 'string', 'max:30']`
    - `buyer_vat_number`: `['nullable', 'string', 'max:40']`
    - `eu_distance_sales_ytd_eur`: `['sometimes', 'numeric', 'min:0']`
    - `ch_mail_order_sales_ytd_chf`: `['sometimes', 'numeric', 'min:0']`
    - `oss_registered`: `['sometimes', 'boolean']`
    - `ioss_registered`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['success' => true, 'message' => 'Tax regime resolved', 'data' => $resolution, 'meta' => []])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->resolverService->resolve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/tax-engine/rules-matrix`

- **Route Name**: `-`
- **Action**: `Modules\MultiCountryTaxEngine\Http\Controllers\TaxEngineController@rulesMatrix`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['success' => true, 'message' => 'Tax rule matrix retrieved', 'data' => $rules, 'meta' => ['count' => $rules->count()]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($tenantId !== null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tax-engine/rules-matrix`

- **Route Name**: `-`
- **Action**: `Modules\MultiCountryTaxEngine\Http\Controllers\TaxEngineController@storeRuleMatrix`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiCountryTaxEngine\Http\Requests\StoreTaxRuleMatrixRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `rule_code`: `['required', 'string', 'max:60']`
    - `seller_country`: `['required', 'string', 'size:2']`
    - `buyer_country`: `['nullable', 'string', 'size:2']`
    - `buyer_country_group`: `['nullable', 'string', 'in:DOMESTIC,EU,EXTRA_EU,CH']`
    - `buyer_type`: `['required', 'string', 'in:B2B,B2C,PA,ANY']`
    - `vat_validation_status`: `['required', 'string', 'in:VALID,INVALID,NOT_APPLICABLE,ANY']`
    - `product_category`: `['required', 'string', 'in:GOODS,DIGITAL_SERVICES,PHYSICAL_SERVICES,TRIANGULATION,ANY']`
    - `regime`: `['required', 'string', 'max:40']`
    - `rate_type`: `['required', 'string', 'max:30']`
    - `uncl5305_category_code`: `['required', 'string', 'in:S,Z,E,AE,K,G,O']`
    - `natura_iva_code`: `['nullable', 'string', 'max:10']`
    - `vatex_code`: `['nullable', 'string', 'max:30']`
    - `exemption_reason_key`: `['nullable', 'string', 'max:150']`
    - `legal_notice_key`: `['nullable', 'string', 'max:150']`
    - `threshold_amount`: `['nullable', 'numeric', 'min:0']`
    - `threshold_currency`: `['nullable', 'string', 'size:3']`
    - `priority`: `['required', 'integer', 'min:1', 'max:1000']`
    - `valid_from`: `['required', 'date']`
    - `valid_to`: `['nullable', 'date', 'after_or_equal:valid_from']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['success' => true, 'message' => 'Tax rule created', 'data' => $rule, 'meta' => []], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tax-engine/validate-vat`

- **Route Name**: `-`
- **Action**: `Modules\MultiCountryTaxEngine\Http\Controllers\TaxEngineController@validateVat`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiCountryTaxEngine\Http\Requests\ValidateVatRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `country_code`: `['required', 'string', 'size:2']`
    - `vat_number`: `['required', 'string', 'max:40']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['success' => true, 'message' => 'VAT/UID validation completed', 'data' => $result, 'meta' => []])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->viesUidService->validate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tax-engine/vida-drr`

- **Route Name**: `-`
- **Action**: `Modules\MultiCountryTaxEngine\Http\Controllers\TaxEngineController@submitVidaDrr`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_engine`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `invoice_number` (default: `'INV-' . time(`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiCountryTaxEngine\Http\Requests\ResolveTaxRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `seller_country`: `['required', 'string', 'size:2']`
    - `buyer_country`: `['required', 'string', 'size:2']`
    - `buyer_type`: `['required', 'string', 'in:B2B,B2C,PA']`
    - `product_category`: `['required', 'string', 'in:GOODS,DIGITAL_SERVICES,PHYSICAL_SERVICES,TRIANGULATION']`
    - `supply_date`: `['required', 'date']`
    - `net_amount`: `['required', 'numeric', 'min:0']`
    - `rate_type`: `['sometimes', 'string', 'max:30']`
    - `buyer_vat_number`: `['nullable', 'string', 'max:40']`
    - `eu_distance_sales_ytd_eur`: `['sometimes', 'numeric', 'min:0']`
    - `ch_mail_order_sales_ytd_chf`: `['sometimes', 'numeric', 'min:0']`
    - `oss_registered`: `['sometimes', 'boolean']`
    - `ioss_registered`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['success' => true, 'message' => 'ViDA DRR submission recorded', 'data' => $submission, 'meta' => []], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->resolverService->resolve()`, `$this->peppolGenerator->generate()`, `$this->vidaDrrService->createSubmission()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

