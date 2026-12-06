# Modulo: VOICE ASSISTANTS

Totale endpoint: **21**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `POST` | `/api/v1/voice/audio/transcribe-and-execute` | `voice.audio.execute` | `Modules\VoiceAssistants\Http\Controllers\AudioController@transcribeAndExecute` | `api, Illuminate\Routing\Middleware\ThrottleRequests:30,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:voice_assistant` |
| `GET|HEAD` | `/api/v1/voice/catalog/intents` | `voice.catalog.intents` | `Modules\VoiceAssistants\Http\Controllers\IntentController@intents` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:voice_assistant` |
| `GET|HEAD` | `/api/v1/voice/catalog/manifests` | `voice.catalog.manifests` | `Modules\VoiceAssistants\Http\Controllers\IntentController@manifests` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:voice_assistant` |
| `POST` | `/api/v1/voice/device/intents/execute` | `voice.public.device.execute` | `Modules\VoiceAssistants\Http\Controllers\IntentController@deviceExecute` | `api, Illuminate\Routing\Middleware\ThrottleRequests:120,1` |
| `POST` | `/api/v1/voice/intents/execute` | `voice.intents.execute` | `Modules\VoiceAssistants\Http\Controllers\IntentController@execute` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:voice_assistant` |
| `GET|HEAD` | `/api/v1/voice/linkings` | `voice.linkings.index` | `Modules\VoiceAssistants\Http\Controllers\LinkingController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:voice_assistant` |
| `POST` | `/api/v1/voice/linkings` | `voice.linkings.store` | `Modules\VoiceAssistants\Http\Controllers\LinkingController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:voice_assistant` |
| `POST` | `/api/v1/voice/linkings/pairing-code` | `voice.linkings.pairing-code` | `Modules\VoiceAssistants\Http\Controllers\LinkingController@pairingCode` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:voice_assistant` |
| `GET|HEAD` | `/api/v1/voice/linkings/{id}` | `voice.linkings.show` | `Modules\VoiceAssistants\Http\Controllers\LinkingController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:voice_assistant` |
| `PATCH` | `/api/v1/voice/linkings/{id}` | `voice.linkings.update` | `Modules\VoiceAssistants\Http\Controllers\LinkingController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:voice_assistant` |
| `DELETE` | `/api/v1/voice/linkings/{id}` | `voice.linkings.destroy` | `Modules\VoiceAssistants\Http\Controllers\LinkingController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:voice_assistant` |
| `PUT` | `/api/v1/voice/linkings/{id}/pin` | `voice.linkings.pin.set` | `Modules\VoiceAssistants\Http\Controllers\LinkingController@setPin` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:voice_assistant` |
| `DELETE` | `/api/v1/voice/linkings/{id}/pin` | `voice.linkings.pin.reset` | `Modules\VoiceAssistants\Http\Controllers\LinkingController@resetPin` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:voice_assistant` |
| `GET|HEAD` | `/api/v1/voice/logs` | `voice.logs.index` | `Modules\VoiceAssistants\Http\Controllers\LogController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:voice_assistant` |
| `GET|HEAD` | `/api/v1/voice/logs/{id}` | `voice.logs.show` | `Modules\VoiceAssistants\Http\Controllers\LogController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:voice_assistant` |
| `POST` | `/api/v1/voice/oauth/authorize` | `voice.oauth.authorize` | `Modules\VoiceAssistants\Http\Controllers\OAuthController@grant` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:voice_assistant` |
| `GET|HEAD` | `/api/v1/voice/oauth/setup` | `voice.oauth.setup` | `Modules\VoiceAssistants\Http\Controllers\OAuthController@setup` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:voice_assistant` |
| `POST` | `/api/v1/voice/oauth/token` | `voice.public.oauth.token` | `Modules\VoiceAssistants\Http\Controllers\OAuthController@token` | `api, Illuminate\Routing\Middleware\ThrottleRequests:30,1` |
| `POST` | `/api/v1/voice/pairing/redeem` | `voice.public.pairing.redeem` | `Modules\VoiceAssistants\Http\Controllers\OAuthController@redeem` | `api, Illuminate\Routing\Middleware\ThrottleRequests:10,1` |
| `POST` | `/api/v1/voice/webhooks/alexa` | `voice.public.webhooks.alexa` | `Modules\VoiceAssistants\Http\Controllers\WebhookController@alexa` | `api, Modules\VoiceAssistants\Http\Middleware\VerifyAlexaRequestSignature, Illuminate\Routing\Middleware\ThrottleRequests:120,1` |
| `POST` | `/api/v1/voice/webhooks/google-assistant` | `voice.public.webhooks.google` | `Modules\VoiceAssistants\Http\Controllers\WebhookController@google` | `api, Modules\VoiceAssistants\Http\Middleware\VerifyGoogleAssistantWebhook, Illuminate\Routing\Middleware\ThrottleRequests:120,1` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `POST /api/v1/voice/audio/transcribe-and-execute`

- **Route Name**: `voice.audio.execute`
- **Action**: `Modules\VoiceAssistants\Http\Controllers\AudioController@transcribeAndExecute`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:voice_assistant`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\VoiceAssistants\Http\Requests\TranscribeAudioRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `audio`: `['required', 'file', 'max:' . (int) config('voice_assistant.speech_to_text.max_audio_kilobytes', 5120), 'mimes:' . implode(',', (array) config('voice_assistant.speech_to_text.allowed_mimes', ['webm', 'wav', 'mp3', 'mp4', 'm4a', 'ogg']))]`
    - `voice_platform`: `['nullable', 'string', Rule::in(VoicePlatform::values())]`
    - `locale`: `['nullable', 'string', Rule::in(VoiceLocale::values())]`
    - `session_id`: `['nullable', 'string', 'max:191']`
    - `device_id`: `['nullable', 'string', 'max:191']`
    - `correlation_id`: `['nullable', 'string', 'max:64']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['transcript' => $result['transcript']] + $result['response']->toArray(), $result['response']->speech, Response::HTTP_OK, ['provider' => $result['provider'], 'locale' => $locale->value, 'speech_tag' => $locale->speechTag()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (SpeechToTextException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/voice/catalog/intents`

- **Route Name**: `voice.catalog.intents`
- **Action**: `Modules\VoiceAssistants\Http\Controllers\IntentController@intents`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:voice_assistant`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `locale` (default: `''`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($query->handle($locale, [])['intents'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/voice/catalog/manifests`

- **Route Name**: `voice.catalog.manifests`
- **Action**: `Modules\VoiceAssistants\Http\Controllers\IntentController@manifests`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:voice_assistant`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `locale` (default: `''`)
  - `platform` (default: `''`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($query->handle($locale, $platforms))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/voice/device/intents/execute`

- **Route Name**: `voice.public.device.execute`
- **Action**: `Modules\VoiceAssistants\Http\Controllers\IntentController@deviceExecute`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:120,1`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\VoiceAssistants\Http\Requests\ExecuteIntentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `voice_platform`: `['nullable', 'string', Rule::in(VoicePlatform::values())]`
    - `intent`: `['required_without:utterance', 'nullable', 'string', 'max:80']`
    - `utterance`: `['required_without:intent', 'nullable', 'string', 'max:1000']`
    - `slots`: `['nullable', 'array']`
    - `slots.*`: `['nullable', 'max:2000']`
    - `session_id`: `['nullable', 'string', 'max:191']`
    - `locale`: `['nullable', 'string', Rule::in(VoiceLocale::values())]`
    - `device_id`: `['nullable', 'string', 'max:191']`
    - `correlation_id`: `['nullable', 'string', 'max:64']`
- **FormRequest**: `Modules\VoiceAssistants\Application\Services\PersonalDeviceRequestBuilder`

#### Response Schema (Status: 200, 422)
- **Inline Response**: `successResponse($response->toArray(), $response->speech, Response::HTTP_OK, ['locale' => $linking->locale->value])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($linking === null)`
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/voice/intents/execute`

- **Route Name**: `voice.intents.execute`
- **Action**: `Modules\VoiceAssistants\Http\Controllers\IntentController@execute`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:voice_assistant`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\VoiceAssistants\Http\Requests\ExecuteIntentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `voice_platform`: `['nullable', 'string', Rule::in(VoicePlatform::values())]`
    - `intent`: `['required_without:utterance', 'nullable', 'string', 'max:80']`
    - `utterance`: `['required_without:intent', 'nullable', 'string', 'max:1000']`
    - `slots`: `['nullable', 'array']`
    - `slots.*`: `['nullable', 'max:2000']`
    - `session_id`: `['nullable', 'string', 'max:191']`
    - `locale`: `['nullable', 'string', Rule::in(VoiceLocale::values())]`
    - `device_id`: `['nullable', 'string', 'max:191']`
    - `correlation_id`: `['nullable', 'string', 'max:64']`
- **FormRequest**: `Modules\VoiceAssistants\Application\Services\PersonalDeviceRequestBuilder`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($response->toArray(), $response->speech, Response::HTTP_OK, ['locale' => $locale->value, 'speech_tag' => $locale->speechTag()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/voice/linkings`

- **Route Name**: `voice.linkings.index`
- **Action**: `Modules\VoiceAssistants\Http\Controllers\LinkingController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:voice_assistant`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\VoiceAssistants\Http\Resources\LinkingResource`
  - `id`: `$this->id`
  - `user_id`: `$this->user_id`
  - `user`: `$this->whenLoaded('user', fn(): array => ['id' => $this->user->id, 'name' => $this->user->name, 'email' => $this->user->email])`
  - `voice_platform`: `$this->voice_platform->value`
  - `display_name`: `$this->display_name`
  - `locale`: `$this->locale->value`
  - `oauth_client_id`: `$this->oauth_client_id`
  - `is_active`: `$this->is_active`
  - `has_pin`: `$this->hasPin()`
  - `pin_set_at`: `$this->pin_set_at?->toIso8601String()`
  - `pin_failed_attempts`: `$this->pin_failed_attempts`
  - `pin_locked`: `$this->isPinLocked()`
  - `pin_locked_until`: `$this->isPinLocked() ? $this->pin_locked_until?->toIso8601String() : null`
  - `pin_elevated_until`: `$this->isPinElevated() ? $this->voice_pin_verified_until?->toIso8601String() : null`
  - `allowed_voice_intents`: `$this->effectiveIntents()`
  - `last_used_at`: `$this->last_used_at?->toIso8601String()`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->scope->isAdmin()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/voice/linkings`

- **Route Name**: `voice.linkings.store`
- **Action**: `Modules\VoiceAssistants\Http\Controllers\LinkingController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:voice_assistant`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\VoiceAssistants\Http\Requests\StoreLinkingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `voice_platform`: `['required', 'string', Rule::in(VoicePlatform::values())]`
    - `locale`: `['required', 'string', Rule::in(VoiceLocale::values())]`
    - `display_name`: `['nullable', 'string', 'max:160']`
    - `device_fingerprint`: `['nullable', 'string', 'max:191']`
    - `allowed_voice_intents`: `['nullable', 'array']`
    - `allowed_voice_intents.*`: `['string', Rule::in(array_map(static fn(VoiceIntent $intent): string => $intent->value, VoiceIntent::configurable()))]`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\VoiceAssistants\Http\Resources\LinkingResource`
  - `id`: `$this->id`
  - `user_id`: `$this->user_id`
  - `user`: `$this->whenLoaded('user', fn(): array => ['id' => $this->user->id, 'name' => $this->user->name, 'email' => $this->user->email])`
  - `voice_platform`: `$this->voice_platform->value`
  - `display_name`: `$this->display_name`
  - `locale`: `$this->locale->value`
  - `oauth_client_id`: `$this->oauth_client_id`
  - `is_active`: `$this->is_active`
  - `has_pin`: `$this->hasPin()`
  - `pin_set_at`: `$this->pin_set_at?->toIso8601String()`
  - `pin_failed_attempts`: `$this->pin_failed_attempts`
  - `pin_locked`: `$this->isPinLocked()`
  - `pin_locked_until`: `$this->isPinLocked() ? $this->pin_locked_until?->toIso8601String() : null`
  - `pin_elevated_until`: `$this->isPinElevated() ? $this->voice_pin_verified_until?->toIso8601String() : null`
  - `allowed_voice_intents`: `$this->effectiveIntents()`
  - `last_used_at`: `$this->last_used_at?->toIso8601String()`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/voice/linkings/pairing-code`

- **Route Name**: `voice.linkings.pairing-code`
- **Action**: `Modules\VoiceAssistants\Http\Controllers\LinkingController@pairingCode`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:voice_assistant`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\VoiceAssistants\Http\Requests\PairingCodeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `voice_platform`: `['required', 'string', Rule::in([VoicePlatform::AppleSiriAppShortcuts->value, VoicePlatform::InAppVoiceWebRtc->value, VoicePlatform::GoogleAssistantAction->value])]`
    - `locale`: `['required', 'string', Rule::in(VoiceLocale::values())]`

#### Response Schema (Status: 201, 401, 403, 422)
- **Inline Response**: `createdResponse($pairing, __('voice_assistant.messages.pairing_created'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/voice/linkings/{id}`

- **Route Name**: `voice.linkings.show`
- **Action**: `Modules\VoiceAssistants\Http\Controllers\LinkingController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:voice_assistant`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\VoiceAssistants\Http\Resources\LinkingResource`
  - `id`: `$this->id`
  - `user_id`: `$this->user_id`
  - `user`: `$this->whenLoaded('user', fn(): array => ['id' => $this->user->id, 'name' => $this->user->name, 'email' => $this->user->email])`
  - `voice_platform`: `$this->voice_platform->value`
  - `display_name`: `$this->display_name`
  - `locale`: `$this->locale->value`
  - `oauth_client_id`: `$this->oauth_client_id`
  - `is_active`: `$this->is_active`
  - `has_pin`: `$this->hasPin()`
  - `pin_set_at`: `$this->pin_set_at?->toIso8601String()`
  - `pin_failed_attempts`: `$this->pin_failed_attempts`
  - `pin_locked`: `$this->isPinLocked()`
  - `pin_locked_until`: `$this->isPinLocked() ? $this->pin_locked_until?->toIso8601String() : null`
  - `pin_elevated_until`: `$this->isPinElevated() ? $this->voice_pin_verified_until?->toIso8601String() : null`
  - `allowed_voice_intents`: `$this->effectiveIntents()`
  - `last_used_at`: `$this->last_used_at?->toIso8601String()`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->scope->linking()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/voice/linkings/{id}`

- **Route Name**: `voice.linkings.update`
- **Action**: `Modules\VoiceAssistants\Http\Controllers\LinkingController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:voice_assistant`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\VoiceAssistants\Http\Requests\UpdateLinkingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `locale`: `['sometimes', 'string', Rule::in(VoiceLocale::values())]`
    - `display_name`: `['sometimes', 'nullable', 'string', 'max:160']`
    - `allowed_voice_intents`: `['sometimes', 'array']`
    - `allowed_voice_intents.*`: `['string', Rule::in(array_map(static fn(VoiceIntent $intent): string => $intent->value, VoiceIntent::configurable()))]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\VoiceAssistants\Http\Resources\LinkingResource`
  - `id`: `$this->id`
  - `user_id`: `$this->user_id`
  - `user`: `$this->whenLoaded('user', fn(): array => ['id' => $this->user->id, 'name' => $this->user->name, 'email' => $this->user->email])`
  - `voice_platform`: `$this->voice_platform->value`
  - `display_name`: `$this->display_name`
  - `locale`: `$this->locale->value`
  - `oauth_client_id`: `$this->oauth_client_id`
  - `is_active`: `$this->is_active`
  - `has_pin`: `$this->hasPin()`
  - `pin_set_at`: `$this->pin_set_at?->toIso8601String()`
  - `pin_failed_attempts`: `$this->pin_failed_attempts`
  - `pin_locked`: `$this->isPinLocked()`
  - `pin_locked_until`: `$this->isPinLocked() ? $this->pin_locked_until?->toIso8601String() : null`
  - `pin_elevated_until`: `$this->isPinElevated() ? $this->voice_pin_verified_until?->toIso8601String() : null`
  - `allowed_voice_intents`: `$this->effectiveIntents()`
  - `last_used_at`: `$this->last_used_at?->toIso8601String()`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->scope->linking()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/voice/linkings/{id}`

- **Route Name**: `voice.linkings.destroy`
- **Action**: `Modules\VoiceAssistants\Http\Controllers\LinkingController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:voice_assistant`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, __('voice_assistant.messages.linking_revoked'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->scope->linking()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/voice/linkings/{id}/pin`

- **Route Name**: `voice.linkings.pin.set`
- **Action**: `Modules\VoiceAssistants\Http\Controllers\LinkingController@setPin`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:voice_assistant`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\VoiceAssistants\Http\Requests\SetVoicePinRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `pin`: `['required', 'string', 'regex:/^\d{' . $min . ',' . $max . '}$/']`
    - `pin_confirmation`: `['required', 'same:pin']`
  - **Messaggi Custom**: `pin.regex => __('voice_assistant.errors.pin_format', ['min' => (int) config('voice_assistant.pin.min_length', 4), 'max' => (int) config('voice_assistant.pin.max_length', 6)])`, `pin_confirmation.same => __('voice_assistant.errors.pin_mismatch')`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\VoiceAssistants\Http\Resources\LinkingResource`
  - `id`: `$this->id`
  - `user_id`: `$this->user_id`
  - `user`: `$this->whenLoaded('user', fn(): array => ['id' => $this->user->id, 'name' => $this->user->name, 'email' => $this->user->email])`
  - `voice_platform`: `$this->voice_platform->value`
  - `display_name`: `$this->display_name`
  - `locale`: `$this->locale->value`
  - `oauth_client_id`: `$this->oauth_client_id`
  - `is_active`: `$this->is_active`
  - `has_pin`: `$this->hasPin()`
  - `pin_set_at`: `$this->pin_set_at?->toIso8601String()`
  - `pin_failed_attempts`: `$this->pin_failed_attempts`
  - `pin_locked`: `$this->isPinLocked()`
  - `pin_locked_until`: `$this->isPinLocked() ? $this->pin_locked_until?->toIso8601String() : null`
  - `pin_elevated_until`: `$this->isPinElevated() ? $this->voice_pin_verified_until?->toIso8601String() : null`
  - `allowed_voice_intents`: `$this->effectiveIntents()`
  - `last_used_at`: `$this->last_used_at?->toIso8601String()`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->scope->linking()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ((string) $linking->user_id !== (string) $request->user()?->id)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/voice/linkings/{id}/pin`

- **Route Name**: `voice.linkings.pin.reset`
- **Action**: `Modules\VoiceAssistants\Http\Controllers\LinkingController@resetPin`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:voice_assistant`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\VoiceAssistants\Http\Resources\LinkingResource`
  - `id`: `$this->id`
  - `user_id`: `$this->user_id`
  - `user`: `$this->whenLoaded('user', fn(): array => ['id' => $this->user->id, 'name' => $this->user->name, 'email' => $this->user->email])`
  - `voice_platform`: `$this->voice_platform->value`
  - `display_name`: `$this->display_name`
  - `locale`: `$this->locale->value`
  - `oauth_client_id`: `$this->oauth_client_id`
  - `is_active`: `$this->is_active`
  - `has_pin`: `$this->hasPin()`
  - `pin_set_at`: `$this->pin_set_at?->toIso8601String()`
  - `pin_failed_attempts`: `$this->pin_failed_attempts`
  - `pin_locked`: `$this->isPinLocked()`
  - `pin_locked_until`: `$this->isPinLocked() ? $this->pin_locked_until?->toIso8601String() : null`
  - `pin_elevated_until`: `$this->isPinElevated() ? $this->voice_pin_verified_until?->toIso8601String() : null`
  - `allowed_voice_intents`: `$this->effectiveIntents()`
  - `last_used_at`: `$this->last_used_at?->toIso8601String()`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->scope->linking()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/voice/logs`

- **Route Name**: `voice.logs.index`
- **Action**: `Modules\VoiceAssistants\Http\Controllers\LogController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:voice_assistant`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\VoiceAssistants\Http\Resources\ExecutionLogResource`
  - `id`: `$this->id`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `user_id`: `$this->user_id`
  - `user`: `$this->whenLoaded('user', fn(): ?array => $this->user === null ? null : ['id' => $this->user->id, 'name' => $this->user->name])`
  - `voice_assistant_account_linking_id`: `$this->voice_assistant_account_linking_id`
  - `voice_platform`: `$this->voice_platform->value`
  - `session_id`: `$this->session_id`
  - `correlation_id`: `$this->correlation_id`
  - `transcribed_utterance`: `$this->transcribed_utterance`
  - `resolved_intent_name`: `$this->resolved_intent_name`
  - `slot_parameters_json`: `$this->slot_parameters_json ?? []`
  - `executed_command_or_query`: `$this->executed_command_or_query`
  - `spoken_response_text`: `$this->spoken_response_text`
  - `requires_pin_verification`: `$this->requires_pin_verification`
  - `pin_verified`: `$this->pin_verified`
  - `success`: `$this->success`
  - `error_code`: `$this->error_code`
  - `status`: `$this->status()`
  - `execution_duration_ms`: `$this->execution_duration_ms`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->scope->isAdmin()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/voice/logs/{id}`

- **Route Name**: `voice.logs.show`
- **Action**: `Modules\VoiceAssistants\Http\Controllers\LogController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:voice_assistant`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\VoiceAssistants\Http\Resources\ExecutionLogResource`
  - `id`: `$this->id`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `user_id`: `$this->user_id`
  - `user`: `$this->whenLoaded('user', fn(): ?array => $this->user === null ? null : ['id' => $this->user->id, 'name' => $this->user->name])`
  - `voice_assistant_account_linking_id`: `$this->voice_assistant_account_linking_id`
  - `voice_platform`: `$this->voice_platform->value`
  - `session_id`: `$this->session_id`
  - `correlation_id`: `$this->correlation_id`
  - `transcribed_utterance`: `$this->transcribed_utterance`
  - `resolved_intent_name`: `$this->resolved_intent_name`
  - `slot_parameters_json`: `$this->slot_parameters_json ?? []`
  - `executed_command_or_query`: `$this->executed_command_or_query`
  - `spoken_response_text`: `$this->spoken_response_text`
  - `requires_pin_verification`: `$this->requires_pin_verification`
  - `pin_verified`: `$this->pin_verified`
  - `success`: `$this->success`
  - `error_code`: `$this->error_code`
  - `status`: `$this->status()`
  - `execution_duration_ms`: `$this->execution_duration_ms`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'user:id,name,email'`
- **Service / Action Calls**: `$this->scope->isAdmin()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ((string) $log->user_id !== (string) $user?->id && ($user === null || !$this->scope->isAdmin($user)))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/voice/oauth/authorize`

- **Route Name**: `voice.oauth.authorize`
- **Action**: `Modules\VoiceAssistants\Http\Controllers\OAuthController@grant`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:voice_assistant`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\VoiceAssistants\Http\Requests\AuthorizeOAuthRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `response_type`: `['required', 'in:code']`
    - `client_id`: `['required', 'string', 'max:120']`
    - `redirect_uri`: `['required', 'string', 'max:500']`
    - `state`: `['nullable', 'string', 'max:500']`
    - `scope`: `['nullable', 'string', 'max:200']`
    - `code_challenge`: `['nullable', 'string', 'min:43', 'max:128']`
    - `code_challenge_method`: `['required_with:code_challenge', 'in:S256']`
    - `locale`: `['nullable', 'string', Rule::in(VoiceLocale::values())]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($granted, __('voice_assistant.messages.oauth_authorized'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->oauth->authorize()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($granted === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/voice/oauth/setup`

- **Route Name**: `voice.oauth.setup`
- **Action**: `Modules\VoiceAssistants\Http\Controllers\OAuthController@setup`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:voice_assistant`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['platforms' => $this->oauth->setupInstructions($web, (string) config('app.url')), 'webhooks' => ['alexa' => url('/api/v1/voice/webhooks/alexa'), 'google_assistant' => url('/api/v1/voice/webhooks/google-assistant'), 'intents_execute' => url('/api/v1/voice/intents/execute'), 'audio_transcribe' => url('/api/v1/voice/audio/transcribe-and-execute'), 'manifests' => url('/api/v1/voice/catalog/manifests')]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->oauth->setupInstructions()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/voice/oauth/token`

- **Route Name**: `voice.public.oauth.token`
- **Action**: `Modules\VoiceAssistants\Http\Controllers\OAuthController@token`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `grant_type`
  - `refresh_token`
  - `code`
  - `redirect_uri`
  - `code_verifier`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\VoiceAssistants\Http\Requests\OAuthTokenRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `grant_type`: `['required', 'in:authorization_code,refresh_token']`
    - `code`: `['required_if:grant_type,authorization_code', 'nullable', 'string', 'max:200']`
    - `redirect_uri`: `['required_if:grant_type,authorization_code', 'nullable', 'string', 'max:500']`
    - `code_verifier`: `['nullable', 'string', 'min:43', 'max:128']`
    - `refresh_token`: `['required_if:grant_type,refresh_token', 'nullable', 'string', 'max:200']`
    - `client_id`: `['nullable', 'string', 'max:120']`
    - `client_secret`: `['nullable', 'string', 'max:200']`

#### Response Schema (Status: 200, 422)
- **Inline Response**: `response()->json(['error' => 'invalid_grant', 'error_description' => __('voice_assistant.errors.oauth_invalid_grant')], Response::HTTP_BAD_REQUEST, ['Cache-Control' => 'no-store', 'Pragma' => 'no-cache'])`
- **Inline Response**: `response()->json(['access_token' => $tokens['access_token'], 'refresh_token' => $tokens['refresh_token'], 'token_type' => $tokens['token_type'], 'expires_in' => $tokens['expires_in']], Response::HTTP_OK, ['Cache-Control' => 'no-store', 'Pragma' => 'no-cache'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->oauth->refresh()`, `$this->oauth->exchangeCode()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($tokens === null)`
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/voice/pairing/redeem`

- **Route Name**: `voice.public.pairing.redeem`
- **Action**: `Modules\VoiceAssistants\Http\Controllers\OAuthController@redeem`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:10,1`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\VoiceAssistants\Http\Requests\RedeemPairingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['required', 'string', 'max:20']`
    - `device_id`: `['required', 'string', 'max:191']`
    - `device_name`: `['nullable', 'string', 'max:160']`

#### Response Schema (Status: 200, 422)
- **Inline Response**: `successResponse(['linking_id' => $linking->id, 'tenant_id' => $linking->tenant_id, 'locale' => $linking->locale->value, 'access_token' => $tokens['access_token'], 'refresh_token' => $tokens['refresh_token'], 'token_type' => $tokens['token_type'], 'expires_in' => $tokens['expires_in']], __('voice_assistant.messages.pairing_redeemed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->oauth->issueTokens()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($linking === null)`
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/voice/webhooks/alexa`

- **Route Name**: `voice.public.webhooks.alexa`
- **Action**: `Modules\VoiceAssistants\Http\Controllers\WebhookController@alexa`
- **Middleware**: `api`, `Modules\VoiceAssistants\Http\Middleware\VerifyAlexaRequestSignature`, `Illuminate\Routing\Middleware\ThrottleRequests:120,1`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **Inline Response**: `response()->json($voiceRequest->type === VoiceRequest::TYPE_SESSION_ENDED ? ['version' => '1.0', 'response' => new \stdClass()] : $alexa->linkAccount($voiceRequest->locale))`
- **Inline Response**: `response()->json($alexa->respond($response, $voiceRequest->locale))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->linkings->resolveAccessToken()`, `$this->handler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($linking === null || $linking->voice_platform !== VoicePlatform::AmazonAlexaSkill)`
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/voice/webhooks/google-assistant`

- **Route Name**: `voice.public.webhooks.google`
- **Action**: `Modules\VoiceAssistants\Http\Controllers\WebhookController@google`
- **Middleware**: `api`, `Modules\VoiceAssistants\Http\Middleware\VerifyGoogleAssistantWebhook`, `Illuminate\Routing\Middleware\ThrottleRequests:120,1`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **Inline Response**: `response()->json($google->linkAccount($voiceRequest->locale, $voiceRequest->sessionId), Response::HTTP_OK)`
- **Inline Response**: `response()->json($google->respond($response, $voiceRequest->sessionId))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->linkings->resolveAccessToken()`, `$this->handler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($linking === null || $linking->voice_platform !== VoicePlatform::GoogleAssistantAction)`
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

