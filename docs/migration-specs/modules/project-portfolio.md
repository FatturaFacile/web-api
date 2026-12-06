# Modulo: PROJECT PORTFOLIO

Totale endpoint: **17**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/project-portfolio` | `-` | `Modules\ProjectPortfolio\Http\Controllers\ProjectPortfolioController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/project-portfolio` | `-` | `Modules\ProjectPortfolio\Http\Controllers\ProjectPortfolioController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/project-portfolio/templates` | `-` | `Modules\ProjectPortfolio\Http\Controllers\ProjectPortfolioController@templates` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/project-portfolio/templates/{template}/instantiate` | `-` | `Modules\ProjectPortfolio\Http\Controllers\ProjectPortfolioController@instantiateTemplate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/project-portfolio/{project}` | `-` | `Modules\ProjectPortfolio\Http\Controllers\ProjectPortfolioController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `PUT` | `/api/v1/project-portfolio/{project}` | `-` | `Modules\ProjectPortfolio\Http\Controllers\ProjectPortfolioController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `DELETE` | `/api/v1/project-portfolio/{project}` | `-` | `Modules\ProjectPortfolio\Http\Controllers\ProjectPortfolioController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/project-portfolio/{project}/baselines` | `-` | `Modules\ProjectPortfolio\Http\Controllers\ProjectBaselineController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/project-portfolio/{project}/baselines/{baseline}/variance` | `-` | `Modules\ProjectPortfolio\Http\Controllers\ProjectBaselineController@variance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/project-portfolio/{project}/dependencies` | `-` | `Modules\ProjectPortfolio\Http\Controllers\TaskDependencyController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `PUT` | `/api/v1/project-portfolio/{project}/dependencies/{dependency}` | `-` | `Modules\ProjectPortfolio\Http\Controllers\TaskDependencyController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `DELETE` | `/api/v1/project-portfolio/{project}/dependencies/{dependency}` | `-` | `Modules\ProjectPortfolio\Http\Controllers\TaskDependencyController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/project-portfolio/{project}/recalculate-cpm` | `-` | `Modules\ProjectPortfolio\Http\Controllers\ProjectPortfolioController@recalculateCpm` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/project-portfolio/{project}/wbs-nodes` | `-` | `Modules\ProjectPortfolio\Http\Controllers\WbsNodeController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `PUT` | `/api/v1/project-portfolio/{project}/wbs-nodes/{node}` | `-` | `Modules\ProjectPortfolio\Http\Controllers\WbsNodeController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `DELETE` | `/api/v1/project-portfolio/{project}/wbs-nodes/{node}` | `-` | `Modules\ProjectPortfolio\Http\Controllers\WbsNodeController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/project-portfolio/{project}/wbs-nodes/{node}/move` | `-` | `Modules\ProjectPortfolio\Http\Controllers\WbsNodeController@move` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/project-portfolio`

- **Route Name**: `-`
- **Action**: `Modules\ProjectPortfolio\Http\Controllers\ProjectPortfolioController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\ProjectPortfolio\Http\Resources\ProjectResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `project_code`: `$this->project_code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `customer_id`: `$this->customer_id`
  - `project_manager_id`: `$this->project_manager_id`
  - `project_type`: `$this->project_type->value`
  - `billing_model`: `$this->billing_model->value`
  - `cost_center_id`: `$this->cost_center_id`
  - `start_date`: `$this->start_date?->format('Y-m-d')`
  - `target_end_date`: `$this->target_end_date?->format('Y-m-d')`
  - `status`: `$this->status->value`
  - `cup_code`: `$this->cup_code`
  - `cig_code`: `$this->cig_code`
  - `contract_number`: `$this->contract_number`
  - `convention_code`: `$this->convention_code`
  - `pa_document_type`: `$this->pa_document_type?->value`
  - `is_template`: `$this->is_template`
  - `template_name`: `$this->template_name`
  - `planned_hours`: `(float) $this->planned_hours`
  - `actual_hours`: `(float) $this->actual_hours`
  - `planned_cost`: `(float) $this->planned_cost`
  - `actual_cost`: `(float) $this->actual_cost`
  - `planned_revenue`: `(float) $this->planned_revenue`
  - `percent_complete`: `(float) $this->percent_complete`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/project-portfolio`

- **Route Name**: `-`
- **Action**: `Modules\ProjectPortfolio\Http\Controllers\ProjectPortfolioController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ProjectPortfolio\Http\Requests\StoreProjectRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `is_template`: `['sometimes', 'boolean']`
    - `template_name`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\ProjectPortfolio\Http\Resources\ProjectResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `project_code`: `$this->project_code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `customer_id`: `$this->customer_id`
  - `project_manager_id`: `$this->project_manager_id`
  - `project_type`: `$this->project_type->value`
  - `billing_model`: `$this->billing_model->value`
  - `cost_center_id`: `$this->cost_center_id`
  - `start_date`: `$this->start_date?->format('Y-m-d')`
  - `target_end_date`: `$this->target_end_date?->format('Y-m-d')`
  - `status`: `$this->status->value`
  - `cup_code`: `$this->cup_code`
  - `cig_code`: `$this->cig_code`
  - `contract_number`: `$this->contract_number`
  - `convention_code`: `$this->convention_code`
  - `pa_document_type`: `$this->pa_document_type?->value`
  - `is_template`: `$this->is_template`
  - `template_name`: `$this->template_name`
  - `planned_hours`: `(float) $this->planned_hours`
  - `actual_hours`: `(float) $this->actual_hours`
  - `planned_cost`: `(float) $this->planned_cost`
  - `actual_cost`: `(float) $this->actual_cost`
  - `planned_revenue`: `(float) $this->planned_revenue`
  - `percent_complete`: `(float) $this->percent_complete`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/project-portfolio/templates`

- **Route Name**: `-`
- **Action**: `Modules\ProjectPortfolio\Http\Controllers\ProjectPortfolioController@templates`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\ProjectPortfolio\Http\Resources\ProjectResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `project_code`: `$this->project_code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `customer_id`: `$this->customer_id`
  - `project_manager_id`: `$this->project_manager_id`
  - `project_type`: `$this->project_type->value`
  - `billing_model`: `$this->billing_model->value`
  - `cost_center_id`: `$this->cost_center_id`
  - `start_date`: `$this->start_date?->format('Y-m-d')`
  - `target_end_date`: `$this->target_end_date?->format('Y-m-d')`
  - `status`: `$this->status->value`
  - `cup_code`: `$this->cup_code`
  - `cig_code`: `$this->cig_code`
  - `contract_number`: `$this->contract_number`
  - `convention_code`: `$this->convention_code`
  - `pa_document_type`: `$this->pa_document_type?->value`
  - `is_template`: `$this->is_template`
  - `template_name`: `$this->template_name`
  - `planned_hours`: `(float) $this->planned_hours`
  - `actual_hours`: `(float) $this->actual_hours`
  - `planned_cost`: `(float) $this->planned_cost`
  - `actual_cost`: `(float) $this->actual_cost`
  - `planned_revenue`: `(float) $this->planned_revenue`
  - `percent_complete`: `(float) $this->percent_complete`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/project-portfolio/templates/{template}/instantiate`

- **Route Name**: `-`
- **Action**: `Modules\ProjectPortfolio\Http\Controllers\ProjectPortfolioController@instantiateTemplate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `template`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ProjectPortfolio\Http\Requests\InstantiateTemplateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$rules = $this->projectFieldRules(partial: false);
$rules['project_code'][0] = 'required';
$rules['name'][0] = 'sometimes';
$rules['project_type'][0] = 'sometimes';
$rules['billing_model'][0] = 'sometimes';
return $rules;`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\ProjectPortfolio\Http\Resources\ProjectResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `project_code`: `$this->project_code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `customer_id`: `$this->customer_id`
  - `project_manager_id`: `$this->project_manager_id`
  - `project_type`: `$this->project_type->value`
  - `billing_model`: `$this->billing_model->value`
  - `cost_center_id`: `$this->cost_center_id`
  - `start_date`: `$this->start_date?->format('Y-m-d')`
  - `target_end_date`: `$this->target_end_date?->format('Y-m-d')`
  - `status`: `$this->status->value`
  - `cup_code`: `$this->cup_code`
  - `cig_code`: `$this->cig_code`
  - `contract_number`: `$this->contract_number`
  - `convention_code`: `$this->convention_code`
  - `pa_document_type`: `$this->pa_document_type?->value`
  - `is_template`: `$this->is_template`
  - `template_name`: `$this->template_name`
  - `planned_hours`: `(float) $this->planned_hours`
  - `actual_hours`: `(float) $this->actual_hours`
  - `planned_cost`: `(float) $this->planned_cost`
  - `actual_cost`: `(float) $this->actual_cost`
  - `planned_revenue`: `(float) $this->planned_revenue`
  - `percent_complete`: `(float) $this->percent_complete`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/project-portfolio/{project}`

- **Route Name**: `-`
- **Action**: `Modules\ProjectPortfolio\Http\Controllers\ProjectPortfolioController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `project`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ProjectPortfolio\Http\Resources\WbsNodeResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `project_id`: `$this->project_id`
  - `parent_node_id`: `$this->parent_node_id`
  - `wbs_code`: `$this->wbs_code`
  - `sort_order`: `$this->sort_order`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `assigned_role`: `$this->assigned_role`
  - `assignee_id`: `$this->assignee_id`
  - `node_type`: `$this->node_type->value`
  - `duration_days`: `$this->duration_days`
  - `planned_hours`: `(float) $this->planned_hours`
  - `actual_hours`: `(float) $this->actual_hours`
  - `planned_cost`: `(float) $this->planned_cost`
  - `actual_cost`: `(float) $this->actual_cost`
  - `planned_revenue`: `(float) $this->planned_revenue`
  - `start_date`: `$this->start_date?->format('Y-m-d')`
  - `end_date`: `$this->end_date?->format('Y-m-d')`
  - `percent_complete`: `(float) $this->percent_complete`
  - `kanban_status`: `$this->kanban_status->value`
  - `early_start`: `$this->early_start`
  - `early_finish`: `$this->early_finish`
  - `late_start`: `$this->late_start`
  - `late_finish`: `$this->late_finish`
  - `total_float_days`: `$this->total_float_days`
  - `free_float_days`: `$this->free_float_days`
  - `is_critical`: `$this->is_critical`
- **JsonResource**: `Modules\ProjectPortfolio\Http\Resources\TaskDependencyResource`
  - `id`: `$this->id`
  - `project_id`: `$this->project_id`
  - `predecessor_node_id`: `$this->predecessor_node_id`
  - `successor_node_id`: `$this->successor_node_id`
  - `dependency_type`: `$this->dependency_type->value`
  - `lag_days`: `$this->lag_days`
- **JsonResource**: `Modules\ProjectPortfolio\Http\Resources\ProjectBaselineResource`
  - `id`: `$this->id`
  - `project_id`: `$this->project_id`
  - `baseline_number`: `$this->baseline_number`
  - `name`: `$this->name`
  - `captured_at`: `$this->captured_at->toIso8601String()`
  - `captured_by`: `$this->captured_by`
  - `snapshot_json`: `$this->snapshot_json`
- **JsonResource**: `Modules\ProjectPortfolio\Http\Resources\ProjectResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `project_code`: `$this->project_code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `customer_id`: `$this->customer_id`
  - `project_manager_id`: `$this->project_manager_id`
  - `project_type`: `$this->project_type->value`
  - `billing_model`: `$this->billing_model->value`
  - `cost_center_id`: `$this->cost_center_id`
  - `start_date`: `$this->start_date?->format('Y-m-d')`
  - `target_end_date`: `$this->target_end_date?->format('Y-m-d')`
  - `status`: `$this->status->value`
  - `cup_code`: `$this->cup_code`
  - `cig_code`: `$this->cig_code`
  - `contract_number`: `$this->contract_number`
  - `convention_code`: `$this->convention_code`
  - `pa_document_type`: `$this->pa_document_type?->value`
  - `is_template`: `$this->is_template`
  - `template_name`: `$this->template_name`
  - `planned_hours`: `(float) $this->planned_hours`
  - `actual_hours`: `(float) $this->actual_hours`
  - `planned_cost`: `(float) $this->planned_cost`
  - `actual_cost`: `(float) $this->actual_cost`
  - `planned_revenue`: `(float) $this->planned_revenue`
  - `percent_complete`: `(float) $this->percent_complete`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/project-portfolio/{project}`

- **Route Name**: `-`
- **Action**: `Modules\ProjectPortfolio\Http\Controllers\ProjectPortfolioController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `project`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ProjectPortfolio\Http\Requests\UpdateProjectRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `is_template`: `['sometimes', 'boolean']`
    - `template_name`: `['nullable', 'string', 'max:255']`
    - `planned_hours`: `['sometimes', 'numeric', 'min:0']`
    - `actual_hours`: `['sometimes', 'numeric', 'min:0']`
    - `planned_cost`: `['sometimes', 'numeric', 'min:0']`
    - `actual_cost`: `['sometimes', 'numeric', 'min:0']`
    - `planned_revenue`: `['sometimes', 'numeric', 'min:0']`
    - `percent_complete`: `['sometimes', 'numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ProjectPortfolio\Http\Resources\ProjectResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `project_code`: `$this->project_code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `customer_id`: `$this->customer_id`
  - `project_manager_id`: `$this->project_manager_id`
  - `project_type`: `$this->project_type->value`
  - `billing_model`: `$this->billing_model->value`
  - `cost_center_id`: `$this->cost_center_id`
  - `start_date`: `$this->start_date?->format('Y-m-d')`
  - `target_end_date`: `$this->target_end_date?->format('Y-m-d')`
  - `status`: `$this->status->value`
  - `cup_code`: `$this->cup_code`
  - `cig_code`: `$this->cig_code`
  - `contract_number`: `$this->contract_number`
  - `convention_code`: `$this->convention_code`
  - `pa_document_type`: `$this->pa_document_type?->value`
  - `is_template`: `$this->is_template`
  - `template_name`: `$this->template_name`
  - `planned_hours`: `(float) $this->planned_hours`
  - `actual_hours`: `(float) $this->actual_hours`
  - `planned_cost`: `(float) $this->planned_cost`
  - `actual_cost`: `(float) $this->actual_cost`
  - `planned_revenue`: `(float) $this->planned_revenue`
  - `percent_complete`: `(float) $this->percent_complete`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/project-portfolio/{project}`

- **Route Name**: `-`
- **Action**: `Modules\ProjectPortfolio\Http\Controllers\ProjectPortfolioController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `project`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['success' => true, 'message' => 'Project deleted.', 'data' => null])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/project-portfolio/{project}/baselines`

- **Route Name**: `-`
- **Action**: `Modules\ProjectPortfolio\Http\Controllers\ProjectBaselineController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `project`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ProjectPortfolio\Http\Requests\CaptureBaselineRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:255']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\ProjectPortfolio\Http\Resources\ProjectBaselineResource`
  - `id`: `$this->id`
  - `project_id`: `$this->project_id`
  - `baseline_number`: `$this->baseline_number`
  - `name`: `$this->name`
  - `captured_at`: `$this->captured_at->toIso8601String()`
  - `captured_by`: `$this->captured_by`
  - `snapshot_json`: `$this->snapshot_json`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/project-portfolio/{project}/baselines/{baseline}/variance`

- **Route Name**: `-`
- **Action**: `Modules\ProjectPortfolio\Http\Controllers\ProjectBaselineController@variance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `project`, `baseline`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ProjectPortfolio\Http\Resources\ProjectBaselineResource`
  - `id`: `$this->id`
  - `project_id`: `$this->project_id`
  - `baseline_number`: `$this->baseline_number`
  - `name`: `$this->name`
  - `captured_at`: `$this->captured_at->toIso8601String()`
  - `captured_by`: `$this->captured_by`
  - `snapshot_json`: `$this->snapshot_json`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/project-portfolio/{project}/dependencies`

- **Route Name**: `-`
- **Action**: `Modules\ProjectPortfolio\Http\Controllers\TaskDependencyController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `project`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ProjectPortfolio\Http\Requests\LinkDependencyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `predecessor_node_id`: `['required', 'uuid', $this->projectNodeExists()]`
    - `successor_node_id`: `['required', 'uuid', 'different:predecessor_node_id', $this->projectNodeExists()]`
    - `dependency_type`: `['sometimes', Rule::enum(DependencyType::class)]`
    - `lag_days`: `['sometimes', 'integer', 'min:-365', 'max:365']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\ProjectPortfolio\Http\Resources\TaskDependencyResource`
  - `id`: `$this->id`
  - `project_id`: `$this->project_id`
  - `predecessor_node_id`: `$this->predecessor_node_id`
  - `successor_node_id`: `$this->successor_node_id`
  - `dependency_type`: `$this->dependency_type->value`
  - `lag_days`: `$this->lag_days`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (DomainException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/project-portfolio/{project}/dependencies/{dependency}`

- **Route Name**: `-`
- **Action**: `Modules\ProjectPortfolio\Http\Controllers\TaskDependencyController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `project`, `dependency`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ProjectPortfolio\Http\Requests\UpdateDependencyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `dependency_type`: `['sometimes', Rule::enum(DependencyType::class)]`
    - `lag_days`: `['sometimes', 'integer', 'min:-365', 'max:365']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ProjectPortfolio\Http\Resources\TaskDependencyResource`
  - `id`: `$this->id`
  - `project_id`: `$this->project_id`
  - `predecessor_node_id`: `$this->predecessor_node_id`
  - `successor_node_id`: `$this->successor_node_id`
  - `dependency_type`: `$this->dependency_type->value`
  - `lag_days`: `$this->lag_days`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/project-portfolio/{project}/dependencies/{dependency}`

- **Route Name**: `-`
- **Action**: `Modules\ProjectPortfolio\Http\Controllers\TaskDependencyController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `project`, `dependency`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['success' => true, 'message' => 'Task dependency unlinked.', 'data' => null])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/project-portfolio/{project}/recalculate-cpm`

- **Route Name**: `-`
- **Action**: `Modules\ProjectPortfolio\Http\Controllers\ProjectPortfolioController@recalculateCpm`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `project`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['success' => true, 'message' => 'Critical path recalculated.', 'data' => null])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/project-portfolio/{project}/wbs-nodes`

- **Route Name**: `-`
- **Action**: `Modules\ProjectPortfolio\Http\Controllers\WbsNodeController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `project`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ProjectPortfolio\Http\Requests\StoreWbsNodeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return $this->wbsNodeRules(partial: false);`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\ProjectPortfolio\Http\Resources\WbsNodeResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `project_id`: `$this->project_id`
  - `parent_node_id`: `$this->parent_node_id`
  - `wbs_code`: `$this->wbs_code`
  - `sort_order`: `$this->sort_order`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `assigned_role`: `$this->assigned_role`
  - `assignee_id`: `$this->assignee_id`
  - `node_type`: `$this->node_type->value`
  - `duration_days`: `$this->duration_days`
  - `planned_hours`: `(float) $this->planned_hours`
  - `actual_hours`: `(float) $this->actual_hours`
  - `planned_cost`: `(float) $this->planned_cost`
  - `actual_cost`: `(float) $this->actual_cost`
  - `planned_revenue`: `(float) $this->planned_revenue`
  - `start_date`: `$this->start_date?->format('Y-m-d')`
  - `end_date`: `$this->end_date?->format('Y-m-d')`
  - `percent_complete`: `(float) $this->percent_complete`
  - `kanban_status`: `$this->kanban_status->value`
  - `early_start`: `$this->early_start`
  - `early_finish`: `$this->early_finish`
  - `late_start`: `$this->late_start`
  - `late_finish`: `$this->late_finish`
  - `total_float_days`: `$this->total_float_days`
  - `free_float_days`: `$this->free_float_days`
  - `is_critical`: `$this->is_critical`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/project-portfolio/{project}/wbs-nodes/{node}`

- **Route Name**: `-`
- **Action**: `Modules\ProjectPortfolio\Http\Controllers\WbsNodeController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `project`, `node`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ProjectPortfolio\Http\Requests\UpdateWbsNodeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$rules = $this->wbsNodeRules(partial: true);
$node = $this->route('node');
// A node cannot be its own parent.
$rules['parent_node_id'][] = Rule::notIn([$node instanceof WbsNode ? (string) $node->id : (string) $node]);
return $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ProjectPortfolio\Http\Resources\WbsNodeResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `project_id`: `$this->project_id`
  - `parent_node_id`: `$this->parent_node_id`
  - `wbs_code`: `$this->wbs_code`
  - `sort_order`: `$this->sort_order`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `assigned_role`: `$this->assigned_role`
  - `assignee_id`: `$this->assignee_id`
  - `node_type`: `$this->node_type->value`
  - `duration_days`: `$this->duration_days`
  - `planned_hours`: `(float) $this->planned_hours`
  - `actual_hours`: `(float) $this->actual_hours`
  - `planned_cost`: `(float) $this->planned_cost`
  - `actual_cost`: `(float) $this->actual_cost`
  - `planned_revenue`: `(float) $this->planned_revenue`
  - `start_date`: `$this->start_date?->format('Y-m-d')`
  - `end_date`: `$this->end_date?->format('Y-m-d')`
  - `percent_complete`: `(float) $this->percent_complete`
  - `kanban_status`: `$this->kanban_status->value`
  - `early_start`: `$this->early_start`
  - `early_finish`: `$this->early_finish`
  - `late_start`: `$this->late_start`
  - `late_finish`: `$this->late_finish`
  - `total_float_days`: `$this->total_float_days`
  - `free_float_days`: `$this->free_float_days`
  - `is_critical`: `$this->is_critical`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/project-portfolio/{project}/wbs-nodes/{node}`

- **Route Name**: `-`
- **Action**: `Modules\ProjectPortfolio\Http\Controllers\WbsNodeController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `project`, `node`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['success' => true, 'message' => 'WBS node deleted.', 'data' => null])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/project-portfolio/{project}/wbs-nodes/{node}/move`

- **Route Name**: `-`
- **Action**: `Modules\ProjectPortfolio\Http\Controllers\WbsNodeController@move`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `project`, `node`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ProjectPortfolio\Http\Requests\MoveWbsNodeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `parent_node_id`: `['nullable', 'uuid', $this->projectNodeExists(), Rule::notIn([$node instanceof WbsNode ? (string) $node->id : (string) $node])]`
    - `sort_order`: `['sometimes', 'integer', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ProjectPortfolio\Http\Resources\WbsNodeResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `project_id`: `$this->project_id`
  - `parent_node_id`: `$this->parent_node_id`
  - `wbs_code`: `$this->wbs_code`
  - `sort_order`: `$this->sort_order`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `assigned_role`: `$this->assigned_role`
  - `assignee_id`: `$this->assignee_id`
  - `node_type`: `$this->node_type->value`
  - `duration_days`: `$this->duration_days`
  - `planned_hours`: `(float) $this->planned_hours`
  - `actual_hours`: `(float) $this->actual_hours`
  - `planned_cost`: `(float) $this->planned_cost`
  - `actual_cost`: `(float) $this->actual_cost`
  - `planned_revenue`: `(float) $this->planned_revenue`
  - `start_date`: `$this->start_date?->format('Y-m-d')`
  - `end_date`: `$this->end_date?->format('Y-m-d')`
  - `percent_complete`: `(float) $this->percent_complete`
  - `kanban_status`: `$this->kanban_status->value`
  - `early_start`: `$this->early_start`
  - `early_finish`: `$this->early_finish`
  - `late_start`: `$this->late_start`
  - `late_finish`: `$this->late_finish`
  - `total_float_days`: `$this->total_float_days`
  - `free_float_days`: `$this->free_float_days`
  - `is_critical`: `$this->is_critical`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

