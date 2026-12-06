# Modulo: CORPORATE CONVENTIONS

Totale endpoint: **42**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/public/conventions/passes/{walletPassId}` | `corporate-conventions.public.pass` | `Modules\CorporateConventions\Http\Controllers\PublicConventionController@pass` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1,conventions_public` |
| `GET|HEAD` | `/api/v1/public/conventions/passes/{walletPassId}/apple.pkpass` | `corporate-conventions.public.apple` | `Modules\CorporateConventions\Http\Controllers\PublicConventionController@applePass` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1,conventions_public` |
| `POST` | `/api/v1/public/conventions/passes/{walletPassId}/family-members` | `corporate-conventions.public.family` | `Modules\CorporateConventions\Http\Controllers\PublicConventionController@addFamilyMember` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1,conventions_public, Illuminate\Routing\Middleware\ThrottleRequests:10,1,conventions_family` |
| `GET|HEAD` | `/api/v1/public/conventions/passes/{walletPassId}/qr.png` | `corporate-conventions.public.qr-png` | `Modules\CorporateConventions\Http\Controllers\PublicConventionController@qrPng` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1,conventions_public` |
| `GET|HEAD` | `/api/v1/public/conventions/passes/{walletPassId}/qr.svg` | `corporate-conventions.public.qr-svg` | `Modules\CorporateConventions\Http\Controllers\PublicConventionController@qrSvg` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1,conventions_public` |
| `GET|HEAD` | `/api/v1/public/conventions/{slug}` | `corporate-conventions.public.show` | `Modules\CorporateConventions\Http\Controllers\PublicConventionController@show` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1,conventions_public` |
| `GET|HEAD` | `/api/v1/public/conventions/{slug}/logo` | `corporate-conventions.public.logo` | `Modules\CorporateConventions\Http\Controllers\PublicConventionController@logo` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1,conventions_public` |
| `POST` | `/api/v1/public/conventions/{slug}/request-otp` | `corporate-conventions.public.request-otp` | `Modules\CorporateConventions\Http\Controllers\PublicConventionController@requestOtp` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1,conventions_public, Illuminate\Routing\Middleware\ThrottleRequests:5,1,conventions_request_otp` |
| `POST` | `/api/v1/public/conventions/{slug}/verify-identifier` | `corporate-conventions.public.verify-identifier` | `Modules\CorporateConventions\Http\Controllers\PublicConventionController@verifyIdentifier` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1,conventions_public, Illuminate\Routing\Middleware\ThrottleRequests:10,1,conventions_verify_identifier` |
| `POST` | `/api/v1/public/conventions/{slug}/verify-otp` | `corporate-conventions.public.verify-otp` | `Modules\CorporateConventions\Http\Controllers\PublicConventionController@verifyOtp` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1,conventions_public, Illuminate\Routing\Middleware\ThrottleRequests:10,1,conventions_verify_otp` |
| `GET|HEAD` | `/api/v1/sales/corporate-conventions` | `corporate-conventions.conventions.index` | `Modules\CorporateConventions\Http\Controllers\ConventionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions` |
| `POST` | `/api/v1/sales/corporate-conventions` | `corporate-conventions.conventions.store` | `Modules\CorporateConventions\Http\Controllers\ConventionController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions` |
| `GET|HEAD` | `/api/v1/sales/corporate-conventions/analytics/roi` | `corporate-conventions.analytics.roi` | `Modules\CorporateConventions\Http\Controllers\AnalyticsController@roi` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions` |
| `GET|HEAD` | `/api/v1/sales/corporate-conventions/analytics/roi/export` | `corporate-conventions.analytics.roi.export` | `Modules\CorporateConventions\Http\Controllers\AnalyticsController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions` |
| `GET|HEAD` | `/api/v1/sales/corporate-conventions/enrollments` | `corporate-conventions.enrollments.index` | `Modules\CorporateConventions\Http\Controllers\EnrollmentController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions` |
| `POST` | `/api/v1/sales/corporate-conventions/enrollments/verify` | `corporate-conventions.enrollments.verify` | `Modules\CorporateConventions\Http\Controllers\EnrollmentController@verify` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions` |
| `GET|HEAD` | `/api/v1/sales/corporate-conventions/enrollments/{id}` | `corporate-conventions.enrollments.show` | `Modules\CorporateConventions\Http\Controllers\EnrollmentController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions` |
| `POST` | `/api/v1/sales/corporate-conventions/enrollments/{id}/family-members` | `corporate-conventions.enrollments.family` | `Modules\CorporateConventions\Http\Controllers\EnrollmentController@addFamilyMember` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions` |
| `GET|HEAD` | `/api/v1/sales/corporate-conventions/enrollments/{id}/qr` | `corporate-conventions.enrollments.qr` | `Modules\CorporateConventions\Http\Controllers\EnrollmentController@qr` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions` |
| `POST` | `/api/v1/sales/corporate-conventions/enrollments/{id}/revoke` | `corporate-conventions.enrollments.revoke` | `Modules\CorporateConventions\Http\Controllers\EnrollmentController@revoke` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions` |
| `GET|HEAD` | `/api/v1/sales/corporate-conventions/lookups` | `corporate-conventions.lookups` | `Modules\CorporateConventions\Http\Controllers\LookupController@lookups` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions` |
| `POST` | `/api/v1/sales/corporate-conventions/pos/checkout` | `corporate-conventions.pos.checkout` | `Modules\CorporateConventions\Http\Controllers\PosController@checkout` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions` |
| `POST` | `/api/v1/sales/corporate-conventions/pos/pricing` | `corporate-conventions.pos.pricing` | `Modules\CorporateConventions\Http\Controllers\PosController@pricing` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions` |
| `GET|HEAD` | `/api/v1/sales/corporate-conventions/{id}` | `corporate-conventions.conventions.show` | `Modules\CorporateConventions\Http\Controllers\ConventionController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions` |
| `PUT` | `/api/v1/sales/corporate-conventions/{id}` | `corporate-conventions.conventions.update` | `Modules\CorporateConventions\Http\Controllers\ConventionController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions` |
| `DELETE` | `/api/v1/sales/corporate-conventions/{id}` | `corporate-conventions.conventions.destroy` | `Modules\CorporateConventions\Http\Controllers\ConventionController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions` |
| `POST` | `/api/v1/sales/corporate-conventions/{id}/contract` | `corporate-conventions.conventions.contract` | `Modules\CorporateConventions\Http\Controllers\ConventionController@uploadContract` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions` |
| `GET|HEAD` | `/api/v1/sales/corporate-conventions/{id}/contract` | `corporate-conventions.conventions.contract.download` | `Modules\CorporateConventions\Http\Controllers\ConventionController@downloadContract` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions` |
| `POST` | `/api/v1/sales/corporate-conventions/{id}/identifiers` | `corporate-conventions.conventions.identifiers` | `Modules\CorporateConventions\Http\Controllers\ConventionController@importIdentifiers` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions` |
| `GET|HEAD` | `/api/v1/sales/corporate-conventions/{id}/identifiers/stats` | `corporate-conventions.conventions.identifier-stats` | `Modules\CorporateConventions\Http\Controllers\ConventionController@identifierStats` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions` |
| `POST` | `/api/v1/sales/corporate-conventions/{id}/logo` | `corporate-conventions.conventions.logo` | `Modules\CorporateConventions\Http\Controllers\ConventionController@uploadLogo` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions` |
| `POST` | `/api/v1/sales/corporate-conventions/{id}/transition` | `corporate-conventions.conventions.transition` | `Modules\CorporateConventions\Http\Controllers\ConventionController@transition` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions` |
| `GET|HEAD` | `/api/v1/sales/split-billings` | `corporate-conventions.split-billings.index` | `Modules\CorporateConventions\Http\Controllers\SplitBillingController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions` |
| `POST` | `/api/v1/sales/split-billings/generate-invoice` | `corporate-conventions.split-billings.generate` | `Modules\CorporateConventions\Http\Controllers\SplitBillingController@generateInvoice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions` |
| `GET|HEAD` | `/api/v1/sales/split-billings/invoices/{invoiceId}/attachment` | `corporate-conventions.split-billings.attachment` | `Modules\CorporateConventions\Http\Controllers\SplitBillingController@attachment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions` |
| `GET|HEAD` | `/api/v1/sales/split-billings/pending` | `corporate-conventions.split-billings.pending` | `Modules\CorporateConventions\Http\Controllers\SplitBillingController@pending` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions` |
| `POST` | `/api/v1/sales/split-billings/preview` | `corporate-conventions.split-billings.preview` | `Modules\CorporateConventions\Http\Controllers\SplitBillingController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions` |
| `GET|HEAD` | `/api/v1/sales/welfare-vouchers` | `corporate-conventions.welfare.index` | `Modules\CorporateConventions\Http\Controllers\WelfareVoucherController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions` |
| `POST` | `/api/v1/sales/welfare-vouchers/reconcile` | `corporate-conventions.welfare.reconcile` | `Modules\CorporateConventions\Http\Controllers\WelfareVoucherController@reconcile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions` |
| `POST` | `/api/v1/sales/welfare-vouchers/redeem` | `corporate-conventions.welfare.redeem` | `Modules\CorporateConventions\Http\Controllers\WelfareVoucherController@redeem` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions` |
| `POST` | `/api/v1/sales/welfare-vouchers/submit-batch` | `corporate-conventions.welfare.submit-batch` | `Modules\CorporateConventions\Http\Controllers\WelfareVoucherController@submitBatch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions` |
| `GET|HEAD` | `/api/v1/sales/welfare-vouchers/summary` | `corporate-conventions.welfare.summary` | `Modules\CorporateConventions\Http\Controllers\WelfareVoucherController@summary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/public/conventions/passes/{walletPassId}`

- **Route Name**: `corporate-conventions.public.pass`
- **Action**: `Modules\CorporateConventions\Http\Controllers\PublicConventionController@pass`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1,conventions_public`

#### Parametri di Route e Query String
- **Route Params**: `walletPassId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **JsonResource**: `Modules\CorporateConventions\Http\Resources\PassResource`
  - `wallet_pass_id`: `$this->wallet_pass_id`
  - `full_name`: `$this->full_name`
  - `beneficiary_type`: `$this->beneficiary_type->value`
  - `relationship`: `$this->relationship->value`
  - `status`: `$this->status->value`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `qr_payload`: `$this->qr_payload`
  - `convention`: `['name' => $convention->name, 'partner_company_name' => $convention->partner_company_name, 'primary_color' => $convention->primary_color, 'allow_family_members' => $convention->allow_family_members, 'max_family_members' => $convention->max_family_members]`
  - `qr_svg_url`: `$base . '/qr.svg'`
  - `qr_png_url`: `$base . '/qr.png'`
  - `apple_wallet_url`: `$wallets->appleAvailable() ? $base . '/apple.pkpass' : null`
  - `google_wallet_url`: `$wallets->googleSaveUrl($this->resource, $convention)`
  - `family_members`: `$members->map(static fn(ConventionBeneficiaryEnrollment $member): array => ['wallet_pass_id' => $member->wallet_pass_id, 'full_name' => $member->full_name, 'relationship' => $member->relationship->value, 'status' => $member->status->value])->values()->all()`
  - `can_add_family_member`: `$this->parent_enrollment_id === null && $convention->allow_family_members && $members->where('status', '!=', 'REVOKED')->count() < $convention->max_family_members`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->access->withPass()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/public/conventions/passes/{walletPassId}/apple.pkpass`

- **Route Name**: `corporate-conventions.public.apple`
- **Action**: `Modules\CorporateConventions\Http\Controllers\PublicConventionController@applePass`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1,conventions_public`

#### Parametri di Route e Query String
- **Route Params**: `walletPassId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->access->withPass()`, `$this->wallets->applePkpass()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/public/conventions/passes/{walletPassId}/family-members`

- **Route Name**: `corporate-conventions.public.family`
- **Action**: `Modules\CorporateConventions\Http\Controllers\PublicConventionController@addFamilyMember`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1,conventions_public`, `Illuminate\Routing\Middleware\ThrottleRequests:10,1,conventions_family`

#### Parametri di Route e Query String
- **Route Params**: `walletPassId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CorporateConventions\Http\Requests\PublicConventionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return match (true) {
    $this->routeIs('corporate-conventions.public.request-otp') => ['email' => ['required', 'email:rfc', 'max:190']],
    $this->routeIs('corporate-conventions.public.verify-otp') => ['email' => ['required', 'email:rfc', 'max:190'], 'code' => ['required', 'digits:6'], 'full_name' => ['required', 'string', 'min:2', 'max:160']],
    $this->routeIs('corporate-conventions.public.verify-identifier') => ['identifier' => ['required', 'string', 'min:3', 'max:120'], 'full_name' => ['required', 'string', 'min:2', 'max:160'], 'email' => ['sometimes', 'nullable', 'email:rfc', 'max:190']],
    default => ['full_name' => ['required', 'string', 'min:2', 'max:160'], 'relationship' => ['required', Rule::in([Relationship::Spouse->value, Relationship::Child->value, Relationship::Parent->value])]],
};`

#### Response Schema (Status: 200, 201, 404, 422)
- **JsonResource**: `Modules\CorporateConventions\Http\Resources\PassResource`
  - `wallet_pass_id`: `$this->wallet_pass_id`
  - `full_name`: `$this->full_name`
  - `beneficiary_type`: `$this->beneficiary_type->value`
  - `relationship`: `$this->relationship->value`
  - `status`: `$this->status->value`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `qr_payload`: `$this->qr_payload`
  - `convention`: `['name' => $convention->name, 'partner_company_name' => $convention->partner_company_name, 'primary_color' => $convention->primary_color, 'allow_family_members' => $convention->allow_family_members, 'max_family_members' => $convention->max_family_members]`
  - `qr_svg_url`: `$base . '/qr.svg'`
  - `qr_png_url`: `$base . '/qr.png'`
  - `apple_wallet_url`: `$wallets->appleAvailable() ? $base . '/apple.pkpass' : null`
  - `google_wallet_url`: `$wallets->googleSaveUrl($this->resource, $convention)`
  - `family_members`: `$members->map(static fn(ConventionBeneficiaryEnrollment $member): array => ['wallet_pass_id' => $member->wallet_pass_id, 'full_name' => $member->full_name, 'relationship' => $member->relationship->value, 'status' => $member->status->value])->values()->all()`
  - `can_add_family_member`: `$this->parent_enrollment_id === null && $convention->allow_family_members && $members->where('status', '!=', 'REVOKED')->count() < $convention->max_family_members`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['convention', 'familyMembers']`
- **Service / Action Calls**: `$this->access->withPass()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/public/conventions/passes/{walletPassId}/qr.png`

- **Route Name**: `corporate-conventions.public.qr-png`
- **Action**: `Modules\CorporateConventions\Http\Controllers\PublicConventionController@qrPng`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1,conventions_public`

#### Parametri di Route e Query String
- **Route Params**: `walletPassId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->access->withPass()`, `$this->wallets->qrPng()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/public/conventions/passes/{walletPassId}/qr.svg`

- **Route Name**: `corporate-conventions.public.qr-svg`
- **Action**: `Modules\CorporateConventions\Http\Controllers\PublicConventionController@qrSvg`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1,conventions_public`

#### Parametri di Route e Query String
- **Route Params**: `walletPassId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->access->withPass()`, `$this->wallets->qrSvg()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/public/conventions/{slug}`

- **Route Name**: `corporate-conventions.public.show`
- **Action**: `Modules\CorporateConventions\Http\Controllers\PublicConventionController@show`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1,conventions_public`

#### Parametri di Route e Query String
- **Route Params**: `slug`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **JsonResource**: `Modules\CorporateConventions\Http\Resources\PublicConventionResource`
  - `slug`: `$this->slug`
  - `name`: `$this->name`
  - `partner_company_name`: `$this->partner_company_name`
  - `country_code`: `$this->country_code`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `primary_color`: `$this->primary_color`
  - `welcome_message_key`: `$this->welcome_message_key`
  - `has_logo`: `$this->logo_path !== null`
  - `allow_family_members`: `$this->allow_family_members`
  - `max_family_members`: `$this->max_family_members`
  - `verification`: `['work_email_otp' => in_array(VerificationMethod::WorkEmailOtp->value, $methods, true), 'identifier' => array_intersect([VerificationMethod::MembershipCardPrefix->value, VerificationMethod::HashedEmployeeList->value, VerificationMethod::PromoCode->value], $methods) !== [], 'card' => in_array(VerificationMethod::MembershipCardPrefix->value, $methods, true), 'hashed_list' => in_array(VerificationMethod::HashedEmployeeList->value, $methods, true), 'promo_code' => in_array(VerificationMethod::PromoCode->value, $methods, true), 'email_domains' => in_array(VerificationMethod::WorkEmailOtp->value, $methods, true) ? array_map(static fn(string $domain): string => '@' . ltrim($domain, '@'), $this->allowed_email_domains ?? []) : []]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->access->withConvention()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/public/conventions/{slug}/logo`

- **Route Name**: `corporate-conventions.public.logo`
- **Action**: `Modules\CorporateConventions\Http\Controllers\PublicConventionController@logo`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1,conventions_public`

#### Parametri di Route e Query String
- **Route Params**: `slug`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->access->withConvention()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($path === null || !$disk->exists($path))`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/public/conventions/{slug}/request-otp`

- **Route Name**: `corporate-conventions.public.request-otp`
- **Action**: `Modules\CorporateConventions\Http\Controllers\PublicConventionController@requestOtp`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1,conventions_public`, `Illuminate\Routing\Middleware\ThrottleRequests:5,1,conventions_request_otp`

#### Parametri di Route e Query String
- **Route Params**: `slug`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CorporateConventions\Http\Requests\PublicConventionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return match (true) {
    $this->routeIs('corporate-conventions.public.request-otp') => ['email' => ['required', 'email:rfc', 'max:190']],
    $this->routeIs('corporate-conventions.public.verify-otp') => ['email' => ['required', 'email:rfc', 'max:190'], 'code' => ['required', 'digits:6'], 'full_name' => ['required', 'string', 'min:2', 'max:160']],
    $this->routeIs('corporate-conventions.public.verify-identifier') => ['identifier' => ['required', 'string', 'min:3', 'max:120'], 'full_name' => ['required', 'string', 'min:2', 'max:160'], 'email' => ['sometimes', 'nullable', 'email:rfc', 'max:190']],
    default => ['full_name' => ['required', 'string', 'min:2', 'max:160'], 'relationship' => ['required', Rule::in([Relationship::Spouse->value, Relationship::Child->value, Relationship::Parent->value])]],
};`
- **FormRequest**: `Modules\CorporateConventions\Application\Commands\RequestWorkEmailOtpHandler`

#### Response Schema (Status: 200, 404, 422)
- **Inline Response**: `successResponse(['expires_at' => $challenge->expires_at->toIso8601String(), 'ttl_minutes' => (int) config('corporate_conventions.otp.ttl_minutes')], $this->message('otp_sent'), 202)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->access->withConvention()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/public/conventions/{slug}/verify-identifier`

- **Route Name**: `corporate-conventions.public.verify-identifier`
- **Action**: `Modules\CorporateConventions\Http\Controllers\PublicConventionController@verifyIdentifier`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1,conventions_public`, `Illuminate\Routing\Middleware\ThrottleRequests:10,1,conventions_verify_identifier`

#### Parametri di Route e Query String
- **Route Params**: `slug`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CorporateConventions\Http\Requests\PublicConventionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return match (true) {
    $this->routeIs('corporate-conventions.public.request-otp') => ['email' => ['required', 'email:rfc', 'max:190']],
    $this->routeIs('corporate-conventions.public.verify-otp') => ['email' => ['required', 'email:rfc', 'max:190'], 'code' => ['required', 'digits:6'], 'full_name' => ['required', 'string', 'min:2', 'max:160']],
    $this->routeIs('corporate-conventions.public.verify-identifier') => ['identifier' => ['required', 'string', 'min:3', 'max:120'], 'full_name' => ['required', 'string', 'min:2', 'max:160'], 'email' => ['sometimes', 'nullable', 'email:rfc', 'max:190']],
    default => ['full_name' => ['required', 'string', 'min:2', 'max:160'], 'relationship' => ['required', Rule::in([Relationship::Spouse->value, Relationship::Child->value, Relationship::Parent->value])]],
};`

#### Response Schema (Status: 200, 404, 422)
- **JsonResource**: `Modules\CorporateConventions\Http\Resources\PassResource`
  - `wallet_pass_id`: `$this->wallet_pass_id`
  - `full_name`: `$this->full_name`
  - `beneficiary_type`: `$this->beneficiary_type->value`
  - `relationship`: `$this->relationship->value`
  - `status`: `$this->status->value`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `qr_payload`: `$this->qr_payload`
  - `convention`: `['name' => $convention->name, 'partner_company_name' => $convention->partner_company_name, 'primary_color' => $convention->primary_color, 'allow_family_members' => $convention->allow_family_members, 'max_family_members' => $convention->max_family_members]`
  - `qr_svg_url`: `$base . '/qr.svg'`
  - `qr_png_url`: `$base . '/qr.png'`
  - `apple_wallet_url`: `$wallets->appleAvailable() ? $base . '/apple.pkpass' : null`
  - `google_wallet_url`: `$wallets->googleSaveUrl($this->resource, $convention)`
  - `family_members`: `$members->map(static fn(ConventionBeneficiaryEnrollment $member): array => ['wallet_pass_id' => $member->wallet_pass_id, 'full_name' => $member->full_name, 'relationship' => $member->relationship->value, 'status' => $member->status->value])->values()->all()`
  - `can_add_family_member`: `$this->parent_enrollment_id === null && $convention->allow_family_members && $members->where('status', '!=', 'REVOKED')->count() < $convention->max_family_members`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['convention', 'familyMembers']`
- **Service / Action Calls**: `$this->access->withConvention()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/public/conventions/{slug}/verify-otp`

- **Route Name**: `corporate-conventions.public.verify-otp`
- **Action**: `Modules\CorporateConventions\Http\Controllers\PublicConventionController@verifyOtp`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1,conventions_public`, `Illuminate\Routing\Middleware\ThrottleRequests:10,1,conventions_verify_otp`

#### Parametri di Route e Query String
- **Route Params**: `slug`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CorporateConventions\Http\Requests\PublicConventionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return match (true) {
    $this->routeIs('corporate-conventions.public.request-otp') => ['email' => ['required', 'email:rfc', 'max:190']],
    $this->routeIs('corporate-conventions.public.verify-otp') => ['email' => ['required', 'email:rfc', 'max:190'], 'code' => ['required', 'digits:6'], 'full_name' => ['required', 'string', 'min:2', 'max:160']],
    $this->routeIs('corporate-conventions.public.verify-identifier') => ['identifier' => ['required', 'string', 'min:3', 'max:120'], 'full_name' => ['required', 'string', 'min:2', 'max:160'], 'email' => ['sometimes', 'nullable', 'email:rfc', 'max:190']],
    default => ['full_name' => ['required', 'string', 'min:2', 'max:160'], 'relationship' => ['required', Rule::in([Relationship::Spouse->value, Relationship::Child->value, Relationship::Parent->value])]],
};`

#### Response Schema (Status: 200, 201, 404, 422)
- **JsonResource**: `Modules\CorporateConventions\Http\Resources\PassResource`
  - `wallet_pass_id`: `$this->wallet_pass_id`
  - `full_name`: `$this->full_name`
  - `beneficiary_type`: `$this->beneficiary_type->value`
  - `relationship`: `$this->relationship->value`
  - `status`: `$this->status->value`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `qr_payload`: `$this->qr_payload`
  - `convention`: `['name' => $convention->name, 'partner_company_name' => $convention->partner_company_name, 'primary_color' => $convention->primary_color, 'allow_family_members' => $convention->allow_family_members, 'max_family_members' => $convention->max_family_members]`
  - `qr_svg_url`: `$base . '/qr.svg'`
  - `qr_png_url`: `$base . '/qr.png'`
  - `apple_wallet_url`: `$wallets->appleAvailable() ? $base . '/apple.pkpass' : null`
  - `google_wallet_url`: `$wallets->googleSaveUrl($this->resource, $convention)`
  - `family_members`: `$members->map(static fn(ConventionBeneficiaryEnrollment $member): array => ['wallet_pass_id' => $member->wallet_pass_id, 'full_name' => $member->full_name, 'relationship' => $member->relationship->value, 'status' => $member->status->value])->values()->all()`
  - `can_add_family_member`: `$this->parent_enrollment_id === null && $convention->allow_family_members && $members->where('status', '!=', 'REVOKED')->count() < $convention->max_family_members`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['convention', 'familyMembers']`
- **Service / Action Calls**: `$this->access->withConvention()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/corporate-conventions`

- **Route Name**: `corporate-conventions.conventions.index`
- **Action**: `Modules\CorporateConventions\Http\Controllers\ConventionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CorporateConventions\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:120']`
    - `country_code`: `['sometimes', Rule::in(['IT', 'CH'])]`
    - `partner_type`: `['sometimes', Rule::in(PartnerType::values())]`
    - `convention_id`: `['sometimes', 'uuid']`
    - `status`: `['sometimes', Rule::in([...ConventionStatus::values(), ...EnrollmentStatus::values(), ...SplitBillingStatus::values(), ...ReimbursementStatus::values()])]`
    - `provider`: `['sometimes', Rule::in(WelfareProvider::values())]`
    - `jurisdiction`: `['sometimes', Rule::in(WelfareJurisdiction::values())]`
    - `batch`: `['sometimes', 'string', 'max:80']`
    - `from`: `['sometimes', 'date']`
    - `to`: `['sometimes', 'date', 'after_or_equal:from']`
    - `per_page`: `['sometimes', 'integer', 'between:1,100']`
    - `page`: `['sometimes', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->conventions->query()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/corporate-conventions`

- **Route Name**: `corporate-conventions.conventions.store`
- **Action**: `Modules\CorporateConventions\Http\Controllers\ConventionController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CorporateConventions\Http\Requests\SaveConventionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:40', $this->tenantUnique('sales_partner_conventions')->ignore($this->route('id'))]`
    - `slug`: `['sometimes', 'nullable', 'string', 'max:120', 'regex:/^[a-z0-9]+(?:-[a-z0-9]+)*$/']`
    - `name`: `[$required, 'string', 'max:160']`
    - `partner_company_name`: `[$required, 'string', 'max:160']`
    - `partner_vat_number`: `['nullable', 'string', 'max:20', 'regex:/^(IT)?\d{11}$/']`
    - `partner_uid_number`: `['nullable', 'string', 'max:20', 'regex:/^CHE-?\d{3}\.?\d{3}\.?\d{3}(\s?(MWST|TVA|IVA))?$/i']`
    - `partner_type`: `[$required, Rule::in(PartnerType::values())]`
    - `country_code`: `[$required, Rule::in(['IT', 'CH'])]`
    - `currency`: `[$required, Rule::in(['EUR', 'CHF'])]`
    - `valid_from`: `[$required, 'date']`
    - `valid_to`: `['nullable', 'date', 'after_or_equal:valid_from']`
    - `eligible_population`: `['nullable', 'integer', 'min:1', 'max:10000000']`
    - `hr_contact_name`: `['nullable', 'string', 'max:160']`
    - `hr_contact_email`: `['nullable', 'email', 'max:190']`
    - `hr_contact_phone`: `['nullable', 'string', 'max:40']`
    - `verification_methods`: `['sometimes', 'array', 'max:4']`
    - `verification_methods.*`: `['string', 'distinct', Rule::in(VerificationMethod::values())]`
    - `allowed_email_domains`: `['sometimes', 'nullable', 'array', 'max:50']`
    - `allowed_email_domains.*`: `['string', 'distinct', 'max:120', 'regex:/^@?[a-z0-9]([a-z0-9-]*[a-z0-9])?(\.[a-z0-9]([a-z0-9-]*[a-z0-9])?)+$/i']`
    - `card_number_prefix`: `['nullable', 'string', 'max:40']`
    - `card_number_regex`: `['nullable', 'string', 'max:190']`
    - `static_convention_code`: `['nullable', 'string', 'min:4', 'max:60']`
    - `allow_family_members`: `['sometimes', 'boolean']`
    - `max_family_members`: `['sometimes', 'integer', 'between:0,20']`
    - `annual_spending_cap_per_beneficiary`: `['nullable', 'numeric', 'min:0', 'max:9999999999']`
    - `employer_subsidy_enabled`: `['sometimes', 'boolean']`
    - `employer_subsidy_type`: `['nullable', Rule::in(SubsidyType::values())]`
    - `employer_subsidy_value`: `['nullable', 'numeric', 'min:0', 'max:9999999999']`
    - `employer_subsidy_annual_cap`: `['nullable', 'numeric', 'min:0', 'max:9999999999']`
    - `subsidy_purpose`: `['sometimes', Rule::in(SubsidyPurpose::values())]`
    - `split_billing_anonymized`: `['sometimes', 'boolean']`
    - `billing_cycle`: `['sometimes', Rule::in(BillingCycle::values())]`
    - `primary_color`: `['nullable', 'string', 'regex:/^#[0-9a-fA-F]{6}$/']`
    - `welcome_message_key`: `['nullable', 'string', 'max:120', 'regex:/^[A-Za-z0-9_.]+$/']`
    - `discount_rules`: `['sometimes', 'array', 'max:100']`
    - `discount_rules.*.priority`: `['sometimes', 'integer', 'between:1,65000']`
    - `discount_rules.*.rule_type`: `['required', Rule::in(RuleType::values())]`
    - `discount_rules.*.target_price_list_id`: `['nullable', 'uuid', $this->tenantExists('price_lists')]`
    - `discount_rules.*.target_category_id`: `['nullable', 'uuid', Rule::exists('product_categories', 'id')->where('tenant_id', $this->tenantId())]`
    - `discount_rules.*.discount_percentage`: `['required', 'numeric', 'between:0,100']`
    - `discount_rules.*.exclude_promotional_items`: `['sometimes', 'boolean']`
    - `discount_rules.*.cumulative_with_other_discounts`: `['sometimes', 'boolean']`
    - `discount_rules.*.min_cart_amount`: `['nullable', 'numeric', 'min:0', 'max:9999999999']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\CorporateConventions\Http\Resources\ConventionResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `slug`: `$this->slug`
  - `landing_path`: `'/convenzioni/' . $this->slug`
  - `name`: `$this->name`
  - `partner_company_name`: `$this->partner_company_name`
  - `partner_vat_number`: `$this->partner_vat_number`
  - `partner_uid_number`: `$this->partner_uid_number`
  - `partner_contact_id`: `$this->partner_contact_id`
  - `partner_type`: `$this->partner_type->value`
  - `country_code`: `$this->country_code`
  - `currency`: `$this->currency`
  - `valid_from`: `$this->valid_from->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `status`: `$this->status->value`
  - `eligible_population`: `$this->eligible_population`
  - `hr_contact_name`: `$this->hr_contact_name`
  - `hr_contact_email`: `$this->hr_contact_email`
  - `hr_contact_phone`: `$this->hr_contact_phone`
  - `has_contract_document`: `$this->contract_document_path !== null`
  - `verification_methods`: `$this->verification_methods ?? []`
  - `allowed_email_domains`: `$this->allowed_email_domains ?? []`
  - `card_number_prefix`: `$this->card_number_prefix`
  - `card_number_regex`: `$this->card_number_regex`
  - `static_convention_code`: `$this->static_convention_code`
  - `allow_family_members`: `$this->allow_family_members`
  - `max_family_members`: `$this->max_family_members`
  - `annual_spending_cap_per_beneficiary`: `$this->annual_spending_cap_per_beneficiary`
  - `employer_subsidy_enabled`: `$this->employer_subsidy_enabled`
  - `employer_subsidy_type`: `$this->employer_subsidy_type?->value`
  - `employer_subsidy_value`: `$this->employer_subsidy_value`
  - `employer_subsidy_annual_cap`: `$this->employer_subsidy_annual_cap`
  - `subsidy_purpose`: `$this->subsidy_purpose->value`
  - `split_billing_anonymized`: `$this->split_billing_anonymized`
  - `billing_cycle`: `$this->billing_cycle->value`
  - `has_logo`: `$this->logo_path !== null`
  - `primary_color`: `$this->primary_color`
  - `welcome_message_key`: `$this->welcome_message_key`
  - `enrolled_employees_count`: `$this->whenCounted('enrolled_employees_count')`
  - `enrolled_family_count`: `$this->whenCounted('enrolled_family_count')`
  - `discount_rules`: `$this->whenLoaded('discountRules', fn(): array => $this->discountRules->map(static fn(ConventionDiscountRule $rule): array => ['id' => $rule->id, 'priority' => $rule->priority, 'rule_type' => $rule->rule_type->value, 'target_price_list_id' => $rule->target_price_list_id, 'target_category_id' => $rule->target_category_id, 'discount_percentage' => $rule->discount_percentage, 'exclude_promotional_items' => $rule->exclude_promotional_items, 'cumulative_with_other_discounts' => $rule->cumulative_with_other_discounts, 'min_cart_amount' => $rule->min_cart_amount])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/corporate-conventions/analytics/roi`

- **Route Name**: `corporate-conventions.analytics.roi`
- **Action**: `Modules\CorporateConventions\Http\Controllers\AnalyticsController@roi`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CorporateConventions\Http\Requests\AnalyticsFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['sometimes', 'nullable', 'date']`
    - `to`: `['sometimes', 'nullable', 'date', 'after_or_equal:from']`
    - `currency`: `['sometimes', 'nullable', Rule::in(['EUR', 'CHF'])]`
    - `country_code`: `['sometimes', 'nullable', Rule::in(['IT', 'CH'])]`
    - `convention_id`: `['sometimes', 'nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new GetCorporateConventionsRoiAnalyticsQuery($request->validated())), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/corporate-conventions/analytics/roi/export`

- **Route Name**: `corporate-conventions.analytics.roi.export`
- **Action**: `Modules\CorporateConventions\Http\Controllers\AnalyticsController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CorporateConventions\Http\Requests\AnalyticsFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['sometimes', 'nullable', 'date']`
    - `to`: `['sometimes', 'nullable', 'date', 'after_or_equal:from']`
    - `currency`: `['sometimes', 'nullable', Rule::in(['EUR', 'CHF'])]`
    - `country_code`: `['sometimes', 'nullable', Rule::in(['IT', 'CH'])]`
    - `convention_id`: `['sometimes', 'nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/corporate-conventions/enrollments`

- **Route Name**: `corporate-conventions.enrollments.index`
- **Action**: `Modules\CorporateConventions\Http\Controllers\EnrollmentController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `convention_id`
  - `status`
  - `q`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CorporateConventions\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:120']`
    - `country_code`: `['sometimes', Rule::in(['IT', 'CH'])]`
    - `partner_type`: `['sometimes', Rule::in(PartnerType::values())]`
    - `convention_id`: `['sometimes', 'uuid']`
    - `status`: `['sometimes', Rule::in([...ConventionStatus::values(), ...EnrollmentStatus::values(), ...SplitBillingStatus::values(), ...ReimbursementStatus::values()])]`
    - `provider`: `['sometimes', Rule::in(WelfareProvider::values())]`
    - `jurisdiction`: `['sometimes', Rule::in(WelfareJurisdiction::values())]`
    - `batch`: `['sometimes', 'string', 'max:80']`
    - `from`: `['sometimes', 'date']`
    - `to`: `['sometimes', 'date', 'after_or_equal:from']`
    - `per_page`: `['sometimes', 'integer', 'between:1,100']`
    - `page`: `['sometimes', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'convention:id,name,currency,annual_spending_cap_per_beneficiary,employer_subsidy_annual_cap'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/corporate-conventions/enrollments/verify`

- **Route Name**: `corporate-conventions.enrollments.verify`
- **Action**: `Modules\CorporateConventions\Http\Controllers\EnrollmentController@verify`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CorporateConventions\Http\Requests\VerifyIdentifierRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `identifier`: `['required', 'string', 'max:190']`
    - `convention_id`: `['sometimes', 'nullable', 'uuid', Rule::exists('sales_partner_conventions', 'id')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')]`
    - `full_name`: `['sometimes', 'nullable', 'string', 'max:160']`
    - `email`: `['sometimes', 'nullable', 'email', 'max:190']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\CorporateConventions\Http\Resources\EnrollmentResource`
  - `id`: `$this->id`
  - `convention_id`: `$this->convention_id`
  - `convention_name`: `$convention?->name`
  - `currency`: `$convention?->currency`
  - `customer_id`: `$this->customer_id`
  - `beneficiary_type`: `$this->beneficiary_type->value`
  - `parent_enrollment_id`: `$this->parent_enrollment_id`
  - `relationship`: `$this->relationship->value`
  - `full_name`: `$this->full_name`
  - `verified_email`: `$this->verified_email`
  - `membership_card_number`: `$this->membership_card_number`
  - `verification_method`: `$this->verification_method->value`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `status`: `$this->status->value`
  - `wallet_pass_id`: `$this->wallet_pass_id`
  - `qr_payload`: `$this->qr_payload`
  - `annual_used_amount`: `$balance->usedAmount`
  - `annual_used_subsidy`: `$balance->usedSubsidy`
  - `annual_spending_cap`: `$cap`
  - `annual_cap_remaining`: `$cap === null ? null : number_format(max(0.0, (float) $cap - (float) $balance->usedAmount), 2, '.', '')`
  - `employer_subsidy_cap_remaining`: `$subsidyCap === null ? null : number_format(max(0.0, (float) $subsidyCap - (float) $balance->usedSubsidy), 2, '.', '')`
  - `family_members`: `$this->whenLoaded('familyMembers', fn() => self::collection($this->familyMembers))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['convention', 'familyMembers']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/corporate-conventions/enrollments/{id}`

- **Route Name**: `corporate-conventions.enrollments.show`
- **Action**: `Modules\CorporateConventions\Http\Controllers\EnrollmentController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CorporateConventions\Http\Resources\EnrollmentResource`
  - `id`: `$this->id`
  - `convention_id`: `$this->convention_id`
  - `convention_name`: `$convention?->name`
  - `currency`: `$convention?->currency`
  - `customer_id`: `$this->customer_id`
  - `beneficiary_type`: `$this->beneficiary_type->value`
  - `parent_enrollment_id`: `$this->parent_enrollment_id`
  - `relationship`: `$this->relationship->value`
  - `full_name`: `$this->full_name`
  - `verified_email`: `$this->verified_email`
  - `membership_card_number`: `$this->membership_card_number`
  - `verification_method`: `$this->verification_method->value`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `status`: `$this->status->value`
  - `wallet_pass_id`: `$this->wallet_pass_id`
  - `qr_payload`: `$this->qr_payload`
  - `annual_used_amount`: `$balance->usedAmount`
  - `annual_used_subsidy`: `$balance->usedSubsidy`
  - `annual_spending_cap`: `$cap`
  - `annual_cap_remaining`: `$cap === null ? null : number_format(max(0.0, (float) $cap - (float) $balance->usedAmount), 2, '.', '')`
  - `employer_subsidy_cap_remaining`: `$subsidyCap === null ? null : number_format(max(0.0, (float) $subsidyCap - (float) $balance->usedSubsidy), 2, '.', '')`
  - `family_members`: `$this->whenLoaded('familyMembers', fn() => self::collection($this->familyMembers))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['convention', 'familyMembers']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/corporate-conventions/enrollments/{id}/family-members`

- **Route Name**: `corporate-conventions.enrollments.family`
- **Action**: `Modules\CorporateConventions\Http\Controllers\EnrollmentController@addFamilyMember`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CorporateConventions\Http\Requests\FamilyMemberRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `full_name`: `['required', 'string', 'min:2', 'max:160']`
    - `relationship`: `['required', Rule::in([Relationship::Spouse->value, Relationship::Child->value, Relationship::Parent->value])]`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\CorporateConventions\Http\Resources\EnrollmentResource`
  - `id`: `$this->id`
  - `convention_id`: `$this->convention_id`
  - `convention_name`: `$convention?->name`
  - `currency`: `$convention?->currency`
  - `customer_id`: `$this->customer_id`
  - `beneficiary_type`: `$this->beneficiary_type->value`
  - `parent_enrollment_id`: `$this->parent_enrollment_id`
  - `relationship`: `$this->relationship->value`
  - `full_name`: `$this->full_name`
  - `verified_email`: `$this->verified_email`
  - `membership_card_number`: `$this->membership_card_number`
  - `verification_method`: `$this->verification_method->value`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `status`: `$this->status->value`
  - `wallet_pass_id`: `$this->wallet_pass_id`
  - `qr_payload`: `$this->qr_payload`
  - `annual_used_amount`: `$balance->usedAmount`
  - `annual_used_subsidy`: `$balance->usedSubsidy`
  - `annual_spending_cap`: `$cap`
  - `annual_cap_remaining`: `$cap === null ? null : number_format(max(0.0, (float) $cap - (float) $balance->usedAmount), 2, '.', '')`
  - `employer_subsidy_cap_remaining`: `$subsidyCap === null ? null : number_format(max(0.0, (float) $subsidyCap - (float) $balance->usedSubsidy), 2, '.', '')`
  - `family_members`: `$this->whenLoaded('familyMembers', fn() => self::collection($this->familyMembers))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'convention'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/corporate-conventions/enrollments/{id}/qr`

- **Route Name**: `corporate-conventions.enrollments.qr`
- **Action**: `Modules\CorporateConventions\Http\Controllers\EnrollmentController@qr`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions`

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

### `POST /api/v1/sales/corporate-conventions/enrollments/{id}/revoke`

- **Route Name**: `corporate-conventions.enrollments.revoke`
- **Action**: `Modules\CorporateConventions\Http\Controllers\EnrollmentController@revoke`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CorporateConventions\Http\Resources\EnrollmentResource`
  - `id`: `$this->id`
  - `convention_id`: `$this->convention_id`
  - `convention_name`: `$convention?->name`
  - `currency`: `$convention?->currency`
  - `customer_id`: `$this->customer_id`
  - `beneficiary_type`: `$this->beneficiary_type->value`
  - `parent_enrollment_id`: `$this->parent_enrollment_id`
  - `relationship`: `$this->relationship->value`
  - `full_name`: `$this->full_name`
  - `verified_email`: `$this->verified_email`
  - `membership_card_number`: `$this->membership_card_number`
  - `verification_method`: `$this->verification_method->value`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `status`: `$this->status->value`
  - `wallet_pass_id`: `$this->wallet_pass_id`
  - `qr_payload`: `$this->qr_payload`
  - `annual_used_amount`: `$balance->usedAmount`
  - `annual_used_subsidy`: `$balance->usedSubsidy`
  - `annual_spending_cap`: `$cap`
  - `annual_cap_remaining`: `$cap === null ? null : number_format(max(0.0, (float) $cap - (float) $balance->usedAmount), 2, '.', '')`
  - `employer_subsidy_cap_remaining`: `$subsidyCap === null ? null : number_format(max(0.0, (float) $subsidyCap - (float) $balance->usedSubsidy), 2, '.', '')`
  - `family_members`: `$this->whenLoaded('familyMembers', fn() => self::collection($this->familyMembers))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'convention'`
- **Service / Action Calls**: `$this->enrollments->revoke()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/corporate-conventions/lookups`

- **Route Name**: `corporate-conventions.lookups`
- **Action**: `Modules\CorporateConventions\Http\Controllers\LookupController@lookups`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['partner_types' => PartnerType::values(), 'convention_statuses' => ConventionStatus::values(), 'verification_methods' => VerificationMethod::values(), 'rule_types' => RuleType::values(), 'subsidy_types' => SubsidyType::values(), 'subsidy_purposes' => SubsidyPurpose::values(), 'billing_cycles' => BillingCycle::values(), 'relationships' => [Relationship::Spouse->value, Relationship::Child->value, Relationship::Parent->value], 'enrollment_statuses' => EnrollmentStatus::values(), 'split_billing_statuses' => SplitBillingStatus::values(), 'reimbursement_statuses' => ReimbursementStatus::values()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/corporate-conventions/pos/checkout`

- **Route Name**: `corporate-conventions.pos.checkout`
- **Action**: `Modules\CorporateConventions\Http\Controllers\PosController@checkout`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CorporateConventions\Http\Requests\CartRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `identifier`: `[$checkout ? 'sometimes' : 'required', 'string', 'max:190']`
    - `enrollment_id`: `[$checkout ? 'required' : 'sometimes', 'uuid', Rule::exists('sales_convention_enrollments', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `convention_id`: `['sometimes', 'nullable', 'uuid', Rule::exists('sales_partner_conventions', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `currency`: `['sometimes', 'nullable', Rule::in(['EUR', 'CHF'])]`
    - `lines`: `['required', 'array', 'min:1', 'max:500']`
    - `lines.*.line_id`: `['sometimes', 'string', 'max:60', 'distinct']`
    - `lines.*.product_id`: `['sometimes', 'nullable', 'uuid']`
    - `lines.*.quantity`: `['required', 'numeric', 'gt:0', 'max:1000000']`
    - `lines.*.unit_price`: `['required_without:lines.*.product_id', 'nullable', 'numeric', 'min:0']`
    - `lines.*.unit_cost`: `['sometimes', 'nullable', 'numeric', 'min:0']`
    - `lines.*.category_id`: `['sometimes', 'nullable', 'uuid']`
    - `lines.*.is_promotional`: `['sometimes', 'boolean']`
    - `lines.*.existing_discount_percent`: `['sometimes', 'numeric', 'between:0,100']`
    - `source_document_type`: `[$checkout ? 'required' : 'prohibited', Rule::in(SourceDocumentType::values())]`
    - `source_document_id`: `[$checkout ? 'required' : 'prohibited', 'uuid']`
    - `employee_document_id`: `['sometimes', 'nullable', 'uuid']`
    - `transaction_date`: `['sometimes', 'nullable', 'date']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\CorporateConventions\Http\Resources\SplitBillingResource`
  - `id`: `$this->id`
  - `convention_id`: `$this->convention_id`
  - `convention_name`: `$this->whenLoaded('convention', fn(): ?string => $this->convention?->name)`
  - `enrollment_id`: `$this->enrollment_id`
  - `beneficiary_name`: `$this->whenLoaded('enrollment', fn(): ?string => $this->enrollment?->full_name)`
  - `source_document_type`: `$this->source_document_type->value`
  - `source_document_id`: `$this->source_document_id`
  - `transaction_date`: `$this->transaction_date->toDateString()`
  - `currency`: `$this->currency`
  - `total_gross_amount`: `$this->total_gross_amount`
  - `convention_discount_amount`: `$this->convention_discount_amount`
  - `employer_subsidy_amount`: `$this->employer_subsidy_amount`
  - `employee_paid_amount`: `$this->employee_paid_amount`
  - `employee_document_id`: `$this->employee_document_id`
  - `b2b_consolidated_invoice_id`: `$this->b2b_consolidated_invoice_id`
  - `billing_status`: `$this->billing_status->value`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/corporate-conventions/pos/pricing`

- **Route Name**: `corporate-conventions.pos.pricing`
- **Action**: `Modules\CorporateConventions\Http\Controllers\PosController@pricing`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CorporateConventions\Http\Requests\CartRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `identifier`: `[$checkout ? 'sometimes' : 'required', 'string', 'max:190']`
    - `enrollment_id`: `[$checkout ? 'required' : 'sometimes', 'uuid', Rule::exists('sales_convention_enrollments', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `convention_id`: `['sometimes', 'nullable', 'uuid', Rule::exists('sales_partner_conventions', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `currency`: `['sometimes', 'nullable', Rule::in(['EUR', 'CHF'])]`
    - `lines`: `['required', 'array', 'min:1', 'max:500']`
    - `lines.*.line_id`: `['sometimes', 'string', 'max:60', 'distinct']`
    - `lines.*.product_id`: `['sometimes', 'nullable', 'uuid']`
    - `lines.*.quantity`: `['required', 'numeric', 'gt:0', 'max:1000000']`
    - `lines.*.unit_price`: `['required_without:lines.*.product_id', 'nullable', 'numeric', 'min:0']`
    - `lines.*.unit_cost`: `['sometimes', 'nullable', 'numeric', 'min:0']`
    - `lines.*.category_id`: `['sometimes', 'nullable', 'uuid']`
    - `lines.*.is_promotional`: `['sometimes', 'boolean']`
    - `lines.*.existing_discount_percent`: `['sometimes', 'numeric', 'between:0,100']`
    - `source_document_type`: `[$checkout ? 'required' : 'prohibited', Rule::in(SourceDocumentType::values())]`
    - `source_document_id`: `[$checkout ? 'required' : 'prohibited', 'uuid']`
    - `employee_document_id`: `['sometimes', 'nullable', 'uuid']`
    - `transaction_date`: `['sometimes', 'nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\CorporateConventions\Http\Resources\EnrollmentResource`
  - `id`: `$this->id`
  - `convention_id`: `$this->convention_id`
  - `convention_name`: `$convention?->name`
  - `currency`: `$convention?->currency`
  - `customer_id`: `$this->customer_id`
  - `beneficiary_type`: `$this->beneficiary_type->value`
  - `parent_enrollment_id`: `$this->parent_enrollment_id`
  - `relationship`: `$this->relationship->value`
  - `full_name`: `$this->full_name`
  - `verified_email`: `$this->verified_email`
  - `membership_card_number`: `$this->membership_card_number`
  - `verification_method`: `$this->verification_method->value`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `status`: `$this->status->value`
  - `wallet_pass_id`: `$this->wallet_pass_id`
  - `qr_payload`: `$this->qr_payload`
  - `annual_used_amount`: `$balance->usedAmount`
  - `annual_used_subsidy`: `$balance->usedSubsidy`
  - `annual_spending_cap`: `$cap`
  - `annual_cap_remaining`: `$cap === null ? null : number_format(max(0.0, (float) $cap - (float) $balance->usedAmount), 2, '.', '')`
  - `employer_subsidy_cap_remaining`: `$subsidyCap === null ? null : number_format(max(0.0, (float) $subsidyCap - (float) $balance->usedSubsidy), 2, '.', '')`
  - `family_members`: `$this->whenLoaded('familyMembers', fn() => self::collection($this->familyMembers))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'convention'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/corporate-conventions/{id}`

- **Route Name**: `corporate-conventions.conventions.show`
- **Action**: `Modules\CorporateConventions\Http\Controllers\ConventionController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CorporateConventions\Http\Resources\ConventionResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `slug`: `$this->slug`
  - `landing_path`: `'/convenzioni/' . $this->slug`
  - `name`: `$this->name`
  - `partner_company_name`: `$this->partner_company_name`
  - `partner_vat_number`: `$this->partner_vat_number`
  - `partner_uid_number`: `$this->partner_uid_number`
  - `partner_contact_id`: `$this->partner_contact_id`
  - `partner_type`: `$this->partner_type->value`
  - `country_code`: `$this->country_code`
  - `currency`: `$this->currency`
  - `valid_from`: `$this->valid_from->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `status`: `$this->status->value`
  - `eligible_population`: `$this->eligible_population`
  - `hr_contact_name`: `$this->hr_contact_name`
  - `hr_contact_email`: `$this->hr_contact_email`
  - `hr_contact_phone`: `$this->hr_contact_phone`
  - `has_contract_document`: `$this->contract_document_path !== null`
  - `verification_methods`: `$this->verification_methods ?? []`
  - `allowed_email_domains`: `$this->allowed_email_domains ?? []`
  - `card_number_prefix`: `$this->card_number_prefix`
  - `card_number_regex`: `$this->card_number_regex`
  - `static_convention_code`: `$this->static_convention_code`
  - `allow_family_members`: `$this->allow_family_members`
  - `max_family_members`: `$this->max_family_members`
  - `annual_spending_cap_per_beneficiary`: `$this->annual_spending_cap_per_beneficiary`
  - `employer_subsidy_enabled`: `$this->employer_subsidy_enabled`
  - `employer_subsidy_type`: `$this->employer_subsidy_type?->value`
  - `employer_subsidy_value`: `$this->employer_subsidy_value`
  - `employer_subsidy_annual_cap`: `$this->employer_subsidy_annual_cap`
  - `subsidy_purpose`: `$this->subsidy_purpose->value`
  - `split_billing_anonymized`: `$this->split_billing_anonymized`
  - `billing_cycle`: `$this->billing_cycle->value`
  - `has_logo`: `$this->logo_path !== null`
  - `primary_color`: `$this->primary_color`
  - `welcome_message_key`: `$this->welcome_message_key`
  - `enrolled_employees_count`: `$this->whenCounted('enrolled_employees_count')`
  - `enrolled_family_count`: `$this->whenCounted('enrolled_family_count')`
  - `discount_rules`: `$this->whenLoaded('discountRules', fn(): array => $this->discountRules->map(static fn(ConventionDiscountRule $rule): array => ['id' => $rule->id, 'priority' => $rule->priority, 'rule_type' => $rule->rule_type->value, 'target_price_list_id' => $rule->target_price_list_id, 'target_category_id' => $rule->target_category_id, 'discount_percentage' => $rule->discount_percentage, 'exclude_promotional_items' => $rule->exclude_promotional_items, 'cumulative_with_other_discounts' => $rule->cumulative_with_other_discounts, 'min_cart_amount' => $rule->min_cart_amount])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'discountRules'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/sales/corporate-conventions/{id}`

- **Route Name**: `corporate-conventions.conventions.update`
- **Action**: `Modules\CorporateConventions\Http\Controllers\ConventionController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CorporateConventions\Http\Requests\SaveConventionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:40', $this->tenantUnique('sales_partner_conventions')->ignore($this->route('id'))]`
    - `slug`: `['sometimes', 'nullable', 'string', 'max:120', 'regex:/^[a-z0-9]+(?:-[a-z0-9]+)*$/']`
    - `name`: `[$required, 'string', 'max:160']`
    - `partner_company_name`: `[$required, 'string', 'max:160']`
    - `partner_vat_number`: `['nullable', 'string', 'max:20', 'regex:/^(IT)?\d{11}$/']`
    - `partner_uid_number`: `['nullable', 'string', 'max:20', 'regex:/^CHE-?\d{3}\.?\d{3}\.?\d{3}(\s?(MWST|TVA|IVA))?$/i']`
    - `partner_type`: `[$required, Rule::in(PartnerType::values())]`
    - `country_code`: `[$required, Rule::in(['IT', 'CH'])]`
    - `currency`: `[$required, Rule::in(['EUR', 'CHF'])]`
    - `valid_from`: `[$required, 'date']`
    - `valid_to`: `['nullable', 'date', 'after_or_equal:valid_from']`
    - `eligible_population`: `['nullable', 'integer', 'min:1', 'max:10000000']`
    - `hr_contact_name`: `['nullable', 'string', 'max:160']`
    - `hr_contact_email`: `['nullable', 'email', 'max:190']`
    - `hr_contact_phone`: `['nullable', 'string', 'max:40']`
    - `verification_methods`: `['sometimes', 'array', 'max:4']`
    - `verification_methods.*`: `['string', 'distinct', Rule::in(VerificationMethod::values())]`
    - `allowed_email_domains`: `['sometimes', 'nullable', 'array', 'max:50']`
    - `allowed_email_domains.*`: `['string', 'distinct', 'max:120', 'regex:/^@?[a-z0-9]([a-z0-9-]*[a-z0-9])?(\.[a-z0-9]([a-z0-9-]*[a-z0-9])?)+$/i']`
    - `card_number_prefix`: `['nullable', 'string', 'max:40']`
    - `card_number_regex`: `['nullable', 'string', 'max:190']`
    - `static_convention_code`: `['nullable', 'string', 'min:4', 'max:60']`
    - `allow_family_members`: `['sometimes', 'boolean']`
    - `max_family_members`: `['sometimes', 'integer', 'between:0,20']`
    - `annual_spending_cap_per_beneficiary`: `['nullable', 'numeric', 'min:0', 'max:9999999999']`
    - `employer_subsidy_enabled`: `['sometimes', 'boolean']`
    - `employer_subsidy_type`: `['nullable', Rule::in(SubsidyType::values())]`
    - `employer_subsidy_value`: `['nullable', 'numeric', 'min:0', 'max:9999999999']`
    - `employer_subsidy_annual_cap`: `['nullable', 'numeric', 'min:0', 'max:9999999999']`
    - `subsidy_purpose`: `['sometimes', Rule::in(SubsidyPurpose::values())]`
    - `split_billing_anonymized`: `['sometimes', 'boolean']`
    - `billing_cycle`: `['sometimes', Rule::in(BillingCycle::values())]`
    - `primary_color`: `['nullable', 'string', 'regex:/^#[0-9a-fA-F]{6}$/']`
    - `welcome_message_key`: `['nullable', 'string', 'max:120', 'regex:/^[A-Za-z0-9_.]+$/']`
    - `discount_rules`: `['sometimes', 'array', 'max:100']`
    - `discount_rules.*.priority`: `['sometimes', 'integer', 'between:1,65000']`
    - `discount_rules.*.rule_type`: `['required', Rule::in(RuleType::values())]`
    - `discount_rules.*.target_price_list_id`: `['nullable', 'uuid', $this->tenantExists('price_lists')]`
    - `discount_rules.*.target_category_id`: `['nullable', 'uuid', Rule::exists('product_categories', 'id')->where('tenant_id', $this->tenantId())]`
    - `discount_rules.*.discount_percentage`: `['required', 'numeric', 'between:0,100']`
    - `discount_rules.*.exclude_promotional_items`: `['sometimes', 'boolean']`
    - `discount_rules.*.cumulative_with_other_discounts`: `['sometimes', 'boolean']`
    - `discount_rules.*.min_cart_amount`: `['nullable', 'numeric', 'min:0', 'max:9999999999']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CorporateConventions\Http\Resources\ConventionResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `slug`: `$this->slug`
  - `landing_path`: `'/convenzioni/' . $this->slug`
  - `name`: `$this->name`
  - `partner_company_name`: `$this->partner_company_name`
  - `partner_vat_number`: `$this->partner_vat_number`
  - `partner_uid_number`: `$this->partner_uid_number`
  - `partner_contact_id`: `$this->partner_contact_id`
  - `partner_type`: `$this->partner_type->value`
  - `country_code`: `$this->country_code`
  - `currency`: `$this->currency`
  - `valid_from`: `$this->valid_from->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `status`: `$this->status->value`
  - `eligible_population`: `$this->eligible_population`
  - `hr_contact_name`: `$this->hr_contact_name`
  - `hr_contact_email`: `$this->hr_contact_email`
  - `hr_contact_phone`: `$this->hr_contact_phone`
  - `has_contract_document`: `$this->contract_document_path !== null`
  - `verification_methods`: `$this->verification_methods ?? []`
  - `allowed_email_domains`: `$this->allowed_email_domains ?? []`
  - `card_number_prefix`: `$this->card_number_prefix`
  - `card_number_regex`: `$this->card_number_regex`
  - `static_convention_code`: `$this->static_convention_code`
  - `allow_family_members`: `$this->allow_family_members`
  - `max_family_members`: `$this->max_family_members`
  - `annual_spending_cap_per_beneficiary`: `$this->annual_spending_cap_per_beneficiary`
  - `employer_subsidy_enabled`: `$this->employer_subsidy_enabled`
  - `employer_subsidy_type`: `$this->employer_subsidy_type?->value`
  - `employer_subsidy_value`: `$this->employer_subsidy_value`
  - `employer_subsidy_annual_cap`: `$this->employer_subsidy_annual_cap`
  - `subsidy_purpose`: `$this->subsidy_purpose->value`
  - `split_billing_anonymized`: `$this->split_billing_anonymized`
  - `billing_cycle`: `$this->billing_cycle->value`
  - `has_logo`: `$this->logo_path !== null`
  - `primary_color`: `$this->primary_color`
  - `welcome_message_key`: `$this->welcome_message_key`
  - `enrolled_employees_count`: `$this->whenCounted('enrolled_employees_count')`
  - `enrolled_family_count`: `$this->whenCounted('enrolled_family_count')`
  - `discount_rules`: `$this->whenLoaded('discountRules', fn(): array => $this->discountRules->map(static fn(ConventionDiscountRule $rule): array => ['id' => $rule->id, 'priority' => $rule->priority, 'rule_type' => $rule->rule_type->value, 'target_price_list_id' => $rule->target_price_list_id, 'target_category_id' => $rule->target_category_id, 'discount_percentage' => $rule->discount_percentage, 'exclude_promotional_items' => $rule->exclude_promotional_items, 'cumulative_with_other_discounts' => $rule->cumulative_with_other_discounts, 'min_cart_amount' => $rule->min_cart_amount])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/sales/corporate-conventions/{id}`

- **Route Name**: `corporate-conventions.conventions.destroy`
- **Action**: `Modules\CorporateConventions\Http\Controllers\ConventionController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->conventions->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/corporate-conventions/{id}/contract`

- **Route Name**: `corporate-conventions.conventions.contract`
- **Action**: `Modules\CorporateConventions\Http\Controllers\ConventionController@uploadContract`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CorporateConventions\Http\Requests\ContractFileRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `file`: `['required', 'file', $this->routeIs('corporate-conventions.conventions.logo') ? 'mimes:png,jpg,jpeg,svg,webp' : 'mimes:pdf', 'max:' . ($this->routeIs('corporate-conventions.conventions.logo') ? 2048 : 10240)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CorporateConventions\Http\Resources\ConventionResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `slug`: `$this->slug`
  - `landing_path`: `'/convenzioni/' . $this->slug`
  - `name`: `$this->name`
  - `partner_company_name`: `$this->partner_company_name`
  - `partner_vat_number`: `$this->partner_vat_number`
  - `partner_uid_number`: `$this->partner_uid_number`
  - `partner_contact_id`: `$this->partner_contact_id`
  - `partner_type`: `$this->partner_type->value`
  - `country_code`: `$this->country_code`
  - `currency`: `$this->currency`
  - `valid_from`: `$this->valid_from->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `status`: `$this->status->value`
  - `eligible_population`: `$this->eligible_population`
  - `hr_contact_name`: `$this->hr_contact_name`
  - `hr_contact_email`: `$this->hr_contact_email`
  - `hr_contact_phone`: `$this->hr_contact_phone`
  - `has_contract_document`: `$this->contract_document_path !== null`
  - `verification_methods`: `$this->verification_methods ?? []`
  - `allowed_email_domains`: `$this->allowed_email_domains ?? []`
  - `card_number_prefix`: `$this->card_number_prefix`
  - `card_number_regex`: `$this->card_number_regex`
  - `static_convention_code`: `$this->static_convention_code`
  - `allow_family_members`: `$this->allow_family_members`
  - `max_family_members`: `$this->max_family_members`
  - `annual_spending_cap_per_beneficiary`: `$this->annual_spending_cap_per_beneficiary`
  - `employer_subsidy_enabled`: `$this->employer_subsidy_enabled`
  - `employer_subsidy_type`: `$this->employer_subsidy_type?->value`
  - `employer_subsidy_value`: `$this->employer_subsidy_value`
  - `employer_subsidy_annual_cap`: `$this->employer_subsidy_annual_cap`
  - `subsidy_purpose`: `$this->subsidy_purpose->value`
  - `split_billing_anonymized`: `$this->split_billing_anonymized`
  - `billing_cycle`: `$this->billing_cycle->value`
  - `has_logo`: `$this->logo_path !== null`
  - `primary_color`: `$this->primary_color`
  - `welcome_message_key`: `$this->welcome_message_key`
  - `enrolled_employees_count`: `$this->whenCounted('enrolled_employees_count')`
  - `enrolled_family_count`: `$this->whenCounted('enrolled_family_count')`
  - `discount_rules`: `$this->whenLoaded('discountRules', fn(): array => $this->discountRules->map(static fn(ConventionDiscountRule $rule): array => ['id' => $rule->id, 'priority' => $rule->priority, 'rule_type' => $rule->rule_type->value, 'target_price_list_id' => $rule->target_price_list_id, 'target_category_id' => $rule->target_category_id, 'discount_percentage' => $rule->discount_percentage, 'exclude_promotional_items' => $rule->exclude_promotional_items, 'cumulative_with_other_discounts' => $rule->cumulative_with_other_discounts, 'min_cart_amount' => $rule->min_cart_amount])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->conventions->storeContract()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/corporate-conventions/{id}/contract`

- **Route Name**: `corporate-conventions.conventions.contract.download`
- **Action**: `Modules\CorporateConventions\Http\Controllers\ConventionController@downloadContract`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($convention->contract_document_path === null || !$disk->exists($convention->contract_document_path))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/corporate-conventions/{id}/identifiers`

- **Route Name**: `corporate-conventions.conventions.identifiers`
- **Action**: `Modules\CorporateConventions\Http\Controllers\ConventionController@importIdentifiers`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `dry_run`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CorporateConventions\Http\Requests\ImportIdentifiersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `identifiers`: `['required_without:file', 'array', 'max:50000']`
    - `identifiers.*`: `['string', 'max:120']`
    - `file`: `['required_without:identifiers', 'file', 'mimes:csv,txt,json', 'max:5120']`
    - `dry_run`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($result, $this->message($request->boolean('dry_run') ? 'import_previewed' : 'imported'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/corporate-conventions/{id}/identifiers/stats`

- **Route Name**: `corporate-conventions.conventions.identifier-stats`
- **Action**: `Modules\CorporateConventions\Http\Controllers\ConventionController@identifierStats`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(['total' => (clone $query)->count(), 'used' => (clone $query)->where('is_used', true)->count()], $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/corporate-conventions/{id}/logo`

- **Route Name**: `corporate-conventions.conventions.logo`
- **Action**: `Modules\CorporateConventions\Http\Controllers\ConventionController@uploadLogo`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CorporateConventions\Http\Requests\ContractFileRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `file`: `['required', 'file', $this->routeIs('corporate-conventions.conventions.logo') ? 'mimes:png,jpg,jpeg,svg,webp' : 'mimes:pdf', 'max:' . ($this->routeIs('corporate-conventions.conventions.logo') ? 2048 : 10240)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CorporateConventions\Http\Resources\ConventionResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `slug`: `$this->slug`
  - `landing_path`: `'/convenzioni/' . $this->slug`
  - `name`: `$this->name`
  - `partner_company_name`: `$this->partner_company_name`
  - `partner_vat_number`: `$this->partner_vat_number`
  - `partner_uid_number`: `$this->partner_uid_number`
  - `partner_contact_id`: `$this->partner_contact_id`
  - `partner_type`: `$this->partner_type->value`
  - `country_code`: `$this->country_code`
  - `currency`: `$this->currency`
  - `valid_from`: `$this->valid_from->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `status`: `$this->status->value`
  - `eligible_population`: `$this->eligible_population`
  - `hr_contact_name`: `$this->hr_contact_name`
  - `hr_contact_email`: `$this->hr_contact_email`
  - `hr_contact_phone`: `$this->hr_contact_phone`
  - `has_contract_document`: `$this->contract_document_path !== null`
  - `verification_methods`: `$this->verification_methods ?? []`
  - `allowed_email_domains`: `$this->allowed_email_domains ?? []`
  - `card_number_prefix`: `$this->card_number_prefix`
  - `card_number_regex`: `$this->card_number_regex`
  - `static_convention_code`: `$this->static_convention_code`
  - `allow_family_members`: `$this->allow_family_members`
  - `max_family_members`: `$this->max_family_members`
  - `annual_spending_cap_per_beneficiary`: `$this->annual_spending_cap_per_beneficiary`
  - `employer_subsidy_enabled`: `$this->employer_subsidy_enabled`
  - `employer_subsidy_type`: `$this->employer_subsidy_type?->value`
  - `employer_subsidy_value`: `$this->employer_subsidy_value`
  - `employer_subsidy_annual_cap`: `$this->employer_subsidy_annual_cap`
  - `subsidy_purpose`: `$this->subsidy_purpose->value`
  - `split_billing_anonymized`: `$this->split_billing_anonymized`
  - `billing_cycle`: `$this->billing_cycle->value`
  - `has_logo`: `$this->logo_path !== null`
  - `primary_color`: `$this->primary_color`
  - `welcome_message_key`: `$this->welcome_message_key`
  - `enrolled_employees_count`: `$this->whenCounted('enrolled_employees_count')`
  - `enrolled_family_count`: `$this->whenCounted('enrolled_family_count')`
  - `discount_rules`: `$this->whenLoaded('discountRules', fn(): array => $this->discountRules->map(static fn(ConventionDiscountRule $rule): array => ['id' => $rule->id, 'priority' => $rule->priority, 'rule_type' => $rule->rule_type->value, 'target_price_list_id' => $rule->target_price_list_id, 'target_category_id' => $rule->target_category_id, 'discount_percentage' => $rule->discount_percentage, 'exclude_promotional_items' => $rule->exclude_promotional_items, 'cumulative_with_other_discounts' => $rule->cumulative_with_other_discounts, 'min_cart_amount' => $rule->min_cart_amount])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->conventions->storeLogo()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/corporate-conventions/{id}/transition`

- **Route Name**: `corporate-conventions.conventions.transition`
- **Action**: `Modules\CorporateConventions\Http\Controllers\ConventionController@transition`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CorporateConventions\Http\Requests\TransitionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['required', Rule::in([ConventionStatus::Active->value, ConventionStatus::Suspended->value, ConventionStatus::Expired->value])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CorporateConventions\Http\Resources\ConventionResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `slug`: `$this->slug`
  - `landing_path`: `'/convenzioni/' . $this->slug`
  - `name`: `$this->name`
  - `partner_company_name`: `$this->partner_company_name`
  - `partner_vat_number`: `$this->partner_vat_number`
  - `partner_uid_number`: `$this->partner_uid_number`
  - `partner_contact_id`: `$this->partner_contact_id`
  - `partner_type`: `$this->partner_type->value`
  - `country_code`: `$this->country_code`
  - `currency`: `$this->currency`
  - `valid_from`: `$this->valid_from->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `status`: `$this->status->value`
  - `eligible_population`: `$this->eligible_population`
  - `hr_contact_name`: `$this->hr_contact_name`
  - `hr_contact_email`: `$this->hr_contact_email`
  - `hr_contact_phone`: `$this->hr_contact_phone`
  - `has_contract_document`: `$this->contract_document_path !== null`
  - `verification_methods`: `$this->verification_methods ?? []`
  - `allowed_email_domains`: `$this->allowed_email_domains ?? []`
  - `card_number_prefix`: `$this->card_number_prefix`
  - `card_number_regex`: `$this->card_number_regex`
  - `static_convention_code`: `$this->static_convention_code`
  - `allow_family_members`: `$this->allow_family_members`
  - `max_family_members`: `$this->max_family_members`
  - `annual_spending_cap_per_beneficiary`: `$this->annual_spending_cap_per_beneficiary`
  - `employer_subsidy_enabled`: `$this->employer_subsidy_enabled`
  - `employer_subsidy_type`: `$this->employer_subsidy_type?->value`
  - `employer_subsidy_value`: `$this->employer_subsidy_value`
  - `employer_subsidy_annual_cap`: `$this->employer_subsidy_annual_cap`
  - `subsidy_purpose`: `$this->subsidy_purpose->value`
  - `split_billing_anonymized`: `$this->split_billing_anonymized`
  - `billing_cycle`: `$this->billing_cycle->value`
  - `has_logo`: `$this->logo_path !== null`
  - `primary_color`: `$this->primary_color`
  - `welcome_message_key`: `$this->welcome_message_key`
  - `enrolled_employees_count`: `$this->whenCounted('enrolled_employees_count')`
  - `enrolled_family_count`: `$this->whenCounted('enrolled_family_count')`
  - `discount_rules`: `$this->whenLoaded('discountRules', fn(): array => $this->discountRules->map(static fn(ConventionDiscountRule $rule): array => ['id' => $rule->id, 'priority' => $rule->priority, 'rule_type' => $rule->rule_type->value, 'target_price_list_id' => $rule->target_price_list_id, 'target_category_id' => $rule->target_category_id, 'discount_percentage' => $rule->discount_percentage, 'exclude_promotional_items' => $rule->exclude_promotional_items, 'cumulative_with_other_discounts' => $rule->cumulative_with_other_discounts, 'min_cart_amount' => $rule->min_cart_amount])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'discountRules'`
- **Service / Action Calls**: `$this->conventions->transition()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/split-billings`

- **Route Name**: `corporate-conventions.split-billings.index`
- **Action**: `Modules\CorporateConventions\Http\Controllers\SplitBillingController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `convention_id`
  - `status`
  - `from`
  - `to`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CorporateConventions\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:120']`
    - `country_code`: `['sometimes', Rule::in(['IT', 'CH'])]`
    - `partner_type`: `['sometimes', Rule::in(PartnerType::values())]`
    - `convention_id`: `['sometimes', 'uuid']`
    - `status`: `['sometimes', Rule::in([...ConventionStatus::values(), ...EnrollmentStatus::values(), ...SplitBillingStatus::values(), ...ReimbursementStatus::values()])]`
    - `provider`: `['sometimes', Rule::in(WelfareProvider::values())]`
    - `jurisdiction`: `['sometimes', Rule::in(WelfareJurisdiction::values())]`
    - `batch`: `['sometimes', 'string', 'max:80']`
    - `from`: `['sometimes', 'date']`
    - `to`: `['sometimes', 'date', 'after_or_equal:from']`
    - `per_page`: `['sometimes', 'integer', 'between:1,100']`
    - `page`: `['sometimes', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['convention:id,name', 'enrollment:id,full_name']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/split-billings/generate-invoice`

- **Route Name**: `corporate-conventions.split-billings.generate`
- **Action**: `Modules\CorporateConventions\Http\Controllers\SplitBillingController@generateInvoice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `anonymize`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CorporateConventions\Http\Requests\ConsolidationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `convention_id`: `['required', 'uuid', Rule::exists('sales_partner_conventions', 'id')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')]`
    - `period`: `['required_without:from', 'nullable', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `from`: `['required_without:period', 'nullable', 'date']`
    - `to`: `['required_without:period', 'nullable', 'date', 'after_or_equal:from']`
    - `anonymize`: `['sometimes', 'nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `successResponse(['invoice_id' => $result['invoice']->id, 'invoice_number' => $result['invoice']->invoice_number, 'total_gross' => (string) $result['invoice']->total_gross, 'rows_count' => $result['rows_count'], 'total_employer_quota' => $result['total_employer_quota'], 'attachment_url' => '/api/v1/sales/split-billings/invoices/' . $result['invoice']->id . '/attachment'], $this->message('invoiced'), 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/split-billings/invoices/{invoiceId}/attachment`

- **Route Name**: `corporate-conventions.split-billings.attachment`
- **Action**: `Modules\CorporateConventions\Http\Controllers\SplitBillingController@attachment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions`

#### Parametri di Route e Query String
- **Route Params**: `invoiceId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->consolidation->attachmentPath()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/split-billings/pending`

- **Route Name**: `corporate-conventions.split-billings.pending`
- **Action**: `Modules\CorporateConventions\Http\Controllers\SplitBillingController@pending`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `convention_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CorporateConventions\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:120']`
    - `country_code`: `['sometimes', Rule::in(['IT', 'CH'])]`
    - `partner_type`: `['sometimes', Rule::in(PartnerType::values())]`
    - `convention_id`: `['sometimes', 'uuid']`
    - `status`: `['sometimes', Rule::in([...ConventionStatus::values(), ...EnrollmentStatus::values(), ...SplitBillingStatus::values(), ...ReimbursementStatus::values()])]`
    - `provider`: `['sometimes', Rule::in(WelfareProvider::values())]`
    - `jurisdiction`: `['sometimes', Rule::in(WelfareJurisdiction::values())]`
    - `batch`: `['sometimes', 'string', 'max:80']`
    - `from`: `['sometimes', 'date']`
    - `to`: `['sometimes', 'date', 'after_or_equal:from']`
    - `per_page`: `['sometimes', 'integer', 'between:1,100']`
    - `page`: `['sometimes', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->consolidation->pending($request->input('convention_id')), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->consolidation->pending()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/split-billings/preview`

- **Route Name**: `corporate-conventions.split-billings.preview`
- **Action**: `Modules\CorporateConventions\Http\Controllers\SplitBillingController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `anonymize`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CorporateConventions\Http\Requests\ConsolidationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `convention_id`: `['required', 'uuid', Rule::exists('sales_partner_conventions', 'id')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')]`
    - `period`: `['required_without:from', 'nullable', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `from`: `['required_without:period', 'nullable', 'date']`
    - `to`: `['required_without:period', 'nullable', 'date', 'after_or_equal:from']`
    - `anonymize`: `['sometimes', 'nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->consolidation->preview($convention, $from, $to, $request->has('anonymize') && $request->input('anonymize') !== null ? $request->boolean('anonymize') : null), $this->message('previewed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->consolidation->preview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/welfare-vouchers`

- **Route Name**: `corporate-conventions.welfare.index`
- **Action**: `Modules\CorporateConventions\Http\Controllers\WelfareVoucherController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CorporateConventions\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:120']`
    - `country_code`: `['sometimes', Rule::in(['IT', 'CH'])]`
    - `partner_type`: `['sometimes', Rule::in(PartnerType::values())]`
    - `convention_id`: `['sometimes', 'uuid']`
    - `status`: `['sometimes', Rule::in([...ConventionStatus::values(), ...EnrollmentStatus::values(), ...SplitBillingStatus::values(), ...ReimbursementStatus::values()])]`
    - `provider`: `['sometimes', Rule::in(WelfareProvider::values())]`
    - `jurisdiction`: `['sometimes', Rule::in(WelfareJurisdiction::values())]`
    - `batch`: `['sometimes', 'string', 'max:80']`
    - `from`: `['sometimes', 'date']`
    - `to`: `['sometimes', 'date', 'after_or_equal:from']`
    - `per_page`: `['sometimes', 'integer', 'between:1,100']`
    - `page`: `['sometimes', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->vouchers->query()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/welfare-vouchers/reconcile`

- **Route Name**: `corporate-conventions.welfare.reconcile`
- **Action**: `Modules\CorporateConventions\Http\Controllers\WelfareVoucherController@reconcile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CorporateConventions\Http\Requests\ReconcileVouchersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `provider`: `['required', Rule::in(WelfareProvider::values())]`
    - `batch_reference`: `['required', 'string', 'max:80']`
    - `self_invoice_number`: `['sometimes', 'nullable', 'string', 'max:80']`
    - `redemption_ids`: `[$submit ? 'required' : 'prohibited', 'array', 'min:1', 'max:1000']`
    - `redemption_ids.*`: `['uuid', 'distinct', $voucher]`
    - `lines`: `[$submit ? 'prohibited' : 'required', 'array', 'min:1', 'max:1000']`
    - `lines.*.redemption_id`: `['required_without:lines.*.voucher_code', 'nullable', 'uuid', $voucher]`
    - `lines.*.voucher_code`: `['required_without:lines.*.redemption_id', 'nullable', 'string', 'max:120']`
    - `lines.*.settled_amount`: `['required', 'numeric', 'min:0', 'max:9999999999']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($result, $this->message('reconciled'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/welfare-vouchers/redeem`

- **Route Name**: `corporate-conventions.welfare.redeem`
- **Action**: `Modules\CorporateConventions\Http\Controllers\WelfareVoucherController@redeem`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CorporateConventions\Http\Requests\RedeemVoucherRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `source_document_type`: `['required', Rule::in(SourceDocumentType::values())]`
    - `source_document_id`: `['required', 'uuid']`
    - `enrollment_id`: `['sometimes', 'nullable', 'uuid', Rule::exists('sales_convention_enrollments', 'id')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')]`
    - `jurisdiction`: `['required', Rule::in(WelfareJurisdiction::values())]`
    - `provider`: `['required', Rule::in(WelfareProvider::values())]`
    - `welfare_category`: `['required', Rule::in(WelfareCategory::values())]`
    - `voucher_code`: `['required', 'string', 'min:4', 'max:120']`
    - `currency`: `['required', Rule::in(['EUR', 'CHF'])]`
    - `gross_voucher_amount`: `['required', 'numeric', 'gt:0', 'max:9999999999']`
    - `merchant_fee_percentage`: `['sometimes', 'nullable', 'numeric', 'min:0', 'lt:100']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\CorporateConventions\Http\Resources\WelfareRedemptionResource`
  - `id`: `$this->id`
  - `source_document_type`: `$this->source_document_type->value`
  - `source_document_id`: `$this->source_document_id`
  - `enrollment_id`: `$this->enrollment_id`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `provider`: `$this->provider->value`
  - `welfare_category`: `$this->welfare_category->value`
  - `voucher_code_masked`: `$this->voucher_code_masked`
  - `currency`: `$this->currency`
  - `gross_voucher_amount`: `$this->gross_voucher_amount`
  - `merchant_fee_percentage`: `$this->merchant_fee_percentage`
  - `merchant_fee_amount`: `$this->merchant_fee_amount`
  - `net_expected_reimbursement`: `$this->net_expected_reimbursement`
  - `reimbursement_status`: `$this->reimbursement_status->value`
  - `settlement_batch_reference`: `$this->settlement_batch_reference`
  - `provider_self_invoice_number`: `$this->provider_self_invoice_number`
  - `settled_amount`: `$this->settled_amount`
  - `reconciled_at`: `$this->reconciled_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/welfare-vouchers/submit-batch`

- **Route Name**: `corporate-conventions.welfare.submit-batch`
- **Action**: `Modules\CorporateConventions\Http\Controllers\WelfareVoucherController@submitBatch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CorporateConventions\Http\Requests\ReconcileVouchersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `provider`: `['required', Rule::in(WelfareProvider::values())]`
    - `batch_reference`: `['required', 'string', 'max:80']`
    - `self_invoice_number`: `['sometimes', 'nullable', 'string', 'max:80']`
    - `redemption_ids`: `[$submit ? 'required' : 'prohibited', 'array', 'min:1', 'max:1000']`
    - `redemption_ids.*`: `['uuid', 'distinct', $voucher]`
    - `lines`: `[$submit ? 'prohibited' : 'required', 'array', 'min:1', 'max:1000']`
    - `lines.*.redemption_id`: `['required_without:lines.*.voucher_code', 'nullable', 'uuid', $voucher]`
    - `lines.*.voucher_code`: `['required_without:lines.*.redemption_id', 'nullable', 'string', 'max:120']`
    - `lines.*.settled_amount`: `['required', 'numeric', 'min:0', 'max:9999999999']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['submitted' => $count, 'batch_reference' => $request->validated('batch_reference')], $this->message('submitted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->vouchers->submitBatch()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/welfare-vouchers/summary`

- **Route Name**: `corporate-conventions.welfare.summary`
- **Action**: `Modules\CorporateConventions\Http\Controllers\WelfareVoucherController@summary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_conventions`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->vouchers->summary(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->vouchers->summary()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

