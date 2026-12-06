# Modulo: APP V1 TAX

Totale endpoint: **4**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/tax/enasarco/status` | `tax.enasarco.status` | `App\Http\Controllers\Api\V1\Tax\EnasarcoStatusController` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/tax/preview` | `tax.preview` | `App\Http\Controllers\Api\V1\Tax\FiscalPreviewController` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/tax/stamp-duty/quarterly` | `tax.stamp-duty.quarterly` | `App\Http\Controllers\Api\V1\Tax\StampDutyReportController` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/tax/withholdings/report` | `tax.withholdings.report` | `App\Http\Controllers\Api\V1\Tax\WithholdingReportController` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/tax/enasarco/status`

- **Route Name**: `tax.enasarco.status`
- **Action**: `App\Http\Controllers\Api\V1\Tax\EnasarcoStatusController`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `contact_id`
  - `year`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Tax\EnasarcoStatusRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `['required', 'uuid', Rule::exists('contacts', 'id')->where('tenant_id', $tenantId)]`
    - `year`: `['required', 'integer', 'min:2000', 'max:2100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->enasarco->status((string) $request->input('contact_id'), $request->integer('year')), __('tax.messages.enasarco_status'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewTaxReports', Invoice::class`
- **Service / Action Calls**: `$this->enasarco->status()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tax/preview`

- **Route Name**: `tax.preview`
- **Action**: `App\Http\Controllers\Api\V1\Tax\FiscalPreviewController`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Tax\FiscalPreviewRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$tenantId = app(TenantContext::class)->getTenantId();
return array_merge(['contact_id' => ['nullable', 'uuid', Rule::exists('contacts', 'id')->where('tenant_id', $tenantId), 'required_with:enasarco'], 'date' => ['nullable', 'date'], 'split_payment' => ['nullable', 'boolean'], 'reverse_charge' => ['nullable', 'boolean'], 'items' => ['required', 'array', 'min:1'], 'items.*.description' => ['nullable', 'string', 'max:1000'], 'items.*.quantity' => ['required', 'numeric', 'gt:0'], 'items.*.unit_price' => ['required', 'numeric', 'min:0'], 'items.*.tax_rate' => ['required', 'numeric', 'min:0', 'max:100'], 'items.*.discount_percentage' => ['nullable', 'numeric', 'min:0', 'max:100']], $this->italianFiscalRules());`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->invoiceService->previewItalianFiscal($request->validated())->toArray(), __('tax.messages.preview'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewTaxReports', Invoice::class`
- **Service / Action Calls**: `$this->invoiceService->previewItalianFiscal()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/tax/stamp-duty/quarterly`

- **Route Name**: `tax.stamp-duty.quarterly`
- **Action**: `App\Http\Controllers\Api\V1\Tax\StampDutyReportController`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `year`
  - `quarter`
  - `format`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Tax\StampDutyReportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['required', 'integer', 'min:2000', 'max:2100']`
    - `quarter`: `['required', 'integer', 'between:1,4']`
    - `format`: `['nullable', 'string', 'in:json,csv']`
  - **Messaggi Custom**: `quarter.between => (string) __('tax.errors.invalid_quarter')`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($report, __('tax.messages.stamp_duty_report'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewTaxReports', Invoice::class`
- **Service / Action Calls**: `$this->reports->quarterly()`, `$this->reports->toCsv()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->input('format') === 'csv')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/tax/withholdings/report`

- **Route Name**: `tax.withholdings.report`
- **Action**: `App\Http\Controllers\Api\V1\Tax\WithholdingReportController`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `year`
  - `format`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Tax\WithholdingReportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['required', 'integer', 'min:2000', 'max:2100']`
    - `format`: `['nullable', 'string', 'in:json,csv']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($report, __('tax.messages.withholding_report'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewTaxReports', Invoice::class`
- **Service / Action Calls**: `$this->reports->annual()`, `$this->reports->toCsv()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->input('format') === 'csv')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

