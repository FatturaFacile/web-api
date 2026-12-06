# Modulo: KPI DASHBOARDS

Totale endpoint: **8**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/kpi-dashboards/alerts` | `kpi-dashboards.alerts` | `Modules\KpiDashboards\Presentation\Http\Controllers\KpiDashboardController@alerts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:kpi_dashboards_admin` |
| `POST` | `/api/v1/kpi-dashboards/alerts` | `kpi-dashboards.alerts.configure` | `Modules\KpiDashboards\Presentation\Http\Controllers\KpiDashboardController@configureAlert` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:kpi_dashboards_admin` |
| `POST` | `/api/v1/kpi-dashboards/alerts/{id}/acknowledge` | `kpi-dashboards.alerts.acknowledge` | `Modules\KpiDashboards\Presentation\Http\Controllers\KpiDashboardController@acknowledgeAlert` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:kpi_dashboards_admin` |
| `GET|HEAD` | `/api/v1/kpi-dashboards/catalog` | `kpi-dashboards.catalog` | `Modules\KpiDashboards\Presentation\Http\Controllers\KpiDashboardController@catalog` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:kpi_dashboards` |
| `GET|HEAD` | `/api/v1/kpi-dashboards/cockpit` | `kpi-dashboards.cockpit` | `Modules\KpiDashboards\Presentation\Http\Controllers\KpiDashboardController@cockpit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:kpi_dashboards` |
| `POST` | `/api/v1/kpi-dashboards/cubes/refresh` | `kpi-dashboards.refresh` | `Modules\KpiDashboards\Presentation\Http\Controllers\KpiDashboardController@refreshCubes` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:kpi_dashboards_admin` |
| `GET|HEAD` | `/api/v1/kpi-dashboards/drill-down/{kpi}` | `kpi-dashboards.drill-down` | `Modules\KpiDashboards\Presentation\Http\Controllers\KpiDashboardController@drillDown` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:kpi_dashboards` |
| `POST` | `/api/v1/kpi-dashboards/layout` | `kpi-dashboards.layout` | `Modules\KpiDashboards\Presentation\Http\Controllers\KpiDashboardController@saveLayout` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:kpi_dashboards` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/kpi-dashboards/alerts`

- **Route Name**: `kpi-dashboards.alerts`
- **Action**: `Modules\KpiDashboards\Presentation\Http\Controllers\KpiDashboardController@alerts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:kpi_dashboards_admin`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['rules' => KpiThresholdRule::query()->where('tenant_id', $this->tenantId())->orderBy('kpi_code')->get()->map(static fn(KpiThresholdRule $rule): array => ['id' => $rule->id, 'kpi_code' => $rule->kpi_code->value, 'operator' => $rule->operator, 'warning_value' => $rule->warning_value, 'critical_value' => $rule->critical_value, 'channels' => $rule->channels_json, 'cooldown_minutes' => $rule->cooldown_minutes, 'is_active' => $rule->is_active])->all(), 'alerts' => KpiThresholdAlertLog::query()->where('tenant_id', $this->tenantId())->latest('triggered_at')->limit(50)->get()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/kpi-dashboards/alerts`

- **Route Name**: `kpi-dashboards.alerts.configure`
- **Action**: `Modules\KpiDashboards\Presentation\Http\Controllers\KpiDashboardController@configureAlert`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:kpi_dashboards_admin`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\KpiDashboards\Presentation\Http\Requests\ConfigureThresholdAlertRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `rule_id`: `['nullable', 'uuid']`
    - `kpi_code`: `['required', Rule::enum(KpiCode::class)]`
    - `operator`: `['required', Rule::in(['<', '<=', '>', '>='])]`
    - `warning_value`: `['nullable', 'numeric', 'required_without:critical_value']`
    - `critical_value`: `['nullable', 'numeric', 'required_without:warning_value']`
    - `channels`: `['nullable', 'array', 'min:1']`
    - `channels.*`: `[Rule::in(['in_app', 'push', 'email'])]`
    - `cooldown_minutes`: `['nullable', 'integer', 'min:1', 'max:43200']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['id' => $rule->id, 'kpi_code' => $rule->kpi_code->value, 'operator' => $rule->operator, 'warning_value' => $rule->warning_value, 'critical_value' => $rule->critical_value, 'channels' => $rule->channels_json, 'cooldown_minutes' => $rule->cooldown_minutes, 'is_active' => $rule->is_active], 'Threshold saved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/kpi-dashboards/alerts/{id}/acknowledge`

- **Route Name**: `kpi-dashboards.alerts.acknowledge`
- **Action**: `Modules\KpiDashboards\Presentation\Http\Controllers\KpiDashboardController@acknowledgeAlert`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:kpi_dashboards_admin`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\KpiDashboards\Presentation\Http\Requests\RefreshCubesRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(['id' => $alert->id, 'status' => $alert->status], 'Alert acknowledged')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$alert instanceof KpiThresholdAlertLog)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/kpi-dashboards/catalog`

- **Route Name**: `kpi-dashboards.catalog`
- **Action**: `Modules\KpiDashboards\Presentation\Http\Controllers\KpiDashboardController@catalog`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:kpi_dashboards`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(array_map(static fn(KpiCode $kpi): array => ['kpi_code' => $kpi->value, 'role_code' => $kpi->role()->value, 'widget_type' => $kpi->widgetType()->value, 'is_monetary' => $kpi->isMonetary(), 'is_stock' => $kpi->isStock(), 'source_document_type' => $kpi->sourceDocumentType(), 'title_key' => 'KPI_DASHBOARDS.KPI_' . strtoupper($kpi->value), 'description_key' => 'KPI_DASHBOARDS.KPI_' . strtoupper($kpi->value) . '_DESC'], KpiCode::cases()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/kpi-dashboards/cockpit`

- **Route Name**: `kpi-dashboards.cockpit`
- **Action**: `Modules\KpiDashboards\Presentation\Http\Controllers\KpiDashboardController@cockpit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:kpi_dashboards`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `role`
  - `dashboard_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\KpiDashboards\Presentation\Http\Requests\CockpitRequest`
  - **Regole**:
    - `role`: `['nullable', Rule::enum(RoleCode::class)]`
    - `dashboard_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new GetExecutiveKpiCockpitQuery($this->user(), $request->toFilter($this->tenantId()), $request->filled('role') ? RoleCode::from((string) $request->input('role')) : null, $request->filled('dashboard_id') ? (string) $request->input('dashboard_id') : null))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/kpi-dashboards/cubes/refresh`

- **Route Name**: `kpi-dashboards.refresh`
- **Action**: `Modules\KpiDashboards\Presentation\Http\Controllers\KpiDashboardController@refreshCubes`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:kpi_dashboards_admin`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\KpiDashboards\Presentation\Http\Requests\RefreshCubesRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new RefreshAnalyticalCubesCommand($this->tenantId())))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/kpi-dashboards/drill-down/{kpi}`

- **Route Name**: `kpi-dashboards.drill-down`
- **Action**: `Modules\KpiDashboards\Presentation\Http\Controllers\KpiDashboardController@drillDown`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:kpi_dashboards`

#### Parametri di Route e Query String
- **Route Params**: `kpi`
- **Query/Input Estratti**:
  - `export`
  - `page` (default: `1`)
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\KpiDashboards\Presentation\Http\Requests\DrillDownRequest`
  - **Regole**:
    - `period`: `['nullable', 'regex:/^\d{4}-\d{2}$/']`
    - `bucket`: `['nullable', Rule::in(['current', '1_30', '31_60', '61_90', 'over_90'])]`
    - `side`: `['nullable', Rule::in(['receivable', 'payable'])]`
    - `stage_id`: `['nullable', 'uuid']`
    - `outcome`: `['nullable', Rule::in(['won', 'lost'])]`
    - `contact_id`: `['nullable', 'uuid']`
    - `product_id`: `['nullable', 'uuid']`
    - `team_id`: `['nullable', 'uuid']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `export`: `['nullable', Rule::in(['csv'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($result)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($code === null)`
  - Branch: `if ($result instanceof JsonResponse)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/kpi-dashboards/layout`

- **Route Name**: `kpi-dashboards.layout`
- **Action**: `Modules\KpiDashboards\Presentation\Http\Controllers\KpiDashboardController@saveLayout`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:kpi_dashboards`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\KpiDashboards\Presentation\Http\Requests\SaveDashboardLayoutRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `dashboard_id`: `['nullable', 'uuid']`
    - `role`: `['nullable', Rule::enum(RoleCode::class)]`
    - `custom_title`: `['nullable', 'string', 'max:160']`
    - `refresh_interval_seconds`: `['required', 'integer', 'min:30', 'max:86400']`
    - `expected_version`: `['nullable', 'integer', 'min:1']`
    - `widgets`: `['required', 'array', 'min:1', 'max:40']`
    - `widgets.*.kpi_code`: `['required', Rule::enum(KpiCode::class)]`
    - `widgets.*.widget_type`: `['nullable', Rule::enum(WidgetType::class)]`
    - `widgets.*.default_time_comparison`: `['nullable', Rule::enum(ComparisonMode::class)]`
    - `widgets.*.x`: `['required', 'integer', 'min:0', 'max:11']`
    - `widgets.*.y`: `['required', 'integer', 'min:0']`
    - `widgets.*.w`: `['required', 'integer', 'min:1', 'max:12']`
    - `widgets.*.h`: `['required', 'integer', 'min:1', 'max:12']`
    - `widgets.*.threshold_rules`: `['nullable', 'array']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\KpiDashboards\Presentation\Http\Resources\KpiDashboardResource`
  - `id`: `$this->id`
  - `role_code`: `$this->role_code->value`
  - `title_key`: `$this->title_key`
  - `custom_title`: `$this->custom_title`
  - `layout_grid`: `$this->layout_grid_json`
  - `refresh_interval_seconds`: `$this->refresh_interval_seconds`
  - `is_system_default`: `$this->is_system_default`
  - `version`: `$this->version`
  - `widgets`: `$this->widgets->map(static fn(KpiWidget $widget): array => ['id' => $widget->id, 'kpi_code' => $widget->kpi_code->value, 'widget_type' => $widget->widget_type->value, 'data_source_query_name' => $widget->data_source_query_name, 'default_time_comparison' => $widget->default_time_comparison->value, 'threshold_rules' => $widget->threshold_rules_json, 'drill_down_route_template' => $widget->drill_down_route_template, 'sort_order' => $widget->sort_order, 'position' => ['x' => $widget->grid_x, 'y' => $widget->grid_y, 'w' => $widget->grid_w, 'h' => $widget->grid_h]])->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

