# Modulo: DATA RESIDENCY

Totale endpoint: **14**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `POST` | `/api/v1/sovereignty/attestations/generate` | `sovereignty.attestations.generate` | `Modules\DataResidency\Presentation\Http\Controllers\DataResidencyController@generateAttestation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sovereignty_attestation` |
| `GET|HEAD` | `/api/v1/sovereignty/attestations/{id}` | `sovereignty.attestations.show` | `Modules\DataResidency\Presentation\Http\Controllers\DataResidencyController@attestation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sovereignty_attestation` |
| `GET|HEAD` | `/api/v1/sovereignty/attestations/{id}/pdf` | `sovereignty.attestations.pdf` | `Modules\DataResidency\Presentation\Http\Controllers\DataResidencyController@attestationPdf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sovereignty_attestation` |
| `GET|HEAD` | `/api/v1/sovereignty/byok` | `sovereignty.byok` | `Modules\DataResidency\Presentation\Http\Controllers\DataResidencyController@envelopes` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sovereignty_byok` |
| `GET|HEAD` | `/api/v1/sovereignty/byok/audit-logs` | `sovereignty.byok.audit` | `Modules\DataResidency\Presentation\Http\Controllers\DataResidencyController@auditLogs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sovereignty_byok` |
| `POST` | `/api/v1/sovereignty/byok/configure` | `sovereignty.byok.configure` | `Modules\DataResidency\Presentation\Http\Controllers\DataResidencyController@configureByok` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sovereignty_byok` |
| `POST` | `/api/v1/sovereignty/byok/{id}/kill-switch` | `sovereignty.byok.kill-switch` | `Modules\DataResidency\Presentation\Http\Controllers\DataResidencyController@killSwitch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sovereignty_killswitch` |
| `POST` | `/api/v1/sovereignty/byok/{id}/rotate` | `sovereignty.byok.rotate` | `Modules\DataResidency\Presentation\Http\Controllers\DataResidencyController@rotate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sovereignty_byok` |
| `GET|HEAD` | `/api/v1/sovereignty/cross-border-rules` | `sovereignty.rules` | `Modules\DataResidency\Presentation\Http\Controllers\DataResidencyController@crossBorderRules` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sovereignty_policy` |
| `POST` | `/api/v1/sovereignty/cross-border-rules/validate` | `sovereignty.rules.validate` | `Modules\DataResidency\Presentation\Http\Controllers\DataResidencyController@validateTransfer` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sovereignty_policy` |
| `GET|HEAD` | `/api/v1/sovereignty/dashboard` | `sovereignty.dashboard` | `Modules\DataResidency\Presentation\Http\Controllers\DataResidencyController@dashboard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sovereignty_policy` |
| `GET|HEAD` | `/api/v1/sovereignty/nodes` | `sovereignty.nodes` | `Modules\DataResidency\Presentation\Http\Controllers\DataResidencyController@nodes` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sovereignty_policy` |
| `GET|HEAD` | `/api/v1/sovereignty/policies` | `sovereignty.policies` | `Modules\DataResidency\Presentation\Http\Controllers\DataResidencyController@policies` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sovereignty_policy` |
| `POST` | `/api/v1/sovereignty/policies` | `sovereignty.policies.enforce` | `Modules\DataResidency\Presentation\Http\Controllers\DataResidencyController@enforcePolicy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sovereignty_policy` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `POST /api/v1/sovereignty/attestations/generate`

- **Route Name**: `sovereignty.attestations.generate`
- **Action**: `Modules\DataResidency\Presentation\Http\Controllers\DataResidencyController@generateAttestation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sovereignty_attestation`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `legal_entity_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DataResidency\Presentation\Http\Requests\GenerateAttestationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `legal_entity_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\DataResidency\Presentation\Http\Resources\AttestationResource`
  - `id`: `$this->id`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `certificate_number`: `$this->certificate_number`
  - `jurisdiction_zone`: `$this->jurisdiction_zone`
  - `compliance_frameworks`: `$this->compliance_frameworks_json`
  - `sha256_payload_hash`: `$this->sha256_payload_hash`
  - `signer_key_fingerprint`: `$this->signer_key_fingerprint`
  - `issued_at`: `$this->issued_at->toIso8601String()`
  - `valid_until`: `$this->valid_until->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sovereignty/attestations/{id}`

- **Route Name**: `sovereignty.attestations.show`
- **Action**: `Modules\DataResidency\Presentation\Http\Controllers\DataResidencyController@attestation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sovereignty_attestation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\DataResidency\Presentation\Http\Resources\AttestationResource`
  - `id`: `$this->id`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `certificate_number`: `$this->certificate_number`
  - `jurisdiction_zone`: `$this->jurisdiction_zone`
  - `compliance_frameworks`: `$this->compliance_frameworks_json`
  - `sha256_payload_hash`: `$this->sha256_payload_hash`
  - `signer_key_fingerprint`: `$this->signer_key_fingerprint`
  - `issued_at`: `$this->issued_at->toIso8601String()`
  - `valid_until`: `$this->valid_until->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sovereignty/attestations/{id}/pdf`

- **Route Name**: `sovereignty.attestations.pdf`
- **Action**: `Modules\DataResidency\Presentation\Http\Controllers\DataResidencyController@attestationPdf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sovereignty_attestation`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `locale`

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

### `GET|HEAD /api/v1/sovereignty/byok`

- **Route Name**: `sovereignty.byok`
- **Action**: `Modules\DataResidency\Presentation\Http\Controllers\DataResidencyController@envelopes`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sovereignty_byok`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\DataResidency\Presentation\Http\Resources\KeyEnvelopeResource`
  - `id`: `$this->id`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `mode`: `$this->key_management_mode->value`
  - `provider_type`: `$this->provider_type->value`
  - `external_key_uri`: `$this->external_key_uri`
  - `current_key_version`: `$this->current_key_version`
  - `status`: `$this->status->value`
  - `dek_cache_ttl_seconds`: `$this->dek_cache_ttl_seconds`
  - `rotation_interval_days`: `$this->rotation_interval_days`
  - `last_rotated_at`: `$this->last_rotated_at?->toIso8601String()`
  - `next_rotation_due_at`: `$this->next_rotation_due_at?->toIso8601String()`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `revocation_reason`: `$this->revocation_reason`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sovereignty/byok/audit-logs`

- **Route Name**: `sovereignty.byok.audit`
- **Action**: `Modules\DataResidency\Presentation\Http\Controllers\DataResidencyController@auditLogs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sovereignty_byok`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `operation`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\DataResidency\Presentation\Http\Resources\AuditEntryResource`
  - `id`: `$this->id`
  - `kms_configuration_id`: `$this->kms_configuration_id`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `operation`: `$this->operation`
  - `key_version`: `$this->key_version`
  - `actor_type`: `$this->actor_type`
  - `actor_id`: `$this->actor_id`
  - `source_node_code`: `$this->source_node_code`
  - `outcome`: `$this->outcome`
  - `latency_ms`: `$this->latency_ms`
  - `previous_entry_hash`: `$this->previous_entry_hash`
  - `entry_hash`: `$this->entry_hash`
  - `occurred_at`: `$this->occurred_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sovereignty/byok/configure`

- **Route Name**: `sovereignty.byok.configure`
- **Action**: `Modules\DataResidency\Presentation\Http\Controllers\DataResidencyController@configureByok`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sovereignty_byok`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `legal_entity_id`
  - `key_management_mode`
  - `provider_type`
  - `external_key_uri`
  - `kmip_endpoint`
  - `credentials` (default: `[]`)
  - `dek_cache_ttl_seconds` (default: `300`)
  - `rotation_interval_days` (default: `90`)
  - `dry_run`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DataResidency\Presentation\Http\Requests\ConfigureByokRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `legal_entity_id`: `['nullable', 'uuid']`
    - `key_management_mode`: `['required', Rule::enum(KeyManagementMode::class)]`
    - `provider_type`: `['required', Rule::enum(KmsProviderType::class)]`
    - `external_key_uri`: `['required', 'string', 'max:512']`
    - `kmip_endpoint`: `['nullable', 'url:https', 'max:255']`
    - `credentials`: `['nullable', 'array', 'max:12']`
    - `credentials.*`: `['nullable', 'string', 'max:4096']`
    - `dek_cache_ttl_seconds`: `['nullable', 'integer', 'min:0', 'max:900']`
    - `rotation_interval_days`: `['nullable', 'integer', 'min:1', 'max:730']`
    - `dry_run`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\DataResidency\Presentation\Http\Resources\KeyEnvelopeResource`
  - `id`: `$this->id`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `mode`: `$this->key_management_mode->value`
  - `provider_type`: `$this->provider_type->value`
  - `external_key_uri`: `$this->external_key_uri`
  - `current_key_version`: `$this->current_key_version`
  - `status`: `$this->status->value`
  - `dek_cache_ttl_seconds`: `$this->dek_cache_ttl_seconds`
  - `rotation_interval_days`: `$this->rotation_interval_days`
  - `last_rotated_at`: `$this->last_rotated_at?->toIso8601String()`
  - `next_rotation_due_at`: `$this->next_rotation_due_at?->toIso8601String()`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `revocation_reason`: `$this->revocation_reason`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sovereignty/byok/{id}/kill-switch`

- **Route Name**: `sovereignty.byok.kill-switch`
- **Action**: `Modules\DataResidency\Presentation\Http\Controllers\DataResidencyController@killSwitch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sovereignty_killswitch`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `action`
  - `confirmation_phrase`
  - `mfa_code`
  - `reason`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DataResidency\Presentation\Http\Requests\KillSwitchRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `action`: `['required', Rule::in([KeyLifecycleAction::Suspend->value, KeyLifecycleAction::CryptoShred->value])]`
    - `reason`: `['required', 'string', 'min:10', 'max:1000']`
    - `confirmation_phrase`: `['required', 'string', 'max:64']`
    - `mfa_code`: `['required', 'string', 'digits:6']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DataResidency\Presentation\Http\Resources\KeyEnvelopeResource`
  - `id`: `$this->id`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `mode`: `$this->key_management_mode->value`
  - `provider_type`: `$this->provider_type->value`
  - `external_key_uri`: `$this->external_key_uri`
  - `current_key_version`: `$this->current_key_version`
  - `status`: `$this->status->value`
  - `dek_cache_ttl_seconds`: `$this->dek_cache_ttl_seconds`
  - `rotation_interval_days`: `$this->rotation_interval_days`
  - `last_rotated_at`: `$this->last_rotated_at?->toIso8601String()`
  - `next_rotation_due_at`: `$this->next_rotation_due_at?->toIso8601String()`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `revocation_reason`: `$this->revocation_reason`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (trim((string) $request->input('confirmation_phrase')) !== $phrase)`
  - Branch: `if (!$twoFactor->isEnabled($user) || $twoFactor->verifyCode($user, (string) $request->input('mfa_code'), null) === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sovereignty/byok/{id}/rotate`

- **Route Name**: `sovereignty.byok.rotate`
- **Action**: `Modules\DataResidency\Presentation\Http\Controllers\DataResidencyController@rotate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sovereignty_byok`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DataResidency\Presentation\Http\Requests\RotateByokRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DataResidency\Presentation\Http\Resources\KeyEnvelopeResource`
  - `id`: `$this->id`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `mode`: `$this->key_management_mode->value`
  - `provider_type`: `$this->provider_type->value`
  - `external_key_uri`: `$this->external_key_uri`
  - `current_key_version`: `$this->current_key_version`
  - `status`: `$this->status->value`
  - `dek_cache_ttl_seconds`: `$this->dek_cache_ttl_seconds`
  - `rotation_interval_days`: `$this->rotation_interval_days`
  - `last_rotated_at`: `$this->last_rotated_at?->toIso8601String()`
  - `next_rotation_due_at`: `$this->next_rotation_due_at?->toIso8601String()`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `revocation_reason`: `$this->revocation_reason`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sovereignty/cross-border-rules`

- **Route Name**: `sovereignty.rules`
- **Action**: `Modules\DataResidency\Presentation\Http\Controllers\DataResidencyController@crossBorderRules`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sovereignty_policy`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\DataResidency\Presentation\Http\Resources\TransferRuleResource`
  - `id`: `$this->id`
  - `is_statutory_baseline`: `$this->tenant_id === null`
  - `source_jurisdiction`: `$this->source_jurisdiction`
  - `destination_country_iso2`: `$this->destination_country_iso2`
  - `destination_country_name`: `$this->destination_country_name`
  - `has_ch_adequacy`: `$this->has_ch_adequacy`
  - `has_eu_adequacy`: `$this->has_eu_adequacy`
  - `decision_status`: `$this->decision_status->value`
  - `legal_basis_reference`: `$this->legal_basis_reference`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sovereignty/cross-border-rules/validate`

- **Route Name**: `sovereignty.rules.validate`
- **Action**: `Modules\DataResidency\Presentation\Http\Controllers\DataResidencyController@validateTransfer`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sovereignty_policy`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `legal_entity_id`
  - `purpose`
  - `target`
  - `destination_country_iso2`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DataResidency\Presentation\Http\Requests\ValidateTransferRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `legal_entity_id`: `['nullable', 'uuid']`
    - `purpose`: `['required', 'string', 'max:64']`
    - `target`: `['required', 'string', 'max:2048']`
    - `destination_country_iso2`: `['nullable', 'string', 'size:2', 'alpha']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new ValidateCrossBorderTransferCommand($this->tenantId(), $request->filled('legal_entity_id') ? (string) $request->input('legal_entity_id') : null, (string) $request->input('purpose'), (string) $request->input('target'), $request->filled('destination_country_iso2') ? (string) $request->input('destination_country_iso2') : null)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sovereignty/dashboard`

- **Route Name**: `sovereignty.dashboard`
- **Action**: `Modules\DataResidency\Presentation\Http\Controllers\DataResidencyController@dashboard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sovereignty_policy`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($handler->handle(new GetDataSovereigntyDashboardQuery($this->tenantId())))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sovereignty/nodes`

- **Route Name**: `sovereignty.nodes`
- **Action**: `Modules\DataResidency\Presentation\Http\Controllers\DataResidencyController@nodes`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sovereignty_policy`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `service_type`
  - `jurisdiction_zone`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DataResidency\Presentation\Http\Requests\ListNodesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `jurisdiction_zone`: `['nullable', Rule::enum(JurisdictionZone::class)]`
    - `service_type`: `['nullable', Rule::enum(SovereignServiceType::class)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\DataResidency\Presentation\Http\Resources\SovereignRegionNodeResource`
  - `id`: `$this->id`
  - `__spread_1__`: `$this->coordinates()->toArray()`
  - `service_type`: `$this->service_type->value`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('jurisdiction_zone'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sovereignty/policies`

- **Route Name**: `sovereignty.policies`
- **Action**: `Modules\DataResidency\Presentation\Http\Controllers\DataResidencyController@policies`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sovereignty_policy`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\DataResidency\Presentation\Http\Resources\ResidencyPolicyResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `scope_type`: `$this->scope_type->value`
  - `jurisdiction_zone`: `$this->jurisdiction_zone->value`
  - `compliance_frameworks`: `$this->jurisdiction_zone->complianceFrameworks()`
  - `primary_db_node_id`: `$this->primary_db_node_id`
  - `replica_db_node_ids`: `$this->replica_db_node_ids_json ?? []`
  - `s3_storage_node_id`: `$this->s3_storage_node_id`
  - `vector_db_node_id`: `$this->vector_db_node_id`
  - `ai_inference_node_id`: `$this->ai_inference_node_id`
  - `backup_node_id`: `$this->backup_node_id`
  - `queue_node_id`: `$this->queue_node_id`
  - `enforce_strict_egress_block`: `$this->enforce_strict_egress_block`
  - `allow_aggregated_non_pii_consolidation`: `$this->allow_aggregated_non_pii_consolidation`
  - `locked_at`: `$this->locked_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sovereignty/policies`

- **Route Name**: `sovereignty.policies.enforce`
- **Action**: `Modules\DataResidency\Presentation\Http\Controllers\DataResidencyController@enforcePolicy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sovereignty_policy`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `legal_entity_id`
  - `jurisdiction_zone`
  - `primary_db_node_id`
  - `replica_db_node_ids` (default: `[]`)
  - `s3_storage_node_id`
  - `vector_db_node_id`
  - `ai_inference_node_id`
  - `backup_node_id`
  - `queue_node_id`
  - `enforce_strict_egress_block` (default: `true`)
  - `allow_aggregated_non_pii_consolidation` (default: `true`)
  - `second_approver_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DataResidency\Presentation\Http\Requests\SaveResidencyPolicyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `legal_entity_id`: `['nullable', 'uuid']`
    - `jurisdiction_zone`: `['required', Rule::enum(JurisdictionZone::class)]`
    - `primary_db_node_id`: `['required', 'uuid']`
    - `replica_db_node_ids`: `['nullable', 'array', 'max:8']`
    - `replica_db_node_ids.*`: `['uuid', 'distinct']`
    - `s3_storage_node_id`: `['required', 'uuid']`
    - `vector_db_node_id`: `['required', 'uuid']`
    - `ai_inference_node_id`: `['required', 'uuid']`
    - `backup_node_id`: `['required', 'uuid']`
    - `queue_node_id`: `['required', 'uuid']`
    - `enforce_strict_egress_block`: `['nullable', 'boolean']`
    - `allow_aggregated_non_pii_consolidation`: `['nullable', 'boolean']`
    - `second_approver_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\DataResidency\Presentation\Http\Resources\ResidencyPolicyResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `scope_type`: `$this->scope_type->value`
  - `jurisdiction_zone`: `$this->jurisdiction_zone->value`
  - `compliance_frameworks`: `$this->jurisdiction_zone->complianceFrameworks()`
  - `primary_db_node_id`: `$this->primary_db_node_id`
  - `replica_db_node_ids`: `$this->replica_db_node_ids_json ?? []`
  - `s3_storage_node_id`: `$this->s3_storage_node_id`
  - `vector_db_node_id`: `$this->vector_db_node_id`
  - `ai_inference_node_id`: `$this->ai_inference_node_id`
  - `backup_node_id`: `$this->backup_node_id`
  - `queue_node_id`: `$this->queue_node_id`
  - `enforce_strict_egress_block`: `$this->enforce_strict_egress_block`
  - `allow_aggregated_non_pii_consolidation`: `$this->allow_aggregated_non_pii_consolidation`
  - `locked_at`: `$this->locked_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

