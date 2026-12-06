# Modulo: ELECTRONIC SIGNATURE

Totale endpoint: **32**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/public/sign/{token}` | `signatures.public.show` | `Modules\ElectronicSignature\Http\Controllers\PublicSigningController@show` | `api, Illuminate\Routing\Middleware\ThrottleRequests:electronic-signature-portal` |
| `POST` | `/api/v1/public/sign/{token}/challenge` | `signatures.public.challenge` | `Modules\ElectronicSignature\Http\Controllers\PublicSigningController@challenge` | `api, Illuminate\Routing\Middleware\ThrottleRequests:electronic-signature-portal, Illuminate\Routing\Middleware\ThrottleRequests:electronic-signature-challenge` |
| `POST` | `/api/v1/public/sign/{token}/decline` | `signatures.public.decline` | `Modules\ElectronicSignature\Http\Controllers\PublicSigningController@decline` | `api, Illuminate\Routing\Middleware\ThrottleRequests:electronic-signature-portal` |
| `GET|HEAD` | `/api/v1/public/sign/{token}/document` | `signatures.public.document` | `Modules\ElectronicSignature\Http\Controllers\PublicSigningController@document` | `api, Illuminate\Routing\Middleware\ThrottleRequests:electronic-signature-portal` |
| `POST` | `/api/v1/public/sign/{token}/sign` | `signatures.public.sign` | `Modules\ElectronicSignature\Http\Controllers\PublicSigningController@sign` | `api, Illuminate\Routing\Middleware\ThrottleRequests:electronic-signature-portal, Illuminate\Routing\Middleware\ThrottleRequests:electronic-signature-challenge` |
| `POST` | `/api/v1/public/signatures/verify` | `signatures.public.verify` | `Modules\ElectronicSignature\Http\Controllers\PublicVerificationController@verify` | `api, Illuminate\Routing\Middleware\ThrottleRequests:electronic-signature-portal` |
| `GET|HEAD` | `/api/v1/signatures/dashboard` | `signatures.dashboard` | `Modules\ElectronicSignature\Http\Controllers\LookupController@dashboard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature` |
| `GET|HEAD` | `/api/v1/signatures/envelopes` | `signatures.envelopes.index` | `Modules\ElectronicSignature\Http\Controllers\EnvelopeController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature` |
| `POST` | `/api/v1/signatures/envelopes` | `signatures.envelopes.store` | `Modules\ElectronicSignature\Http\Controllers\EnvelopeController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature` |
| `GET|HEAD` | `/api/v1/signatures/envelopes/{id}` | `signatures.envelopes.show` | `Modules\ElectronicSignature\Http\Controllers\EnvelopeController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature` |
| `GET|HEAD` | `/api/v1/signatures/envelopes/{id}/audit` | `signatures.envelopes.audit` | `Modules\ElectronicSignature\Http\Controllers\EnvelopeController@audit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature` |
| `GET|HEAD` | `/api/v1/signatures/envelopes/{id}/download/{kind}` | `signatures.envelopes.download` | `Modules\ElectronicSignature\Http\Controllers\EnvelopeController@download` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature` |
| `POST` | `/api/v1/signatures/envelopes/{id}/recipients/{recipientId}/graphometric` | `signatures.envelopes.graphometric` | `Modules\ElectronicSignature\Http\Controllers\GraphometricSignatureController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature` |
| `POST` | `/api/v1/signatures/envelopes/{id}/remind` | `signatures.envelopes.remind` | `Modules\ElectronicSignature\Http\Controllers\EnvelopeController@remind` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature` |
| `POST` | `/api/v1/signatures/envelopes/{id}/send` | `signatures.envelopes.send` | `Modules\ElectronicSignature\Http\Controllers\EnvelopeController@send` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature` |
| `POST` | `/api/v1/signatures/envelopes/{id}/void` | `signatures.envelopes.void` | `Modules\ElectronicSignature\Http\Controllers\EnvelopeController@void` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature` |
| `GET|HEAD` | `/api/v1/signatures/lookups` | `signatures.lookups` | `Modules\ElectronicSignature\Http\Controllers\LookupController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature` |
| `GET|HEAD` | `/api/v1/signatures/policy` | `signatures.policy` | `Modules\ElectronicSignature\Http\Controllers\LookupController@policy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature` |
| `GET|HEAD` | `/api/v1/signatures/preview` | `signatures.preview` | `Modules\ElectronicSignature\Http\Controllers\EnvelopeController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature` |
| `GET|HEAD` | `/api/v1/signatures/providers` | `signatures.providers.index` | `Modules\ElectronicSignature\Http\Controllers\ProviderConfigController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature` |
| `POST` | `/api/v1/signatures/providers` | `signatures.providers.store` | `Modules\ElectronicSignature\Http\Controllers\ProviderConfigController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature` |
| `PUT` | `/api/v1/signatures/providers/{id}` | `signatures.providers.update` | `Modules\ElectronicSignature\Http\Controllers\ProviderConfigController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature` |
| `DELETE` | `/api/v1/signatures/providers/{id}` | `signatures.providers.destroy` | `Modules\ElectronicSignature\Http\Controllers\ProviderConfigController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature` |
| `POST` | `/api/v1/signatures/providers/{id}/test` | `signatures.providers.test` | `Modules\ElectronicSignature\Http\Controllers\ProviderConfigController@test` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature` |
| `GET|HEAD` | `/api/v1/signatures/templates` | `signatures.templates.index` | `Modules\ElectronicSignature\Http\Controllers\TemplateController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature` |
| `POST` | `/api/v1/signatures/templates` | `signatures.templates.store` | `Modules\ElectronicSignature\Http\Controllers\TemplateController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature` |
| `PUT` | `/api/v1/signatures/templates/{id}` | `signatures.templates.update` | `Modules\ElectronicSignature\Http\Controllers\TemplateController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature` |
| `DELETE` | `/api/v1/signatures/templates/{id}` | `signatures.templates.destroy` | `Modules\ElectronicSignature\Http\Controllers\TemplateController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature` |
| `GET|HEAD` | `/api/v1/signatures/trust-lists` | `signatures.trust-lists.index` | `Modules\ElectronicSignature\Http\Controllers\SignatureValidatorController@trustLists` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature` |
| `POST` | `/api/v1/signatures/trust-lists/sync` | `signatures.trust-lists.sync` | `Modules\ElectronicSignature\Http\Controllers\SignatureValidatorController@syncTrustLists` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature` |
| `POST` | `/api/v1/signatures/validator` | `signatures.validator` | `Modules\ElectronicSignature\Http\Controllers\SignatureValidatorController@validateFile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature` |
| `POST` | `/api/v1/webhooks/signatures/{provider}` | `signatures.webhooks.handle` | `Modules\ElectronicSignature\Http\Controllers\SignatureWebhookController@handle` | `api, Illuminate\Routing\Middleware\ThrottleRequests:120,1` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/public/sign/{token}`

- **Route Name**: `signatures.public.show`
- **Action**: `Modules\ElectronicSignature\Http\Controllers\PublicSigningController@show`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:electronic-signature-portal`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `successResponse(['envelope' => ['title' => $envelope->title, 'message' => $envelope->message, 'status' => $envelope->status->value, 'required_level' => $envelope->required_level->value, 'jurisdiction' => $envelope->jurisdiction->value, 'provider' => $envelope->provider->value, 'document_format' => $envelope->document_format, 'locale' => $envelope->locale, 'expires_at' => $envelope->expires_at?->toIso8601String(), 'verification_code' => $envelope->verification_code, 'sandbox' => (bool) ($envelope->metadata['sandbox'] ?? false)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->signing->resolveToken()`, `$this->signing->markViewed()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/public/sign/{token}/challenge`

- **Route Name**: `signatures.public.challenge`
- **Action**: `Modules\ElectronicSignature\Http\Controllers\PublicSigningController@challenge`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:electronic-signature-portal`, `Illuminate\Routing\Middleware\ThrottleRequests:electronic-signature-challenge`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `successResponse($result->toArray(), 'signatures.message.challengeSent')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->signing->resolveToken()`, `$this->signing->challenge()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/public/sign/{token}/decline`

- **Route Name**: `signatures.public.decline`
- **Action**: `Modules\ElectronicSignature\Http\Controllers\PublicSigningController@decline`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:electronic-signature-portal`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ElectronicSignature\Http\Requests\DeclineSignatureRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'min:3', 'max:1000']`

#### Response Schema (Status: 200, 404, 422)
- **Inline Response**: `successResponse(null, 'signatures.message.declined')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->signing->resolveToken()`, `$this->signing->decline()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/public/sign/{token}/document`

- **Route Name**: `signatures.public.document`
- **Action**: `Modules\ElectronicSignature\Http\Controllers\PublicSigningController@document`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:electronic-signature-portal`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->signing->resolveToken()`, `$this->audit->record()`, `$this->storage->extension()`, `$this->storage->signed()`, `$this->storage->working()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$signed && !$envelope->status->isOpen())`
  - Branch: `if ($signed)`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/public/sign/{token}/sign`

- **Route Name**: `signatures.public.sign`
- **Action**: `Modules\ElectronicSignature\Http\Controllers\PublicSigningController@sign`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:electronic-signature-portal`, `Illuminate\Routing\Middleware\ThrottleRequests:electronic-signature-challenge`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ElectronicSignature\Http\Requests\SignDocumentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `consent_terms`: `['required', 'accepted']`
    - `consent_legal`: `['required', 'accepted']`
    - `signature_method`: `['required', Rule::in(['typed', 'drawn', 'click'])]`
    - `signature_data`: `[Rule::requiredIf(fn(): bool => in_array($this->input('signature_method'), ['typed', 'drawn'], true)), 'nullable', 'string', 'max:400000']`
    - `otp`: `['nullable', 'string', 'max:12']`
    - `identity`: `['nullable', 'array']`
    - `identity.id_document_type`: `['nullable', 'string', Rule::in(['passport', 'identity_card', 'driving_licence', 'residence_permit'])]`
    - `identity.id_document_number`: `['nullable', 'string', 'max:40']`
    - `identity.fiscal_code`: `['nullable', 'string', 'max:32']`
    - `identity.ahv_number`: `['nullable', 'string', 'max:32']`

#### Response Schema (Status: 200, 404, 422)
- **Inline Response**: `successResponse($result, $result['status'] === 'signed' ? 'signatures.message.signed' : 'signatures.message.signingPending')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->signing->resolveToken()`, `$this->signing->sign()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (($data['signature_method'] ?? '') === 'drawn' && isset($data['signature_data']) && !str_starts_with((string) $data['signature_data'], 'data:image/png;base64,'))`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/public/signatures/verify`

- **Route Name**: `signatures.public.verify`
- **Action**: `Modules\ElectronicSignature\Http\Controllers\PublicVerificationController@verify`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:electronic-signature-portal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ElectronicSignature\Http\Requests\VerifySignatureRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['nullable', 'string', 'max:40', 'required_without_all:sha256,file']`
    - `sha256`: `['nullable', 'string', 'size:64', 'regex:/^[A-Fa-f0-9]{64}$/', 'required_without_all:code,file']`
    - `file`: `['nullable', 'file', 'max:25600', 'required_without_all:code,sha256']`

#### Response Schema (Status: 200, 422)
- **Inline Response**: `successResponse($result, $result['found'] ? 'signatures.message.verified' : 'signatures.message.verifyNotFound')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->verification->byFile()`, `$this->verification->byHash()`, `$this->verification->byCode()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `match (true) => $file instanceof UploadedFile`
  - Branch: `match (true) => $request->filled('sha256')`
  - Branch: `match (true) => default`
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/signatures/dashboard`

- **Route Name**: `signatures.dashboard`
- **Action**: `Modules\ElectronicSignature\Http\Controllers\LookupController@dashboard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->queries->dashboard())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->queries->dashboard()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/signatures/envelopes`

- **Route Name**: `signatures.envelopes.index`
- **Action**: `Modules\ElectronicSignature\Http\Controllers\EnvelopeController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\ElectronicSignature\Http\Resources\EnvelopeResource`
  - `id`: `$this->id`
  - `signable_type`: `$this->signable_type`
  - `signable_id`: `$this->signable_id`
  - `verification_code`: `$this->verification_code`
  - `title`: `$this->title`
  - `subject`: `$this->subject`
  - `message`: `$this->message`
  - `required_level`: `$this->required_level->value`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `routing_mode`: `$this->routing_mode->value`
  - `status`: `$this->status->value`
  - `provider`: `$this->provider->value`
  - `provider_config_id`: `$this->provider_config_id`
  - `locale`: `$this->locale`
  - `document_format`: `$this->document_format`
  - `file_name`: `$this->file_name`
  - `original_sha256`: `$this->original_sha256`
  - `signed_sha256`: `$this->signed_sha256`
  - `has_signed_document`: `$this->signed_path !== null`
  - `sandbox`: `(bool) ($this->metadata['sandbox'] ?? false)`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `recipients`: `RecipientResource::collection($this->whenLoaded('recipients'))`
  - **Nested Resource `Modules\ElectronicSignature\Http\Resources\RecipientResource`**:
    - `id`: `$this->id`
    - `signing_order`: `$this->signing_order`
    - `role`: `$this->role->value`
    - `full_name`: `$this->full_name`
    - `email`: `$this->email`
    - `phone`: `$this->phone`
    - `auth_method`: `$this->auth_method->value`
    - `signature_box`: `$this->signature_box`
    - `status`: `$this->status->value`
    - `notified_at`: `$this->notified_at?->toIso8601String()`
    - `viewed_at`: `$this->viewed_at?->toIso8601String()`
    - `signed_at`: `$this->signed_at?->toIso8601String()`
    - `declined_at`: `$this->declined_at?->toIso8601String()`
    - `decline_reason`: `$this->decline_reason`
    - `signature_method`: `$this->signature_method`
    - `certificate_serial`: `$this->certificate_serial`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->queries->list()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/signatures/envelopes`

- **Route Name**: `signatures.envelopes.store`
- **Action**: `Modules\ElectronicSignature\Http\Controllers\EnvelopeController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `send`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ElectronicSignature\Http\Requests\CreateEnvelopeRequest`
  - `authorize()`: `return Gate::allows('signatures.send');`
  - `prepareForValidation()`: `$recipients = $this->input('recipients');
if (!is_array($recipients)) {
    return;
}
foreach ($recipients as $index => $recipient) {
    if (is_array($recipient) && is_array($recipient['signature_box'] ?? null)) {
        $recipients[$index]['signature_box'] = array_map(static fn(mixed $value): mixed => is_numeric($value) ? $value + 0 : $value, $recipient['signature_box']);
    }
}
$this->merge(['recipients' => $recipients]);
if ($this->has('send')) {
    $this->merge(['send' => filter_var($this->input('send'), FILTER_VALIDATE_BOOLEAN)]);
}`
  - **Regole**:
    - `signable_type`: `['required', Rule::enum(SignableType::class)]`
    - `signable_id`: `[$type === SignableType::Upload->value ? 'nullable' : 'required', 'uuid']`
    - `file`: `[$type === SignableType::Upload->value ? 'required' : 'nullable', 'file', 'max:15360']`
    - `amount`: `['nullable', 'numeric', 'min:0', 'max:999999999999']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `title`: `['nullable', 'string', 'max:200']`
    - `subject`: `['nullable', 'string', 'max:200']`
    - `message`: `['nullable', 'string', 'max:2000']`
    - `required_level`: `['required', Rule::enum(SignatureLevel::class)]`
    - `jurisdiction`: `['required', Rule::enum(Jurisdiction::class)]`
    - `routing_mode`: `['nullable', Rule::enum(RoutingMode::class)]`
    - `provider_config_id`: `['nullable', 'uuid', Rule::exists('signature_provider_configs', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `template_id`: `['nullable', 'uuid', Rule::exists('signature_templates', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `expiration_days`: `['nullable', 'integer', 'min:1', 'max:90']`
    - `expires_at`: `['nullable', 'date', 'after:now']`
    - `reminder_days`: `['nullable', 'array', 'max:5']`
    - `reminder_days.*`: `['integer', 'min:1', 'max:60']`
    - `locale`: `['nullable', 'string', Rule::in(array_merge(Translation::SUPPORTED_LOCALES, array_keys(Translation::REGIONAL_LOCALES)))]`
    - `send`: `['nullable', 'boolean']`
    - `recipients`: `['required', 'array', 'min:1', 'max:20']`
    - `recipients.*.full_name`: `['required', 'string', 'max:160']`
    - `recipients.*.email`: `['required', 'email:rfc', 'max:190']`
    - `recipients.*.phone`: `['nullable', 'string', 'regex:/^\+[1-9]\d{6,14}$/']`
    - `recipients.*.role`: `['nullable', Rule::enum(RecipientRole::class)]`
    - `recipients.*.signing_order`: `['nullable', 'integer', 'min:1', 'max:50']`
    - `recipients.*.auth_method`: `['nullable', Rule::enum(AuthMethod::class)]`
    - `recipients.*.identity_metadata`: `['nullable', 'array']`
    - `recipients.*.identity_metadata.fiscal_code`: `['nullable', 'string', 'max:32']`
    - `recipients.*.identity_metadata.ahv_number`: `['nullable', 'string', 'max:32']`
    - `recipients.*.identity_metadata.country`: `['nullable', 'string', 'size:2']`
    - `recipients.*.signature_box`: `['nullable', 'array']`
    - `recipients.*.signature_box.page`: `['required_with:recipients.*.signature_box', 'integer', 'min:1', 'max:1000']`
    - `recipients.*.signature_box.x`: `['required_with:recipients.*.signature_box', 'numeric', 'between:0,1']`
    - `recipients.*.signature_box.y`: `['required_with:recipients.*.signature_box', 'numeric', 'between:0,1']`
    - `recipients.*.signature_box.width`: `['required_with:recipients.*.signature_box', 'numeric', 'between:0.05,1']`
    - `recipients.*.signature_box.height`: `['required_with:recipients.*.signature_box', 'numeric', 'between:0.03,1']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\ElectronicSignature\Http\Resources\EnvelopeResource`
  - `id`: `$this->id`
  - `signable_type`: `$this->signable_type`
  - `signable_id`: `$this->signable_id`
  - `verification_code`: `$this->verification_code`
  - `title`: `$this->title`
  - `subject`: `$this->subject`
  - `message`: `$this->message`
  - `required_level`: `$this->required_level->value`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `routing_mode`: `$this->routing_mode->value`
  - `status`: `$this->status->value`
  - `provider`: `$this->provider->value`
  - `provider_config_id`: `$this->provider_config_id`
  - `locale`: `$this->locale`
  - `document_format`: `$this->document_format`
  - `file_name`: `$this->file_name`
  - `original_sha256`: `$this->original_sha256`
  - `signed_sha256`: `$this->signed_sha256`
  - `has_signed_document`: `$this->signed_path !== null`
  - `sandbox`: `(bool) ($this->metadata['sandbox'] ?? false)`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `recipients`: `RecipientResource::collection($this->whenLoaded('recipients'))`
  - **Nested Resource `Modules\ElectronicSignature\Http\Resources\RecipientResource`**:
    - `id`: `$this->id`
    - `signing_order`: `$this->signing_order`
    - `role`: `$this->role->value`
    - `full_name`: `$this->full_name`
    - `email`: `$this->email`
    - `phone`: `$this->phone`
    - `auth_method`: `$this->auth_method->value`
    - `signature_box`: `$this->signature_box`
    - `status`: `$this->status->value`
    - `notified_at`: `$this->notified_at?->toIso8601String()`
    - `viewed_at`: `$this->viewed_at?->toIso8601String()`
    - `signed_at`: `$this->signed_at?->toIso8601String()`
    - `declined_at`: `$this->declined_at?->toIso8601String()`
    - `decline_reason`: `$this->decline_reason`
    - `signature_method`: `$this->signature_method`
    - `certificate_serial`: `$this->certificate_serial`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->envelopes->create()`, `$this->envelopes->send()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->boolean('send'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/signatures/envelopes/{id}`

- **Route Name**: `signatures.envelopes.show`
- **Action**: `Modules\ElectronicSignature\Http\Controllers\EnvelopeController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ElectronicSignature\Http\Resources\EnvelopeResource`
  - `id`: `$this->id`
  - `signable_type`: `$this->signable_type`
  - `signable_id`: `$this->signable_id`
  - `verification_code`: `$this->verification_code`
  - `title`: `$this->title`
  - `subject`: `$this->subject`
  - `message`: `$this->message`
  - `required_level`: `$this->required_level->value`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `routing_mode`: `$this->routing_mode->value`
  - `status`: `$this->status->value`
  - `provider`: `$this->provider->value`
  - `provider_config_id`: `$this->provider_config_id`
  - `locale`: `$this->locale`
  - `document_format`: `$this->document_format`
  - `file_name`: `$this->file_name`
  - `original_sha256`: `$this->original_sha256`
  - `signed_sha256`: `$this->signed_sha256`
  - `has_signed_document`: `$this->signed_path !== null`
  - `sandbox`: `(bool) ($this->metadata['sandbox'] ?? false)`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `recipients`: `RecipientResource::collection($this->whenLoaded('recipients'))`
  - **Nested Resource `Modules\ElectronicSignature\Http\Resources\RecipientResource`**:
    - `id`: `$this->id`
    - `signing_order`: `$this->signing_order`
    - `role`: `$this->role->value`
    - `full_name`: `$this->full_name`
    - `email`: `$this->email`
    - `phone`: `$this->phone`
    - `auth_method`: `$this->auth_method->value`
    - `signature_box`: `$this->signature_box`
    - `status`: `$this->status->value`
    - `notified_at`: `$this->notified_at?->toIso8601String()`
    - `viewed_at`: `$this->viewed_at?->toIso8601String()`
    - `signed_at`: `$this->signed_at?->toIso8601String()`
    - `declined_at`: `$this->declined_at?->toIso8601String()`
    - `decline_reason`: `$this->decline_reason`
    - `signature_method`: `$this->signature_method`
    - `certificate_serial`: `$this->certificate_serial`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'recipients'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/signatures/envelopes/{id}/audit`

- **Route Name**: `signatures.envelopes.audit`
- **Action**: `Modules\ElectronicSignature\Http\Controllers\EnvelopeController@audit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ElectronicSignature\Http\Resources\AuditLogResource`
  - `id`: `$this->id`
  - `sequence`: `$this->sequence`
  - `event`: `$this->event`
  - `actor_type`: `$this->actor_type`
  - `actor_id`: `$this->actor_id`
  - `recipient_id`: `$this->recipient_id`
  - `ip_address`: `$this->ip_address`
  - `user_agent`: `$this->user_agent`
  - `metadata`: `$this->metadata`
  - `document_sha256`: `$this->document_sha256`
  - `receipt`: `$this->receipt`
  - `has_timestamp_token`: `$this->timestamp_token !== null`
  - `previous_hash`: `$this->previous_hash`
  - `entry_hash`: `$this->entry_hash`
  - `occurred_at`: `$this->occurred_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->audit->verifyChain()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/signatures/envelopes/{id}/download/{kind}`

- **Route Name**: `signatures.envelopes.download`
- **Action**: `Modules\ElectronicSignature\Http\Controllers\EnvelopeController@download`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature`

#### Parametri di Route e Query String
- **Route Params**: `id`, `kind`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['recipients', 'auditLogs']`
- **Service / Action Calls**: `$this->storage->extension()`, `$this->storage->original()`, `$this->storage->signed()`, `$this->certificate->render()`, `$this->audit->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `match ($kind) => 'original'`
  - Branch: `match ($kind) => 'signed'`
  - Branch: `match ($kind) => 'certificate'`
  - Branch: `match ($kind) => default`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/signatures/envelopes/{id}/recipients/{recipientId}/graphometric`

- **Route Name**: `signatures.envelopes.graphometric`
- **Action**: `Modules\ElectronicSignature\Http\Controllers\GraphometricSignatureController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature`

#### Parametri di Route e Query String
- **Route Params**: `id`, `recipientId`
- **Query/Input Estratti**:
  - `consent_terms`
  - `consent_legal`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ElectronicSignature\Http\Requests\RecordGraphometricSignatureRequest`
  - `authorize()`: `return Gate::allows('signatures.send');`
  - **Regole**:
    - `strokes`: `['required', 'array', 'min:8', 'max:20000']`
    - `strokes.*.x`: `['required', 'numeric', 'between:0,10000']`
    - `strokes.*.y`: `['required', 'numeric', 'between:0,10000']`
    - `strokes.*.pressure`: `['required', 'numeric', 'between:0,1']`
    - `strokes.*.t`: `['required', 'numeric', 'between:0,600000']`
    - `strokes.*.stroke`: `['nullable', 'integer', 'between:0,500']`
    - `strokes.*.tilt_x`: `['nullable', 'numeric', 'between:-90,90']`
    - `strokes.*.tilt_y`: `['nullable', 'numeric', 'between:-90,90']`
    - `canvas`: `['required', 'array']`
    - `canvas.width`: `['required', 'integer', 'between:100,4000']`
    - `canvas.height`: `['required', 'integer', 'between:40,2000']`
    - `device`: `['nullable', 'array']`
    - `device.name`: `['nullable', 'string', 'max:120']`
    - `device.pressure_supported`: `['nullable', 'boolean']`
    - `image`: `['nullable', 'string', 'max:700000', 'regex:#^data:image/png;base64,[A-Za-z0-9+/=]+$#']`
    - `consent_terms`: `['required', 'accepted']`
    - `consent_legal`: `['required', 'accepted']`
    - `identity`: `['nullable', 'array']`
    - `identity.id_document_type`: `['nullable', 'string', 'max:40']`
    - `identity.id_document_number`: `['nullable', 'string', 'max:60']`
    - `identity.fiscal_code`: `['nullable', 'string', 'max:32']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($result, 'signatures.message.graphometricRecorded')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->graphometric->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/signatures/envelopes/{id}/remind`

- **Route Name**: `signatures.envelopes.remind`
- **Action**: `Modules\ElectronicSignature\Http\Controllers\EnvelopeController@remind`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(['reminded' => $count], 'signatures.message.reminded')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->envelopes->remind()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/signatures/envelopes/{id}/send`

- **Route Name**: `signatures.envelopes.send`
- **Action**: `Modules\ElectronicSignature\Http\Controllers\EnvelopeController@send`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ElectronicSignature\Http\Resources\EnvelopeResource`
  - `id`: `$this->id`
  - `signable_type`: `$this->signable_type`
  - `signable_id`: `$this->signable_id`
  - `verification_code`: `$this->verification_code`
  - `title`: `$this->title`
  - `subject`: `$this->subject`
  - `message`: `$this->message`
  - `required_level`: `$this->required_level->value`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `routing_mode`: `$this->routing_mode->value`
  - `status`: `$this->status->value`
  - `provider`: `$this->provider->value`
  - `provider_config_id`: `$this->provider_config_id`
  - `locale`: `$this->locale`
  - `document_format`: `$this->document_format`
  - `file_name`: `$this->file_name`
  - `original_sha256`: `$this->original_sha256`
  - `signed_sha256`: `$this->signed_sha256`
  - `has_signed_document`: `$this->signed_path !== null`
  - `sandbox`: `(bool) ($this->metadata['sandbox'] ?? false)`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `recipients`: `RecipientResource::collection($this->whenLoaded('recipients'))`
  - **Nested Resource `Modules\ElectronicSignature\Http\Resources\RecipientResource`**:
    - `id`: `$this->id`
    - `signing_order`: `$this->signing_order`
    - `role`: `$this->role->value`
    - `full_name`: `$this->full_name`
    - `email`: `$this->email`
    - `phone`: `$this->phone`
    - `auth_method`: `$this->auth_method->value`
    - `signature_box`: `$this->signature_box`
    - `status`: `$this->status->value`
    - `notified_at`: `$this->notified_at?->toIso8601String()`
    - `viewed_at`: `$this->viewed_at?->toIso8601String()`
    - `signed_at`: `$this->signed_at?->toIso8601String()`
    - `declined_at`: `$this->declined_at?->toIso8601String()`
    - `decline_reason`: `$this->decline_reason`
    - `signature_method`: `$this->signature_method`
    - `certificate_serial`: `$this->certificate_serial`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->envelopes->send()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/signatures/envelopes/{id}/void`

- **Route Name**: `signatures.envelopes.void`
- **Action**: `Modules\ElectronicSignature\Http\Controllers\EnvelopeController@void`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ElectronicSignature\Http\Requests\VoidEnvelopeRequest`
  - `authorize()`: `return Gate::allows('signatures.send');`
  - **Regole**:
    - `reason`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ElectronicSignature\Http\Resources\EnvelopeResource`
  - `id`: `$this->id`
  - `signable_type`: `$this->signable_type`
  - `signable_id`: `$this->signable_id`
  - `verification_code`: `$this->verification_code`
  - `title`: `$this->title`
  - `subject`: `$this->subject`
  - `message`: `$this->message`
  - `required_level`: `$this->required_level->value`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `routing_mode`: `$this->routing_mode->value`
  - `status`: `$this->status->value`
  - `provider`: `$this->provider->value`
  - `provider_config_id`: `$this->provider_config_id`
  - `locale`: `$this->locale`
  - `document_format`: `$this->document_format`
  - `file_name`: `$this->file_name`
  - `original_sha256`: `$this->original_sha256`
  - `signed_sha256`: `$this->signed_sha256`
  - `has_signed_document`: `$this->signed_path !== null`
  - `sandbox`: `(bool) ($this->metadata['sandbox'] ?? false)`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `recipients`: `RecipientResource::collection($this->whenLoaded('recipients'))`
  - **Nested Resource `Modules\ElectronicSignature\Http\Resources\RecipientResource`**:
    - `id`: `$this->id`
    - `signing_order`: `$this->signing_order`
    - `role`: `$this->role->value`
    - `full_name`: `$this->full_name`
    - `email`: `$this->email`
    - `phone`: `$this->phone`
    - `auth_method`: `$this->auth_method->value`
    - `signature_box`: `$this->signature_box`
    - `status`: `$this->status->value`
    - `notified_at`: `$this->notified_at?->toIso8601String()`
    - `viewed_at`: `$this->viewed_at?->toIso8601String()`
    - `signed_at`: `$this->signed_at?->toIso8601String()`
    - `declined_at`: `$this->declined_at?->toIso8601String()`
    - `decline_reason`: `$this->decline_reason`
    - `signature_method`: `$this->signature_method`
    - `certificate_serial`: `$this->certificate_serial`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'recipients'`
- **Service / Action Calls**: `$this->envelopes->void()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/signatures/lookups`

- **Route Name**: `signatures.lookups`
- **Action**: `Modules\ElectronicSignature\Http\Controllers\LookupController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\ElectronicSignature\Http\Resources\ProviderConfigResource`
  - `id`: `$this->id`
  - `provider`: `$this->provider->value`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `name`: `$this->name`
  - `is_sandbox`: `$this->is_sandbox`
  - `is_active`: `$this->is_active`
  - `is_default`: `$this->is_default`
  - `has_certificate`: `$this->certificate_path !== null && $this->certificate_path !== ''`
  - `configured_credentials`: `array_keys(array_filter($credentials, static fn(mixed $value): bool => is_string($value) && $value !== ''))`
  - `settings`: `$this->settings`
  - `last_tested_at`: `$this->last_tested_at?->toIso8601String()`
  - `last_test_status`: `$this->last_test_status`
  - `last_test_message`: `$this->last_test_message`
  - `created_at`: `$this->created_at?->toIso8601String()`
- **JsonResource**: `Modules\ElectronicSignature\Http\Resources\TemplateResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `document_type`: `$this->document_type`
  - `required_level`: `$this->required_level->value`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `provider_config_id`: `$this->provider_config_id`
  - `routing_mode`: `$this->routing_mode->value`
  - `expiration_days`: `$this->expiration_days`
  - `reminder_days`: `$this->reminder_days ?? []`
  - `min_amount`: `$this->min_amount`
  - `amount_currency`: `$this->amount_currency`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->providers->capabilities()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/signatures/policy`

- **Route Name**: `signatures.policy`
- **Action**: `Modules\ElectronicSignature\Http\Controllers\LookupController@policy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ElectronicSignature\Http\Requests\PolicyQueryRequest`
  - `authorize()`: `return Gate::allows('signatures.view');`
  - **Regole**:
    - `document_type`: `['required', Rule::enum(SignableType::class)]`
    - `amount`: `['nullable', 'numeric', 'min:0', 'max:999999999999']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\ElectronicSignature\Http\Resources\TemplateResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `document_type`: `$this->document_type`
  - `required_level`: `$this->required_level->value`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `provider_config_id`: `$this->provider_config_id`
  - `routing_mode`: `$this->routing_mode->value`
  - `expiration_days`: `$this->expiration_days`
  - `reminder_days`: `$this->reminder_days ?? []`
  - `min_amount`: `$this->min_amount`
  - `amount_currency`: `$this->amount_currency`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->policy->template()`, `$this->policy->minimumLevel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/signatures/preview`

- **Route Name**: `signatures.preview`
- **Action**: `Modules\ElectronicSignature\Http\Controllers\EnvelopeController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ElectronicSignature\Http\Requests\PreviewDocumentRequest`
  - `authorize()`: `return Gate::allows('signatures.send');`
  - **Regole**:
    - `signable_type`: `['required', Rule::enum(SignableType::class), Rule::notIn([SignableType::Upload->value])]`
    - `signable_id`: `['required', 'uuid']`
    - `locale`: `['nullable', 'string', Rule::in(array_merge(Translation::SUPPORTED_LOCALES, array_keys(Translation::REGIONAL_LOCALES)))]`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->envelopes->preview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/signatures/providers`

- **Route Name**: `signatures.providers.index`
- **Action**: `Modules\ElectronicSignature\Http\Controllers\ProviderConfigController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\ElectronicSignature\Http\Resources\ProviderConfigResource`
  - `id`: `$this->id`
  - `provider`: `$this->provider->value`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `name`: `$this->name`
  - `is_sandbox`: `$this->is_sandbox`
  - `is_active`: `$this->is_active`
  - `is_default`: `$this->is_default`
  - `has_certificate`: `$this->certificate_path !== null && $this->certificate_path !== ''`
  - `configured_credentials`: `array_keys(array_filter($credentials, static fn(mixed $value): bool => is_string($value) && $value !== ''))`
  - `settings`: `$this->settings`
  - `last_tested_at`: `$this->last_tested_at?->toIso8601String()`
  - `last_test_status`: `$this->last_test_status`
  - `last_test_message`: `$this->last_test_message`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/signatures/providers`

- **Route Name**: `signatures.providers.store`
- **Action**: `Modules\ElectronicSignature\Http\Controllers\ProviderConfigController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ElectronicSignature\Http\Requests\SaveProviderConfigRequest`
  - `authorize()`: `return Gate::allows('signatures.configure');`
  - `prepareForValidation()`: `// Multipart bodies carry booleans as strings.
foreach (['is_sandbox', 'is_active', 'is_default'] as $flag) {
    if ($this->has($flag)) {
        $this->merge([$flag => filter_var($this->input($flag), FILTER_VALIDATE_BOOLEAN, FILTER_NULL_ON_FAILURE) ?? $this->input($flag)]);
    }
}`
  - **Regole**:
    - `provider`: `[$this->isMethod('POST') ? 'required' : 'sometimes', Rule::enum(ProviderType::class)]`
    - `jurisdiction`: `['required', Rule::enum(ProviderJurisdiction::class)]`
    - `name`: `['required', 'string', 'max:160']`
    - `credentials`: `['nullable', 'array']`
    - `credentials.*`: `['nullable', 'string', 'max:8000']`
    - `settings`: `['nullable', 'array']`
    - `settings.base_url`: `['nullable', 'url:https', 'max:300']`
    - `settings.endpoints`: `['nullable', 'array']`
    - `settings.endpoints.*`: `['nullable', 'string', 'max:200']`
    - `is_sandbox`: `['required', 'boolean']`
    - `is_active`: `['required', 'boolean']`
    - `is_default`: `['required', 'boolean']`
    - `certificate`: `['nullable', 'file', 'max:512', 'extensions:p12,pfx']`
    - `certificate_password`: `['nullable', 'string', 'max:200', 'required_with:certificate']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\ElectronicSignature\Http\Resources\ProviderConfigResource`
  - `id`: `$this->id`
  - `provider`: `$this->provider->value`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `name`: `$this->name`
  - `is_sandbox`: `$this->is_sandbox`
  - `is_active`: `$this->is_active`
  - `is_default`: `$this->is_default`
  - `has_certificate`: `$this->certificate_path !== null && $this->certificate_path !== ''`
  - `configured_credentials`: `array_keys(array_filter($credentials, static fn(mixed $value): bool => is_string($value) && $value !== ''))`
  - `settings`: `$this->settings`
  - `last_tested_at`: `$this->last_tested_at?->toIso8601String()`
  - `last_test_status`: `$this->last_test_status`
  - `last_test_message`: `$this->last_test_message`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: Sì (`DB::transaction`)
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/signatures/providers/{id}`

- **Route Name**: `signatures.providers.update`
- **Action**: `Modules\ElectronicSignature\Http\Controllers\ProviderConfigController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ElectronicSignature\Http\Requests\SaveProviderConfigRequest`
  - `authorize()`: `return Gate::allows('signatures.configure');`
  - `prepareForValidation()`: `// Multipart bodies carry booleans as strings.
foreach (['is_sandbox', 'is_active', 'is_default'] as $flag) {
    if ($this->has($flag)) {
        $this->merge([$flag => filter_var($this->input($flag), FILTER_VALIDATE_BOOLEAN, FILTER_NULL_ON_FAILURE) ?? $this->input($flag)]);
    }
}`
  - **Regole**:
    - `provider`: `[$this->isMethod('POST') ? 'required' : 'sometimes', Rule::enum(ProviderType::class)]`
    - `jurisdiction`: `['required', Rule::enum(ProviderJurisdiction::class)]`
    - `name`: `['required', 'string', 'max:160']`
    - `credentials`: `['nullable', 'array']`
    - `credentials.*`: `['nullable', 'string', 'max:8000']`
    - `settings`: `['nullable', 'array']`
    - `settings.base_url`: `['nullable', 'url:https', 'max:300']`
    - `settings.endpoints`: `['nullable', 'array']`
    - `settings.endpoints.*`: `['nullable', 'string', 'max:200']`
    - `is_sandbox`: `['required', 'boolean']`
    - `is_active`: `['required', 'boolean']`
    - `is_default`: `['required', 'boolean']`
    - `certificate`: `['nullable', 'file', 'max:512', 'extensions:p12,pfx']`
    - `certificate_password`: `['nullable', 'string', 'max:200', 'required_with:certificate']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ElectronicSignature\Http\Resources\ProviderConfigResource`
  - `id`: `$this->id`
  - `provider`: `$this->provider->value`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `name`: `$this->name`
  - `is_sandbox`: `$this->is_sandbox`
  - `is_active`: `$this->is_active`
  - `is_default`: `$this->is_default`
  - `has_certificate`: `$this->certificate_path !== null && $this->certificate_path !== ''`
  - `configured_credentials`: `array_keys(array_filter($credentials, static fn(mixed $value): bool => is_string($value) && $value !== ''))`
  - `settings`: `$this->settings`
  - `last_tested_at`: `$this->last_tested_at?->toIso8601String()`
  - `last_test_status`: `$this->last_test_status`
  - `last_test_message`: `$this->last_test_message`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: Sì (`DB::transaction`)
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/signatures/providers/{id}`

- **Route Name**: `signatures.providers.destroy`
- **Action**: `Modules\ElectronicSignature\Http\Controllers\ProviderConfigController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404, 409)
- **Inline Response**: `successResponse(null, 'signatures.message.deleted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->storage->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($inUse)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/signatures/providers/{id}/test`

- **Route Name**: `signatures.providers.test`
- **Action**: `Modules\ElectronicSignature\Http\Controllers\ProviderConfigController@test`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ElectronicSignature\Http\Resources\ProviderConfigResource`
  - `id`: `$this->id`
  - `provider`: `$this->provider->value`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `name`: `$this->name`
  - `is_sandbox`: `$this->is_sandbox`
  - `is_active`: `$this->is_active`
  - `is_default`: `$this->is_default`
  - `has_certificate`: `$this->certificate_path !== null && $this->certificate_path !== ''`
  - `configured_credentials`: `array_keys(array_filter($credentials, static fn(mixed $value): bool => is_string($value) && $value !== ''))`
  - `settings`: `$this->settings`
  - `last_tested_at`: `$this->last_tested_at?->toIso8601String()`
  - `last_test_status`: `$this->last_test_status`
  - `last_test_message`: `$this->last_test_message`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->providers->provider()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/signatures/templates`

- **Route Name**: `signatures.templates.index`
- **Action**: `Modules\ElectronicSignature\Http\Controllers\TemplateController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\ElectronicSignature\Http\Resources\TemplateResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `document_type`: `$this->document_type`
  - `required_level`: `$this->required_level->value`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `provider_config_id`: `$this->provider_config_id`
  - `routing_mode`: `$this->routing_mode->value`
  - `expiration_days`: `$this->expiration_days`
  - `reminder_days`: `$this->reminder_days ?? []`
  - `min_amount`: `$this->min_amount`
  - `amount_currency`: `$this->amount_currency`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/signatures/templates`

- **Route Name**: `signatures.templates.store`
- **Action**: `Modules\ElectronicSignature\Http\Controllers\TemplateController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ElectronicSignature\Http\Requests\SaveTemplateRequest`
  - `authorize()`: `return Gate::allows('signatures.configure');`
  - **Regole**:
    - `name`: `['required', 'string', 'max:160']`
    - `document_type`: `['required', Rule::enum(SignableType::class)]`
    - `required_level`: `['required', Rule::enum(SignatureLevel::class)]`
    - `jurisdiction`: `['required', Rule::enum(Jurisdiction::class)]`
    - `provider_config_id`: `['nullable', 'uuid', Rule::exists('signature_provider_configs', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `routing_mode`: `['required', Rule::enum(RoutingMode::class)]`
    - `expiration_days`: `['required', 'integer', 'min:1', 'max:90']`
    - `reminder_days`: `['nullable', 'array', 'max:5']`
    - `reminder_days.*`: `['integer', 'min:1', 'max:60']`
    - `min_amount`: `['nullable', 'numeric', 'min:0', 'max:999999999999']`
    - `amount_currency`: `['nullable', 'string', 'size:3', Rule::in(['CHF', 'EUR'])]`
    - `is_active`: `['required', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\ElectronicSignature\Http\Resources\TemplateResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `document_type`: `$this->document_type`
  - `required_level`: `$this->required_level->value`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `provider_config_id`: `$this->provider_config_id`
  - `routing_mode`: `$this->routing_mode->value`
  - `expiration_days`: `$this->expiration_days`
  - `reminder_days`: `$this->reminder_days ?? []`
  - `min_amount`: `$this->min_amount`
  - `amount_currency`: `$this->amount_currency`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/signatures/templates/{id}`

- **Route Name**: `signatures.templates.update`
- **Action**: `Modules\ElectronicSignature\Http\Controllers\TemplateController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ElectronicSignature\Http\Requests\SaveTemplateRequest`
  - `authorize()`: `return Gate::allows('signatures.configure');`
  - **Regole**:
    - `name`: `['required', 'string', 'max:160']`
    - `document_type`: `['required', Rule::enum(SignableType::class)]`
    - `required_level`: `['required', Rule::enum(SignatureLevel::class)]`
    - `jurisdiction`: `['required', Rule::enum(Jurisdiction::class)]`
    - `provider_config_id`: `['nullable', 'uuid', Rule::exists('signature_provider_configs', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `routing_mode`: `['required', Rule::enum(RoutingMode::class)]`
    - `expiration_days`: `['required', 'integer', 'min:1', 'max:90']`
    - `reminder_days`: `['nullable', 'array', 'max:5']`
    - `reminder_days.*`: `['integer', 'min:1', 'max:60']`
    - `min_amount`: `['nullable', 'numeric', 'min:0', 'max:999999999999']`
    - `amount_currency`: `['nullable', 'string', 'size:3', Rule::in(['CHF', 'EUR'])]`
    - `is_active`: `['required', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ElectronicSignature\Http\Resources\TemplateResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `document_type`: `$this->document_type`
  - `required_level`: `$this->required_level->value`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `provider_config_id`: `$this->provider_config_id`
  - `routing_mode`: `$this->routing_mode->value`
  - `expiration_days`: `$this->expiration_days`
  - `reminder_days`: `$this->reminder_days ?? []`
  - `min_amount`: `$this->min_amount`
  - `amount_currency`: `$this->amount_currency`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/signatures/templates/{id}`

- **Route Name**: `signatures.templates.destroy`
- **Action**: `Modules\ElectronicSignature\Http\Controllers\TemplateController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'signatures.message.deleted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/signatures/trust-lists`

- **Route Name**: `signatures.trust-lists.index`
- **Action**: `Modules\ElectronicSignature\Http\Controllers\SignatureValidatorController@trustLists`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->trustLists->status())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->trustLists->status()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/signatures/trust-lists/sync`

- **Route Name**: `signatures.trust-lists.sync`
- **Action**: `Modules\ElectronicSignature\Http\Controllers\SignatureValidatorController@syncTrustLists`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ElectronicSignature\Http\Requests\SyncTrustListsRequest`
  - `authorize()`: `return Gate::allows('signatures.configure');`
  - **Regole**:
    - `source`: `['nullable', 'string', Rule::in(SignatureTrustAnchor::Sources)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->trustLists->status(), 'signatures.message.trustListsSynced')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->trustLists->sync()`, `$this->trustLists->status()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('source'))`
  - Branch: `catch (SignatureException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/signatures/validator`

- **Route Name**: `signatures.validator`
- **Action**: `Modules\ElectronicSignature\Http\Controllers\SignatureValidatorController@validateFile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:electronic_signature`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ElectronicSignature\Http\Requests\ValidateSignatureFileRequest`
  - `authorize()`: `return Gate::allows('signatures.view');`
  - **Regole**:
    - `file`: `['required', 'file', 'max:15360', 'extensions:pdf,p7m,p7s,p7,xml']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->validator->validate((string) file_get_contents((string) $file->getRealPath()), $file->getClientOriginalName()), 'signatures.message.validated')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->validator->validate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/webhooks/signatures/{provider}`

- **Route Name**: `signatures.webhooks.handle`
- **Action**: `Modules\ElectronicSignature\Http\Controllers\SignatureWebhookController@handle`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:120,1`

#### Parametri di Route e Query String
- **Route Params**: `provider`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 404)
- **Inline Response**: `successResponse(['received' => true], 'signatures.message.callbackAccepted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'providerConfig'`
- **Service / Action Calls**: `$this->providers->provider()`, `$this->tenantContext->setTenant()`, `$this->signing->applyWebhook()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($type === null || $type === ProviderType::Native)`
  - Branch: `if ($envelope === null || !$tenant instanceof Tenant)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

