# Modulo: CORE SYSTEM

Totale endpoint: **16**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/` | `-` | `Closure` | `web` |
| `POST` | `/_boost/browser-logs` | `boost.browser-logs` | `Closure` | `` |
| `GET|HEAD` | `/_scramble/dev-tools/devtools.js` | `scramble.dev-tools.asset` | `Closure` | `web, Dedoc\Scramble\Http\Middleware\RestrictedDocsAccess` |
| `GET|HEAD` | `/api/documentation` | `l5-swagger.default.api` | `L5Swagger\Http\Controllers\SwaggerController@api` | `L5Swagger\Http\Middleware\Config, App\Http\Middleware\ProtectApiDocumentation` |
| `GET|HEAD` | `/api/oauth2-callback` | `l5-swagger.default.oauth2_callback` | `L5Swagger\Http\Controllers\SwaggerController@oauth2Callback` | `L5Swagger\Http\Middleware\Config` |
| `GET|POST|HEAD` | `/api/v1/broadcasting/auth` | `-` | `Illuminate\Broadcasting\BroadcastController@authenticate` | `Illuminate\Auth\Middleware\Authenticate:sanctum` |
| `GET|HEAD` | `/docs` | `l5-swagger.default.docs` | `L5Swagger\Http\Controllers\SwaggerController@docs` | `L5Swagger\Http\Middleware\Config, App\Http\Middleware\ProtectApiDocumentation` |
| `GET|HEAD` | `/docs/api` | `scramble.docs.ui` | `Closure` | `web, Dedoc\Scramble\Http\Middleware\RestrictedDocsAccess` |
| `GET|HEAD` | `/docs/api-docs.json` | `-` | `Closure` | `web, App\Http\Middleware\ProtectApiDocumentation` |
| `GET|HEAD` | `/docs/api-docs.yaml` | `-` | `Closure` | `web, App\Http\Middleware\ProtectApiDocumentation` |
| `GET|HEAD` | `/docs/api.json` | `scramble.docs.document` | `Closure` | `web, Dedoc\Scramble\Http\Middleware\RestrictedDocsAccess` |
| `GET|HEAD` | `/docs/asset/{asset}` | `l5-swagger.default.asset` | `L5Swagger\Http\Controllers\SwaggerAssetController@index` | `L5Swagger\Http\Middleware\Config` |
| `GET|HEAD` | `/sanctum/csrf-cookie` | `sanctum.csrf-cookie` | `Laravel\Sanctum\Http\Controllers\CsrfCookieController@show` | `web` |
| `GET|HEAD` | `/storage/{path}` | `storage.local` | `Closure` | `` |
| `PUT` | `/storage/{path}` | `storage.local.upload` | `Closure` | `` |
| `GET|HEAD` | `/up` | `-` | `Illuminate\Foundation\Http\HealthCheck` | `` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /`

- **Route Name**: `-`
- **Action**: `Closure`
- **Middleware**: `web`
- **Parametri Route**: nessuno
- **Logica**: Closure inline definita in `routes/web.php:9`.

### `POST /_boost/browser-logs`

- **Route Name**: `boost.browser-logs`
- **Action**: `Closure`
- **Middleware**: nessuno
- **Parametri Route**: nessuno
- **Logica**: Closure inline definita in `vendor/laravel/boost/src/BoostServiceProvider.php:107`.

### `GET|HEAD /_scramble/dev-tools/devtools.js`

- **Route Name**: `scramble.dev-tools.asset`
- **Action**: `Closure`
- **Middleware**: `web`, `Dedoc\Scramble\Http\Middleware\RestrictedDocsAccess`
- **Parametri Route**: nessuno
- **Logica**: Closure inline definita in `vendor/dedoc/scramble/src/ScrambleServiceProvider.php:420`.

### `GET|HEAD /api/documentation`

- **Route Name**: `l5-swagger.default.api`
- **Action**: `L5Swagger\Http\Controllers\SwaggerController@api`
- **Middleware**: `L5Swagger\Http\Middleware\Config`, `App\Http\Middleware\ProtectApiDocumentation`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($proxy)`
  - Branch: `if (!is_array($proxy))`
  - Branch: `if ($configUrl !== null)`
  - Branch: `if (!str_starts_with($configUrl, 'https://') && !str_starts_with($configUrl, 'http://'))`
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/oauth2-callback`

- **Route Name**: `l5-swagger.default.oauth2_callback`
- **Action**: `L5Swagger\Http\Controllers\SwaggerController@oauth2Callback`
- **Middleware**: `L5Swagger\Http\Middleware\Config`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|POST|HEAD /api/v1/broadcasting/auth`

- **Route Name**: `-`
- **Action**: `Illuminate\Broadcasting\BroadcastController@authenticate`
- **Middleware**: `Illuminate\Auth\Middleware\Authenticate:sanctum`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->hasSession())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /docs`

- **Route Name**: `l5-swagger.default.docs`
- **Action**: `L5Swagger\Http\Controllers\SwaggerController@docs`
- **Middleware**: `L5Swagger\Http\Middleware\Config`, `App\Http\Middleware\ProtectApiDocumentation`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->generatorFactory->make()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($config['generate_always'])`
  - Branch: `if (app()->environment('production'))`
  - Branch: `if (!$fileSystem->exists($filePath))`
  - Branch: `if ($yamlFormat)`
  - Branch: `catch (Exception)`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /docs/api`

- **Route Name**: `scramble.docs.ui`
- **Action**: `Closure`
- **Middleware**: `web`, `Dedoc\Scramble\Http\Middleware\RestrictedDocsAccess`
- **Parametri Route**: nessuno
- **Logica**: Closure inline definita in `vendor/dedoc/scramble/src/ScrambleServiceProvider.php:377`.

### `GET|HEAD /docs/api-docs.json`

- **Route Name**: `-`
- **Action**: `Closure`
- **Middleware**: `web`, `App\Http\Middleware\ProtectApiDocumentation`
- **Parametri Route**: nessuno
- **Logica**: Closure inline definita in `routes/web.php:15`.

### `GET|HEAD /docs/api-docs.yaml`

- **Route Name**: `-`
- **Action**: `Closure`
- **Middleware**: `web`, `App\Http\Middleware\ProtectApiDocumentation`
- **Parametri Route**: nessuno
- **Logica**: Closure inline definita in `routes/web.php:22`.

### `GET|HEAD /docs/api.json`

- **Route Name**: `scramble.docs.document`
- **Action**: `Closure`
- **Middleware**: `web`, `Dedoc\Scramble\Http\Middleware\RestrictedDocsAccess`
- **Parametri Route**: nessuno
- **Logica**: Closure inline definita in `vendor/dedoc/scramble/src/ScrambleServiceProvider.php:398`.

### `GET|HEAD /docs/asset/{asset}`

- **Route Name**: `l5-swagger.default.asset`
- **Action**: `L5Swagger\Http\Controllers\SwaggerAssetController@index`
- **Middleware**: `L5Swagger\Http\Middleware\Config`

#### Parametri di Route e Query String
- **Route Params**: `asset`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `match (true) => str_ends_with($asset, '.png')`
  - Branch: `match (true) => str_ends_with($asset, '.js')`
  - Branch: `match (true) => default`
  - Branch: `catch (L5SwaggerException)`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /sanctum/csrf-cookie`

- **Route Name**: `sanctum.csrf-cookie`
- **Action**: `Laravel\Sanctum\Http\Controllers\CsrfCookieController@show`
- **Middleware**: `web`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->expectsJson())`
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /storage/{path}`

- **Route Name**: `storage.local`
- **Action**: `Closure`
- **Middleware**: nessuno
- **Parametri Route**: `path`
- **Logica**: Closure inline definita in `vendor/laravel/framework/src/Illuminate/Filesystem/FilesystemServiceProvider.php:111`.

### `PUT /storage/{path}`

- **Route Name**: `storage.local.upload`
- **Action**: `Closure`
- **Middleware**: nessuno
- **Parametri Route**: `path`
- **Logica**: Closure inline definita in `vendor/laravel/framework/src/Illuminate/Filesystem/FilesystemServiceProvider.php:119`.

### `GET|HEAD /up`

- **Route Name**: `-`
- **Action**: `Illuminate\Foundation\Http\HealthCheck`
- **Middleware**: nessuno

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **Inline Response**: `response()->json(['status' => $exception ? 'down' : 'up'], $status)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eventi / Job**: `Event`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (app()->hasDebugModeEnabled())`
  - Branch: `if ($request->expectsJson())`
  - Branch: `catch (Throwable)`
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

