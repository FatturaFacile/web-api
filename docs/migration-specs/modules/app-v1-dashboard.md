# Modulo: APP V1 DASHBOARD

Totale endpoint: **5**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/dashboard/available-widgets` | `dashboard.available-widgets` | `App\Http\Controllers\Api\V1\Dashboard\DashboardBuilderController@availableWidgets` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/dashboard/data` | `dashboard.data` | `App\Http\Controllers\Api\V1\Dashboard\DashboardBuilderController@data` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/dashboard/layout` | `dashboard.layout` | `App\Http\Controllers\Api\V1\Dashboard\DashboardBuilderController@showLayout` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `PUT` | `/api/v1/dashboard/layout` | `dashboard.layout.update` | `App\Http\Controllers\Api\V1\Dashboard\DashboardBuilderController@updateLayout` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/dashboard/layout/reset` | `dashboard.layout.reset` | `App\Http\Controllers\Api\V1\Dashboard\DashboardBuilderController@resetLayout` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/dashboard/available-widgets`

- **Route Name**: `dashboard.available-widgets`
- **Action**: `App\Http\Controllers\Api\V1\Dashboard\DashboardBuilderController@availableWidgets`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($widgets, __('dashboard.messages.widgets_retrieved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registry->all()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dashboard/data`

- **Route Name**: `dashboard.data`
- **Action**: `App\Http\Controllers\Api\V1\Dashboard\DashboardBuilderController@data`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `widgets` (default: `''`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['widgets' => $widgets, 'generated_at' => now()->toIso8601String()], __('dashboard.messages.data_retrieved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registry->has()`, `$this->registry->get()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$this->registry->has($id))`
  - Branch: `catch (Throwable)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dashboard/layout`

- **Route Name**: `dashboard.layout`
- **Action**: `App\Http\Controllers\Api\V1\Dashboard\DashboardBuilderController@showLayout`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->present($this->savedLayout($request)), __('dashboard.messages.layout_retrieved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/dashboard/layout`

- **Route Name**: `dashboard.layout.update`
- **Action**: `App\Http\Controllers\Api\V1\Dashboard\DashboardBuilderController@updateLayout`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `name` (default: `$saved?->name ?? self::DEFAULT_NAME`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Dashboard\UpdateDashboardLayoutRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['sometimes', 'string', 'max:100']`
    - `widgets_layout`: `['present', 'array', 'max:' . count($registry->ids())]`
    - `widgets_layout.*`: `['array']`
    - `widgets_layout.*.widget_id`: `['required', 'string', 'distinct', function (string $attribute, mixed $value, Closure $fail) use ($registry): void {
    if (!$registry->has((string) $value)) {
        $fail(__('dashboard.errors.unknown_widget', ['widget' => $value]));
    }
}]`
    - `widgets_layout.*.x`: `['required', 'integer', 'min:0', 'max:' . (WidgetRegistry::GRID_COLUMNS - 1)]`
    - `widgets_layout.*.y`: `['required', 'integer', 'min:0', 'max:1000']`
    - `widgets_layout.*.w`: `['required', 'integer', 'min:1', 'max:' . WidgetRegistry::GRID_COLUMNS]`
    - `widgets_layout.*.h`: `['required', 'integer', 'min:1', 'max:50']`
    - `widgets_layout.*.settings`: `['nullable', 'array']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->present($layout), __('dashboard.messages.layout_updated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dashboard/layout/reset`

- **Route Name**: `dashboard.layout.reset`
- **Action**: `App\Http\Controllers\Api\V1\Dashboard\DashboardBuilderController@resetLayout`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->present(null), __('dashboard.messages.layout_reset'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

