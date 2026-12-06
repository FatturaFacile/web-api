# Modulo: TAX PAYMENT COMPLIANCE

Totale endpoint: **42**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/tax-payments/credits` | `tax-payments.credits.index` | `Modules\TaxPaymentCompliance\Http\Controllers\TaxCreditController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments` |
| `POST` | `/api/v1/tax-payments/credits` | `tax-payments.credits.store` | `Modules\TaxPaymentCompliance\Http\Controllers\TaxCreditController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments` |
| `GET|HEAD` | `/api/v1/tax-payments/credits/drawer` | `tax-payments.credits.drawer` | `Modules\TaxPaymentCompliance\Http\Controllers\TaxCreditController@drawer` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments` |
| `PUT` | `/api/v1/tax-payments/credits/{id}` | `tax-payments.credits.update` | `Modules\TaxPaymentCompliance\Http\Controllers\TaxCreditController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments` |
| `DELETE` | `/api/v1/tax-payments/credits/{id}` | `tax-payments.credits.destroy` | `Modules\TaxPaymentCompliance\Http\Controllers\TaxCreditController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments` |
| `GET|HEAD` | `/api/v1/tax-payments/f24` | `tax-payments.f24.index` | `Modules\TaxPaymentCompliance\Http\Controllers\F24DelegationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments` |
| `POST` | `/api/v1/tax-payments/f24` | `tax-payments.f24.store` | `Modules\TaxPaymentCompliance\Http\Controllers\F24DelegationController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments` |
| `POST` | `/api/v1/tax-payments/f24/compile` | `tax-payments.f24.compile` | `Modules\TaxPaymentCompliance\Http\Controllers\F24DelegationController@compile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments` |
| `GET|HEAD` | `/api/v1/tax-payments/f24/{id}` | `tax-payments.f24.show` | `Modules\TaxPaymentCompliance\Http\Controllers\F24DelegationController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments` |
| `PUT` | `/api/v1/tax-payments/f24/{id}` | `tax-payments.f24.update` | `Modules\TaxPaymentCompliance\Http\Controllers\F24DelegationController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments` |
| `DELETE` | `/api/v1/tax-payments/f24/{id}` | `tax-payments.f24.destroy` | `Modules\TaxPaymentCompliance\Http\Controllers\F24DelegationController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments` |
| `GET|HEAD` | `/api/v1/tax-payments/f24/{id}/download/{kind}` | `tax-payments.f24.download` | `Modules\TaxPaymentCompliance\Http\Controllers\F24DelegationController@download` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments` |
| `POST` | `/api/v1/tax-payments/f24/{id}/export` | `tax-payments.f24.export` | `Modules\TaxPaymentCompliance\Http\Controllers\F24DelegationController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments` |
| `POST` | `/api/v1/tax-payments/f24/{id}/quietanza` | `tax-payments.f24.quietanza` | `Modules\TaxPaymentCompliance\Http\Controllers\F24DelegationController@reconcile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments` |
| `POST` | `/api/v1/tax-payments/f24/{id}/ravvedimento` | `tax-payments.f24.ravvedimento` | `Modules\TaxPaymentCompliance\Http\Controllers\RavvedimentoController@apply` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments` |
| `POST` | `/api/v1/tax-payments/f24/{id}/validate` | `tax-payments.f24.validate` | `Modules\TaxPaymentCompliance\Http\Controllers\F24DelegationController@validateDelegation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments` |
| `GET|HEAD` | `/api/v1/tax-payments/legal-interest-rates` | `tax-payments.legal-rates` | `Modules\TaxPaymentCompliance\Http\Controllers\ReferenceController@legalRates` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments` |
| `GET|HEAD` | `/api/v1/tax-payments/profile` | `tax-payments.profile.show` | `Modules\TaxPaymentCompliance\Http\Controllers\ReferenceController@profile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments` |
| `PUT` | `/api/v1/tax-payments/profile` | `tax-payments.profile.update` | `Modules\TaxPaymentCompliance\Http\Controllers\ReferenceController@updateProfile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments` |
| `POST` | `/api/v1/tax-payments/ravvedimento` | `tax-payments.ravvedimento.store` | `Modules\TaxPaymentCompliance\Http\Controllers\RavvedimentoController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments` |
| `POST` | `/api/v1/tax-payments/ravvedimento/simulate` | `tax-payments.ravvedimento.simulate` | `Modules\TaxPaymentCompliance\Http\Controllers\RavvedimentoController@simulate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments` |
| `POST` | `/api/v1/tax-payments/swiss/late-payment-cost` | `tax-payments.swiss.late-cost` | `Modules\TaxPaymentCompliance\Http\Controllers\SwissTaxController@lateCost` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments` |
| `GET|HEAD` | `/api/v1/tax-payments/swiss/pain001/{exportId}/download` | `tax-payments.swiss.pain001.download` | `Modules\TaxPaymentCompliance\Http\Controllers\SwissTaxController@download` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments` |
| `GET|HEAD` | `/api/v1/tax-payments/swiss/schedules` | `tax-payments.swiss.index` | `Modules\TaxPaymentCompliance\Http\Controllers\SwissTaxController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments` |
| `POST` | `/api/v1/tax-payments/swiss/schedules/sync` | `tax-payments.swiss.sync` | `Modules\TaxPaymentCompliance\Http\Controllers\SwissTaxController@sync` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments` |
| `GET|HEAD` | `/api/v1/tax-payments/swiss/schedules/{id}` | `tax-payments.swiss.show` | `Modules\TaxPaymentCompliance\Http\Controllers\SwissTaxController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments` |
| `POST` | `/api/v1/tax-payments/swiss/schedules/{id}/installments/{installmentId}/qr-bill` | `tax-payments.swiss.qr-bill` | `Modules\TaxPaymentCompliance\Http\Controllers\SwissTaxController@qrBill` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments` |
| `POST` | `/api/v1/tax-payments/swiss/schedules/{id}/pain001` | `tax-payments.swiss.pain001` | `Modules\TaxPaymentCompliance\Http\Controllers\SwissTaxController@pain001` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments` |
| `POST` | `/api/v1/tax-payments/swiss/schedules/{id}/payments` | `tax-payments.swiss.payment` | `Modules\TaxPaymentCompliance\Http\Controllers\SwissTaxController@pay` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments` |
| `GET|HEAD` | `/api/v1/tax-payments/swiss/verrechnungssteuer/deadlines` | `tax-payments.vst.deadlines` | `Modules\TaxPaymentCompliance\Http\Controllers\VerrechnungssteuerController@deadlines` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments` |
| `GET|HEAD` | `/api/v1/tax-payments/swiss/verrechnungssteuer/declarations` | `tax-payments.vst.declarations.index` | `Modules\TaxPaymentCompliance\Http\Controllers\VerrechnungssteuerController@declarations` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments` |
| `POST` | `/api/v1/tax-payments/swiss/verrechnungssteuer/declarations` | `tax-payments.vst.declarations.store` | `Modules\TaxPaymentCompliance\Http\Controllers\VerrechnungssteuerController@storeDeclaration` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments` |
| `GET|HEAD` | `/api/v1/tax-payments/swiss/verrechnungssteuer/declarations/{id}` | `tax-payments.vst.declarations.show` | `Modules\TaxPaymentCompliance\Http\Controllers\VerrechnungssteuerController@showDeclaration` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments` |
| `POST` | `/api/v1/tax-payments/swiss/verrechnungssteuer/declarations/{id}/declare` | `tax-payments.vst.declarations.declare` | `Modules\TaxPaymentCompliance\Http\Controllers\VerrechnungssteuerController@declare` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments` |
| `POST` | `/api/v1/tax-payments/swiss/verrechnungssteuer/declarations/{id}/payment` | `tax-payments.vst.declarations.payment` | `Modules\TaxPaymentCompliance\Http\Controllers\VerrechnungssteuerController@pay` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments` |
| `POST` | `/api/v1/tax-payments/swiss/verrechnungssteuer/preview` | `tax-payments.vst.preview` | `Modules\TaxPaymentCompliance\Http\Controllers\VerrechnungssteuerController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments` |
| `GET|HEAD` | `/api/v1/tax-payments/swiss/verrechnungssteuer/refund-claims` | `tax-payments.vst.claims.index` | `Modules\TaxPaymentCompliance\Http\Controllers\VerrechnungssteuerController@claims` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments` |
| `POST` | `/api/v1/tax-payments/swiss/verrechnungssteuer/refund-claims` | `tax-payments.vst.claims.store` | `Modules\TaxPaymentCompliance\Http\Controllers\VerrechnungssteuerController@storeClaim` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments` |
| `GET|HEAD` | `/api/v1/tax-payments/swiss/verrechnungssteuer/refund-claims/{id}` | `tax-payments.vst.claims.show` | `Modules\TaxPaymentCompliance\Http\Controllers\VerrechnungssteuerController@showClaim` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments` |
| `POST` | `/api/v1/tax-payments/swiss/verrechnungssteuer/refund-claims/{id}/file` | `tax-payments.vst.claims.file` | `Modules\TaxPaymentCompliance\Http\Controllers\VerrechnungssteuerController@fileClaim` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments` |
| `POST` | `/api/v1/tax-payments/swiss/verrechnungssteuer/refund-claims/{id}/refund` | `tax-payments.vst.claims.refund` | `Modules\TaxPaymentCompliance\Http\Controllers\VerrechnungssteuerController@refund` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments` |
| `GET|HEAD` | `/api/v1/tax-payments/tax-codes` | `tax-payments.tax-codes` | `Modules\TaxPaymentCompliance\Http\Controllers\ReferenceController@taxCodes` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/tax-payments/credits`

- **Route Name**: `tax-payments.credits.index`
- **Action**: `Modules\TaxPaymentCompliance\Http\Controllers\TaxCreditController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TaxPaymentCompliance\Http\Requests\ListFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['nullable', Rule::in(F24Status::values())]`
    - `transmission_channel`: `['nullable', Rule::in(TransmissionChannel::values())]`
    - `authority_level`: `['nullable', Rule::in(SwissAuthorityLevel::values())]`
    - `canton_code`: `['nullable', 'string', 'size:2']`
    - `tax_year`: `['nullable', 'integer', 'between:2000,2100']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `per_page`: `['nullable', 'integer', 'between:1,100']`
    - `page`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tax-payments/credits`

- **Route Name**: `tax-payments.credits.store`
- **Action**: `Modules\TaxPaymentCompliance\Http\Controllers\TaxCreditController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TaxPaymentCompliance\Http\Requests\SaveTaxCreditRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `tax_code`: `[$this->isMethod('POST') ? 'required' : 'sometimes', 'string', 'max:12']`
    - `credit_type`: `[$this->isMethod('POST') ? 'required' : 'sometimes', Rule::in(['vat_annual', 'vat_quarterly', 'income_advance', 'research_development', 'tax_bonus', 'other'])]`
    - `credit_year`: `[$this->isMethod('POST') ? 'required' : 'sometimes', 'integer', 'between:2000,2100']`
    - `description`: `['nullable', 'string', 'max:160']`
    - `original_amount`: `[$this->isMethod('POST') ? 'required' : 'sometimes', 'numeric', 'gt:0', 'max:999999999999.99']`
    - `available_from`: `['nullable', 'date']`
    - `expires_on`: `['nullable', 'date', 'after_or_equal:available_from']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\TaxPaymentCompliance\Http\Resources\TaxCreditResource`
  - `id`: `$this->id`
  - `tax_code`: `$this->tax_code`
  - `credit_type`: `$this->credit_type`
  - `credit_year`: `$this->credit_year`
  - `description`: `$this->description`
  - `original_amount`: `$this->original_amount`
  - `used_amount`: `$this->used_amount`
  - `residual_amount`: `$this->residual()`
  - `available_from`: `$this->available_from?->toDateString()`
  - `expires_on`: `$this->expires_on?->toDateString()`
  - `source`: `$this->source`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/tax-payments/credits/drawer`

- **Route Name**: `tax-payments.credits.drawer`
- **Action**: `Modules\TaxPaymentCompliance\Http\Controllers\TaxCreditController@drawer`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\TaxPaymentCompliance\Http\Resources\TaxCreditResource`
  - `id`: `$this->id`
  - `tax_code`: `$this->tax_code`
  - `credit_type`: `$this->credit_type`
  - `credit_year`: `$this->credit_year`
  - `description`: `$this->description`
  - `original_amount`: `$this->original_amount`
  - `used_amount`: `$this->used_amount`
  - `residual_amount`: `$this->residual()`
  - `available_from`: `$this->available_from?->toDateString()`
  - `expires_on`: `$this->expires_on?->toDateString()`
  - `source`: `$this->source`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/tax-payments/credits/{id}`

- **Route Name**: `tax-payments.credits.update`
- **Action**: `Modules\TaxPaymentCompliance\Http\Controllers\TaxCreditController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TaxPaymentCompliance\Http\Requests\SaveTaxCreditRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `tax_code`: `[$this->isMethod('POST') ? 'required' : 'sometimes', 'string', 'max:12']`
    - `credit_type`: `[$this->isMethod('POST') ? 'required' : 'sometimes', Rule::in(['vat_annual', 'vat_quarterly', 'income_advance', 'research_development', 'tax_bonus', 'other'])]`
    - `credit_year`: `[$this->isMethod('POST') ? 'required' : 'sometimes', 'integer', 'between:2000,2100']`
    - `description`: `['nullable', 'string', 'max:160']`
    - `original_amount`: `[$this->isMethod('POST') ? 'required' : 'sometimes', 'numeric', 'gt:0', 'max:999999999999.99']`
    - `available_from`: `['nullable', 'date']`
    - `expires_on`: `['nullable', 'date', 'after_or_equal:available_from']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TaxPaymentCompliance\Http\Resources\TaxCreditResource`
  - `id`: `$this->id`
  - `tax_code`: `$this->tax_code`
  - `credit_type`: `$this->credit_type`
  - `credit_year`: `$this->credit_year`
  - `description`: `$this->description`
  - `original_amount`: `$this->original_amount`
  - `used_amount`: `$this->used_amount`
  - `residual_amount`: `$this->residual()`
  - `available_from`: `$this->available_from?->toDateString()`
  - `expires_on`: `$this->expires_on?->toDateString()`
  - `source`: `$this->source`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/tax-payments/credits/{id}`

- **Route Name**: `tax-payments.credits.destroy`
- **Action**: `Modules\TaxPaymentCompliance\Http\Controllers\TaxCreditController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('credit_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/tax-payments/f24`

- **Route Name**: `tax-payments.f24.index`
- **Action**: `Modules\TaxPaymentCompliance\Http\Controllers\F24DelegationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TaxPaymentCompliance\Http\Requests\ListFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['nullable', Rule::in(F24Status::values())]`
    - `transmission_channel`: `['nullable', Rule::in(TransmissionChannel::values())]`
    - `authority_level`: `['nullable', Rule::in(SwissAuthorityLevel::values())]`
    - `canton_code`: `['nullable', 'string', 'size:2']`
    - `tax_year`: `['nullable', 'integer', 'between:2000,2100']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `per_page`: `['nullable', 'integer', 'between:1,100']`
    - `page`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tax-payments/f24`

- **Route Name**: `tax-payments.f24.store`
- **Action**: `Modules\TaxPaymentCompliance\Http\Controllers\F24DelegationController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TaxPaymentCompliance\Http\Requests\SaveF24DelegationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `model_type`: `['sometimes', Rule::in(F24ModelType::values())]`
    - `payment_due_date`: `[$this->isMethod('POST') ? 'required' : 'sometimes', 'date']`
    - `taxpayer_fiscal_code`: `['nullable', 'string', 'max:16']`
    - `vat_number`: `['nullable', 'string', 'max:20']`
    - `taxpayer_name`: `['nullable', 'string', 'max:100']`
    - `transmission_channel`: `['nullable', Rule::in(TransmissionChannel::values())]`
    - `bank_account_id`: `['nullable', 'uuid']`
    - `lines`: `[$this->isMethod('POST') ? 'required' : 'sometimes', 'array', 'min:1', 'max:200']`
    - `lines.*.section`: `['required', Rule::in(F24Section::values())]`
    - `lines.*.tax_code`: `['required', 'string', 'max:12']`
    - `lines.*.entity_code`: `['nullable', 'string', 'max:20']`
    - `lines.*.installment`: `['nullable', 'string', 'max:8']`
    - `lines.*.reference_number`: `['nullable', 'string', 'max:20']`
    - `lines.*.reference_year`: `['nullable', 'string', 'max:4']`
    - `lines.*.debit_amount`: `['nullable', 'numeric', 'min:0', 'max:999999999999.99']`
    - `lines.*.credit_amount`: `['nullable', 'numeric', 'min:0', 'max:999999999999.99']`
    - `lines.*.tax_credit_id`: `['nullable', 'uuid']`
    - `lines.*.ravvedimento_reference_id`: `['nullable', 'uuid']`
    - `lines.*.source`: `['nullable', 'string', 'max:30']`
    - `lines.*.source_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\TaxPaymentCompliance\Http\Resources\F24DelegationResource`
  - `id`: `$this->id`
  - `reference`: `$this->reference`
  - `model_type`: `$this->model_type->value`
  - `payment_due_date`: `$this->payment_due_date?->toDateString()`
  - `taxpayer_fiscal_code`: `$this->taxpayer_fiscal_code`
  - `vat_number`: `$this->vat_number`
  - `taxpayer_name`: `$this->taxpayer_name`
  - `sections`: `$this->sections ?? []`
  - `section_subtotals`: `$this->section_subtotals ?? []`
  - `total_debit`: `$this->total_debit`
  - `total_credit_offset`: `$this->total_credit_offset`
  - `final_net_balance`: `$this->final_net_balance`
  - `transmission_channel`: `$this->transmission_channel->value`
  - `status`: `$this->status->value`
  - `compile_sources`: `$this->compile_sources`
  - `has_pdf`: `$this->pdf_path !== null`
  - `telematic_file_name`: `$this->telematic_file_name`
  - `telematic_file_hash`: `$this->telematic_file_hash`
  - `exported_at`: `$this->exported_at?->toIso8601String()`
  - `has_quietanza`: `$this->quietanza_pdf_path !== null`
  - `quietanza_protocol_number`: `$this->quietanza_protocol_number`
  - `quietanza_paid_on`: `$this->quietanza_paid_on?->toDateString()`
  - `bank_account_id`: `$this->bank_account_id`
  - `accounting_journal_entry_id`: `$this->accounting_journal_entry_id`
  - `payment_journal_entry_id`: `$this->payment_journal_entry_id`
  - `lines`: `$this->relationLoaded('lines') ? $this->lines->map(static fn($line): array => ['id' => $line->id, 'section' => $line->section, 'tax_code' => $line->tax_code, 'entity_code' => $line->entity_code, 'installment' => $line->installment, 'reference_number' => $line->reference_number, 'reference_year' => $line->reference_year, 'debit_amount' => $line->debit_amount, 'credit_amount' => $line->credit_amount, 'source' => $line->source, 'source_id' => $line->source_id, 'tax_credit_id' => $line->tax_credit_id, 'ravvedimento_reference_id' => $line->ravvedimento_reference_id, 'position' => $line->position])->values()->all() : []`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/tax-payments/f24/compile`

- **Route Name**: `tax-payments.f24.compile`
- **Action**: `Modules\TaxPaymentCompliance\Http\Controllers\F24DelegationController@compile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TaxPaymentCompliance\Http\Requests\CompileF24Request`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['required', 'integer', 'between:2000,2100']`
    - `period_type`: `['required', Rule::in(['month', 'quarter'])]`
    - `period`: `['required', 'integer', 'min:1', 'max:' . ($this->input('period_type') === 'quarter' ? 4 : 12)]`
    - `sources`: `['required', 'array', 'min:1']`
    - `sources.*`: `['string', Rule::in(F24CompilerService::SOURCES)]`
    - `apply_credits`: `['sometimes', 'boolean']`
    - `payment_due_date`: `['nullable', 'date']`
    - `model_type`: `['sometimes', Rule::in(F24ModelType::values())]`
    - `bank_account_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\TaxPaymentCompliance\Http\Resources\F24DelegationResource`
  - `id`: `$this->id`
  - `reference`: `$this->reference`
  - `model_type`: `$this->model_type->value`
  - `payment_due_date`: `$this->payment_due_date?->toDateString()`
  - `taxpayer_fiscal_code`: `$this->taxpayer_fiscal_code`
  - `vat_number`: `$this->vat_number`
  - `taxpayer_name`: `$this->taxpayer_name`
  - `sections`: `$this->sections ?? []`
  - `section_subtotals`: `$this->section_subtotals ?? []`
  - `total_debit`: `$this->total_debit`
  - `total_credit_offset`: `$this->total_credit_offset`
  - `final_net_balance`: `$this->final_net_balance`
  - `transmission_channel`: `$this->transmission_channel->value`
  - `status`: `$this->status->value`
  - `compile_sources`: `$this->compile_sources`
  - `has_pdf`: `$this->pdf_path !== null`
  - `telematic_file_name`: `$this->telematic_file_name`
  - `telematic_file_hash`: `$this->telematic_file_hash`
  - `exported_at`: `$this->exported_at?->toIso8601String()`
  - `has_quietanza`: `$this->quietanza_pdf_path !== null`
  - `quietanza_protocol_number`: `$this->quietanza_protocol_number`
  - `quietanza_paid_on`: `$this->quietanza_paid_on?->toDateString()`
  - `bank_account_id`: `$this->bank_account_id`
  - `accounting_journal_entry_id`: `$this->accounting_journal_entry_id`
  - `payment_journal_entry_id`: `$this->payment_journal_entry_id`
  - `lines`: `$this->relationLoaded('lines') ? $this->lines->map(static fn($line): array => ['id' => $line->id, 'section' => $line->section, 'tax_code' => $line->tax_code, 'entity_code' => $line->entity_code, 'installment' => $line->installment, 'reference_number' => $line->reference_number, 'reference_year' => $line->reference_year, 'debit_amount' => $line->debit_amount, 'credit_amount' => $line->credit_amount, 'source' => $line->source, 'source_id' => $line->source_id, 'tax_credit_id' => $line->tax_credit_id, 'ravvedimento_reference_id' => $line->ravvedimento_reference_id, 'position' => $line->position])->values()->all() : []`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/tax-payments/f24/{id}`

- **Route Name**: `tax-payments.f24.show`
- **Action**: `Modules\TaxPaymentCompliance\Http\Controllers\F24DelegationController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\TaxPaymentCompliance\Http\Resources\F24DelegationResource`
  - `id`: `$this->id`
  - `reference`: `$this->reference`
  - `model_type`: `$this->model_type->value`
  - `payment_due_date`: `$this->payment_due_date?->toDateString()`
  - `taxpayer_fiscal_code`: `$this->taxpayer_fiscal_code`
  - `vat_number`: `$this->vat_number`
  - `taxpayer_name`: `$this->taxpayer_name`
  - `sections`: `$this->sections ?? []`
  - `section_subtotals`: `$this->section_subtotals ?? []`
  - `total_debit`: `$this->total_debit`
  - `total_credit_offset`: `$this->total_credit_offset`
  - `final_net_balance`: `$this->final_net_balance`
  - `transmission_channel`: `$this->transmission_channel->value`
  - `status`: `$this->status->value`
  - `compile_sources`: `$this->compile_sources`
  - `has_pdf`: `$this->pdf_path !== null`
  - `telematic_file_name`: `$this->telematic_file_name`
  - `telematic_file_hash`: `$this->telematic_file_hash`
  - `exported_at`: `$this->exported_at?->toIso8601String()`
  - `has_quietanza`: `$this->quietanza_pdf_path !== null`
  - `quietanza_protocol_number`: `$this->quietanza_protocol_number`
  - `quietanza_paid_on`: `$this->quietanza_paid_on?->toDateString()`
  - `bank_account_id`: `$this->bank_account_id`
  - `accounting_journal_entry_id`: `$this->accounting_journal_entry_id`
  - `payment_journal_entry_id`: `$this->payment_journal_entry_id`
  - `lines`: `$this->relationLoaded('lines') ? $this->lines->map(static fn($line): array => ['id' => $line->id, 'section' => $line->section, 'tax_code' => $line->tax_code, 'entity_code' => $line->entity_code, 'installment' => $line->installment, 'reference_number' => $line->reference_number, 'reference_year' => $line->reference_year, 'debit_amount' => $line->debit_amount, 'credit_amount' => $line->credit_amount, 'source' => $line->source, 'source_id' => $line->source_id, 'tax_credit_id' => $line->tax_credit_id, 'ravvedimento_reference_id' => $line->ravvedimento_reference_id, 'position' => $line->position])->values()->all() : []`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/tax-payments/f24/{id}`

- **Route Name**: `tax-payments.f24.update`
- **Action**: `Modules\TaxPaymentCompliance\Http\Controllers\F24DelegationController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TaxPaymentCompliance\Http\Requests\SaveF24DelegationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `model_type`: `['sometimes', Rule::in(F24ModelType::values())]`
    - `payment_due_date`: `[$this->isMethod('POST') ? 'required' : 'sometimes', 'date']`
    - `taxpayer_fiscal_code`: `['nullable', 'string', 'max:16']`
    - `vat_number`: `['nullable', 'string', 'max:20']`
    - `taxpayer_name`: `['nullable', 'string', 'max:100']`
    - `transmission_channel`: `['nullable', Rule::in(TransmissionChannel::values())]`
    - `bank_account_id`: `['nullable', 'uuid']`
    - `lines`: `[$this->isMethod('POST') ? 'required' : 'sometimes', 'array', 'min:1', 'max:200']`
    - `lines.*.section`: `['required', Rule::in(F24Section::values())]`
    - `lines.*.tax_code`: `['required', 'string', 'max:12']`
    - `lines.*.entity_code`: `['nullable', 'string', 'max:20']`
    - `lines.*.installment`: `['nullable', 'string', 'max:8']`
    - `lines.*.reference_number`: `['nullable', 'string', 'max:20']`
    - `lines.*.reference_year`: `['nullable', 'string', 'max:4']`
    - `lines.*.debit_amount`: `['nullable', 'numeric', 'min:0', 'max:999999999999.99']`
    - `lines.*.credit_amount`: `['nullable', 'numeric', 'min:0', 'max:999999999999.99']`
    - `lines.*.tax_credit_id`: `['nullable', 'uuid']`
    - `lines.*.ravvedimento_reference_id`: `['nullable', 'uuid']`
    - `lines.*.source`: `['nullable', 'string', 'max:30']`
    - `lines.*.source_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TaxPaymentCompliance\Http\Resources\F24DelegationResource`
  - `id`: `$this->id`
  - `reference`: `$this->reference`
  - `model_type`: `$this->model_type->value`
  - `payment_due_date`: `$this->payment_due_date?->toDateString()`
  - `taxpayer_fiscal_code`: `$this->taxpayer_fiscal_code`
  - `vat_number`: `$this->vat_number`
  - `taxpayer_name`: `$this->taxpayer_name`
  - `sections`: `$this->sections ?? []`
  - `section_subtotals`: `$this->section_subtotals ?? []`
  - `total_debit`: `$this->total_debit`
  - `total_credit_offset`: `$this->total_credit_offset`
  - `final_net_balance`: `$this->final_net_balance`
  - `transmission_channel`: `$this->transmission_channel->value`
  - `status`: `$this->status->value`
  - `compile_sources`: `$this->compile_sources`
  - `has_pdf`: `$this->pdf_path !== null`
  - `telematic_file_name`: `$this->telematic_file_name`
  - `telematic_file_hash`: `$this->telematic_file_hash`
  - `exported_at`: `$this->exported_at?->toIso8601String()`
  - `has_quietanza`: `$this->quietanza_pdf_path !== null`
  - `quietanza_protocol_number`: `$this->quietanza_protocol_number`
  - `quietanza_paid_on`: `$this->quietanza_paid_on?->toDateString()`
  - `bank_account_id`: `$this->bank_account_id`
  - `accounting_journal_entry_id`: `$this->accounting_journal_entry_id`
  - `payment_journal_entry_id`: `$this->payment_journal_entry_id`
  - `lines`: `$this->relationLoaded('lines') ? $this->lines->map(static fn($line): array => ['id' => $line->id, 'section' => $line->section, 'tax_code' => $line->tax_code, 'entity_code' => $line->entity_code, 'installment' => $line->installment, 'reference_number' => $line->reference_number, 'reference_year' => $line->reference_year, 'debit_amount' => $line->debit_amount, 'credit_amount' => $line->credit_amount, 'source' => $line->source, 'source_id' => $line->source_id, 'tax_credit_id' => $line->tax_credit_id, 'ravvedimento_reference_id' => $line->ravvedimento_reference_id, 'position' => $line->position])->values()->all() : []`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/tax-payments/f24/{id}`

- **Route Name**: `tax-payments.f24.destroy`
- **Action**: `Modules\TaxPaymentCompliance\Http\Controllers\F24DelegationController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('f24_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/tax-payments/f24/{id}/download/{kind}`

- **Route Name**: `tax-payments.f24.download`
- **Action**: `Modules\TaxPaymentCompliance\Http\Controllers\F24DelegationController@download`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments`

#### Parametri di Route e Query String
- **Route Params**: `id`, `kind`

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

### `POST /api/v1/tax-payments/f24/{id}/export`

- **Route Name**: `tax-payments.f24.export`
- **Action**: `Modules\TaxPaymentCompliance\Http\Controllers\F24DelegationController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\TaxPaymentCompliance\Http\Resources\F24DelegationResource`
  - `id`: `$this->id`
  - `reference`: `$this->reference`
  - `model_type`: `$this->model_type->value`
  - `payment_due_date`: `$this->payment_due_date?->toDateString()`
  - `taxpayer_fiscal_code`: `$this->taxpayer_fiscal_code`
  - `vat_number`: `$this->vat_number`
  - `taxpayer_name`: `$this->taxpayer_name`
  - `sections`: `$this->sections ?? []`
  - `section_subtotals`: `$this->section_subtotals ?? []`
  - `total_debit`: `$this->total_debit`
  - `total_credit_offset`: `$this->total_credit_offset`
  - `final_net_balance`: `$this->final_net_balance`
  - `transmission_channel`: `$this->transmission_channel->value`
  - `status`: `$this->status->value`
  - `compile_sources`: `$this->compile_sources`
  - `has_pdf`: `$this->pdf_path !== null`
  - `telematic_file_name`: `$this->telematic_file_name`
  - `telematic_file_hash`: `$this->telematic_file_hash`
  - `exported_at`: `$this->exported_at?->toIso8601String()`
  - `has_quietanza`: `$this->quietanza_pdf_path !== null`
  - `quietanza_protocol_number`: `$this->quietanza_protocol_number`
  - `quietanza_paid_on`: `$this->quietanza_paid_on?->toDateString()`
  - `bank_account_id`: `$this->bank_account_id`
  - `accounting_journal_entry_id`: `$this->accounting_journal_entry_id`
  - `payment_journal_entry_id`: `$this->payment_journal_entry_id`
  - `lines`: `$this->relationLoaded('lines') ? $this->lines->map(static fn($line): array => ['id' => $line->id, 'section' => $line->section, 'tax_code' => $line->tax_code, 'entity_code' => $line->entity_code, 'installment' => $line->installment, 'reference_number' => $line->reference_number, 'reference_year' => $line->reference_year, 'debit_amount' => $line->debit_amount, 'credit_amount' => $line->credit_amount, 'source' => $line->source, 'source_id' => $line->source_id, 'tax_credit_id' => $line->tax_credit_id, 'ravvedimento_reference_id' => $line->ravvedimento_reference_id, 'position' => $line->position])->values()->all() : []`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tax-payments/f24/{id}/quietanza`

- **Route Name**: `tax-payments.f24.quietanza`
- **Action**: `Modules\TaxPaymentCompliance\Http\Controllers\F24DelegationController@reconcile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TaxPaymentCompliance\Http\Requests\ReconcileQuietanzaRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `protocol_number`: `['nullable', 'string', 'max:40']`
    - `paid_on`: `['nullable', 'date']`
    - `receipt`: `['nullable', 'file', 'max:10240', 'mimes:pdf,txt,xml']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TaxPaymentCompliance\Http\Resources\F24DelegationResource`
  - `id`: `$this->id`
  - `reference`: `$this->reference`
  - `model_type`: `$this->model_type->value`
  - `payment_due_date`: `$this->payment_due_date?->toDateString()`
  - `taxpayer_fiscal_code`: `$this->taxpayer_fiscal_code`
  - `vat_number`: `$this->vat_number`
  - `taxpayer_name`: `$this->taxpayer_name`
  - `sections`: `$this->sections ?? []`
  - `section_subtotals`: `$this->section_subtotals ?? []`
  - `total_debit`: `$this->total_debit`
  - `total_credit_offset`: `$this->total_credit_offset`
  - `final_net_balance`: `$this->final_net_balance`
  - `transmission_channel`: `$this->transmission_channel->value`
  - `status`: `$this->status->value`
  - `compile_sources`: `$this->compile_sources`
  - `has_pdf`: `$this->pdf_path !== null`
  - `telematic_file_name`: `$this->telematic_file_name`
  - `telematic_file_hash`: `$this->telematic_file_hash`
  - `exported_at`: `$this->exported_at?->toIso8601String()`
  - `has_quietanza`: `$this->quietanza_pdf_path !== null`
  - `quietanza_protocol_number`: `$this->quietanza_protocol_number`
  - `quietanza_paid_on`: `$this->quietanza_paid_on?->toDateString()`
  - `bank_account_id`: `$this->bank_account_id`
  - `accounting_journal_entry_id`: `$this->accounting_journal_entry_id`
  - `payment_journal_entry_id`: `$this->payment_journal_entry_id`
  - `lines`: `$this->relationLoaded('lines') ? $this->lines->map(static fn($line): array => ['id' => $line->id, 'section' => $line->section, 'tax_code' => $line->tax_code, 'entity_code' => $line->entity_code, 'installment' => $line->installment, 'reference_number' => $line->reference_number, 'reference_year' => $line->reference_year, 'debit_amount' => $line->debit_amount, 'credit_amount' => $line->credit_amount, 'source' => $line->source, 'source_id' => $line->source_id, 'tax_credit_id' => $line->tax_credit_id, 'ravvedimento_reference_id' => $line->ravvedimento_reference_id, 'position' => $line->position])->values()->all() : []`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tax-payments/f24/{id}/ravvedimento`

- **Route Name**: `tax-payments.f24.ravvedimento`
- **Action**: `Modules\TaxPaymentCompliance\Http\Controllers\RavvedimentoController@apply`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TaxPaymentCompliance\Http\Requests\RavvedimentoRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `original_tax_code`: `['required', 'string', 'max:12']`
    - `original_tax_amount`: `['required', 'numeric', 'gt:0', 'max:999999999999.99']`
    - `original_due_date`: `['required', 'date']`
    - `planned_late_payment_date`: `['required', 'date', 'after:original_due_date']`
    - `f24_id`: `['nullable', 'uuid']`
    - `entity_code`: `['nullable', 'string', 'max:20']`
    - `installment`: `['nullable', 'string', 'max:8']`
    - `reference_number`: `['nullable', 'string', 'max:20']`
    - `reference_year`: `['nullable', 'string', 'size:4']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TaxPaymentCompliance\Http\Resources\F24DelegationResource`
  - `id`: `$this->id`
  - `reference`: `$this->reference`
  - `model_type`: `$this->model_type->value`
  - `payment_due_date`: `$this->payment_due_date?->toDateString()`
  - `taxpayer_fiscal_code`: `$this->taxpayer_fiscal_code`
  - `vat_number`: `$this->vat_number`
  - `taxpayer_name`: `$this->taxpayer_name`
  - `sections`: `$this->sections ?? []`
  - `section_subtotals`: `$this->section_subtotals ?? []`
  - `total_debit`: `$this->total_debit`
  - `total_credit_offset`: `$this->total_credit_offset`
  - `final_net_balance`: `$this->final_net_balance`
  - `transmission_channel`: `$this->transmission_channel->value`
  - `status`: `$this->status->value`
  - `compile_sources`: `$this->compile_sources`
  - `has_pdf`: `$this->pdf_path !== null`
  - `telematic_file_name`: `$this->telematic_file_name`
  - `telematic_file_hash`: `$this->telematic_file_hash`
  - `exported_at`: `$this->exported_at?->toIso8601String()`
  - `has_quietanza`: `$this->quietanza_pdf_path !== null`
  - `quietanza_protocol_number`: `$this->quietanza_protocol_number`
  - `quietanza_paid_on`: `$this->quietanza_paid_on?->toDateString()`
  - `bank_account_id`: `$this->bank_account_id`
  - `accounting_journal_entry_id`: `$this->accounting_journal_entry_id`
  - `payment_journal_entry_id`: `$this->payment_journal_entry_id`
  - `lines`: `$this->relationLoaded('lines') ? $this->lines->map(static fn($line): array => ['id' => $line->id, 'section' => $line->section, 'tax_code' => $line->tax_code, 'entity_code' => $line->entity_code, 'installment' => $line->installment, 'reference_number' => $line->reference_number, 'reference_year' => $line->reference_year, 'debit_amount' => $line->debit_amount, 'credit_amount' => $line->credit_amount, 'source' => $line->source, 'source_id' => $line->source_id, 'tax_credit_id' => $line->tax_credit_id, 'ravvedimento_reference_id' => $line->ravvedimento_reference_id, 'position' => $line->position])->values()->all() : []`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tax-payments/f24/{id}/validate`

- **Route Name**: `tax-payments.f24.validate`
- **Action**: `Modules\TaxPaymentCompliance\Http\Controllers\F24DelegationController@validateDelegation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\TaxPaymentCompliance\Http\Resources\F24DelegationResource`
  - `id`: `$this->id`
  - `reference`: `$this->reference`
  - `model_type`: `$this->model_type->value`
  - `payment_due_date`: `$this->payment_due_date?->toDateString()`
  - `taxpayer_fiscal_code`: `$this->taxpayer_fiscal_code`
  - `vat_number`: `$this->vat_number`
  - `taxpayer_name`: `$this->taxpayer_name`
  - `sections`: `$this->sections ?? []`
  - `section_subtotals`: `$this->section_subtotals ?? []`
  - `total_debit`: `$this->total_debit`
  - `total_credit_offset`: `$this->total_credit_offset`
  - `final_net_balance`: `$this->final_net_balance`
  - `transmission_channel`: `$this->transmission_channel->value`
  - `status`: `$this->status->value`
  - `compile_sources`: `$this->compile_sources`
  - `has_pdf`: `$this->pdf_path !== null`
  - `telematic_file_name`: `$this->telematic_file_name`
  - `telematic_file_hash`: `$this->telematic_file_hash`
  - `exported_at`: `$this->exported_at?->toIso8601String()`
  - `has_quietanza`: `$this->quietanza_pdf_path !== null`
  - `quietanza_protocol_number`: `$this->quietanza_protocol_number`
  - `quietanza_paid_on`: `$this->quietanza_paid_on?->toDateString()`
  - `bank_account_id`: `$this->bank_account_id`
  - `accounting_journal_entry_id`: `$this->accounting_journal_entry_id`
  - `payment_journal_entry_id`: `$this->payment_journal_entry_id`
  - `lines`: `$this->relationLoaded('lines') ? $this->lines->map(static fn($line): array => ['id' => $line->id, 'section' => $line->section, 'tax_code' => $line->tax_code, 'entity_code' => $line->entity_code, 'installment' => $line->installment, 'reference_number' => $line->reference_number, 'reference_year' => $line->reference_year, 'debit_amount' => $line->debit_amount, 'credit_amount' => $line->credit_amount, 'source' => $line->source, 'source_id' => $line->source_id, 'tax_credit_id' => $line->tax_credit_id, 'ravvedimento_reference_id' => $line->ravvedimento_reference_id, 'position' => $line->position])->values()->all() : []`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/tax-payments/legal-interest-rates`

- **Route Name**: `tax-payments.legal-rates`
- **Action**: `Modules\TaxPaymentCompliance\Http\Controllers\ReferenceController@legalRates`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(LegalInterestRate::query()->orderByDesc('valid_from')->get()->map(static fn(LegalInterestRate $rate): array => ['valid_from' => $rate->valid_from?->toDateString(), 'valid_to' => $rate->valid_to?->toDateString(), 'annual_percent' => $rate->annual_percent, 'legal_reference' => $rate->legal_reference])->values()->all(), $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/tax-payments/profile`

- **Route Name**: `tax-payments.profile.show`
- **Action**: `Modules\TaxPaymentCompliance\Http\Controllers\ReferenceController@profile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\TaxPaymentCompliance\Http\Resources\TaxpayerProfileResource`
  - `country`: `$this->country`
  - `fiscal_code`: `$this->fiscal_code`
  - `vat_number`: `$this->vat_number`
  - `taxpayer_name`: `$this->taxpayer_name`
  - `canton_code`: `$this->canton_code`
  - `swiss_vat_method`: `$this->swiss_vat_method`
  - `swiss_uid`: `$this->swiss_uid`
  - `overdue_tax_rolls_amount`: `$this->overdue_tax_rolls_amount`
  - `debtor_iban`: `$this->debtor_iban`
  - `inps_matricola`: `$this->inps_matricola`
  - `inps_office_code`: `$this->inps_office_code`
  - `inail_office_code`: `$this->inail_office_code`
  - `inail_position`: `$this->inail_position`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/tax-payments/profile`

- **Route Name**: `tax-payments.profile.update`
- **Action**: `Modules\TaxPaymentCompliance\Http\Controllers\ReferenceController@updateProfile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TaxPaymentCompliance\Http\Requests\SaveTaxpayerProfileRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `country`: `['sometimes', Rule::in(['IT', 'CH'])]`
    - `fiscal_code`: `['nullable', 'string', 'max:16']`
    - `vat_number`: `['nullable', 'string', 'max:20']`
    - `taxpayer_name`: `['nullable', 'string', 'max:100']`
    - `canton_code`: `['nullable', 'string', 'size:2']`
    - `swiss_vat_method`: `['sometimes', Rule::in(SwissVatMethod::values())]`
    - `swiss_uid`: `['nullable', 'string', 'max:20']`
    - `overdue_tax_rolls_amount`: `['sometimes', 'numeric', 'min:0', 'max:999999999999.99']`
    - `debtor_iban`: `['nullable', 'string', 'max:34']`
    - `inps_matricola`: `['nullable', 'string', 'max:20']`
    - `inps_office_code`: `['nullable', 'string', 'max:6']`
    - `inail_office_code`: `['nullable', 'string', 'max:10']`
    - `inail_position`: `['nullable', 'string', 'max:12']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\TaxPaymentCompliance\Http\Resources\TaxpayerProfileResource`
  - `country`: `$this->country`
  - `fiscal_code`: `$this->fiscal_code`
  - `vat_number`: `$this->vat_number`
  - `taxpayer_name`: `$this->taxpayer_name`
  - `canton_code`: `$this->canton_code`
  - `swiss_vat_method`: `$this->swiss_vat_method`
  - `swiss_uid`: `$this->swiss_uid`
  - `overdue_tax_rolls_amount`: `$this->overdue_tax_rolls_amount`
  - `debtor_iban`: `$this->debtor_iban`
  - `inps_matricola`: `$this->inps_matricola`
  - `inps_office_code`: `$this->inps_office_code`
  - `inail_office_code`: `$this->inail_office_code`
  - `inail_position`: `$this->inail_position`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tax-payments/ravvedimento`

- **Route Name**: `tax-payments.ravvedimento.store`
- **Action**: `Modules\TaxPaymentCompliance\Http\Controllers\RavvedimentoController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TaxPaymentCompliance\Http\Requests\RavvedimentoRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `original_tax_code`: `['required', 'string', 'max:12']`
    - `original_tax_amount`: `['required', 'numeric', 'gt:0', 'max:999999999999.99']`
    - `original_due_date`: `['required', 'date']`
    - `planned_late_payment_date`: `['required', 'date', 'after:original_due_date']`
    - `f24_id`: `['nullable', 'uuid']`
    - `entity_code`: `['nullable', 'string', 'max:20']`
    - `installment`: `['nullable', 'string', 'max:8']`
    - `reference_number`: `['nullable', 'string', 'max:20']`
    - `reference_year`: `['nullable', 'string', 'size:4']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\TaxPaymentCompliance\Http\Resources\RavvedimentoCalculationResource`
  - `id`: `$this->id`
  - `f24_id`: `$this->f24_id`
  - `original_tax_code`: `$this->original_tax_code`
  - `original_tax_amount`: `$this->original_tax_amount`
  - `original_due_date`: `$this->original_due_date?->toDateString()`
  - `planned_late_payment_date`: `$this->planned_late_payment_date?->toDateString()`
  - `delay_days_count`: `$this->delay_days_count`
  - `regime`: `$this->regime`
  - `ravvedimento_tier`: `$this->ravvedimento_tier`
  - `tier_rule_code`: `$this->tier_rule_code`
  - `reduced_penalty_percentage`: `$this->reduced_penalty_percentage`
  - `calculated_penalty_amount`: `$this->calculated_penalty_amount`
  - `penalty_tax_code`: `$this->penalty_tax_code`
  - `interest_breakdown_by_year`: `$this->interest_breakdown_by_year`
  - `calculated_interest_amount`: `$this->calculated_interest_amount`
  - `interest_tax_code`: `$this->interest_tax_code`
  - `interest_added_to_tax`: `$this->interest_added_to_tax`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/tax-payments/ravvedimento/simulate`

- **Route Name**: `tax-payments.ravvedimento.simulate`
- **Action**: `Modules\TaxPaymentCompliance\Http\Controllers\RavvedimentoController@simulate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TaxPaymentCompliance\Http\Requests\RavvedimentoRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `original_tax_code`: `['required', 'string', 'max:12']`
    - `original_tax_amount`: `['required', 'numeric', 'gt:0', 'max:999999999999.99']`
    - `original_due_date`: `['required', 'date']`
    - `planned_late_payment_date`: `['required', 'date', 'after:original_due_date']`
    - `f24_id`: `['nullable', 'uuid']`
    - `entity_code`: `['nullable', 'string', 'max:20']`
    - `installment`: `['nullable', 'string', 'max:8']`
    - `reference_number`: `['nullable', 'string', 'max:20']`
    - `reference_year`: `['nullable', 'string', 'size:4']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new SimulateRavvedimentoOperosoQuery($request->validated())), $this->message('ravvedimento_simulated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tax-payments/swiss/late-payment-cost`

- **Route Name**: `tax-payments.swiss.late-cost`
- **Action**: `Modules\TaxPaymentCompliance\Http\Controllers\SwissTaxController@lateCost`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TaxPaymentCompliance\Http\Requests\SwissLateCostRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `tax_year`: `['required', 'integer', 'between:2000,2100']`
    - `authority_level`: `['required', Rule::in(SwissAuthorityLevel::values())]`
    - `canton_code`: `['nullable', 'string', 'size:2']`
    - `vat_method`: `['nullable', Rule::in(SwissVatMethod::values())]`
    - `amount`: `['required', 'numeric', 'gt:0', 'max:999999999999.99']`
    - `due_date`: `['required', 'date']`
    - `payment_date`: `['required', 'date', 'after:due_date']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($strategies->for('CH')->latePaymentCost($request->validated()), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/tax-payments/swiss/pain001/{exportId}/download`

- **Route Name**: `tax-payments.swiss.pain001.download`
- **Action**: `Modules\TaxPaymentCompliance\Http\Controllers\SwissTaxController@download`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments`

#### Parametri di Route e Query String
- **Route Params**: `exportId`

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

### `GET|HEAD /api/v1/tax-payments/swiss/schedules`

- **Route Name**: `tax-payments.swiss.index`
- **Action**: `Modules\TaxPaymentCompliance\Http\Controllers\SwissTaxController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TaxPaymentCompliance\Http\Requests\ListFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['nullable', Rule::in(F24Status::values())]`
    - `transmission_channel`: `['nullable', Rule::in(TransmissionChannel::values())]`
    - `authority_level`: `['nullable', Rule::in(SwissAuthorityLevel::values())]`
    - `canton_code`: `['nullable', 'string', 'size:2']`
    - `tax_year`: `['nullable', 'integer', 'between:2000,2100']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `per_page`: `['nullable', 'integer', 'between:1,100']`
    - `page`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tax-payments/swiss/schedules/sync`

- **Route Name**: `tax-payments.swiss.sync`
- **Action**: `Modules\TaxPaymentCompliance\Http\Controllers\SwissTaxController@sync`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TaxPaymentCompliance\Http\Requests\SyncSwissScheduleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `tax_year`: `['required', 'integer', 'between:2000,2100']`
    - `authority_level`: `['required', Rule::in(SwissAuthorityLevel::values())]`
    - `canton_code`: `['nullable', 'string', 'size:2']`
    - `vat_method`: `['nullable', Rule::in(SwissVatMethod::values())]`
    - `ytd_profit`: `['nullable', 'numeric']`
    - `ytd_capital`: `['nullable', 'numeric', 'min:0']`
    - `estimated_amount`: `['nullable', 'numeric', 'min:0']`
    - `as_of`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\TaxPaymentCompliance\Http\Resources\SwissScheduleResource`
  - `id`: `$this->id`
  - `tax_year`: `$this->tax_year`
  - `canton_code`: `$this->canton_code`
  - `authority_level`: `$this->authority_level->value`
  - `vat_method`: `$this->vat_method->value`
  - `ytd_profit`: `$this->ytd_profit`
  - `ytd_capital`: `$this->ytd_capital`
  - `paid_advances_total`: `$this->paid_advances_total`
  - `estimated_final_tax_liability`: `$this->estimated_final_tax_liability`
  - `estimated_balance_delta`: `$this->estimated_balance_delta`
  - `compensatory_interest_rate`: `$this->compensatory_interest_rate`
  - `default_interest_rate`: `$this->default_interest_rate`
  - `remunerative_interest`: `$this->remunerative_interest`
  - `default_interest`: `$this->default_interest`
  - `calculated_interest_delta`: `$this->calculated_interest_delta`
  - `synced_on`: `$this->synced_on?->toDateString()`
  - `pain001_export_id`: `$this->last_pain001_export_id`
  - `installments`: `$installments->map(static fn($item): array => ['id' => $item->id, 'installment_number' => $item->installment_number, 'due_date' => $item->due_date?->toDateString(), 'billed_amount' => $item->billed_amount, 'paid_amount' => $item->paid_amount, 'payment_date' => $item->payment_date?->toDateString(), 'status' => $item->status->value, 'qr_bill_reference' => $item->qr_bill_reference, 'has_qr_bill' => $item->qr_bill_payload !== null, 'qr_bill_creditor' => $item->qr_bill_data['creditor']['name'] ?? null, 'qr_bill_iban' => $item->qr_bill_data['iban'] ?? null])->values()->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/tax-payments/swiss/schedules/{id}`

- **Route Name**: `tax-payments.swiss.show`
- **Action**: `Modules\TaxPaymentCompliance\Http\Controllers\SwissTaxController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\TaxPaymentCompliance\Http\Resources\SwissScheduleResource`
  - `id`: `$this->id`
  - `tax_year`: `$this->tax_year`
  - `canton_code`: `$this->canton_code`
  - `authority_level`: `$this->authority_level->value`
  - `vat_method`: `$this->vat_method->value`
  - `ytd_profit`: `$this->ytd_profit`
  - `ytd_capital`: `$this->ytd_capital`
  - `paid_advances_total`: `$this->paid_advances_total`
  - `estimated_final_tax_liability`: `$this->estimated_final_tax_liability`
  - `estimated_balance_delta`: `$this->estimated_balance_delta`
  - `compensatory_interest_rate`: `$this->compensatory_interest_rate`
  - `default_interest_rate`: `$this->default_interest_rate`
  - `remunerative_interest`: `$this->remunerative_interest`
  - `default_interest`: `$this->default_interest`
  - `calculated_interest_delta`: `$this->calculated_interest_delta`
  - `synced_on`: `$this->synced_on?->toDateString()`
  - `pain001_export_id`: `$this->last_pain001_export_id`
  - `installments`: `$installments->map(static fn($item): array => ['id' => $item->id, 'installment_number' => $item->installment_number, 'due_date' => $item->due_date?->toDateString(), 'billed_amount' => $item->billed_amount, 'paid_amount' => $item->paid_amount, 'payment_date' => $item->payment_date?->toDateString(), 'status' => $item->status->value, 'qr_bill_reference' => $item->qr_bill_reference, 'has_qr_bill' => $item->qr_bill_payload !== null, 'qr_bill_creditor' => $item->qr_bill_data['creditor']['name'] ?? null, 'qr_bill_iban' => $item->qr_bill_data['iban'] ?? null])->values()->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tax-payments/swiss/schedules/{id}/installments/{installmentId}/qr-bill`

- **Route Name**: `tax-payments.swiss.qr-bill`
- **Action**: `Modules\TaxPaymentCompliance\Http\Controllers\SwissTaxController@qrBill`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments`

#### Parametri di Route e Query String
- **Route Params**: `id`, `installmentId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TaxPaymentCompliance\Http\Requests\AttachQrBillRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `qr_payload`: `['required', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TaxPaymentCompliance\Http\Resources\SwissScheduleResource`
  - `id`: `$this->id`
  - `tax_year`: `$this->tax_year`
  - `canton_code`: `$this->canton_code`
  - `authority_level`: `$this->authority_level->value`
  - `vat_method`: `$this->vat_method->value`
  - `ytd_profit`: `$this->ytd_profit`
  - `ytd_capital`: `$this->ytd_capital`
  - `paid_advances_total`: `$this->paid_advances_total`
  - `estimated_final_tax_liability`: `$this->estimated_final_tax_liability`
  - `estimated_balance_delta`: `$this->estimated_balance_delta`
  - `compensatory_interest_rate`: `$this->compensatory_interest_rate`
  - `default_interest_rate`: `$this->default_interest_rate`
  - `remunerative_interest`: `$this->remunerative_interest`
  - `default_interest`: `$this->default_interest`
  - `calculated_interest_delta`: `$this->calculated_interest_delta`
  - `synced_on`: `$this->synced_on?->toDateString()`
  - `pain001_export_id`: `$this->last_pain001_export_id`
  - `installments`: `$installments->map(static fn($item): array => ['id' => $item->id, 'installment_number' => $item->installment_number, 'due_date' => $item->due_date?->toDateString(), 'billed_amount' => $item->billed_amount, 'paid_amount' => $item->paid_amount, 'payment_date' => $item->payment_date?->toDateString(), 'status' => $item->status->value, 'qr_bill_reference' => $item->qr_bill_reference, 'has_qr_bill' => $item->qr_bill_payload !== null, 'qr_bill_creditor' => $item->qr_bill_data['creditor']['name'] ?? null, 'qr_bill_iban' => $item->qr_bill_data['iban'] ?? null])->values()->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tax-payments/swiss/schedules/{id}/pain001`

- **Route Name**: `tax-payments.swiss.pain001`
- **Action**: `Modules\TaxPaymentCompliance\Http\Controllers\SwissTaxController@pain001`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TaxPaymentCompliance\Http\Requests\GeneratePain001Request`
  - `authorize()`: `return true;`
  - **Regole**:
    - `version`: `['sometimes', Rule::in(['03', '09'])]`
    - `installment_ids`: `['nullable', 'array', 'min:1']`
    - `installment_ids.*`: `['uuid']`
    - `execution_date`: `['nullable', 'date', 'after_or_equal:today']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\TaxPaymentCompliance\Http\Resources\Pain001ExportResource`
  - `id`: `$this->id`
  - `schedule_id`: `$this->schedule_id`
  - `message_id`: `$this->message_id`
  - `schema_version`: `$this->schema_version`
  - `transactions_count`: `$this->transactions_count`
  - `control_sum`: `$this->control_sum`
  - `installment_ids`: `$this->installment_ids`
  - `xml_hash`: `$this->xml_hash`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/tax-payments/swiss/schedules/{id}/payments`

- **Route Name**: `tax-payments.swiss.payment`
- **Action**: `Modules\TaxPaymentCompliance\Http\Controllers\SwissTaxController@pay`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TaxPaymentCompliance\Http\Requests\SwissInstallmentPaymentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `installment_id`: `['required', 'uuid']`
    - `paid_amount`: `['required', 'numeric', 'gt:0', 'max:999999999999.99']`
    - `payment_date`: `['required', 'date']`
    - `qr_payload`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TaxPaymentCompliance\Http\Resources\SwissScheduleResource`
  - `id`: `$this->id`
  - `tax_year`: `$this->tax_year`
  - `canton_code`: `$this->canton_code`
  - `authority_level`: `$this->authority_level->value`
  - `vat_method`: `$this->vat_method->value`
  - `ytd_profit`: `$this->ytd_profit`
  - `ytd_capital`: `$this->ytd_capital`
  - `paid_advances_total`: `$this->paid_advances_total`
  - `estimated_final_tax_liability`: `$this->estimated_final_tax_liability`
  - `estimated_balance_delta`: `$this->estimated_balance_delta`
  - `compensatory_interest_rate`: `$this->compensatory_interest_rate`
  - `default_interest_rate`: `$this->default_interest_rate`
  - `remunerative_interest`: `$this->remunerative_interest`
  - `default_interest`: `$this->default_interest`
  - `calculated_interest_delta`: `$this->calculated_interest_delta`
  - `synced_on`: `$this->synced_on?->toDateString()`
  - `pain001_export_id`: `$this->last_pain001_export_id`
  - `installments`: `$installments->map(static fn($item): array => ['id' => $item->id, 'installment_number' => $item->installment_number, 'due_date' => $item->due_date?->toDateString(), 'billed_amount' => $item->billed_amount, 'paid_amount' => $item->paid_amount, 'payment_date' => $item->payment_date?->toDateString(), 'status' => $item->status->value, 'qr_bill_reference' => $item->qr_bill_reference, 'has_qr_bill' => $item->qr_bill_payload !== null, 'qr_bill_creditor' => $item->qr_bill_data['creditor']['name'] ?? null, 'qr_bill_iban' => $item->qr_bill_data['iban'] ?? null])->values()->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/tax-payments/swiss/verrechnungssteuer/deadlines`

- **Route Name**: `tax-payments.vst.deadlines`
- **Action**: `Modules\TaxPaymentCompliance\Http\Controllers\VerrechnungssteuerController@deadlines`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->service->deadlines(), $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->deadlines()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/tax-payments/swiss/verrechnungssteuer/declarations`

- **Route Name**: `tax-payments.vst.declarations.index`
- **Action**: `Modules\TaxPaymentCompliance\Http\Controllers\VerrechnungssteuerController@declarations`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TaxPaymentCompliance\Http\Requests\VstListRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['sometimes', Rule::in(['draft', 'declared', 'paid', 'filed', 'refunded'])]`
    - `tax_year`: `['sometimes', 'integer', 'between:1990,2100']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->declarations()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tax-payments/swiss/verrechnungssteuer/declarations`

- **Route Name**: `tax-payments.vst.declarations.store`
- **Action**: `Modules\TaxPaymentCompliance\Http\Controllers\VerrechnungssteuerController@storeDeclaration`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TaxPaymentCompliance\Http\Requests\StoreVstDeclarationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `form_code`: `['required', Rule::in(VstDeclaration::Forms)]`
    - `tax_year`: `['sometimes', 'integer', 'between:1990,2100']`
    - `benefit_type`: `['sometimes', Rule::in(['dividend', 'liquidation_surplus', 'hidden_distribution', 'interest', 'other'])]`
    - `beneficiary_name`: `['nullable', 'string', 'max:190']`
    - `beneficiary_country`: `['nullable', 'string', 'size:2', 'alpha']`
    - `resolution_date`: `['nullable', 'date_format:Y-m-d']`
    - `due_date`: `['required', 'date_format:Y-m-d']`
    - `gross_amount`: `['required', 'numeric', 'gt:0', 'max:999999999999']`
    - `form_data`: `['nullable', 'array']`
    - `notes`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\TaxPaymentCompliance\Http\Resources\VstDeclarationResource`
  - `id`: `$this->id`
  - `form_code`: `$this->form_code`
  - `tax_year`: `$this->tax_year`
  - `benefit_type`: `$this->benefit_type`
  - `beneficiary_name`: `$this->beneficiary_name`
  - `beneficiary_country`: `$this->beneficiary_country`
  - `resolution_date`: `$this->resolution_date?->toDateString()`
  - `due_date`: `$this->due_date->toDateString()`
  - `gross_amount`: `$this->gross_amount`
  - `rate_percent`: `$this->rate_percent`
  - `tax_amount`: `$this->tax_amount`
  - `net_amount`: `$this->net_amount`
  - `payment_deadline`: `$this->payment_deadline->toDateString()`
  - `days_remaining`: `$this->isOpen() ? $days : null`
  - `overdue`: `$this->isOpen() && $days < 0`
  - `paid_late`: `$this->paid_on !== null && $this->paid_on->gt($this->payment_deadline)`
  - `status`: `$this->status`
  - `declared_at`: `$this->declared_at?->toIso8601String()`
  - `paid_on`: `$this->paid_on?->toDateString()`
  - `paid_amount`: `$this->paid_amount`
  - `payment_reference`: `$this->payment_reference`
  - `form_data`: `$this->form_data`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->createDeclaration()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/tax-payments/swiss/verrechnungssteuer/declarations/{id}`

- **Route Name**: `tax-payments.vst.declarations.show`
- **Action**: `Modules\TaxPaymentCompliance\Http\Controllers\VerrechnungssteuerController@showDeclaration`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\TaxPaymentCompliance\Http\Resources\VstDeclarationResource`
  - `id`: `$this->id`
  - `form_code`: `$this->form_code`
  - `tax_year`: `$this->tax_year`
  - `benefit_type`: `$this->benefit_type`
  - `beneficiary_name`: `$this->beneficiary_name`
  - `beneficiary_country`: `$this->beneficiary_country`
  - `resolution_date`: `$this->resolution_date?->toDateString()`
  - `due_date`: `$this->due_date->toDateString()`
  - `gross_amount`: `$this->gross_amount`
  - `rate_percent`: `$this->rate_percent`
  - `tax_amount`: `$this->tax_amount`
  - `net_amount`: `$this->net_amount`
  - `payment_deadline`: `$this->payment_deadline->toDateString()`
  - `days_remaining`: `$this->isOpen() ? $days : null`
  - `overdue`: `$this->isOpen() && $days < 0`
  - `paid_late`: `$this->paid_on !== null && $this->paid_on->gt($this->payment_deadline)`
  - `status`: `$this->status`
  - `declared_at`: `$this->declared_at?->toIso8601String()`
  - `paid_on`: `$this->paid_on?->toDateString()`
  - `paid_amount`: `$this->paid_amount`
  - `payment_reference`: `$this->payment_reference`
  - `form_data`: `$this->form_data`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->declaration()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tax-payments/swiss/verrechnungssteuer/declarations/{id}/declare`

- **Route Name**: `tax-payments.vst.declarations.declare`
- **Action**: `Modules\TaxPaymentCompliance\Http\Controllers\VerrechnungssteuerController@declare`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TaxPaymentCompliance\Http\Requests\VstActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TaxPaymentCompliance\Http\Resources\VstDeclarationResource`
  - `id`: `$this->id`
  - `form_code`: `$this->form_code`
  - `tax_year`: `$this->tax_year`
  - `benefit_type`: `$this->benefit_type`
  - `beneficiary_name`: `$this->beneficiary_name`
  - `beneficiary_country`: `$this->beneficiary_country`
  - `resolution_date`: `$this->resolution_date?->toDateString()`
  - `due_date`: `$this->due_date->toDateString()`
  - `gross_amount`: `$this->gross_amount`
  - `rate_percent`: `$this->rate_percent`
  - `tax_amount`: `$this->tax_amount`
  - `net_amount`: `$this->net_amount`
  - `payment_deadline`: `$this->payment_deadline->toDateString()`
  - `days_remaining`: `$this->isOpen() ? $days : null`
  - `overdue`: `$this->isOpen() && $days < 0`
  - `paid_late`: `$this->paid_on !== null && $this->paid_on->gt($this->payment_deadline)`
  - `status`: `$this->status`
  - `declared_at`: `$this->declared_at?->toIso8601String()`
  - `paid_on`: `$this->paid_on?->toDateString()`
  - `paid_amount`: `$this->paid_amount`
  - `payment_reference`: `$this->payment_reference`
  - `form_data`: `$this->form_data`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->declaration()`, `$this->service->declare()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tax-payments/swiss/verrechnungssteuer/declarations/{id}/payment`

- **Route Name**: `tax-payments.vst.declarations.payment`
- **Action**: `Modules\TaxPaymentCompliance\Http\Controllers\VerrechnungssteuerController@pay`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TaxPaymentCompliance\Http\Requests\VstPaymentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `paid_on`: `['required', 'date_format:Y-m-d']`
    - `amount`: `['required', 'numeric', 'gt:0', 'max:999999999999']`
    - `payment_reference`: `['nullable', 'string', 'max:80']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TaxPaymentCompliance\Http\Resources\VstDeclarationResource`
  - `id`: `$this->id`
  - `form_code`: `$this->form_code`
  - `tax_year`: `$this->tax_year`
  - `benefit_type`: `$this->benefit_type`
  - `beneficiary_name`: `$this->beneficiary_name`
  - `beneficiary_country`: `$this->beneficiary_country`
  - `resolution_date`: `$this->resolution_date?->toDateString()`
  - `due_date`: `$this->due_date->toDateString()`
  - `gross_amount`: `$this->gross_amount`
  - `rate_percent`: `$this->rate_percent`
  - `tax_amount`: `$this->tax_amount`
  - `net_amount`: `$this->net_amount`
  - `payment_deadline`: `$this->payment_deadline->toDateString()`
  - `days_remaining`: `$this->isOpen() ? $days : null`
  - `overdue`: `$this->isOpen() && $days < 0`
  - `paid_late`: `$this->paid_on !== null && $this->paid_on->gt($this->payment_deadline)`
  - `status`: `$this->status`
  - `declared_at`: `$this->declared_at?->toIso8601String()`
  - `paid_on`: `$this->paid_on?->toDateString()`
  - `paid_amount`: `$this->paid_amount`
  - `payment_reference`: `$this->payment_reference`
  - `form_data`: `$this->form_data`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->declaration()`, `$this->service->recordPayment()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tax-payments/swiss/verrechnungssteuer/preview`

- **Route Name**: `tax-payments.vst.preview`
- **Action**: `Modules\TaxPaymentCompliance\Http\Controllers\VerrechnungssteuerController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TaxPaymentCompliance\Http\Requests\VstPreviewRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `gross_amount`: `['required', 'numeric', 'min:0', 'max:999999999999']`
    - `due_date`: `['required', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->service->preview((string) $request->validated('gross_amount'), (string) $request->validated('due_date')), $this->message('vst_computed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->preview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/tax-payments/swiss/verrechnungssteuer/refund-claims`

- **Route Name**: `tax-payments.vst.claims.index`
- **Action**: `Modules\TaxPaymentCompliance\Http\Controllers\VerrechnungssteuerController@claims`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TaxPaymentCompliance\Http\Requests\VstListRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['sometimes', Rule::in(['draft', 'declared', 'paid', 'filed', 'refunded'])]`
    - `tax_year`: `['sometimes', 'integer', 'between:1990,2100']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->claims()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tax-payments/swiss/verrechnungssteuer/refund-claims`

- **Route Name**: `tax-payments.vst.claims.store`
- **Action**: `Modules\TaxPaymentCompliance\Http\Controllers\VerrechnungssteuerController@storeClaim`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TaxPaymentCompliance\Http\Requests\StoreVstRefundClaimRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `declaration_id`: `['sometimes', 'nullable', 'uuid', Rule::exists('tpc_vst_declarations', 'id')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')]`
    - `claimant_name`: `['nullable', 'string', 'max:190']`
    - `claim_year`: `['sometimes', 'integer', 'between:1990,2100']`
    - `due_date`: `['required_without:declaration_id', 'nullable', 'date_format:Y-m-d']`
    - `gross_income`: `['required_without:declaration_id', 'nullable', 'numeric', 'gt:0', 'max:999999999999']`
    - `withheld_amount`: `['sometimes', 'nullable', 'numeric', 'gte:0', 'max:999999999999']`
    - `form_data`: `['nullable', 'array']`
    - `notes`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\TaxPaymentCompliance\Http\Resources\VstRefundClaimResource`
  - `id`: `$this->id`
  - `declaration_id`: `$this->declaration_id`
  - `claimant_name`: `$this->claimant_name`
  - `claim_year`: `$this->claim_year`
  - `due_date`: `$this->due_date->toDateString()`
  - `gross_income`: `$this->gross_income`
  - `rate_percent`: `$this->rate_percent`
  - `withheld_amount`: `$this->withheld_amount`
  - `refund_amount`: `$this->refund_amount`
  - `claim_deadline`: `$this->claim_deadline->toDateString()`
  - `days_remaining`: `$this->isOpen() ? $days : null`
  - `expired`: `$this->status === VstRefundClaim::Draft && $days < 0`
  - `status`: `$this->status`
  - `filed_at`: `$this->filed_at?->toIso8601String()`
  - `refunded_on`: `$this->refunded_on?->toDateString()`
  - `refunded_amount`: `$this->refunded_amount`
  - `form_data`: `$this->form_data`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->createClaim()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/tax-payments/swiss/verrechnungssteuer/refund-claims/{id}`

- **Route Name**: `tax-payments.vst.claims.show`
- **Action**: `Modules\TaxPaymentCompliance\Http\Controllers\VerrechnungssteuerController@showClaim`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\TaxPaymentCompliance\Http\Resources\VstRefundClaimResource`
  - `id`: `$this->id`
  - `declaration_id`: `$this->declaration_id`
  - `claimant_name`: `$this->claimant_name`
  - `claim_year`: `$this->claim_year`
  - `due_date`: `$this->due_date->toDateString()`
  - `gross_income`: `$this->gross_income`
  - `rate_percent`: `$this->rate_percent`
  - `withheld_amount`: `$this->withheld_amount`
  - `refund_amount`: `$this->refund_amount`
  - `claim_deadline`: `$this->claim_deadline->toDateString()`
  - `days_remaining`: `$this->isOpen() ? $days : null`
  - `expired`: `$this->status === VstRefundClaim::Draft && $days < 0`
  - `status`: `$this->status`
  - `filed_at`: `$this->filed_at?->toIso8601String()`
  - `refunded_on`: `$this->refunded_on?->toDateString()`
  - `refunded_amount`: `$this->refunded_amount`
  - `form_data`: `$this->form_data`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->claim()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tax-payments/swiss/verrechnungssteuer/refund-claims/{id}/file`

- **Route Name**: `tax-payments.vst.claims.file`
- **Action**: `Modules\TaxPaymentCompliance\Http\Controllers\VerrechnungssteuerController@fileClaim`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TaxPaymentCompliance\Http\Requests\VstActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TaxPaymentCompliance\Http\Resources\VstRefundClaimResource`
  - `id`: `$this->id`
  - `declaration_id`: `$this->declaration_id`
  - `claimant_name`: `$this->claimant_name`
  - `claim_year`: `$this->claim_year`
  - `due_date`: `$this->due_date->toDateString()`
  - `gross_income`: `$this->gross_income`
  - `rate_percent`: `$this->rate_percent`
  - `withheld_amount`: `$this->withheld_amount`
  - `refund_amount`: `$this->refund_amount`
  - `claim_deadline`: `$this->claim_deadline->toDateString()`
  - `days_remaining`: `$this->isOpen() ? $days : null`
  - `expired`: `$this->status === VstRefundClaim::Draft && $days < 0`
  - `status`: `$this->status`
  - `filed_at`: `$this->filed_at?->toIso8601String()`
  - `refunded_on`: `$this->refunded_on?->toDateString()`
  - `refunded_amount`: `$this->refunded_amount`
  - `form_data`: `$this->form_data`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->claim()`, `$this->service->fileClaim()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tax-payments/swiss/verrechnungssteuer/refund-claims/{id}/refund`

- **Route Name**: `tax-payments.vst.claims.refund`
- **Action**: `Modules\TaxPaymentCompliance\Http\Controllers\VerrechnungssteuerController@refund`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TaxPaymentCompliance\Http\Requests\VstPaymentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `paid_on`: `['required', 'date_format:Y-m-d']`
    - `amount`: `['required', 'numeric', 'gt:0', 'max:999999999999']`
    - `payment_reference`: `['nullable', 'string', 'max:80']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TaxPaymentCompliance\Http\Resources\VstRefundClaimResource`
  - `id`: `$this->id`
  - `declaration_id`: `$this->declaration_id`
  - `claimant_name`: `$this->claimant_name`
  - `claim_year`: `$this->claim_year`
  - `due_date`: `$this->due_date->toDateString()`
  - `gross_income`: `$this->gross_income`
  - `rate_percent`: `$this->rate_percent`
  - `withheld_amount`: `$this->withheld_amount`
  - `refund_amount`: `$this->refund_amount`
  - `claim_deadline`: `$this->claim_deadline->toDateString()`
  - `days_remaining`: `$this->isOpen() ? $days : null`
  - `expired`: `$this->status === VstRefundClaim::Draft && $days < 0`
  - `status`: `$this->status`
  - `filed_at`: `$this->filed_at?->toIso8601String()`
  - `refunded_on`: `$this->refunded_on?->toDateString()`
  - `refunded_amount`: `$this->refunded_amount`
  - `form_data`: `$this->form_data`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->claim()`, `$this->service->recordRefund()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/tax-payments/tax-codes`

- **Route Name**: `tax-payments.tax-codes`
- **Action**: `Modules\TaxPaymentCompliance\Http\Controllers\ReferenceController@taxCodes`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:tax_payments`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TaxPaymentCompliance\Http\Requests\TaxCodeSearchRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `search`: `['nullable', 'string', 'max:40']`
    - `section`: `['nullable', 'string', 'max:20']`
    - `group`: `['nullable', 'string', 'max:20']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\TaxPaymentCompliance\Http\Resources\TaxCodeResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `section`: `$this->section`
  - `tax_group`: `$this->tax_group`
  - `translation_key`: `$this->translation_key`
  - `requires_rateazione`: `$this->requires_rateazione`
  - `requires_mese`: `$this->requires_mese`
  - `requires_anno`: `$this->requires_anno`
  - `requires_codice_ente`: `$this->requires_codice_ente`
  - `requires_matricola`: `$this->requires_matricola`
  - `allowed_debit`: `$this->allowed_debit`
  - `allowed_credit`: `$this->allowed_credit`
  - `penalty_tax_code`: `$this->penalty_tax_code`
  - `interest_tax_code`: `$this->interest_tax_code`
  - `is_ravvedimento_code`: `$this->is_ravvedimento_code`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

