# Modulo: APP V1 SCIM

Totale endpoint: **16**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/scim/v2/Groups` | `scim.groups.index` | `App\Http\Controllers\Api\V1\Scim\ScimGroupController@index` | `api, Illuminate\Routing\Middleware\ThrottleRequests:300,1, App\Http\Middleware\AuthenticateScim` |
| `POST` | `/api/v1/scim/v2/Groups` | `scim.groups.store` | `App\Http\Controllers\Api\V1\Scim\ScimGroupController@store` | `api, Illuminate\Routing\Middleware\ThrottleRequests:300,1, App\Http\Middleware\AuthenticateScim` |
| `GET|HEAD` | `/api/v1/scim/v2/Groups/{id}` | `scim.groups.show` | `App\Http\Controllers\Api\V1\Scim\ScimGroupController@show` | `api, Illuminate\Routing\Middleware\ThrottleRequests:300,1, App\Http\Middleware\AuthenticateScim` |
| `PUT` | `/api/v1/scim/v2/Groups/{id}` | `scim.groups.replace` | `App\Http\Controllers\Api\V1\Scim\ScimGroupController@replace` | `api, Illuminate\Routing\Middleware\ThrottleRequests:300,1, App\Http\Middleware\AuthenticateScim` |
| `PATCH` | `/api/v1/scim/v2/Groups/{id}` | `scim.groups.update` | `App\Http\Controllers\Api\V1\Scim\ScimGroupController@update` | `api, Illuminate\Routing\Middleware\ThrottleRequests:300,1, App\Http\Middleware\AuthenticateScim` |
| `DELETE` | `/api/v1/scim/v2/Groups/{id}` | `scim.groups.destroy` | `App\Http\Controllers\Api\V1\Scim\ScimGroupController@destroy` | `api, Illuminate\Routing\Middleware\ThrottleRequests:300,1, App\Http\Middleware\AuthenticateScim` |
| `GET|HEAD` | `/api/v1/scim/v2/ResourceTypes` | `scim.resource-types` | `App\Http\Controllers\Api\V1\Scim\ScimDiscoveryController@resourceTypes` | `api, Illuminate\Routing\Middleware\ThrottleRequests:300,1, App\Http\Middleware\AuthenticateScim` |
| `GET|HEAD` | `/api/v1/scim/v2/Schemas` | `scim.schemas` | `App\Http\Controllers\Api\V1\Scim\ScimDiscoveryController@schemas` | `api, Illuminate\Routing\Middleware\ThrottleRequests:300,1, App\Http\Middleware\AuthenticateScim` |
| `GET|HEAD` | `/api/v1/scim/v2/Schemas/{id}` | `scim.schemas.show` | `App\Http\Controllers\Api\V1\Scim\ScimDiscoveryController@schema` | `api, Illuminate\Routing\Middleware\ThrottleRequests:300,1, App\Http\Middleware\AuthenticateScim` |
| `GET|HEAD` | `/api/v1/scim/v2/ServiceProviderConfig` | `scim.service-provider-config` | `App\Http\Controllers\Api\V1\Scim\ScimDiscoveryController@serviceProviderConfig` | `api, Illuminate\Routing\Middleware\ThrottleRequests:300,1, App\Http\Middleware\AuthenticateScim` |
| `GET|HEAD` | `/api/v1/scim/v2/Users` | `scim.users.index` | `App\Http\Controllers\Api\V1\Scim\ScimUserController@index` | `api, Illuminate\Routing\Middleware\ThrottleRequests:300,1, App\Http\Middleware\AuthenticateScim` |
| `POST` | `/api/v1/scim/v2/Users` | `scim.users.store` | `App\Http\Controllers\Api\V1\Scim\ScimUserController@store` | `api, Illuminate\Routing\Middleware\ThrottleRequests:300,1, App\Http\Middleware\AuthenticateScim` |
| `GET|HEAD` | `/api/v1/scim/v2/Users/{id}` | `scim.users.show` | `App\Http\Controllers\Api\V1\Scim\ScimUserController@show` | `api, Illuminate\Routing\Middleware\ThrottleRequests:300,1, App\Http\Middleware\AuthenticateScim` |
| `PUT` | `/api/v1/scim/v2/Users/{id}` | `scim.users.replace` | `App\Http\Controllers\Api\V1\Scim\ScimUserController@replace` | `api, Illuminate\Routing\Middleware\ThrottleRequests:300,1, App\Http\Middleware\AuthenticateScim` |
| `PATCH` | `/api/v1/scim/v2/Users/{id}` | `scim.users.update` | `App\Http\Controllers\Api\V1\Scim\ScimUserController@update` | `api, Illuminate\Routing\Middleware\ThrottleRequests:300,1, App\Http\Middleware\AuthenticateScim` |
| `DELETE` | `/api/v1/scim/v2/Users/{id}` | `scim.users.destroy` | `App\Http\Controllers\Api\V1\Scim\ScimUserController@destroy` | `api, Illuminate\Routing\Middleware\ThrottleRequests:300,1, App\Http\Middleware\AuthenticateScim` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/scim/v2/Groups`

- **Route Name**: `scim.groups.index`
- **Action**: `App\Http\Controllers\Api\V1\Scim\ScimGroupController@index`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:300,1`, `App\Http\Middleware\AuthenticateScim`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `filter`
  - `startIndex` (default: `1`)
  - `count` (default: `ScimUsers::MAX_PAGE_SIZE`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->groups->list()`
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/scim/v2/Groups`

- **Route Name**: `scim.groups.store`
- **Action**: `App\Http\Controllers\Api\V1\Scim\ScimGroupController@store`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:300,1`, `App\Http\Middleware\AuthenticateScim`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 201)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->groups->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/scim/v2/Groups/{id}`

- **Route Name**: `scim.groups.show`
- **Action**: `App\Http\Controllers\Api\V1\Scim\ScimGroupController@show`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:300,1`, `App\Http\Middleware\AuthenticateScim`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->groups->get()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/scim/v2/Groups/{id}`

- **Route Name**: `scim.groups.replace`
- **Action**: `App\Http\Controllers\Api\V1\Scim\ScimGroupController@replace`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:300,1`, `App\Http\Middleware\AuthenticateScim`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->groups->replace()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/scim/v2/Groups/{id}`

- **Route Name**: `scim.groups.update`
- **Action**: `App\Http\Controllers\Api\V1\Scim\ScimGroupController@update`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:300,1`, `App\Http\Middleware\AuthenticateScim`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->groups->patch()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/scim/v2/Groups/{id}`

- **Route Name**: `scim.groups.destroy`
- **Action**: `App\Http\Controllers\Api\V1\Scim\ScimGroupController@destroy`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:300,1`, `App\Http\Middleware\AuthenticateScim`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->groups->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/scim/v2/ResourceTypes`

- **Route Name**: `scim.resource-types`
- **Action**: `App\Http\Controllers\Api\V1\Scim\ScimDiscoveryController@resourceTypes`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:300,1`, `App\Http\Middleware\AuthenticateScim`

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

### `GET|HEAD /api/v1/scim/v2/Schemas`

- **Route Name**: `scim.schemas`
- **Action**: `App\Http\Controllers\Api\V1\Scim\ScimDiscoveryController@schemas`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:300,1`, `App\Http\Middleware\AuthenticateScim`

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

### `GET|HEAD /api/v1/scim/v2/Schemas/{id}`

- **Route Name**: `scim.schemas.show`
- **Action**: `App\Http\Controllers\Api\V1\Scim\ScimDiscoveryController@schema`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:300,1`, `App\Http\Middleware\AuthenticateScim`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `response()->json(['schemas' => ['urn:ietf:params:scim:api:messages:2.0:Error'], 'status' => '404', 'detail' => 'Schema not found.'], Response::HTTP_NOT_FOUND, ['Content-Type' => 'application/scim+json'])`
- **Inline Response**: `response()->json($schema, Response::HTTP_OK, ['Content-Type' => 'application/scim+json'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($schema === null)`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/scim/v2/ServiceProviderConfig`

- **Route Name**: `scim.service-provider-config`
- **Action**: `App\Http\Controllers\Api\V1\Scim\ScimDiscoveryController@serviceProviderConfig`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:300,1`, `App\Http\Middleware\AuthenticateScim`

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

### `GET|HEAD /api/v1/scim/v2/Users`

- **Route Name**: `scim.users.index`
- **Action**: `App\Http\Controllers\Api\V1\Scim\ScimUserController@index`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:300,1`, `App\Http\Middleware\AuthenticateScim`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `filter`
  - `startIndex` (default: `1`)
  - `count` (default: `ScimUsers::MAX_PAGE_SIZE`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->users->list()`
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/scim/v2/Users`

- **Route Name**: `scim.users.store`
- **Action**: `App\Http\Controllers\Api\V1\Scim\ScimUserController@store`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:300,1`, `App\Http\Middleware\AuthenticateScim`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 201)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->users->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/scim/v2/Users/{id}`

- **Route Name**: `scim.users.show`
- **Action**: `App\Http\Controllers\Api\V1\Scim\ScimUserController@show`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:300,1`, `App\Http\Middleware\AuthenticateScim`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->users->get()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/scim/v2/Users/{id}`

- **Route Name**: `scim.users.replace`
- **Action**: `App\Http\Controllers\Api\V1\Scim\ScimUserController@replace`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:300,1`, `App\Http\Middleware\AuthenticateScim`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->users->replace()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/scim/v2/Users/{id}`

- **Route Name**: `scim.users.update`
- **Action**: `App\Http\Controllers\Api\V1\Scim\ScimUserController@update`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:300,1`, `App\Http\Middleware\AuthenticateScim`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->users->patch()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/scim/v2/Users/{id}`

- **Route Name**: `scim.users.destroy`
- **Action**: `App\Http\Controllers\Api\V1\Scim\ScimUserController@destroy`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:300,1`, `App\Http\Middleware\AuthenticateScim`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->users->deactivate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

