# Modulo: CUTTING OPTIMIZER

Totale endpoint: **32**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/manufacturing/cutting-dictionary` | `cutting.dictionary` | `Modules\CuttingOptimizer\Http\Controllers\DictionaryController@dictionary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting` |
| `GET|HEAD` | `/api/v1/manufacturing/cutting-jobs` | `cutting.jobs.index` | `Modules\CuttingOptimizer\Http\Controllers\JobController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting` |
| `POST` | `/api/v1/manufacturing/cutting-jobs` | `cutting.jobs.store` | `Modules\CuttingOptimizer\Http\Controllers\JobController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting` |
| `GET|HEAD` | `/api/v1/manufacturing/cutting-jobs/{id}` | `cutting.jobs.show` | `Modules\CuttingOptimizer\Http\Controllers\JobController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting` |
| `PUT` | `/api/v1/manufacturing/cutting-jobs/{id}` | `cutting.jobs.update` | `Modules\CuttingOptimizer\Http\Controllers\JobController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting` |
| `DELETE` | `/api/v1/manufacturing/cutting-jobs/{id}` | `cutting.jobs.destroy` | `Modules\CuttingOptimizer\Http\Controllers\JobController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting` |
| `POST` | `/api/v1/manufacturing/cutting-jobs/{id}/cancel` | `cutting.jobs.cancel` | `Modules\CuttingOptimizer\Http\Controllers\JobController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting` |
| `GET|HEAD` | `/api/v1/manufacturing/cutting-jobs/{id}/demand-items` | `cutting.demand.index` | `Modules\CuttingOptimizer\Http\Controllers\DemandController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting` |
| `POST` | `/api/v1/manufacturing/cutting-jobs/{id}/demand-items` | `cutting.demand.store` | `Modules\CuttingOptimizer\Http\Controllers\DemandController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting` |
| `POST` | `/api/v1/manufacturing/cutting-jobs/{id}/demand-items/import` | `cutting.demand.import` | `Modules\CuttingOptimizer\Http\Controllers\DemandController@import` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting` |
| `PUT` | `/api/v1/manufacturing/cutting-jobs/{id}/demand-items/{itemId}` | `cutting.demand.update` | `Modules\CuttingOptimizer\Http\Controllers\DemandController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting` |
| `DELETE` | `/api/v1/manufacturing/cutting-jobs/{id}/demand-items/{itemId}` | `cutting.demand.destroy` | `Modules\CuttingOptimizer\Http\Controllers\DemandController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting` |
| `GET|HEAD` | `/api/v1/manufacturing/cutting-jobs/{id}/export/csv` | `cutting.export.csv` | `Modules\CuttingOptimizer\Http\Controllers\ExportController@csv` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting` |
| `GET|HEAD` | `/api/v1/manufacturing/cutting-jobs/{id}/export/dxf` | `cutting.export.dxf` | `Modules\CuttingOptimizer\Http\Controllers\ExportController@dxf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting` |
| `GET|HEAD` | `/api/v1/manufacturing/cutting-jobs/{id}/export/gcode` | `cutting.export.gcode` | `Modules\CuttingOptimizer\Http\Controllers\ExportController@gcode` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting` |
| `GET|HEAD` | `/api/v1/manufacturing/cutting-jobs/{id}/export/xml` | `cutting.export.xml` | `Modules\CuttingOptimizer\Http\Controllers\ExportController@xml` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting` |
| `GET|HEAD` | `/api/v1/manufacturing/cutting-jobs/{id}/labels/pdf` | `cutting.labels.pdf` | `Modules\CuttingOptimizer\Http\Controllers\ExportController@labels` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting` |
| `GET|HEAD` | `/api/v1/manufacturing/cutting-jobs/{id}/patterns` | `cutting.patterns.index` | `Modules\CuttingOptimizer\Http\Controllers\ExecutionController@patterns` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting` |
| `POST` | `/api/v1/manufacturing/cutting-jobs/{id}/patterns/{patternId}/confirm` | `cutting.patterns.confirm` | `Modules\CuttingOptimizer\Http\Controllers\ExecutionController@confirmPattern` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting` |
| `POST` | `/api/v1/manufacturing/cutting-jobs/{id}/patterns/{patternId}/steps/{stepNumber}/confirm` | `cutting.patterns.steps.confirm` | `Modules\CuttingOptimizer\Http\Controllers\ExecutionController@confirmStep` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting` |
| `POST` | `/api/v1/manufacturing/cutting-jobs/{id}/solve` | `cutting.jobs.solve` | `Modules\CuttingOptimizer\Http\Controllers\ExecutionController@solve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting` |
| `GET|HEAD` | `/api/v1/manufacturing/cutting-stock-profiles` | `cutting.profiles.index` | `Modules\CuttingOptimizer\Http\Controllers\StockController@profiles` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting` |
| `POST` | `/api/v1/manufacturing/cutting-stock-profiles` | `cutting.profiles.store` | `Modules\CuttingOptimizer\Http\Controllers\StockController@storeProfile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting` |
| `GET|HEAD` | `/api/v1/manufacturing/cutting-stock-profiles/{id}` | `cutting.profiles.show` | `Modules\CuttingOptimizer\Http\Controllers\StockController@showProfile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting` |
| `PUT` | `/api/v1/manufacturing/cutting-stock-profiles/{id}` | `cutting.profiles.update` | `Modules\CuttingOptimizer\Http\Controllers\StockController@updateProfile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting` |
| `DELETE` | `/api/v1/manufacturing/cutting-stock-profiles/{id}` | `cutting.profiles.destroy` | `Modules\CuttingOptimizer\Http\Controllers\StockController@destroyProfile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting` |
| `GET|HEAD` | `/api/v1/wms/reusable-remnants` | `cutting.remnants.index` | `Modules\CuttingOptimizer\Http\Controllers\StockController@remnants` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting` |
| `POST` | `/api/v1/wms/reusable-remnants` | `cutting.remnants.store` | `Modules\CuttingOptimizer\Http\Controllers\StockController@storeRemnant` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting` |
| `GET|HEAD` | `/api/v1/wms/reusable-remnants/{id}` | `cutting.remnants.show` | `Modules\CuttingOptimizer\Http\Controllers\StockController@showRemnant` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting` |
| `PUT` | `/api/v1/wms/reusable-remnants/{id}` | `cutting.remnants.update` | `Modules\CuttingOptimizer\Http\Controllers\StockController@updateRemnant` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting` |
| `DELETE` | `/api/v1/wms/reusable-remnants/{id}` | `cutting.remnants.destroy` | `Modules\CuttingOptimizer\Http\Controllers\StockController@destroyRemnant` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting` |
| `PUT` | `/api/v1/wms/reusable-remnants/{id}/defect-zones` | `cutting.remnants.defects` | `Modules\CuttingOptimizer\Http\Controllers\StockController@defectZones` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/manufacturing/cutting-dictionary`

- **Route Name**: `cutting.dictionary`
- **Action**: `Modules\CuttingOptimizer\Http\Controllers\DictionaryController@dictionary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['locale' => $locale, 'texts' => $texts, 'catalogs' => ['optimization_types' => OptimizationType::values(), 'job_statuses' => JobStatus::values(), 'source_types' => SourceType::values(), 'grain_directions' => GrainDirection::values(), 'remnant_statuses' => RemnantStatus::values(), 'execution_statuses' => ExecutionStatus::values(), 'stock_kinds' => StockKind::values()]], $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/cutting-jobs`

- **Route Name**: `cutting.jobs.index`
- **Action**: `Modules\CuttingOptimizer\Http\Controllers\JobController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/cutting-jobs`

- **Route Name**: `cutting.jobs.store`
- **Action**: `Modules\CuttingOptimizer\Http\Controllers\JobController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CuttingOptimizer\Http\Requests\SaveJobRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `job_code`: `[$create ? 'nullable' : 'prohibited', 'string', 'max:40']`
    - `name`: `[$required, 'string', 'max:160']`
    - `optimization_type`: `[$create ? 'required' : 'prohibited', Rule::enum(OptimizationType::class)]`
    - `source_type`: `['sometimes', Rule::enum(SourceType::class)]`
    - `source_references`: `['nullable', 'array']`
    - `source_references.*`: `['string', 'max:80']`
    - `simulation`: `['sometimes', 'boolean']`
    - `material`: `[$required, 'string', 'max:60']`
    - `alloy`: `['nullable', 'string', 'max:60']`
    - `thickness_mm`: `['nullable', 'numeric', 'min:0', 'max:1000']`
    - `finish`: `['nullable', 'string', 'max:60']`
    - `color`: `['nullable', 'string', 'max:60']`
    - `blade_kerf_mm`: `['sometimes', 'numeric', 'min:0', 'max:100']`
    - `head_trim_mm`: `['sometimes', 'numeric', 'min:0', 'max:1000']`
    - `tail_trim_mm`: `['sometimes', 'numeric', 'min:0', 'max:1000']`
    - `clamp_grip_mm`: `['sometimes', 'numeric', 'min:0', 'max:1000']`
    - `part_spacing_mm`: `['sometimes', 'numeric', 'min:0', 'max:500']`
    - `min_reusable_remnant_length_mm`: `['sometimes', 'numeric', 'min:0', 'max:100000']`
    - `min_reusable_remnant_width_mm`: `['sometimes', 'numeric', 'min:0', 'max:100000']`
    - `min_reusable_remnant_height_mm`: `['sometimes', 'numeric', 'min:0', 'max:1000']`
    - `remnant_priority_enabled`: `['sometimes', 'boolean']`
    - `allow_90_deg_rotation`: `['sometimes', 'boolean']`
    - `enforce_grain_direction`: `['sometimes', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `demand_items`: `[$create ? 'sometimes' : 'prohibited', 'array', 'max:500']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\CuttingOptimizer\Http\Resources\JobResource`
  - `id`: `$this->id`
  - `job_code`: `$this->job_code`
  - `name`: `$this->name`
  - `optimization_type`: `$this->optimization_type->value`
  - `source_type`: `$this->source_type->value`
  - `source_references`: `$this->source_references ?? []`
  - `simulation`: `$this->simulation`
  - `material`: `$this->material`
  - `alloy`: `$this->alloy`
  - `thickness_mm`: `$this->thickness_mm`
  - `finish`: `$this->finish`
  - `color`: `$this->color`
  - `parameters`: `$this->solverParameters()`
  - `status`: `$this->status->value`
  - `metrics`: `['total_stock_used' => $this->total_stock_used, 'existing_remnants_used' => $this->existing_remnants_used, 'yield_percent' => $this->yield_percent, 'scrap_percent' => $this->scrap_percent, 'reusable_remnant_percent' => $this->reusable_remnant_percent, 'estimated_material_cost' => $this->estimated_material_cost, 'baseline_material_cost' => $this->baseline_material_cost, 'unplaced_pieces' => $this->unplaced_pieces]`
  - `solved_at`: `$this->solved_at?->toIso8601String()`
  - `executed_at`: `$this->executed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `demand_items`: `DemandItemResource::collection($this->whenLoaded('demandItems'))`
  - `patterns`: `PatternResource::collection($this->whenLoaded('patterns'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\CuttingOptimizer\Http\Resources\DemandItemResource`**:
    - `id`: `$this->id`
    - `job_id`: `$this->job_id`
    - `source_type`: `$this->source_type->value`
    - `source_id`: `$this->source_id`
    - `source_reference`: `$this->source_reference`
    - `label`: `$this->label`
    - `quantity`: `$this->quantity`
    - `allocated_quantity`: `$this->allocated_quantity`
    - `length_mm`: `$this->length_mm`
    - `width_mm`: `$this->width_mm`
    - `thickness_mm`: `$this->thickness_mm`
    - `contour_json`: `$this->contour_json`
    - `left_angle_deg`: `$this->left_angle_deg`
    - `right_angle_deg`: `$this->right_angle_deg`
    - `grain_direction`: `$this->grain_direction->value`
    - `assembly_position`: `$this->assembly_position`
    - `customer_reference`: `$this->customer_reference`
  - **Nested Resource `Modules\CuttingOptimizer\Http\Resources\PatternResource`**:
    - `id`: `$this->id`
    - `job_id`: `$this->job_id`
    - `sequence`: `$this->sequence`
    - `stock_source`: `$this->stock_source`
    - `stock_profile_id`: `$this->stock_profile_id`
    - `remnant_lot_id`: `$this->remnant_lot_id`
    - `stock`: `['length_mm' => $this->stock_length_mm, 'width_mm' => $this->stock_width_mm, 'thickness_mm' => $this->stock_thickness_mm, 'unit_cost' => $this->stock_unit_cost]`
    - `cut_sequence`: `$this->cut_sequence ?? []`
    - `leftover_zones`: `$this->leftover_zones ?? []`
    - `created_remnant_specs`: `$this->created_remnant_specs ?? []`
    - `defect_zones`: `$this->defect_zones ?? []`
    - `yield_percent`: `$this->yield_percent`
    - `scrap_percent`: `$this->scrap_percent`
    - `reusable_remnant_percent`: `$this->reusable_remnant_percent`
    - `execution_status`: `$this->execution_status->value`
    - `executed_at`: `$this->executed_at?->toIso8601String()`
    - `placements`: `PlacementResource::collection($this->whenLoaded('placements'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/cutting-jobs/{id}`

- **Route Name**: `cutting.jobs.show`
- **Action**: `Modules\CuttingOptimizer\Http\Controllers\JobController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CuttingOptimizer\Http\Resources\JobResource`
  - `id`: `$this->id`
  - `job_code`: `$this->job_code`
  - `name`: `$this->name`
  - `optimization_type`: `$this->optimization_type->value`
  - `source_type`: `$this->source_type->value`
  - `source_references`: `$this->source_references ?? []`
  - `simulation`: `$this->simulation`
  - `material`: `$this->material`
  - `alloy`: `$this->alloy`
  - `thickness_mm`: `$this->thickness_mm`
  - `finish`: `$this->finish`
  - `color`: `$this->color`
  - `parameters`: `$this->solverParameters()`
  - `status`: `$this->status->value`
  - `metrics`: `['total_stock_used' => $this->total_stock_used, 'existing_remnants_used' => $this->existing_remnants_used, 'yield_percent' => $this->yield_percent, 'scrap_percent' => $this->scrap_percent, 'reusable_remnant_percent' => $this->reusable_remnant_percent, 'estimated_material_cost' => $this->estimated_material_cost, 'baseline_material_cost' => $this->baseline_material_cost, 'unplaced_pieces' => $this->unplaced_pieces]`
  - `solved_at`: `$this->solved_at?->toIso8601String()`
  - `executed_at`: `$this->executed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `demand_items`: `DemandItemResource::collection($this->whenLoaded('demandItems'))`
  - `patterns`: `PatternResource::collection($this->whenLoaded('patterns'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\CuttingOptimizer\Http\Resources\DemandItemResource`**:
    - `id`: `$this->id`
    - `job_id`: `$this->job_id`
    - `source_type`: `$this->source_type->value`
    - `source_id`: `$this->source_id`
    - `source_reference`: `$this->source_reference`
    - `label`: `$this->label`
    - `quantity`: `$this->quantity`
    - `allocated_quantity`: `$this->allocated_quantity`
    - `length_mm`: `$this->length_mm`
    - `width_mm`: `$this->width_mm`
    - `thickness_mm`: `$this->thickness_mm`
    - `contour_json`: `$this->contour_json`
    - `left_angle_deg`: `$this->left_angle_deg`
    - `right_angle_deg`: `$this->right_angle_deg`
    - `grain_direction`: `$this->grain_direction->value`
    - `assembly_position`: `$this->assembly_position`
    - `customer_reference`: `$this->customer_reference`
  - **Nested Resource `Modules\CuttingOptimizer\Http\Resources\PatternResource`**:
    - `id`: `$this->id`
    - `job_id`: `$this->job_id`
    - `sequence`: `$this->sequence`
    - `stock_source`: `$this->stock_source`
    - `stock_profile_id`: `$this->stock_profile_id`
    - `remnant_lot_id`: `$this->remnant_lot_id`
    - `stock`: `['length_mm' => $this->stock_length_mm, 'width_mm' => $this->stock_width_mm, 'thickness_mm' => $this->stock_thickness_mm, 'unit_cost' => $this->stock_unit_cost]`
    - `cut_sequence`: `$this->cut_sequence ?? []`
    - `leftover_zones`: `$this->leftover_zones ?? []`
    - `created_remnant_specs`: `$this->created_remnant_specs ?? []`
    - `defect_zones`: `$this->defect_zones ?? []`
    - `yield_percent`: `$this->yield_percent`
    - `scrap_percent`: `$this->scrap_percent`
    - `reusable_remnant_percent`: `$this->reusable_remnant_percent`
    - `execution_status`: `$this->execution_status->value`
    - `executed_at`: `$this->executed_at?->toIso8601String()`
    - `placements`: `PlacementResource::collection($this->whenLoaded('placements'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/manufacturing/cutting-jobs/{id}`

- **Route Name**: `cutting.jobs.update`
- **Action**: `Modules\CuttingOptimizer\Http\Controllers\JobController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CuttingOptimizer\Http\Requests\SaveJobRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `job_code`: `[$create ? 'nullable' : 'prohibited', 'string', 'max:40']`
    - `name`: `[$required, 'string', 'max:160']`
    - `optimization_type`: `[$create ? 'required' : 'prohibited', Rule::enum(OptimizationType::class)]`
    - `source_type`: `['sometimes', Rule::enum(SourceType::class)]`
    - `source_references`: `['nullable', 'array']`
    - `source_references.*`: `['string', 'max:80']`
    - `simulation`: `['sometimes', 'boolean']`
    - `material`: `[$required, 'string', 'max:60']`
    - `alloy`: `['nullable', 'string', 'max:60']`
    - `thickness_mm`: `['nullable', 'numeric', 'min:0', 'max:1000']`
    - `finish`: `['nullable', 'string', 'max:60']`
    - `color`: `['nullable', 'string', 'max:60']`
    - `blade_kerf_mm`: `['sometimes', 'numeric', 'min:0', 'max:100']`
    - `head_trim_mm`: `['sometimes', 'numeric', 'min:0', 'max:1000']`
    - `tail_trim_mm`: `['sometimes', 'numeric', 'min:0', 'max:1000']`
    - `clamp_grip_mm`: `['sometimes', 'numeric', 'min:0', 'max:1000']`
    - `part_spacing_mm`: `['sometimes', 'numeric', 'min:0', 'max:500']`
    - `min_reusable_remnant_length_mm`: `['sometimes', 'numeric', 'min:0', 'max:100000']`
    - `min_reusable_remnant_width_mm`: `['sometimes', 'numeric', 'min:0', 'max:100000']`
    - `min_reusable_remnant_height_mm`: `['sometimes', 'numeric', 'min:0', 'max:1000']`
    - `remnant_priority_enabled`: `['sometimes', 'boolean']`
    - `allow_90_deg_rotation`: `['sometimes', 'boolean']`
    - `enforce_grain_direction`: `['sometimes', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `demand_items`: `[$create ? 'sometimes' : 'prohibited', 'array', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CuttingOptimizer\Http\Resources\JobResource`
  - `id`: `$this->id`
  - `job_code`: `$this->job_code`
  - `name`: `$this->name`
  - `optimization_type`: `$this->optimization_type->value`
  - `source_type`: `$this->source_type->value`
  - `source_references`: `$this->source_references ?? []`
  - `simulation`: `$this->simulation`
  - `material`: `$this->material`
  - `alloy`: `$this->alloy`
  - `thickness_mm`: `$this->thickness_mm`
  - `finish`: `$this->finish`
  - `color`: `$this->color`
  - `parameters`: `$this->solverParameters()`
  - `status`: `$this->status->value`
  - `metrics`: `['total_stock_used' => $this->total_stock_used, 'existing_remnants_used' => $this->existing_remnants_used, 'yield_percent' => $this->yield_percent, 'scrap_percent' => $this->scrap_percent, 'reusable_remnant_percent' => $this->reusable_remnant_percent, 'estimated_material_cost' => $this->estimated_material_cost, 'baseline_material_cost' => $this->baseline_material_cost, 'unplaced_pieces' => $this->unplaced_pieces]`
  - `solved_at`: `$this->solved_at?->toIso8601String()`
  - `executed_at`: `$this->executed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `demand_items`: `DemandItemResource::collection($this->whenLoaded('demandItems'))`
  - `patterns`: `PatternResource::collection($this->whenLoaded('patterns'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\CuttingOptimizer\Http\Resources\DemandItemResource`**:
    - `id`: `$this->id`
    - `job_id`: `$this->job_id`
    - `source_type`: `$this->source_type->value`
    - `source_id`: `$this->source_id`
    - `source_reference`: `$this->source_reference`
    - `label`: `$this->label`
    - `quantity`: `$this->quantity`
    - `allocated_quantity`: `$this->allocated_quantity`
    - `length_mm`: `$this->length_mm`
    - `width_mm`: `$this->width_mm`
    - `thickness_mm`: `$this->thickness_mm`
    - `contour_json`: `$this->contour_json`
    - `left_angle_deg`: `$this->left_angle_deg`
    - `right_angle_deg`: `$this->right_angle_deg`
    - `grain_direction`: `$this->grain_direction->value`
    - `assembly_position`: `$this->assembly_position`
    - `customer_reference`: `$this->customer_reference`
  - **Nested Resource `Modules\CuttingOptimizer\Http\Resources\PatternResource`**:
    - `id`: `$this->id`
    - `job_id`: `$this->job_id`
    - `sequence`: `$this->sequence`
    - `stock_source`: `$this->stock_source`
    - `stock_profile_id`: `$this->stock_profile_id`
    - `remnant_lot_id`: `$this->remnant_lot_id`
    - `stock`: `['length_mm' => $this->stock_length_mm, 'width_mm' => $this->stock_width_mm, 'thickness_mm' => $this->stock_thickness_mm, 'unit_cost' => $this->stock_unit_cost]`
    - `cut_sequence`: `$this->cut_sequence ?? []`
    - `leftover_zones`: `$this->leftover_zones ?? []`
    - `created_remnant_specs`: `$this->created_remnant_specs ?? []`
    - `defect_zones`: `$this->defect_zones ?? []`
    - `yield_percent`: `$this->yield_percent`
    - `scrap_percent`: `$this->scrap_percent`
    - `reusable_remnant_percent`: `$this->reusable_remnant_percent`
    - `execution_status`: `$this->execution_status->value`
    - `executed_at`: `$this->executed_at?->toIso8601String()`
    - `placements`: `PlacementResource::collection($this->whenLoaded('placements'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/manufacturing/cutting-jobs/{id}`

- **Route Name**: `cutting.jobs.destroy`
- **Action**: `Modules\CuttingOptimizer\Http\Controllers\JobController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('job_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/cutting-jobs/{id}/cancel`

- **Route Name**: `cutting.jobs.cancel`
- **Action**: `Modules\CuttingOptimizer\Http\Controllers\JobController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CuttingOptimizer\Http\Requests\ActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CuttingOptimizer\Http\Resources\JobResource`
  - `id`: `$this->id`
  - `job_code`: `$this->job_code`
  - `name`: `$this->name`
  - `optimization_type`: `$this->optimization_type->value`
  - `source_type`: `$this->source_type->value`
  - `source_references`: `$this->source_references ?? []`
  - `simulation`: `$this->simulation`
  - `material`: `$this->material`
  - `alloy`: `$this->alloy`
  - `thickness_mm`: `$this->thickness_mm`
  - `finish`: `$this->finish`
  - `color`: `$this->color`
  - `parameters`: `$this->solverParameters()`
  - `status`: `$this->status->value`
  - `metrics`: `['total_stock_used' => $this->total_stock_used, 'existing_remnants_used' => $this->existing_remnants_used, 'yield_percent' => $this->yield_percent, 'scrap_percent' => $this->scrap_percent, 'reusable_remnant_percent' => $this->reusable_remnant_percent, 'estimated_material_cost' => $this->estimated_material_cost, 'baseline_material_cost' => $this->baseline_material_cost, 'unplaced_pieces' => $this->unplaced_pieces]`
  - `solved_at`: `$this->solved_at?->toIso8601String()`
  - `executed_at`: `$this->executed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `demand_items`: `DemandItemResource::collection($this->whenLoaded('demandItems'))`
  - `patterns`: `PatternResource::collection($this->whenLoaded('patterns'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\CuttingOptimizer\Http\Resources\DemandItemResource`**:
    - `id`: `$this->id`
    - `job_id`: `$this->job_id`
    - `source_type`: `$this->source_type->value`
    - `source_id`: `$this->source_id`
    - `source_reference`: `$this->source_reference`
    - `label`: `$this->label`
    - `quantity`: `$this->quantity`
    - `allocated_quantity`: `$this->allocated_quantity`
    - `length_mm`: `$this->length_mm`
    - `width_mm`: `$this->width_mm`
    - `thickness_mm`: `$this->thickness_mm`
    - `contour_json`: `$this->contour_json`
    - `left_angle_deg`: `$this->left_angle_deg`
    - `right_angle_deg`: `$this->right_angle_deg`
    - `grain_direction`: `$this->grain_direction->value`
    - `assembly_position`: `$this->assembly_position`
    - `customer_reference`: `$this->customer_reference`
  - **Nested Resource `Modules\CuttingOptimizer\Http\Resources\PatternResource`**:
    - `id`: `$this->id`
    - `job_id`: `$this->job_id`
    - `sequence`: `$this->sequence`
    - `stock_source`: `$this->stock_source`
    - `stock_profile_id`: `$this->stock_profile_id`
    - `remnant_lot_id`: `$this->remnant_lot_id`
    - `stock`: `['length_mm' => $this->stock_length_mm, 'width_mm' => $this->stock_width_mm, 'thickness_mm' => $this->stock_thickness_mm, 'unit_cost' => $this->stock_unit_cost]`
    - `cut_sequence`: `$this->cut_sequence ?? []`
    - `leftover_zones`: `$this->leftover_zones ?? []`
    - `created_remnant_specs`: `$this->created_remnant_specs ?? []`
    - `defect_zones`: `$this->defect_zones ?? []`
    - `yield_percent`: `$this->yield_percent`
    - `scrap_percent`: `$this->scrap_percent`
    - `reusable_remnant_percent`: `$this->reusable_remnant_percent`
    - `execution_status`: `$this->execution_status->value`
    - `executed_at`: `$this->executed_at?->toIso8601String()`
    - `placements`: `PlacementResource::collection($this->whenLoaded('placements'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/cutting-jobs/{id}/demand-items`

- **Route Name**: `cutting.demand.index`
- **Action**: `Modules\CuttingOptimizer\Http\Controllers\DemandController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CuttingOptimizer\Http\Resources\DemandItemResource`
  - `id`: `$this->id`
  - `job_id`: `$this->job_id`
  - `source_type`: `$this->source_type->value`
  - `source_id`: `$this->source_id`
  - `source_reference`: `$this->source_reference`
  - `label`: `$this->label`
  - `quantity`: `$this->quantity`
  - `allocated_quantity`: `$this->allocated_quantity`
  - `length_mm`: `$this->length_mm`
  - `width_mm`: `$this->width_mm`
  - `thickness_mm`: `$this->thickness_mm`
  - `contour_json`: `$this->contour_json`
  - `left_angle_deg`: `$this->left_angle_deg`
  - `right_angle_deg`: `$this->right_angle_deg`
  - `grain_direction`: `$this->grain_direction->value`
  - `assembly_position`: `$this->assembly_position`
  - `customer_reference`: `$this->customer_reference`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/cutting-jobs/{id}/demand-items`

- **Route Name**: `cutting.demand.store`
- **Action**: `Modules\CuttingOptimizer\Http\Controllers\DemandController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CuttingOptimizer\Http\Requests\SaveDemandItemsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `items`: `['required', 'array', 'min:1', 'max:500']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\CuttingOptimizer\Http\Resources\DemandItemResource`
  - `id`: `$this->id`
  - `job_id`: `$this->job_id`
  - `source_type`: `$this->source_type->value`
  - `source_id`: `$this->source_id`
  - `source_reference`: `$this->source_reference`
  - `label`: `$this->label`
  - `quantity`: `$this->quantity`
  - `allocated_quantity`: `$this->allocated_quantity`
  - `length_mm`: `$this->length_mm`
  - `width_mm`: `$this->width_mm`
  - `thickness_mm`: `$this->thickness_mm`
  - `contour_json`: `$this->contour_json`
  - `left_angle_deg`: `$this->left_angle_deg`
  - `right_angle_deg`: `$this->right_angle_deg`
  - `grain_direction`: `$this->grain_direction->value`
  - `assembly_position`: `$this->assembly_position`
  - `customer_reference`: `$this->customer_reference`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/cutting-jobs/{id}/demand-items/import`

- **Route Name**: `cutting.demand.import`
- **Action**: `Modules\CuttingOptimizer\Http\Controllers\DemandController@import`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CuttingOptimizer\Http\Requests\ImportDemandRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `sources`: `['required', 'array', 'min:1', 'max:50']`
    - `sources.*.type`: `['required', Rule::in($this->sourceTypes())]`
    - `sources.*.id`: `['required', 'uuid']`
    - `sources.*.lines`: `['required', 'array', 'min:1', 'max:500']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\CuttingOptimizer\Http\Resources\DemandItemResource`
  - `id`: `$this->id`
  - `job_id`: `$this->job_id`
  - `source_type`: `$this->source_type->value`
  - `source_id`: `$this->source_id`
  - `source_reference`: `$this->source_reference`
  - `label`: `$this->label`
  - `quantity`: `$this->quantity`
  - `allocated_quantity`: `$this->allocated_quantity`
  - `length_mm`: `$this->length_mm`
  - `width_mm`: `$this->width_mm`
  - `thickness_mm`: `$this->thickness_mm`
  - `contour_json`: `$this->contour_json`
  - `left_angle_deg`: `$this->left_angle_deg`
  - `right_angle_deg`: `$this->right_angle_deg`
  - `grain_direction`: `$this->grain_direction->value`
  - `assembly_position`: `$this->assembly_position`
  - `customer_reference`: `$this->customer_reference`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/manufacturing/cutting-jobs/{id}/demand-items/{itemId}`

- **Route Name**: `cutting.demand.update`
- **Action**: `Modules\CuttingOptimizer\Http\Controllers\DemandController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting`

#### Parametri di Route e Query String
- **Route Params**: `id`, `itemId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CuttingOptimizer\Http\Requests\UpdateDemandItemRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return $this->itemRules('', false);`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CuttingOptimizer\Http\Resources\DemandItemResource`
  - `id`: `$this->id`
  - `job_id`: `$this->job_id`
  - `source_type`: `$this->source_type->value`
  - `source_id`: `$this->source_id`
  - `source_reference`: `$this->source_reference`
  - `label`: `$this->label`
  - `quantity`: `$this->quantity`
  - `allocated_quantity`: `$this->allocated_quantity`
  - `length_mm`: `$this->length_mm`
  - `width_mm`: `$this->width_mm`
  - `thickness_mm`: `$this->thickness_mm`
  - `contour_json`: `$this->contour_json`
  - `left_angle_deg`: `$this->left_angle_deg`
  - `right_angle_deg`: `$this->right_angle_deg`
  - `grain_direction`: `$this->grain_direction->value`
  - `assembly_position`: `$this->assembly_position`
  - `customer_reference`: `$this->customer_reference`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/manufacturing/cutting-jobs/{id}/demand-items/{itemId}`

- **Route Name**: `cutting.demand.destroy`
- **Action**: `Modules\CuttingOptimizer\Http\Controllers\DemandController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting`

#### Parametri di Route e Query String
- **Route Params**: `id`, `itemId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('item_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/cutting-jobs/{id}/export/csv`

- **Route Name**: `cutting.export.csv`
- **Action**: `Modules\CuttingOptimizer\Http\Controllers\ExportController@csv`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting`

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

### `GET|HEAD /api/v1/manufacturing/cutting-jobs/{id}/export/dxf`

- **Route Name**: `cutting.export.dxf`
- **Action**: `Modules\CuttingOptimizer\Http\Controllers\ExportController@dxf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting`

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

### `GET|HEAD /api/v1/manufacturing/cutting-jobs/{id}/export/gcode`

- **Route Name**: `cutting.export.gcode`
- **Action**: `Modules\CuttingOptimizer\Http\Controllers\ExportController@gcode`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting`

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

### `GET|HEAD /api/v1/manufacturing/cutting-jobs/{id}/export/xml`

- **Route Name**: `cutting.export.xml`
- **Action**: `Modules\CuttingOptimizer\Http\Controllers\ExportController@xml`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting`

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

### `GET|HEAD /api/v1/manufacturing/cutting-jobs/{id}/labels/pdf`

- **Route Name**: `cutting.labels.pdf`
- **Action**: `Modules\CuttingOptimizer\Http\Controllers\ExportController@labels`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting`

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

### `GET|HEAD /api/v1/manufacturing/cutting-jobs/{id}/patterns`

- **Route Name**: `cutting.patterns.index`
- **Action**: `Modules\CuttingOptimizer\Http\Controllers\ExecutionController@patterns`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CuttingOptimizer\Http\Resources\PatternResource`
  - `id`: `$this->id`
  - `job_id`: `$this->job_id`
  - `sequence`: `$this->sequence`
  - `stock_source`: `$this->stock_source`
  - `stock_profile_id`: `$this->stock_profile_id`
  - `remnant_lot_id`: `$this->remnant_lot_id`
  - `stock`: `['length_mm' => $this->stock_length_mm, 'width_mm' => $this->stock_width_mm, 'thickness_mm' => $this->stock_thickness_mm, 'unit_cost' => $this->stock_unit_cost]`
  - `cut_sequence`: `$this->cut_sequence ?? []`
  - `leftover_zones`: `$this->leftover_zones ?? []`
  - `created_remnant_specs`: `$this->created_remnant_specs ?? []`
  - `defect_zones`: `$this->defect_zones ?? []`
  - `yield_percent`: `$this->yield_percent`
  - `scrap_percent`: `$this->scrap_percent`
  - `reusable_remnant_percent`: `$this->reusable_remnant_percent`
  - `execution_status`: `$this->execution_status->value`
  - `executed_at`: `$this->executed_at?->toIso8601String()`
  - `placements`: `PlacementResource::collection($this->whenLoaded('placements'))`
  - **Nested Resource `Modules\CuttingOptimizer\Http\Resources\PlacementResource`**:
    - `id`: `$this->id`
    - `demand_item_id`: `$this->demand_item_id`
    - `piece_index`: `$this->piece_index`
    - `x_mm`: `$this->x_mm`
    - `y_mm`: `$this->y_mm`
    - `width_mm`: `$this->width_mm`
    - `height_mm`: `$this->height_mm`
    - `length_mm`: `$this->length_mm`
    - `rotation_deg`: `$this->rotation_deg`
    - `left_angle_deg`: `$this->left_angle_deg`
    - `right_angle_deg`: `$this->right_angle_deg`
    - `step_sequence`: `$this->step_sequence`
    - `guillotine_stage`: `$this->guillotine_stage`
    - `outline`: `$this->outline_json`
    - `cut_confirmed`: `$this->cut_confirmed`
    - `label_ready_at`: `$this->label_ready_at?->toIso8601String()`
    - `label_printed_at`: `$this->label_printed_at?->toIso8601String()`
    - `label`: `$this->whenLoaded('demandItem', fn(): ?string => $this->demandItem?->label)`
    - `assembly_position`: `$this->whenLoaded('demandItem', fn(): ?string => $this->demandItem?->assembly_position)`
    - `customer_reference`: `$this->whenLoaded('demandItem', fn(): ?string => $this->demandItem?->customer_reference)`
    - `source_reference`: `$this->whenLoaded('demandItem', fn(): ?string => $this->demandItem?->source_reference)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/cutting-jobs/{id}/patterns/{patternId}/confirm`

- **Route Name**: `cutting.patterns.confirm`
- **Action**: `Modules\CuttingOptimizer\Http\Controllers\ExecutionController@confirmPattern`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting`

#### Parametri di Route e Query String
- **Route Params**: `id`, `patternId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CuttingOptimizer\Http\Requests\ConfirmPatternRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `location`: `['nullable', 'string', 'max:80']`
    - `warehouse_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CuttingOptimizer\Http\Resources\RemnantResource`
  - `id`: `$this->id`
  - `barcode`: `$this->barcode`
  - `kind`: `$this->kind->value`
  - `stock_profile_id`: `$this->stock_profile_id`
  - `sku`: `$this->sku`
  - `material`: `$this->material`
  - `alloy`: `$this->alloy`
  - `length_mm`: `$this->length_mm`
  - `width_mm`: `$this->width_mm`
  - `thickness_mm`: `$this->thickness_mm`
  - `finish`: `$this->finish`
  - `color`: `$this->color`
  - `defect_zones`: `$this->defect_zones ?? []`
  - `location`: `$this->location`
  - `warehouse_id`: `$this->warehouse_id`
  - `unit_cost`: `$this->unit_cost`
  - `status`: `$this->status->value`
  - `parent_pattern_id`: `$this->parent_pattern_id`
  - `reserved_job_id`: `$this->reserved_job_id`
- **JsonResource**: `Modules\CuttingOptimizer\Http\Resources\PatternResource`
  - `id`: `$this->id`
  - `job_id`: `$this->job_id`
  - `sequence`: `$this->sequence`
  - `stock_source`: `$this->stock_source`
  - `stock_profile_id`: `$this->stock_profile_id`
  - `remnant_lot_id`: `$this->remnant_lot_id`
  - `stock`: `['length_mm' => $this->stock_length_mm, 'width_mm' => $this->stock_width_mm, 'thickness_mm' => $this->stock_thickness_mm, 'unit_cost' => $this->stock_unit_cost]`
  - `cut_sequence`: `$this->cut_sequence ?? []`
  - `leftover_zones`: `$this->leftover_zones ?? []`
  - `created_remnant_specs`: `$this->created_remnant_specs ?? []`
  - `defect_zones`: `$this->defect_zones ?? []`
  - `yield_percent`: `$this->yield_percent`
  - `scrap_percent`: `$this->scrap_percent`
  - `reusable_remnant_percent`: `$this->reusable_remnant_percent`
  - `execution_status`: `$this->execution_status->value`
  - `executed_at`: `$this->executed_at?->toIso8601String()`
  - `placements`: `PlacementResource::collection($this->whenLoaded('placements'))`
  - **Nested Resource `Modules\CuttingOptimizer\Http\Resources\PlacementResource`**:
    - `id`: `$this->id`
    - `demand_item_id`: `$this->demand_item_id`
    - `piece_index`: `$this->piece_index`
    - `x_mm`: `$this->x_mm`
    - `y_mm`: `$this->y_mm`
    - `width_mm`: `$this->width_mm`
    - `height_mm`: `$this->height_mm`
    - `length_mm`: `$this->length_mm`
    - `rotation_deg`: `$this->rotation_deg`
    - `left_angle_deg`: `$this->left_angle_deg`
    - `right_angle_deg`: `$this->right_angle_deg`
    - `step_sequence`: `$this->step_sequence`
    - `guillotine_stage`: `$this->guillotine_stage`
    - `outline`: `$this->outline_json`
    - `cut_confirmed`: `$this->cut_confirmed`
    - `label_ready_at`: `$this->label_ready_at?->toIso8601String()`
    - `label_printed_at`: `$this->label_printed_at?->toIso8601String()`
    - `label`: `$this->whenLoaded('demandItem', fn(): ?string => $this->demandItem?->label)`
    - `assembly_position`: `$this->whenLoaded('demandItem', fn(): ?string => $this->demandItem?->assembly_position)`
    - `customer_reference`: `$this->whenLoaded('demandItem', fn(): ?string => $this->demandItem?->customer_reference)`
    - `source_reference`: `$this->whenLoaded('demandItem', fn(): ?string => $this->demandItem?->source_reference)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'placements'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/cutting-jobs/{id}/patterns/{patternId}/steps/{stepNumber}/confirm`

- **Route Name**: `cutting.patterns.steps.confirm`
- **Action**: `Modules\CuttingOptimizer\Http\Controllers\ExecutionController@confirmStep`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting`

#### Parametri di Route e Query String
- **Route Params**: `id`, `patternId`, `stepNumber`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CuttingOptimizer\Http\Requests\ActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(['step_number' => $result['step_number'], 'labels' => $result['labels'], 'remaining_pieces' => $result['remaining_steps'], 'execution_status' => $result['pattern']->execution_status->value], $this->message('step_confirmed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/cutting-jobs/{id}/solve`

- **Route Name**: `cutting.jobs.solve`
- **Action**: `Modules\CuttingOptimizer\Http\Controllers\ExecutionController@solve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `simulate`
  - `seed` (default: `1`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CuttingOptimizer\Http\Requests\SolveJobRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `simulate`: `['sometimes', 'boolean']`
    - `seed`: `['sometimes', 'integer', 'min:1', 'max:2147483647']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CuttingOptimizer\Http\Resources\JobResource`
  - `id`: `$this->id`
  - `job_code`: `$this->job_code`
  - `name`: `$this->name`
  - `optimization_type`: `$this->optimization_type->value`
  - `source_type`: `$this->source_type->value`
  - `source_references`: `$this->source_references ?? []`
  - `simulation`: `$this->simulation`
  - `material`: `$this->material`
  - `alloy`: `$this->alloy`
  - `thickness_mm`: `$this->thickness_mm`
  - `finish`: `$this->finish`
  - `color`: `$this->color`
  - `parameters`: `$this->solverParameters()`
  - `status`: `$this->status->value`
  - `metrics`: `['total_stock_used' => $this->total_stock_used, 'existing_remnants_used' => $this->existing_remnants_used, 'yield_percent' => $this->yield_percent, 'scrap_percent' => $this->scrap_percent, 'reusable_remnant_percent' => $this->reusable_remnant_percent, 'estimated_material_cost' => $this->estimated_material_cost, 'baseline_material_cost' => $this->baseline_material_cost, 'unplaced_pieces' => $this->unplaced_pieces]`
  - `solved_at`: `$this->solved_at?->toIso8601String()`
  - `executed_at`: `$this->executed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `demand_items`: `DemandItemResource::collection($this->whenLoaded('demandItems'))`
  - `patterns`: `PatternResource::collection($this->whenLoaded('patterns'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\CuttingOptimizer\Http\Resources\DemandItemResource`**:
    - `id`: `$this->id`
    - `job_id`: `$this->job_id`
    - `source_type`: `$this->source_type->value`
    - `source_id`: `$this->source_id`
    - `source_reference`: `$this->source_reference`
    - `label`: `$this->label`
    - `quantity`: `$this->quantity`
    - `allocated_quantity`: `$this->allocated_quantity`
    - `length_mm`: `$this->length_mm`
    - `width_mm`: `$this->width_mm`
    - `thickness_mm`: `$this->thickness_mm`
    - `contour_json`: `$this->contour_json`
    - `left_angle_deg`: `$this->left_angle_deg`
    - `right_angle_deg`: `$this->right_angle_deg`
    - `grain_direction`: `$this->grain_direction->value`
    - `assembly_position`: `$this->assembly_position`
    - `customer_reference`: `$this->customer_reference`
  - **Nested Resource `Modules\CuttingOptimizer\Http\Resources\PatternResource`**:
    - `id`: `$this->id`
    - `job_id`: `$this->job_id`
    - `sequence`: `$this->sequence`
    - `stock_source`: `$this->stock_source`
    - `stock_profile_id`: `$this->stock_profile_id`
    - `remnant_lot_id`: `$this->remnant_lot_id`
    - `stock`: `['length_mm' => $this->stock_length_mm, 'width_mm' => $this->stock_width_mm, 'thickness_mm' => $this->stock_thickness_mm, 'unit_cost' => $this->stock_unit_cost]`
    - `cut_sequence`: `$this->cut_sequence ?? []`
    - `leftover_zones`: `$this->leftover_zones ?? []`
    - `created_remnant_specs`: `$this->created_remnant_specs ?? []`
    - `defect_zones`: `$this->defect_zones ?? []`
    - `yield_percent`: `$this->yield_percent`
    - `scrap_percent`: `$this->scrap_percent`
    - `reusable_remnant_percent`: `$this->reusable_remnant_percent`
    - `execution_status`: `$this->execution_status->value`
    - `executed_at`: `$this->executed_at?->toIso8601String()`
    - `placements`: `PlacementResource::collection($this->whenLoaded('placements'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/cutting-stock-profiles`

- **Route Name**: `cutting.profiles.index`
- **Action**: `Modules\CuttingOptimizer\Http\Controllers\StockController@profiles`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/cutting-stock-profiles`

- **Route Name**: `cutting.profiles.store`
- **Action**: `Modules\CuttingOptimizer\Http\Controllers\StockController@storeProfile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CuttingOptimizer\Http\Requests\SaveStockProfileRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$create ? 'required' : 'prohibited', 'string', 'max:40']`
    - `name`: `[$required, 'string', 'max:120']`
    - `kind`: `[$required, Rule::enum(StockKind::class)]`
    - `material`: `[$required, 'string', 'max:60']`
    - `alloy`: `['nullable', 'string', 'max:60']`
    - `thickness_mm`: `['nullable', 'numeric', 'min:0', 'max:1000']`
    - `finish`: `['nullable', 'string', 'max:60']`
    - `color`: `['nullable', 'string', 'max:60']`
    - `length_mm`: `[$required, 'numeric', 'gt:0', 'max:100000']`
    - `width_mm`: `[Rule::requiredIf(fn(): bool => $this->input('kind') === StockKind::SHEET->value), 'nullable', 'numeric', 'min:0', 'max:100000']`
    - `unit_cost`: `['nullable', 'numeric', 'min:0']`
    - `available_quantity`: `['nullable', 'integer', 'min:0']`
    - `product_id`: `['nullable', 'uuid']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\CuttingOptimizer\Http\Resources\StockProfileResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `kind`: `$this->kind->value`
  - `material`: `$this->material`
  - `alloy`: `$this->alloy`
  - `thickness_mm`: `$this->thickness_mm`
  - `finish`: `$this->finish`
  - `color`: `$this->color`
  - `length_mm`: `$this->length_mm`
  - `width_mm`: `$this->width_mm`
  - `unit_cost`: `$this->unit_cost`
  - `available_quantity`: `$this->available_quantity`
  - `product_id`: `$this->product_id`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/cutting-stock-profiles/{id}`

- **Route Name**: `cutting.profiles.show`
- **Action**: `Modules\CuttingOptimizer\Http\Controllers\StockController@showProfile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CuttingOptimizer\Http\Resources\StockProfileResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `kind`: `$this->kind->value`
  - `material`: `$this->material`
  - `alloy`: `$this->alloy`
  - `thickness_mm`: `$this->thickness_mm`
  - `finish`: `$this->finish`
  - `color`: `$this->color`
  - `length_mm`: `$this->length_mm`
  - `width_mm`: `$this->width_mm`
  - `unit_cost`: `$this->unit_cost`
  - `available_quantity`: `$this->available_quantity`
  - `product_id`: `$this->product_id`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/manufacturing/cutting-stock-profiles/{id}`

- **Route Name**: `cutting.profiles.update`
- **Action**: `Modules\CuttingOptimizer\Http\Controllers\StockController@updateProfile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CuttingOptimizer\Http\Requests\SaveStockProfileRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$create ? 'required' : 'prohibited', 'string', 'max:40']`
    - `name`: `[$required, 'string', 'max:120']`
    - `kind`: `[$required, Rule::enum(StockKind::class)]`
    - `material`: `[$required, 'string', 'max:60']`
    - `alloy`: `['nullable', 'string', 'max:60']`
    - `thickness_mm`: `['nullable', 'numeric', 'min:0', 'max:1000']`
    - `finish`: `['nullable', 'string', 'max:60']`
    - `color`: `['nullable', 'string', 'max:60']`
    - `length_mm`: `[$required, 'numeric', 'gt:0', 'max:100000']`
    - `width_mm`: `[Rule::requiredIf(fn(): bool => $this->input('kind') === StockKind::SHEET->value), 'nullable', 'numeric', 'min:0', 'max:100000']`
    - `unit_cost`: `['nullable', 'numeric', 'min:0']`
    - `available_quantity`: `['nullable', 'integer', 'min:0']`
    - `product_id`: `['nullable', 'uuid']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CuttingOptimizer\Http\Resources\StockProfileResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `kind`: `$this->kind->value`
  - `material`: `$this->material`
  - `alloy`: `$this->alloy`
  - `thickness_mm`: `$this->thickness_mm`
  - `finish`: `$this->finish`
  - `color`: `$this->color`
  - `length_mm`: `$this->length_mm`
  - `width_mm`: `$this->width_mm`
  - `unit_cost`: `$this->unit_cost`
  - `available_quantity`: `$this->available_quantity`
  - `product_id`: `$this->product_id`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/manufacturing/cutting-stock-profiles/{id}`

- **Route Name**: `cutting.profiles.destroy`
- **Action**: `Modules\CuttingOptimizer\Http\Controllers\StockController@destroyProfile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('profile_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/reusable-remnants`

- **Route Name**: `cutting.remnants.index`
- **Action**: `Modules\CuttingOptimizer\Http\Controllers\StockController@remnants`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/reusable-remnants`

- **Route Name**: `cutting.remnants.store`
- **Action**: `Modules\CuttingOptimizer\Http\Controllers\StockController@storeRemnant`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CuttingOptimizer\Http\Requests\SaveRemnantRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `barcode`: `[$create ? 'nullable' : 'prohibited', 'string', 'max:60']`
    - `kind`: `[$required, Rule::enum(StockKind::class)]`
    - `stock_profile_id`: `['nullable', 'uuid']`
    - `sku`: `['nullable', 'string', 'max:60']`
    - `material`: `[$required, 'string', 'max:60']`
    - `alloy`: `['nullable', 'string', 'max:60']`
    - `length_mm`: `[$required, 'numeric', 'gt:0', 'max:100000']`
    - `width_mm`: `['nullable', 'numeric', 'min:0', 'max:100000']`
    - `thickness_mm`: `['nullable', 'numeric', 'min:0', 'max:1000']`
    - `finish`: `['nullable', 'string', 'max:60']`
    - `color`: `['nullable', 'string', 'max:60']`
    - `location`: `['nullable', 'string', 'max:80']`
    - `warehouse_id`: `['nullable', 'uuid']`
    - `unit_cost`: `['nullable', 'numeric', 'min:0']`
    - `status`: `[$create ? 'prohibited' : 'sometimes', Rule::enum(RemnantStatus::class)]`
    - `defect_zones`: `['nullable', 'array', 'max:200']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\CuttingOptimizer\Http\Resources\RemnantResource`
  - `id`: `$this->id`
  - `barcode`: `$this->barcode`
  - `kind`: `$this->kind->value`
  - `stock_profile_id`: `$this->stock_profile_id`
  - `sku`: `$this->sku`
  - `material`: `$this->material`
  - `alloy`: `$this->alloy`
  - `length_mm`: `$this->length_mm`
  - `width_mm`: `$this->width_mm`
  - `thickness_mm`: `$this->thickness_mm`
  - `finish`: `$this->finish`
  - `color`: `$this->color`
  - `defect_zones`: `$this->defect_zones ?? []`
  - `location`: `$this->location`
  - `warehouse_id`: `$this->warehouse_id`
  - `unit_cost`: `$this->unit_cost`
  - `status`: `$this->status->value`
  - `parent_pattern_id`: `$this->parent_pattern_id`
  - `reserved_job_id`: `$this->reserved_job_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/reusable-remnants/{id}`

- **Route Name**: `cutting.remnants.show`
- **Action**: `Modules\CuttingOptimizer\Http\Controllers\StockController@showRemnant`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CuttingOptimizer\Http\Resources\RemnantResource`
  - `id`: `$this->id`
  - `barcode`: `$this->barcode`
  - `kind`: `$this->kind->value`
  - `stock_profile_id`: `$this->stock_profile_id`
  - `sku`: `$this->sku`
  - `material`: `$this->material`
  - `alloy`: `$this->alloy`
  - `length_mm`: `$this->length_mm`
  - `width_mm`: `$this->width_mm`
  - `thickness_mm`: `$this->thickness_mm`
  - `finish`: `$this->finish`
  - `color`: `$this->color`
  - `defect_zones`: `$this->defect_zones ?? []`
  - `location`: `$this->location`
  - `warehouse_id`: `$this->warehouse_id`
  - `unit_cost`: `$this->unit_cost`
  - `status`: `$this->status->value`
  - `parent_pattern_id`: `$this->parent_pattern_id`
  - `reserved_job_id`: `$this->reserved_job_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/wms/reusable-remnants/{id}`

- **Route Name**: `cutting.remnants.update`
- **Action**: `Modules\CuttingOptimizer\Http\Controllers\StockController@updateRemnant`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CuttingOptimizer\Http\Requests\SaveRemnantRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `barcode`: `[$create ? 'nullable' : 'prohibited', 'string', 'max:60']`
    - `kind`: `[$required, Rule::enum(StockKind::class)]`
    - `stock_profile_id`: `['nullable', 'uuid']`
    - `sku`: `['nullable', 'string', 'max:60']`
    - `material`: `[$required, 'string', 'max:60']`
    - `alloy`: `['nullable', 'string', 'max:60']`
    - `length_mm`: `[$required, 'numeric', 'gt:0', 'max:100000']`
    - `width_mm`: `['nullable', 'numeric', 'min:0', 'max:100000']`
    - `thickness_mm`: `['nullable', 'numeric', 'min:0', 'max:1000']`
    - `finish`: `['nullable', 'string', 'max:60']`
    - `color`: `['nullable', 'string', 'max:60']`
    - `location`: `['nullable', 'string', 'max:80']`
    - `warehouse_id`: `['nullable', 'uuid']`
    - `unit_cost`: `['nullable', 'numeric', 'min:0']`
    - `status`: `[$create ? 'prohibited' : 'sometimes', Rule::enum(RemnantStatus::class)]`
    - `defect_zones`: `['nullable', 'array', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CuttingOptimizer\Http\Resources\RemnantResource`
  - `id`: `$this->id`
  - `barcode`: `$this->barcode`
  - `kind`: `$this->kind->value`
  - `stock_profile_id`: `$this->stock_profile_id`
  - `sku`: `$this->sku`
  - `material`: `$this->material`
  - `alloy`: `$this->alloy`
  - `length_mm`: `$this->length_mm`
  - `width_mm`: `$this->width_mm`
  - `thickness_mm`: `$this->thickness_mm`
  - `finish`: `$this->finish`
  - `color`: `$this->color`
  - `defect_zones`: `$this->defect_zones ?? []`
  - `location`: `$this->location`
  - `warehouse_id`: `$this->warehouse_id`
  - `unit_cost`: `$this->unit_cost`
  - `status`: `$this->status->value`
  - `parent_pattern_id`: `$this->parent_pattern_id`
  - `reserved_job_id`: `$this->reserved_job_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/wms/reusable-remnants/{id}`

- **Route Name**: `cutting.remnants.destroy`
- **Action**: `Modules\CuttingOptimizer\Http\Controllers\StockController@destroyRemnant`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('remnant_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/wms/reusable-remnants/{id}/defect-zones`

- **Route Name**: `cutting.remnants.defects`
- **Action**: `Modules\CuttingOptimizer\Http\Controllers\StockController@defectZones`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cutting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CuttingOptimizer\Http\Requests\DefectZonesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `zones`: `['present', 'array', 'max:200']`
    - `zones.*.x`: `['required', 'numeric', 'min:0']`
    - `zones.*.y`: `['required', 'numeric', 'min:0']`
    - `zones.*.width`: `['required', 'numeric', 'gt:0']`
    - `zones.*.height`: `['required', 'numeric', 'gt:0']`
    - `zones.*.type`: `['nullable', 'string', 'max:30']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CuttingOptimizer\Http\Resources\RemnantResource`
  - `id`: `$this->id`
  - `barcode`: `$this->barcode`
  - `kind`: `$this->kind->value`
  - `stock_profile_id`: `$this->stock_profile_id`
  - `sku`: `$this->sku`
  - `material`: `$this->material`
  - `alloy`: `$this->alloy`
  - `length_mm`: `$this->length_mm`
  - `width_mm`: `$this->width_mm`
  - `thickness_mm`: `$this->thickness_mm`
  - `finish`: `$this->finish`
  - `color`: `$this->color`
  - `defect_zones`: `$this->defect_zones ?? []`
  - `location`: `$this->location`
  - `warehouse_id`: `$this->warehouse_id`
  - `unit_cost`: `$this->unit_cost`
  - `status`: `$this->status->value`
  - `parent_pattern_id`: `$this->parent_pattern_id`
  - `reserved_job_id`: `$this->reserved_job_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

