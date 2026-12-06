# Modulo: ITALIAN VAT

Totale endpoint: **48**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/italian-vat/annual-vat/{year}` | `italian-vat.annual.show` | `Modules\ItalianVat\Http\Controllers\AnnualVatController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat` |
| `POST` | `/api/v1/italian-vat/annual-vat/{year}/calculate` | `italian-vat.annual.calculate` | `Modules\ItalianVat\Http\Controllers\AnnualVatController@calculate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat` |
| `GET|HEAD` | `/api/v1/italian-vat/annual-vat/{year}/export` | `italian-vat.annual.export` | `Modules\ItalianVat\Http\Controllers\AnnualVatController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat` |
| `POST` | `/api/v1/italian-vat/annual-vat/{year}/finalize` | `italian-vat.annual.finalize` | `Modules\ItalianVat\Http\Controllers\AnnualVatController@finalize` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat` |
| `GET|HEAD` | `/api/v1/italian-vat/cu/certifications/{id}/pdf` | `italian-vat.cu.pdf` | `Modules\ItalianVat\Http\Controllers\CuController@pdf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat` |
| `GET|HEAD` | `/api/v1/italian-vat/cu/{year}` | `italian-vat.cu.index` | `Modules\ItalianVat\Http\Controllers\CuController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat` |
| `POST` | `/api/v1/italian-vat/cu/{year}/build` | `italian-vat.cu.build` | `Modules\ItalianVat\Http\Controllers\CuController@build` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat` |
| `GET|HEAD` | `/api/v1/italian-vat/cu/{year}/file` | `italian-vat.cu.file` | `Modules\ItalianVat\Http\Controllers\CuController@file` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat` |
| `POST` | `/api/v1/italian-vat/cu/{year}/issue` | `italian-vat.cu.issue` | `Modules\ItalianVat\Http\Controllers\CuController@issue` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat` |
| `GET|HEAD` | `/api/v1/italian-vat/cu/{year}/validation` | `italian-vat.cu.validation` | `Modules\ItalianVat\Http\Controllers\CuController@validation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat` |
| `POST` | `/api/v1/italian-vat/f24/payments/{id}/payments` | `italian-vat.f24.pay` | `Modules\ItalianVat\Http\Controllers\CuController@f24Pay` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat` |
| `GET|HEAD` | `/api/v1/italian-vat/f24/{year}` | `italian-vat.f24.index` | `Modules\ItalianVat\Http\Controllers\CuController@f24` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat` |
| `GET|HEAD` | `/api/v1/italian-vat/f24/{year}/reconciliation` | `italian-vat.f24.reconciliation` | `Modules\ItalianVat\Http\Controllers\CuController@f24Reconciliation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat` |
| `POST` | `/api/v1/italian-vat/f24/{year}/sync` | `italian-vat.f24.sync` | `Modules\ItalianVat\Http\Controllers\CuController@f24Sync` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat` |
| `GET|HEAD` | `/api/v1/italian-vat/goods-balances` | `italian-vat.goods.balances` | `Modules\ItalianVat\Http\Controllers\ThirdPartyGoodsController@balances` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat` |
| `GET|HEAD` | `/api/v1/italian-vat/goods-movements` | `italian-vat.goods.index` | `Modules\ItalianVat\Http\Controllers\ThirdPartyGoodsController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat` |
| `POST` | `/api/v1/italian-vat/goods-movements` | `italian-vat.goods.store` | `Modules\ItalianVat\Http\Controllers\ThirdPartyGoodsController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat` |
| `GET|HEAD` | `/api/v1/italian-vat/lipe` | `italian-vat.lipe.index` | `Modules\ItalianVat\Http\Controllers\LipeController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat` |
| `POST` | `/api/v1/italian-vat/lipe` | `italian-vat.lipe.generate` | `Modules\ItalianVat\Http\Controllers\LipeController@generate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat` |
| `GET|HEAD` | `/api/v1/italian-vat/lipe/{id}` | `italian-vat.lipe.show` | `Modules\ItalianVat\Http\Controllers\LipeController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat` |
| `POST` | `/api/v1/italian-vat/lipe/{id}/ready` | `italian-vat.lipe.ready` | `Modules\ItalianVat\Http\Controllers\LipeController@ready` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat` |
| `POST` | `/api/v1/italian-vat/lipe/{id}/reconcile` | `italian-vat.lipe.reconcile` | `Modules\ItalianVat\Http\Controllers\LipeController@reconcile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat` |
| `POST` | `/api/v1/italian-vat/lipe/{id}/rejection` | `italian-vat.lipe.rejection` | `Modules\ItalianVat\Http\Controllers\LipeController@rejection` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat` |
| `POST` | `/api/v1/italian-vat/lipe/{id}/signature` | `italian-vat.lipe.signature` | `Modules\ItalianVat\Http\Controllers\LipeController@signature` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat` |
| `POST` | `/api/v1/italian-vat/lipe/{id}/transmission` | `italian-vat.lipe.transmission` | `Modules\ItalianVat\Http\Controllers\LipeController@transmission` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat` |
| `GET|HEAD` | `/api/v1/italian-vat/lipe/{id}/xml` | `italian-vat.lipe.xml` | `Modules\ItalianVat\Http\Controllers\LipeController@xml` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat` |
| `POST` | `/api/v1/italian-vat/plafond/check` | `italian-vat.plafond.check` | `Modules\ItalianVat\Http\Controllers\PlafondController@check` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat,read` |
| `POST` | `/api/v1/italian-vat/plafond/declarations/{id}/revoke` | `italian-vat.plafond.revoke` | `Modules\ItalianVat\Http\Controllers\PlafondController@revoke` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat` |
| `GET|HEAD` | `/api/v1/italian-vat/plafond/exporter` | `italian-vat.plafond.exporter` | `Modules\ItalianVat\Http\Controllers\PlafondController@exporter` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat` |
| `POST` | `/api/v1/italian-vat/plafond/exporter/evaluate` | `italian-vat.plafond.exporter.evaluate` | `Modules\ItalianVat\Http\Controllers\PlafondController@evaluateExporter` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat` |
| `GET|HEAD` | `/api/v1/italian-vat/plafond/monitor` | `italian-vat.plafond.monitor` | `Modules\ItalianVat\Http\Controllers\PlafondController@monitor` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat` |
| `GET|HEAD` | `/api/v1/italian-vat/pro-rata/{year}` | `italian-vat.pro-rata.show` | `Modules\ItalianVat\Http\Controllers\VatRegisterController@proRata` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat` |
| `PUT` | `/api/v1/italian-vat/pro-rata/{year}` | `italian-vat.pro-rata.save` | `Modules\ItalianVat\Http\Controllers\VatRegisterController@saveProRata` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat` |
| `POST` | `/api/v1/italian-vat/receipts/by-rate` | `italian-vat.receipts.by-rate` | `Modules\ItalianVat\Http\Controllers\ReceiptsController@byRate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat` |
| `POST` | `/api/v1/italian-vat/receipts/ventilation` | `italian-vat.receipts.ventilate` | `Modules\ItalianVat\Http\Controllers\ReceiptsController@ventilate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat` |
| `POST` | `/api/v1/italian-vat/receipts/ventilation/preview` | `italian-vat.receipts.preview` | `Modules\ItalianVat\Http\Controllers\ReceiptsController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat,read` |
| `POST` | `/api/v1/italian-vat/register-bridge/corrispettivi` | `italian-vat.bridge.corrispettivi` | `Modules\ItalianVat\Http\Controllers\VatRegisterBridgeController@corrispettivi` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat` |
| `POST` | `/api/v1/italian-vat/register-entries` | `italian-vat.entries.store` | `Modules\ItalianVat\Http\Controllers\VatRegisterController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat` |
| `DELETE` | `/api/v1/italian-vat/register-entries/{id}` | `italian-vat.entries.destroy` | `Modules\ItalianVat\Http\Controllers\VatRegisterController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat` |
| `POST` | `/api/v1/italian-vat/register-entries/{id}/reverse` | `italian-vat.entries.reverse` | `Modules\ItalianVat\Http\Controllers\VatRegisterController@reverse` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat` |
| `GET|HEAD` | `/api/v1/italian-vat/register-prints` | `italian-vat.prints.index` | `Modules\ItalianVat\Http\Controllers\VatRegisterController@prints` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat` |
| `GET|HEAD` | `/api/v1/italian-vat/register-prints/{id}/pdf` | `italian-vat.prints.pdf` | `Modules\ItalianVat\Http\Controllers\VatRegisterController@pdf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat` |
| `GET|HEAD` | `/api/v1/italian-vat/register-prints/{id}/verify` | `italian-vat.prints.verify` | `Modules\ItalianVat\Http\Controllers\VatRegisterController@verify` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat` |
| `GET|HEAD` | `/api/v1/italian-vat/registers/{sectionId}` | `italian-vat.registers.show` | `Modules\ItalianVat\Http\Controllers\VatRegisterController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat` |
| `POST` | `/api/v1/italian-vat/registers/{sectionId}/prints` | `italian-vat.registers.print` | `Modules\ItalianVat\Http\Controllers\VatRegisterController@print` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat` |
| `GET|HEAD` | `/api/v1/italian-vat/sections` | `italian-vat.sections.index` | `Modules\ItalianVat\Http\Controllers\VatSectionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat` |
| `POST` | `/api/v1/italian-vat/sections` | `italian-vat.sections.store` | `Modules\ItalianVat\Http\Controllers\VatSectionController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat` |
| `PUT` | `/api/v1/italian-vat/sections/{id}` | `italian-vat.sections.update` | `Modules\ItalianVat\Http\Controllers\VatSectionController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/italian-vat/annual-vat/{year}`

- **Route Name**: `italian-vat.annual.show`
- **Action**: `Modules\ItalianVat\Http\Controllers\AnnualVatController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat`

#### Parametri di Route e Query String
- **Route Params**: `year`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ItalianVat\Http\Resources\AnnualVatReconciliationResource`
  - `id`: `$this->id`
  - `year`: `$this->year`
  - `status`: `$this->status`
  - `periods`: `$this->periods`
  - `total_output_vat`: `(string) $this->total_output_vat`
  - `total_input_vat`: `(string) $this->total_input_vat`
  - `pro_rata_percentage`: `$this->pro_rata_percentage`
  - `pro_rata_adjustment`: `(string) $this->pro_rata_adjustment`
  - `prior_year_credit`: `(string) $this->prior_year_credit`
  - `interest_total`: `(string) $this->interest_total`
  - `paid_total`: `(string) $this->paid_total`
  - `annual_debit`: `(string) $this->annual_debit`
  - `annual_credit`: `(string) $this->annual_credit`
  - `ledger_balance`: `(string) $this->ledger_balance`
  - `difference`: `(string) $this->difference`
  - `is_reconciled`: `$this->is_reconciled`
  - `diagnostics`: `$this->diagnostics`
  - `finalized_at`: `$this->finalized_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->annual->find()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/italian-vat/annual-vat/{year}/calculate`

- **Route Name**: `italian-vat.annual.calculate`
- **Action**: `Modules\ItalianVat\Http\Controllers\AnnualVatController@calculate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat`

#### Parametri di Route e Query String
- **Route Params**: `year`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ItalianVat\Http\Requests\EmptyActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ItalianVat\Http\Resources\AnnualVatReconciliationResource`
  - `id`: `$this->id`
  - `year`: `$this->year`
  - `status`: `$this->status`
  - `periods`: `$this->periods`
  - `total_output_vat`: `(string) $this->total_output_vat`
  - `total_input_vat`: `(string) $this->total_input_vat`
  - `pro_rata_percentage`: `$this->pro_rata_percentage`
  - `pro_rata_adjustment`: `(string) $this->pro_rata_adjustment`
  - `prior_year_credit`: `(string) $this->prior_year_credit`
  - `interest_total`: `(string) $this->interest_total`
  - `paid_total`: `(string) $this->paid_total`
  - `annual_debit`: `(string) $this->annual_debit`
  - `annual_credit`: `(string) $this->annual_credit`
  - `ledger_balance`: `(string) $this->ledger_balance`
  - `difference`: `(string) $this->difference`
  - `is_reconciled`: `$this->is_reconciled`
  - `diagnostics`: `$this->diagnostics`
  - `finalized_at`: `$this->finalized_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->annual->calculate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/italian-vat/annual-vat/{year}/export`

- **Route Name**: `italian-vat.annual.export`
- **Action**: `Modules\ItalianVat\Http\Controllers\AnnualVatController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat`

#### Parametri di Route e Query String
- **Route Params**: `year`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ItalianVat\Http\Requests\AnnualVatExportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `format`: `['nullable', 'in:xml,pdf,json']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->export->summary($this->tenantId(), (int) $year)), default => $this->downloadFile($this->export->xml($this->tenantId(), (int) $year)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->export->pdf()`, `$this->export->summary()`, `$this->export->xml()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `match ($format) => 'pdf'`
  - Branch: `match ($format) => 'json'`
  - Branch: `match ($format) => default`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/italian-vat/annual-vat/{year}/finalize`

- **Route Name**: `italian-vat.annual.finalize`
- **Action**: `Modules\ItalianVat\Http\Controllers\AnnualVatController@finalize`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat`

#### Parametri di Route e Query String
- **Route Params**: `year`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ItalianVat\Http\Requests\EmptyActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ItalianVat\Http\Resources\AnnualVatReconciliationResource`
  - `id`: `$this->id`
  - `year`: `$this->year`
  - `status`: `$this->status`
  - `periods`: `$this->periods`
  - `total_output_vat`: `(string) $this->total_output_vat`
  - `total_input_vat`: `(string) $this->total_input_vat`
  - `pro_rata_percentage`: `$this->pro_rata_percentage`
  - `pro_rata_adjustment`: `(string) $this->pro_rata_adjustment`
  - `prior_year_credit`: `(string) $this->prior_year_credit`
  - `interest_total`: `(string) $this->interest_total`
  - `paid_total`: `(string) $this->paid_total`
  - `annual_debit`: `(string) $this->annual_debit`
  - `annual_credit`: `(string) $this->annual_credit`
  - `ledger_balance`: `(string) $this->ledger_balance`
  - `difference`: `(string) $this->difference`
  - `is_reconciled`: `$this->is_reconciled`
  - `diagnostics`: `$this->diagnostics`
  - `finalized_at`: `$this->finalized_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->annual->finalize()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/italian-vat/cu/certifications/{id}/pdf`

- **Route Name**: `italian-vat.cu.pdf`
- **Action**: `Modules\ItalianVat\Http\Controllers\CuController@pdf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->certifications->pdf()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/italian-vat/cu/{year}`

- **Route Name**: `italian-vat.cu.index`
- **Action**: `Modules\ItalianVat\Http\Controllers\CuController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat`

#### Parametri di Route e Query String
- **Route Params**: `year`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ItalianVat\Http\Resources\CuCertificationResource`
  - `id`: `$this->id`
  - `year`: `$this->year`
  - `supplier_id`: `$this->supplier_id`
  - `recipient_name`: `$this->recipient_name`
  - `recipient_tax_code`: `$this->recipient_tax_code`
  - `recipient_vat_number`: `$this->recipient_vat_number`
  - `recipient_kind`: `$this->recipient_kind`
  - `reason_code`: `$this->reason_code`
  - `gross_amount`: `(string) $this->gross_amount`
  - `non_taxable_amount`: `(string) $this->non_taxable_amount`
  - `taxable_amount`: `(string) $this->taxable_amount`
  - `withheld_amount`: `(string) $this->withheld_amount`
  - `contributions_amount`: `(string) $this->contributions_amount`
  - `payments_count`: `$this->payments_count`
  - `status`: `$this->status`
  - `validation_errors`: `$this->validation_errors`
  - `issued_at`: `$this->issued_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->certifications->list()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/italian-vat/cu/{year}/build`

- **Route Name**: `italian-vat.cu.build`
- **Action**: `Modules\ItalianVat\Http\Controllers\CuController@build`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat`

#### Parametri di Route e Query String
- **Route Params**: `year`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ItalianVat\Http\Requests\EmptyActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ItalianVat\Http\Resources\CuCertificationResource`
  - `id`: `$this->id`
  - `year`: `$this->year`
  - `supplier_id`: `$this->supplier_id`
  - `recipient_name`: `$this->recipient_name`
  - `recipient_tax_code`: `$this->recipient_tax_code`
  - `recipient_vat_number`: `$this->recipient_vat_number`
  - `recipient_kind`: `$this->recipient_kind`
  - `reason_code`: `$this->reason_code`
  - `gross_amount`: `(string) $this->gross_amount`
  - `non_taxable_amount`: `(string) $this->non_taxable_amount`
  - `taxable_amount`: `(string) $this->taxable_amount`
  - `withheld_amount`: `(string) $this->withheld_amount`
  - `contributions_amount`: `(string) $this->contributions_amount`
  - `payments_count`: `$this->payments_count`
  - `status`: `$this->status`
  - `validation_errors`: `$this->validation_errors`
  - `issued_at`: `$this->issued_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->certifications->build()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/italian-vat/cu/{year}/file`

- **Route Name**: `italian-vat.cu.file`
- **Action**: `Modules\ItalianVat\Http\Controllers\CuController@file`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat`

#### Parametri di Route e Query String
- **Route Params**: `year`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->fileBuilder->build()`, `$this->certifications->list()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/italian-vat/cu/{year}/issue`

- **Route Name**: `italian-vat.cu.issue`
- **Action**: `Modules\ItalianVat\Http\Controllers\CuController@issue`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat`

#### Parametri di Route e Query String
- **Route Params**: `year`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ItalianVat\Http\Requests\EmptyActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ItalianVat\Http\Resources\CuCertificationResource`
  - `id`: `$this->id`
  - `year`: `$this->year`
  - `supplier_id`: `$this->supplier_id`
  - `recipient_name`: `$this->recipient_name`
  - `recipient_tax_code`: `$this->recipient_tax_code`
  - `recipient_vat_number`: `$this->recipient_vat_number`
  - `recipient_kind`: `$this->recipient_kind`
  - `reason_code`: `$this->reason_code`
  - `gross_amount`: `(string) $this->gross_amount`
  - `non_taxable_amount`: `(string) $this->non_taxable_amount`
  - `taxable_amount`: `(string) $this->taxable_amount`
  - `withheld_amount`: `(string) $this->withheld_amount`
  - `contributions_amount`: `(string) $this->contributions_amount`
  - `payments_count`: `$this->payments_count`
  - `status`: `$this->status`
  - `validation_errors`: `$this->validation_errors`
  - `issued_at`: `$this->issued_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->certifications->issue()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/italian-vat/cu/{year}/validation`

- **Route Name**: `italian-vat.cu.validation`
- **Action**: `Modules\ItalianVat\Http\Controllers\CuController@validation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat`

#### Parametri di Route e Query String
- **Route Params**: `year`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(['valid' => $errors === [], 'errors' => $errors])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->fileBuilder->preflight()`, `$this->certifications->list()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/italian-vat/f24/payments/{id}/payments`

- **Route Name**: `italian-vat.f24.pay`
- **Action**: `Modules\ItalianVat\Http\Controllers\CuController@f24Pay`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ItalianVat\Http\Requests\F24PaymentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `amount`: `['required', 'numeric', 'gt:0']`
    - `paid_at`: `['required', 'date']`
    - `reference`: `['nullable', 'string', 'max:40']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ItalianVat\Http\Resources\F24PaymentResource`
  - `id`: `$this->id`
  - `year`: `$this->year`
  - `month`: `$this->month`
  - `tax_code`: `$this->tax_code`
  - `amount_due`: `(string) $this->amount_due`
  - `amount_paid`: `(string) $this->amount_paid`
  - `due_date`: `$this->due_date->toDateString()`
  - `paid_at`: `$this->paid_at?->toDateString()`
  - `f24_reference`: `$this->f24_reference`
  - `withholding_settlement_id`: `$this->withholding_settlement_id`
  - `status`: `$this->status`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->f24->recordPayment()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/italian-vat/f24/{year}`

- **Route Name**: `italian-vat.f24.index`
- **Action**: `Modules\ItalianVat\Http\Controllers\CuController@f24`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat`

#### Parametri di Route e Query String
- **Route Params**: `year`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ItalianVat\Http\Resources\F24PaymentResource`
  - `id`: `$this->id`
  - `year`: `$this->year`
  - `month`: `$this->month`
  - `tax_code`: `$this->tax_code`
  - `amount_due`: `(string) $this->amount_due`
  - `amount_paid`: `(string) $this->amount_paid`
  - `due_date`: `$this->due_date->toDateString()`
  - `paid_at`: `$this->paid_at?->toDateString()`
  - `f24_reference`: `$this->f24_reference`
  - `withholding_settlement_id`: `$this->withholding_settlement_id`
  - `status`: `$this->status`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->f24->list()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/italian-vat/f24/{year}/reconciliation`

- **Route Name**: `italian-vat.f24.reconciliation`
- **Action**: `Modules\ItalianVat\Http\Controllers\CuController@f24Reconciliation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat`

#### Parametri di Route e Query String
- **Route Params**: `year`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->f24->reconcile($this->tenantId(), (int) $year))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->f24->reconcile()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/italian-vat/f24/{year}/sync`

- **Route Name**: `italian-vat.f24.sync`
- **Action**: `Modules\ItalianVat\Http\Controllers\CuController@f24Sync`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat`

#### Parametri di Route e Query String
- **Route Params**: `year`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ItalianVat\Http\Requests\EmptyActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ItalianVat\Http\Resources\F24PaymentResource`
  - `id`: `$this->id`
  - `year`: `$this->year`
  - `month`: `$this->month`
  - `tax_code`: `$this->tax_code`
  - `amount_due`: `(string) $this->amount_due`
  - `amount_paid`: `(string) $this->amount_paid`
  - `due_date`: `$this->due_date->toDateString()`
  - `paid_at`: `$this->paid_at?->toDateString()`
  - `f24_reference`: `$this->f24_reference`
  - `withholding_settlement_id`: `$this->withholding_settlement_id`
  - `status`: `$this->status`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->f24->sync()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/italian-vat/goods-balances`

- **Route Name**: `italian-vat.goods.balances`
- **Action**: `Modules\ItalianVat\Http\Controllers\ThirdPartyGoodsController@balances`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ItalianVat\Http\Requests\GoodsQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `['nullable', 'uuid']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `as_of`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->goods->balances($this->tenantId(), $request->validated('contact_id'), $asOf === null ? null : CarbonImmutable::parse((string) $asOf)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->goods->balances()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/italian-vat/goods-movements`

- **Route Name**: `italian-vat.goods.index`
- **Action**: `Modules\ItalianVat\Http\Controllers\ThirdPartyGoodsController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ItalianVat\Http\Requests\GoodsQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `['nullable', 'uuid']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `as_of`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\ItalianVat\Http\Resources\ThirdPartyGoodsMovementResource`
  - `id`: `$this->id`
  - `section_id`: `$this->section_id`
  - `year`: `$this->year`
  - `protocol_number`: `$this->protocol_number`
  - `movement_date`: `$this->movement_date->toDateString()`
  - `movement_type`: `$this->movement_type`
  - `contact_id`: `$this->contact_id`
  - `description`: `$this->description`
  - `unit`: `$this->unit`
  - `quantity`: `(string) $this->quantity`
  - `value`: `(string) $this->value`
  - `document_number`: `$this->document_number`
  - `document_date`: `$this->document_date?->toDateString()`
  - `print_id`: `$this->print_id`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->goods->movements()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/italian-vat/goods-movements`

- **Route Name**: `italian-vat.goods.store`
- **Action**: `Modules\ItalianVat\Http\Controllers\ThirdPartyGoodsController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ItalianVat\Http\Requests\GoodsMovementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `section_id`: `['nullable', 'uuid']`
    - `movement_date`: `['required', 'date']`
    - `movement_type`: `['required', Rule::in(ThirdPartyGoodsService::TYPES)]`
    - `contact_id`: `['required', 'uuid', Rule::exists('contacts', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `description`: `['required', 'string', 'max:200']`
    - `unit`: `['nullable', 'string', 'max:10']`
    - `quantity`: `['required', 'numeric', 'gt:0']`
    - `value`: `['nullable', 'numeric', 'min:0']`
    - `document_number`: `['nullable', 'string', 'max:50']`
    - `document_date`: `['nullable', 'date']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\ItalianVat\Http\Resources\ThirdPartyGoodsMovementResource`
  - `id`: `$this->id`
  - `section_id`: `$this->section_id`
  - `year`: `$this->year`
  - `protocol_number`: `$this->protocol_number`
  - `movement_date`: `$this->movement_date->toDateString()`
  - `movement_type`: `$this->movement_type`
  - `contact_id`: `$this->contact_id`
  - `description`: `$this->description`
  - `unit`: `$this->unit`
  - `quantity`: `(string) $this->quantity`
  - `value`: `(string) $this->value`
  - `document_number`: `$this->document_number`
  - `document_date`: `$this->document_date?->toDateString()`
  - `print_id`: `$this->print_id`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->goods->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/italian-vat/lipe`

- **Route Name**: `italian-vat.lipe.index`
- **Action**: `Modules\ItalianVat\Http\Controllers\LipeController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ItalianVat\Http\Requests\LipeListRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['nullable', 'integer', 'between:2017,2100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\ItalianVat\Http\Resources\LipeCommunicationResource`
  - `id`: `$this->id`
  - `year`: `$this->year`
  - `quarter`: `$this->quarter`
  - `status`: `$this->status`
  - `settlement_ids`: `$this->settlement_ids`
  - `totals`: `$this->totals`
  - `file_name`: `$this->file_name`
  - `xsd_errors`: `$this->xsd_errors`
  - `reconciliation_status`: `$this->reconciliation_status`
  - `reconciliation`: `$this->reconciliation`
  - `signature_status`: `$this->signature_status`
  - `signature_digest`: `$this->signature_digest`
  - `signer_fingerprint`: `$this->signer_fingerprint`
  - `signed_at`: `$this->signed_at?->toIso8601String()`
  - `transmission_protocol`: `$this->transmission_protocol`
  - `transmitted_at`: `$this->transmitted_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->lipe->list()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/italian-vat/lipe`

- **Route Name**: `italian-vat.lipe.generate`
- **Action**: `Modules\ItalianVat\Http\Controllers\LipeController@generate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ItalianVat\Http\Requests\GenerateLipeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['required', 'integer', 'between:2017,2100']`
    - `quarter`: `['required', 'integer', 'between:1,4']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\ItalianVat\Http\Resources\LipeCommunicationResource`
  - `id`: `$this->id`
  - `year`: `$this->year`
  - `quarter`: `$this->quarter`
  - `status`: `$this->status`
  - `settlement_ids`: `$this->settlement_ids`
  - `totals`: `$this->totals`
  - `file_name`: `$this->file_name`
  - `xsd_errors`: `$this->xsd_errors`
  - `reconciliation_status`: `$this->reconciliation_status`
  - `reconciliation`: `$this->reconciliation`
  - `signature_status`: `$this->signature_status`
  - `signature_digest`: `$this->signature_digest`
  - `signer_fingerprint`: `$this->signer_fingerprint`
  - `signed_at`: `$this->signed_at?->toIso8601String()`
  - `transmission_protocol`: `$this->transmission_protocol`
  - `transmitted_at`: `$this->transmitted_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->lipe->generate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/italian-vat/lipe/{id}`

- **Route Name**: `italian-vat.lipe.show`
- **Action**: `Modules\ItalianVat\Http\Controllers\LipeController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ItalianVat\Http\Resources\LipeCommunicationResource`
  - `id`: `$this->id`
  - `year`: `$this->year`
  - `quarter`: `$this->quarter`
  - `status`: `$this->status`
  - `settlement_ids`: `$this->settlement_ids`
  - `totals`: `$this->totals`
  - `file_name`: `$this->file_name`
  - `xsd_errors`: `$this->xsd_errors`
  - `reconciliation_status`: `$this->reconciliation_status`
  - `reconciliation`: `$this->reconciliation`
  - `signature_status`: `$this->signature_status`
  - `signature_digest`: `$this->signature_digest`
  - `signer_fingerprint`: `$this->signer_fingerprint`
  - `signed_at`: `$this->signed_at?->toIso8601String()`
  - `transmission_protocol`: `$this->transmission_protocol`
  - `transmitted_at`: `$this->transmitted_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->lipe->find()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/italian-vat/lipe/{id}/ready`

- **Route Name**: `italian-vat.lipe.ready`
- **Action**: `Modules\ItalianVat\Http\Controllers\LipeController@ready`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ItalianVat\Http\Requests\EmptyActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ItalianVat\Http\Resources\LipeCommunicationResource`
  - `id`: `$this->id`
  - `year`: `$this->year`
  - `quarter`: `$this->quarter`
  - `status`: `$this->status`
  - `settlement_ids`: `$this->settlement_ids`
  - `totals`: `$this->totals`
  - `file_name`: `$this->file_name`
  - `xsd_errors`: `$this->xsd_errors`
  - `reconciliation_status`: `$this->reconciliation_status`
  - `reconciliation`: `$this->reconciliation`
  - `signature_status`: `$this->signature_status`
  - `signature_digest`: `$this->signature_digest`
  - `signer_fingerprint`: `$this->signer_fingerprint`
  - `signed_at`: `$this->signed_at?->toIso8601String()`
  - `transmission_protocol`: `$this->transmission_protocol`
  - `transmitted_at`: `$this->transmitted_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->lipe->markReady()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/italian-vat/lipe/{id}/reconcile`

- **Route Name**: `italian-vat.lipe.reconcile`
- **Action**: `Modules\ItalianVat\Http\Controllers\LipeController@reconcile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ItalianVat\Http\Requests\EmptyActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ItalianVat\Http\Resources\LipeCommunicationResource`
  - `id`: `$this->id`
  - `year`: `$this->year`
  - `quarter`: `$this->quarter`
  - `status`: `$this->status`
  - `settlement_ids`: `$this->settlement_ids`
  - `totals`: `$this->totals`
  - `file_name`: `$this->file_name`
  - `xsd_errors`: `$this->xsd_errors`
  - `reconciliation_status`: `$this->reconciliation_status`
  - `reconciliation`: `$this->reconciliation`
  - `signature_status`: `$this->signature_status`
  - `signature_digest`: `$this->signature_digest`
  - `signer_fingerprint`: `$this->signer_fingerprint`
  - `signed_at`: `$this->signed_at?->toIso8601String()`
  - `transmission_protocol`: `$this->transmission_protocol`
  - `transmitted_at`: `$this->transmitted_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->lipe->refreshReconciliation()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/italian-vat/lipe/{id}/rejection`

- **Route Name**: `italian-vat.lipe.rejection`
- **Action**: `Modules\ItalianVat\Http\Controllers\LipeController@rejection`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ItalianVat\Http\Requests\RecordRejectionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ItalianVat\Http\Resources\LipeCommunicationResource`
  - `id`: `$this->id`
  - `year`: `$this->year`
  - `quarter`: `$this->quarter`
  - `status`: `$this->status`
  - `settlement_ids`: `$this->settlement_ids`
  - `totals`: `$this->totals`
  - `file_name`: `$this->file_name`
  - `xsd_errors`: `$this->xsd_errors`
  - `reconciliation_status`: `$this->reconciliation_status`
  - `reconciliation`: `$this->reconciliation`
  - `signature_status`: `$this->signature_status`
  - `signature_digest`: `$this->signature_digest`
  - `signer_fingerprint`: `$this->signer_fingerprint`
  - `signed_at`: `$this->signed_at?->toIso8601String()`
  - `transmission_protocol`: `$this->transmission_protocol`
  - `transmitted_at`: `$this->transmitted_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->lipe->recordRejection()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/italian-vat/lipe/{id}/signature`

- **Route Name**: `italian-vat.lipe.signature`
- **Action**: `Modules\ItalianVat\Http\Controllers\LipeController@signature`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ItalianVat\Http\Requests\AttachSignatureRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `signature`: `['required', 'string']`
    - `certificate`: `['required', 'string']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ItalianVat\Http\Resources\LipeCommunicationResource`
  - `id`: `$this->id`
  - `year`: `$this->year`
  - `quarter`: `$this->quarter`
  - `status`: `$this->status`
  - `settlement_ids`: `$this->settlement_ids`
  - `totals`: `$this->totals`
  - `file_name`: `$this->file_name`
  - `xsd_errors`: `$this->xsd_errors`
  - `reconciliation_status`: `$this->reconciliation_status`
  - `reconciliation`: `$this->reconciliation`
  - `signature_status`: `$this->signature_status`
  - `signature_digest`: `$this->signature_digest`
  - `signer_fingerprint`: `$this->signer_fingerprint`
  - `signed_at`: `$this->signed_at?->toIso8601String()`
  - `transmission_protocol`: `$this->transmission_protocol`
  - `transmitted_at`: `$this->transmitted_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->lipe->attachSignature()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/italian-vat/lipe/{id}/transmission`

- **Route Name**: `italian-vat.lipe.transmission`
- **Action**: `Modules\ItalianVat\Http\Controllers\LipeController@transmission`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ItalianVat\Http\Requests\RecordTransmissionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `protocol`: `['required', 'string', 'regex:/^\d{17}([-\/]\d{6})?$/']`
    - `transmitted_at`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ItalianVat\Http\Resources\LipeCommunicationResource`
  - `id`: `$this->id`
  - `year`: `$this->year`
  - `quarter`: `$this->quarter`
  - `status`: `$this->status`
  - `settlement_ids`: `$this->settlement_ids`
  - `totals`: `$this->totals`
  - `file_name`: `$this->file_name`
  - `xsd_errors`: `$this->xsd_errors`
  - `reconciliation_status`: `$this->reconciliation_status`
  - `reconciliation`: `$this->reconciliation`
  - `signature_status`: `$this->signature_status`
  - `signature_digest`: `$this->signature_digest`
  - `signer_fingerprint`: `$this->signer_fingerprint`
  - `signed_at`: `$this->signed_at?->toIso8601String()`
  - `transmission_protocol`: `$this->transmission_protocol`
  - `transmitted_at`: `$this->transmitted_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->lipe->recordTransmission()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/italian-vat/lipe/{id}/xml`

- **Route Name**: `italian-vat.lipe.xml`
- **Action**: `Modules\ItalianVat\Http\Controllers\LipeController@xml`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->lipe->find()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/italian-vat/plafond/check`

- **Route Name**: `italian-vat.plafond.check`
- **Action**: `Modules\ItalianVat\Http\Controllers\PlafondController@check`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ItalianVat\Http\Requests\PlafondCheckRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `['required', 'uuid']`
    - `date`: `['required', 'date']`
    - `amount`: `['required', 'numeric', 'gt:0']`
    - `declaration_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->guard->assess($this->tenantId(), (string) $data['contact_id'], (string) $data['date'], (string) $data['amount'], $data['declaration_id'] ?? null))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->guard->assess()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/italian-vat/plafond/declarations/{id}/revoke`

- **Route Name**: `italian-vat.plafond.revoke`
- **Action**: `Modules\ItalianVat\Http\Controllers\PlafondController@revoke`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ItalianVat\Http\Requests\RevokeDeclarationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['nullable', 'string', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(['id' => (string) $declaration->id, 'protocol_number' => $declaration->protocol_number, 'revoked_at' => $declaration->revoked_at?->toIso8601String(), 'revocation_reason' => $declaration->revocation_reason], 'Declaration revoked')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->guard->revoke()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/italian-vat/plafond/exporter`

- **Route Name**: `italian-vat.plafond.exporter`
- **Action**: `Modules\ItalianVat\Http\Controllers\PlafondController@exporter`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ItalianVat\Http\Requests\HabitualExporterPlafondRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `mode`: `['nullable', Rule::in(HabitualExporterPlafondService::modes())]`
    - `as_of`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\ItalianVat\Http\Resources\HabitualExporterPlafondResource`
  - `mode`: `$this->resource['mode']`
  - `as_of`: `$this->resource['as_of']`
  - `reference_period`: `$this->resource['reference_period']`
  - `usage_period`: `$this->resource['usage_period']`
  - `export_turnover`: `$this->resource['export_turnover']`
  - `plafond`: `$this->resource['plafond']`
  - `used`: `$this->resource['used']`
  - `residual`: `$this->resource['residual']`
  - `usage_percentage`: `$this->resource['usage_percentage']`
  - `status`: `$this->resource['status']`
  - `exceeded`: `$this->resource['exceeded']`
  - `excess`: `$this->resource['excess']`
  - `regularization_deadline`: `$this->resource['regularization_deadline']`
  - `period_key`: `$this->resource['period_key']`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->exporter->assess()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/italian-vat/plafond/exporter/evaluate`

- **Route Name**: `italian-vat.plafond.exporter.evaluate`
- **Action**: `Modules\ItalianVat\Http\Controllers\PlafondController@evaluateExporter`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ItalianVat\Http\Requests\HabitualExporterPlafondRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `mode`: `['nullable', Rule::in(HabitualExporterPlafondService::modes())]`
    - `as_of`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\ItalianVat\Http\Resources\HabitualExporterPlafondResource`
  - `mode`: `$this->resource['mode']`
  - `as_of`: `$this->resource['as_of']`
  - `reference_period`: `$this->resource['reference_period']`
  - `usage_period`: `$this->resource['usage_period']`
  - `export_turnover`: `$this->resource['export_turnover']`
  - `plafond`: `$this->resource['plafond']`
  - `used`: `$this->resource['used']`
  - `residual`: `$this->resource['residual']`
  - `usage_percentage`: `$this->resource['usage_percentage']`
  - `status`: `$this->resource['status']`
  - `exceeded`: `$this->resource['exceeded']`
  - `excess`: `$this->resource['excess']`
  - `regularization_deadline`: `$this->resource['regularization_deadline']`
  - `period_key`: `$this->resource['period_key']`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->exporter->evaluate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/italian-vat/plafond/monitor`

- **Route Name**: `italian-vat.plafond.monitor`
- **Action**: `Modules\ItalianVat\Http\Controllers\PlafondController@monitor`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ItalianVat\Http\Requests\PlafondMonitorRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['required', 'integer', 'between:2000,2100']`
    - `as_of`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->guard->monitor($this->tenantId(), (int) $request->validated('year'), $asOf === null ? null : CarbonImmutable::parse((string) $asOf)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->guard->monitor()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/italian-vat/pro-rata/{year}`

- **Route Name**: `italian-vat.pro-rata.show`
- **Action**: `Modules\ItalianVat\Http\Controllers\VatRegisterController@proRata`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat`

#### Parametri di Route e Query String
- **Route Params**: `year`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ItalianVat\Http\Resources\VatProRataRateResource`
  - `id`: `$this->id`
  - `year`: `$this->year`
  - `deductible_operations`: `(string) $this->deductible_operations`
  - `total_operations`: `(string) $this->total_operations`
  - `provisional_percentage`: `$this->provisional_percentage`
  - `definitive_percentage`: `$this->definitive_percentage`
  - `is_definitive`: `$this->is_definitive`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->proRata->rateOf()`, `$this->proRata->percentageFor()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/italian-vat/pro-rata/{year}`

- **Route Name**: `italian-vat.pro-rata.save`
- **Action**: `Modules\ItalianVat\Http\Controllers\VatRegisterController@saveProRata`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat`

#### Parametri di Route e Query String
- **Route Params**: `year`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ItalianVat\Http\Requests\ProRataRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `deductible_operations`: `['required', 'numeric', 'min:0']`
    - `total_operations`: `['required', 'numeric', 'min:0']`
    - `definitive`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ItalianVat\Http\Resources\VatProRataRateResource`
  - `id`: `$this->id`
  - `year`: `$this->year`
  - `deductible_operations`: `(string) $this->deductible_operations`
  - `total_operations`: `(string) $this->total_operations`
  - `provisional_percentage`: `$this->provisional_percentage`
  - `definitive_percentage`: `$this->definitive_percentage`
  - `is_definitive`: `$this->is_definitive`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->proRata->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/italian-vat/receipts/by-rate`

- **Route Name**: `italian-vat.receipts.by-rate`
- **Action**: `Modules\ItalianVat\Http\Controllers\ReceiptsController@byRate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ItalianVat\Http\Requests\ReceiptsByRateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `entry_date`: `['required', 'date']`
    - `lines`: `['required', 'array', 'min:1']`
    - `lines.*.rate`: `['required', 'numeric', 'between:0,100']`
    - `lines.*.gross`: `['required', 'numeric', 'gt:0']`
    - `lines.*.nature`: `['nullable', 'string', 'max:6']`
    - `section_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\ItalianVat\Http\Resources\VatRegisterEntryResource`
  - `id`: `$this->id`
  - `section_id`: `$this->section_id`
  - `register_type`: `$this->register_type`
  - `year`: `$this->year`
  - `protocol_number`: `$this->protocol_number`
  - `entry_date`: `$this->entry_date->toDateString()`
  - `document_date`: `$this->document_date?->toDateString()`
  - `document_number`: `$this->document_number`
  - `document_kind`: `$this->document_kind`
  - `document_type_code`: `$this->document_type_code`
  - `contact_id`: `$this->contact_id`
  - `counterparty_name`: `$this->counterparty_name`
  - `counterparty_vat`: `$this->counterparty_vat`
  - `taxable_amount`: `(string) $this->taxable_amount`
  - `vat_rate`: `(string) $this->vat_rate`
  - `vat_amount`: `(string) $this->vat_amount`
  - `vat_nature`: `$this->vat_nature`
  - `gross_amount`: `(string) $this->gross_amount`
  - `deduction_percentage`: `(string) $this->deduction_percentage`
  - `deductible_vat`: `(string) $this->deductible_vat`
  - `non_deductible_vat`: `(string) $this->non_deductible_vat`
  - `non_deductible_reason`: `$this->non_deductible_reason`
  - `print_id`: `$this->print_id`
  - `notes`: `$this->notes`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `is_locked`: `$this->isLocked()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->receipts->registerByRate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/italian-vat/receipts/ventilation`

- **Route Name**: `italian-vat.receipts.ventilate`
- **Action**: `Modules\ItalianVat\Http\Controllers\ReceiptsController@ventilate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ItalianVat\Http\Requests\VentilationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `entry_date`: `['required', 'date']`
    - `gross_takings`: `['required', 'numeric', 'gt:0']`
    - `purchase_basis`: `['required', 'array', 'min:1']`
    - `purchase_basis.*.rate`: `['required', 'numeric', 'between:0,100']`
    - `purchase_basis.*.amount`: `['required', 'numeric', 'min:0']`
    - `purchase_basis.*.nature`: `['nullable', 'string', 'max:6']`
    - `section_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\ItalianVat\Http\Resources\VatRegisterEntryResource`
  - `id`: `$this->id`
  - `section_id`: `$this->section_id`
  - `register_type`: `$this->register_type`
  - `year`: `$this->year`
  - `protocol_number`: `$this->protocol_number`
  - `entry_date`: `$this->entry_date->toDateString()`
  - `document_date`: `$this->document_date?->toDateString()`
  - `document_number`: `$this->document_number`
  - `document_kind`: `$this->document_kind`
  - `document_type_code`: `$this->document_type_code`
  - `contact_id`: `$this->contact_id`
  - `counterparty_name`: `$this->counterparty_name`
  - `counterparty_vat`: `$this->counterparty_vat`
  - `taxable_amount`: `(string) $this->taxable_amount`
  - `vat_rate`: `(string) $this->vat_rate`
  - `vat_amount`: `(string) $this->vat_amount`
  - `vat_nature`: `$this->vat_nature`
  - `gross_amount`: `(string) $this->gross_amount`
  - `deduction_percentage`: `(string) $this->deduction_percentage`
  - `deductible_vat`: `(string) $this->deductible_vat`
  - `non_deductible_vat`: `(string) $this->non_deductible_vat`
  - `non_deductible_reason`: `$this->non_deductible_reason`
  - `print_id`: `$this->print_id`
  - `notes`: `$this->notes`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `is_locked`: `$this->isLocked()`
- **JsonResource**: `Modules\ItalianVat\Http\Resources\VatVentilationResource`
  - `id`: `$this->id`
  - `entry_date`: `$this->entry_date->toDateString()`
  - `gross_takings`: `(string) $this->gross_takings`
  - `purchase_basis`: `$this->purchase_basis`
  - `breakdown`: `$this->breakdown`
  - `total_taxable`: `(string) $this->total_taxable`
  - `total_vat`: `(string) $this->total_vat`
  - `registered_at`: `$this->registered_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->receipts->registerVentilated()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/italian-vat/receipts/ventilation/preview`

- **Route Name**: `italian-vat.receipts.preview`
- **Action**: `Modules\ItalianVat\Http\Controllers\ReceiptsController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ItalianVat\Http\Requests\VentilationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `entry_date`: `['required', 'date']`
    - `gross_takings`: `['required', 'numeric', 'gt:0']`
    - `purchase_basis`: `['required', 'array', 'min:1']`
    - `purchase_basis.*.rate`: `['required', 'numeric', 'between:0,100']`
    - `purchase_basis.*.amount`: `['required', 'numeric', 'min:0']`
    - `purchase_basis.*.nature`: `['nullable', 'string', 'max:6']`
    - `section_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->receipts->ventilate((string) $request->validated('gross_takings'), $request->validated('purchase_basis')))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->receipts->ventilate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/italian-vat/register-bridge/corrispettivi`

- **Route Name**: `italian-vat.bridge.corrispettivi`
- **Action**: `Modules\ItalianVat\Http\Controllers\VatRegisterBridgeController@corrispettivi`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ItalianVat\Http\Requests\RegisterBridgeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['required', 'date']`
    - `to`: `['required', 'date', 'after_or_equal:from']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->bridge->recordCorrispettivi($this->tenantId(), CarbonImmutable::parse((string) $data['from']), CarbonImmutable::parse((string) $data['to'])))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->bridge->recordCorrispettivi()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/italian-vat/register-entries`

- **Route Name**: `italian-vat.entries.store`
- **Action**: `Modules\ItalianVat\Http\Controllers\VatRegisterController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ItalianVat\Http\Requests\RecordEntryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `section_id`: `['required', 'uuid', Rule::exists('it_vat_sections', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId))]`
    - `entry_date`: `['required', 'date']`
    - `document_date`: `['nullable', 'date']`
    - `document_number`: `['nullable', 'string', 'max:50']`
    - `document_kind`: `['nullable', Rule::in(VatSectionService::DOCUMENT_KINDS)]`
    - `document_type_code`: `['nullable', 'string', 'max:4']`
    - `contact_id`: `['nullable', 'uuid', Rule::exists('contacts', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `counterparty_name`: `['nullable', 'string', 'max:200']`
    - `counterparty_vat`: `['nullable', 'string', 'max:30']`
    - `taxable_amount`: `['required', 'numeric', 'min:0']`
    - `vat_rate`: `['nullable', 'numeric', 'between:0,100']`
    - `vat_amount`: `['nullable', 'numeric', 'min:0']`
    - `vat_nature`: `['nullable', 'string', 'max:6']`
    - `apply_pro_rata`: `['nullable', 'boolean']`
    - `deduction_percentage`: `['nullable', 'numeric', 'between:0,100']`
    - `non_deductible_reason`: `['nullable', Rule::in(['pro_rata', 'art_19_bis_1', 'other'])]`
    - `branch_id`: `['nullable', 'uuid', Rule::exists('company_branch_locations', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId))]`
    - `separate_vat_activity_art36_id`: `['nullable', 'uuid', Rule::exists('separate_vat_activities_art36', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId))]`
    - `source_type`: `['nullable', 'string', 'max:40']`
    - `source_id`: `['nullable', 'uuid']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\ItalianVat\Http\Resources\VatRegisterEntryResource`
  - `id`: `$this->id`
  - `section_id`: `$this->section_id`
  - `register_type`: `$this->register_type`
  - `year`: `$this->year`
  - `protocol_number`: `$this->protocol_number`
  - `entry_date`: `$this->entry_date->toDateString()`
  - `document_date`: `$this->document_date?->toDateString()`
  - `document_number`: `$this->document_number`
  - `document_kind`: `$this->document_kind`
  - `document_type_code`: `$this->document_type_code`
  - `contact_id`: `$this->contact_id`
  - `counterparty_name`: `$this->counterparty_name`
  - `counterparty_vat`: `$this->counterparty_vat`
  - `taxable_amount`: `(string) $this->taxable_amount`
  - `vat_rate`: `(string) $this->vat_rate`
  - `vat_amount`: `(string) $this->vat_amount`
  - `vat_nature`: `$this->vat_nature`
  - `gross_amount`: `(string) $this->gross_amount`
  - `deduction_percentage`: `(string) $this->deduction_percentage`
  - `deductible_vat`: `(string) $this->deductible_vat`
  - `non_deductible_vat`: `(string) $this->non_deductible_vat`
  - `non_deductible_reason`: `$this->non_deductible_reason`
  - `print_id`: `$this->print_id`
  - `notes`: `$this->notes`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `is_locked`: `$this->isLocked()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registers->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/italian-vat/register-entries/{id}`

- **Route Name**: `italian-vat.entries.destroy`
- **Action**: `Modules\ItalianVat\Http\Controllers\VatRegisterController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, Response::HTTP_NO_CONTENT)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registers->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/italian-vat/register-entries/{id}/reverse`

- **Route Name**: `italian-vat.entries.reverse`
- **Action**: `Modules\ItalianVat\Http\Controllers\VatRegisterController@reverse`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ItalianVat\Http\Requests\ReverseEntryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `entry_date`: `['required', 'date']`
    - `reason`: `['nullable', 'string', 'max:200']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\ItalianVat\Http\Resources\VatRegisterEntryResource`
  - `id`: `$this->id`
  - `section_id`: `$this->section_id`
  - `register_type`: `$this->register_type`
  - `year`: `$this->year`
  - `protocol_number`: `$this->protocol_number`
  - `entry_date`: `$this->entry_date->toDateString()`
  - `document_date`: `$this->document_date?->toDateString()`
  - `document_number`: `$this->document_number`
  - `document_kind`: `$this->document_kind`
  - `document_type_code`: `$this->document_type_code`
  - `contact_id`: `$this->contact_id`
  - `counterparty_name`: `$this->counterparty_name`
  - `counterparty_vat`: `$this->counterparty_vat`
  - `taxable_amount`: `(string) $this->taxable_amount`
  - `vat_rate`: `(string) $this->vat_rate`
  - `vat_amount`: `(string) $this->vat_amount`
  - `vat_nature`: `$this->vat_nature`
  - `gross_amount`: `(string) $this->gross_amount`
  - `deduction_percentage`: `(string) $this->deduction_percentage`
  - `deductible_vat`: `(string) $this->deductible_vat`
  - `non_deductible_vat`: `(string) $this->non_deductible_vat`
  - `non_deductible_reason`: `$this->non_deductible_reason`
  - `print_id`: `$this->print_id`
  - `notes`: `$this->notes`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `is_locked`: `$this->isLocked()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registers->reverse()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/italian-vat/register-prints`

- **Route Name**: `italian-vat.prints.index`
- **Action**: `Modules\ItalianVat\Http\Controllers\VatRegisterController@prints`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ItalianVat\Http\Requests\PrintListRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `section_id`: `['nullable', 'uuid']`
    - `year`: `['nullable', 'integer', 'between:2000,2100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\ItalianVat\Http\Resources\VatRegisterPrintResource`
  - `id`: `$this->id`
  - `section_id`: `$this->section_id`
  - `year`: `$this->year`
  - `period_from`: `$this->period_from->toDateString()`
  - `period_to`: `$this->period_to->toDateString()`
  - `first_protocol`: `$this->first_protocol`
  - `last_protocol`: `$this->last_protocol`
  - `entries_count`: `$this->entries_count`
  - `page_from`: `$this->page_from`
  - `page_to`: `$this->page_to`
  - `total_taxable`: `(string) $this->total_taxable`
  - `total_vat`: `(string) $this->total_vat`
  - `total_deductible_vat`: `(string) $this->total_deductible_vat`
  - `content_hash`: `$this->content_hash`
  - `stamp_reference`: `$this->stamp_reference`
  - `printed_at`: `$this->printed_at->toIso8601String()`
  - `printed_by`: `$this->printed_by`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registers->prints()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/italian-vat/register-prints/{id}/pdf`

- **Route Name**: `italian-vat.prints.pdf`
- **Action**: `Modules\ItalianVat\Http\Controllers\VatRegisterController@pdf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registers->printPdf()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/italian-vat/register-prints/{id}/verify`

- **Route Name**: `italian-vat.prints.verify`
- **Action**: `Modules\ItalianVat\Http\Controllers\VatRegisterController@verify`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->registers->verifyPrint($this->tenantId(), $id))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registers->verifyPrint()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/italian-vat/registers/{sectionId}`

- **Route Name**: `italian-vat.registers.show`
- **Action**: `Modules\ItalianVat\Http\Controllers\VatRegisterController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat`

#### Parametri di Route e Query String
- **Route Params**: `sectionId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ItalianVat\Http\Requests\RegisterPeriodRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['required', 'date']`
    - `to`: `['required', 'date', 'after_or_equal:from']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ItalianVat\Http\Resources\VatRegisterEntryResource`
  - `id`: `$this->id`
  - `section_id`: `$this->section_id`
  - `register_type`: `$this->register_type`
  - `year`: `$this->year`
  - `protocol_number`: `$this->protocol_number`
  - `entry_date`: `$this->entry_date->toDateString()`
  - `document_date`: `$this->document_date?->toDateString()`
  - `document_number`: `$this->document_number`
  - `document_kind`: `$this->document_kind`
  - `document_type_code`: `$this->document_type_code`
  - `contact_id`: `$this->contact_id`
  - `counterparty_name`: `$this->counterparty_name`
  - `counterparty_vat`: `$this->counterparty_vat`
  - `taxable_amount`: `(string) $this->taxable_amount`
  - `vat_rate`: `(string) $this->vat_rate`
  - `vat_amount`: `(string) $this->vat_amount`
  - `vat_nature`: `$this->vat_nature`
  - `gross_amount`: `(string) $this->gross_amount`
  - `deduction_percentage`: `(string) $this->deduction_percentage`
  - `deductible_vat`: `(string) $this->deductible_vat`
  - `non_deductible_vat`: `(string) $this->non_deductible_vat`
  - `non_deductible_reason`: `$this->non_deductible_reason`
  - `print_id`: `$this->print_id`
  - `notes`: `$this->notes`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `is_locked`: `$this->isLocked()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registers->summary()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/italian-vat/registers/{sectionId}/prints`

- **Route Name**: `italian-vat.registers.print`
- **Action**: `Modules\ItalianVat\Http\Controllers\VatRegisterController@print`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat`

#### Parametri di Route e Query String
- **Route Params**: `sectionId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ItalianVat\Http\Requests\DefinitivePrintRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['required', 'integer', 'between:2000,2100']`
    - `period_to`: `['required', 'date']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\ItalianVat\Http\Resources\VatRegisterPrintResource`
  - `id`: `$this->id`
  - `section_id`: `$this->section_id`
  - `year`: `$this->year`
  - `period_from`: `$this->period_from->toDateString()`
  - `period_to`: `$this->period_to->toDateString()`
  - `first_protocol`: `$this->first_protocol`
  - `last_protocol`: `$this->last_protocol`
  - `entries_count`: `$this->entries_count`
  - `page_from`: `$this->page_from`
  - `page_to`: `$this->page_to`
  - `total_taxable`: `(string) $this->total_taxable`
  - `total_vat`: `(string) $this->total_vat`
  - `total_deductible_vat`: `(string) $this->total_deductible_vat`
  - `content_hash`: `$this->content_hash`
  - `stamp_reference`: `$this->stamp_reference`
  - `printed_at`: `$this->printed_at->toIso8601String()`
  - `printed_by`: `$this->printed_by`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registers->definitivePrint()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/italian-vat/sections`

- **Route Name**: `italian-vat.sections.index`
- **Action**: `Modules\ItalianVat\Http\Controllers\VatSectionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `register_type`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\ItalianVat\Http\Resources\VatSectionResource`
  - `id`: `$this->id`
  - `register_type`: `$this->register_type`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `document_kind`: `$this->document_kind`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sections->list()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/italian-vat/sections`

- **Route Name**: `italian-vat.sections.store`
- **Action**: `Modules\ItalianVat\Http\Controllers\VatSectionController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ItalianVat\Http\Requests\StoreSectionRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `if (is_string($this->input('code'))) {
    $this->merge(['code' => strtoupper(trim($this->input('code')))]);
}`
  - **Regole**:
    - `register_type`: `['required', Rule::in(VatSectionService::REGISTER_TYPES)]`
    - `code`: `['required', 'string', 'max:20', 'regex:/^[A-Za-z0-9\-]+$/', Rule::unique('it_vat_sections', 'code')->where(fn($query) => $query->where('tenant_id', $tenantId))]`
    - `name`: `['required', 'string', 'max:120']`
    - `document_kind`: `['nullable', Rule::in(VatSectionService::DOCUMENT_KINDS)]`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\ItalianVat\Http\Resources\VatSectionResource`
  - `id`: `$this->id`
  - `register_type`: `$this->register_type`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `document_kind`: `$this->document_kind`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sections->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/italian-vat/sections/{id}`

- **Route Name**: `italian-vat.sections.update`
- **Action**: `Modules\ItalianVat\Http\Controllers\VatSectionController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_vat`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ItalianVat\Http\Requests\UpdateSectionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['sometimes', 'string', 'max:120']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ItalianVat\Http\Resources\VatSectionResource`
  - `id`: `$this->id`
  - `register_type`: `$this->register_type`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `document_kind`: `$this->document_kind`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sections->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

