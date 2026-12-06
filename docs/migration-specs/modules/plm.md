# Modulo: PLM

Totale endpoint: **40**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/plm/bom-diff` | `api.v1.plm.bom-diff` | `Modules\Plm\Http\Controllers\PlmEngineeringController@bomDiff` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm` |
| `GET|HEAD` | `/api/v1/plm/cad-imports` | `api.v1.plm.cad-imports.index` | `Modules\Plm\Http\Controllers\PlmEngineeringController@listCadImports` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm` |
| `POST` | `/api/v1/plm/cad-imports` | `api.v1.plm.cad-imports.store` | `Modules\Plm\Http\Controllers\PlmEngineeringController@importCad` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm` |
| `GET|HEAD` | `/api/v1/plm/cad-imports/{id}` | `api.v1.plm.cad-imports.show` | `Modules\Plm\Http\Controllers\PlmEngineeringController@showCadImport` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm` |
| `POST` | `/api/v1/plm/cad-imports/{id}/commit` | `api.v1.plm.cad-imports.commit` | `Modules\Plm\Http\Controllers\PlmEngineeringController@commitCadImport` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm` |
| `GET|HEAD` | `/api/v1/plm/change-orders` | `api.v1.plm.change-orders.index` | `Modules\Plm\Http\Controllers\ChangeOrderController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm` |
| `POST` | `/api/v1/plm/change-orders` | `api.v1.plm.change-orders.store` | `Modules\Plm\Http\Controllers\ChangeOrderController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm` |
| `GET|HEAD` | `/api/v1/plm/change-orders/{id}` | `api.v1.plm.change-orders.show` | `Modules\Plm\Http\Controllers\ChangeOrderController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm` |
| `PUT` | `/api/v1/plm/change-orders/{id}` | `api.v1.plm.change-orders.update` | `Modules\Plm\Http\Controllers\ChangeOrderController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm` |
| `DELETE` | `/api/v1/plm/change-orders/{id}` | `api.v1.plm.change-orders.destroy` | `Modules\Plm\Http\Controllers\ChangeOrderController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm` |
| `POST` | `/api/v1/plm/change-orders/{id}/advance-stage` | `api.v1.plm.change-orders.advance-stage` | `Modules\Plm\Http\Controllers\PlmEngineeringController@advanceStage` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm` |
| `POST` | `/api/v1/plm/change-orders/{id}/cancel` | `api.v1.plm.change-orders.cancel` | `Modules\Plm\Http\Controllers\ChangeOrderController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm` |
| `POST` | `/api/v1/plm/change-orders/{id}/decide` | `api.v1.plm.change-orders.decide` | `Modules\Plm\Http\Controllers\ChangeOrderController@decide` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm` |
| `POST` | `/api/v1/plm/change-orders/{id}/department-signoff` | `api.v1.plm.change-orders.department-signoff` | `Modules\Plm\Http\Controllers\PlmEngineeringController@departmentSignoff` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm` |
| `POST` | `/api/v1/plm/change-orders/{id}/execute-cutover` | `api.v1.plm.change-orders.execute-cutover` | `Modules\Plm\Http\Controllers\PlmEngineeringController@executeCutover` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm` |
| `POST` | `/api/v1/plm/change-orders/{id}/implement` | `api.v1.plm.change-orders.implement` | `Modules\Plm\Http\Controllers\ChangeOrderController@implement` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm` |
| `POST` | `/api/v1/plm/change-orders/{id}/submit` | `api.v1.plm.change-orders.submit` | `Modules\Plm\Http\Controllers\ChangeOrderController@submit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm` |
| `GET|HEAD` | `/api/v1/plm/dictionary` | `api.v1.plm.dictionary` | `Modules\Plm\Http\Controllers\PlmEngineeringController@dictionary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm` |
| `GET|HEAD` | `/api/v1/plm/documents` | `api.v1.plm.documents.index` | `Modules\Plm\Http\Controllers\DocumentController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm` |
| `POST` | `/api/v1/plm/documents` | `api.v1.plm.documents.store` | `Modules\Plm\Http\Controllers\DocumentController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm` |
| `GET|HEAD` | `/api/v1/plm/documents-compare` | `api.v1.plm.documents.compare` | `Modules\Plm\Http\Controllers\DocumentController@compare` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm` |
| `GET|HEAD` | `/api/v1/plm/documents/{id}` | `api.v1.plm.documents.show` | `Modules\Plm\Http\Controllers\DocumentController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm` |
| `PUT` | `/api/v1/plm/documents/{id}` | `api.v1.plm.documents.update` | `Modules\Plm\Http\Controllers\DocumentController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm` |
| `DELETE` | `/api/v1/plm/documents/{id}` | `api.v1.plm.documents.destroy` | `Modules\Plm\Http\Controllers\DocumentController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm` |
| `POST` | `/api/v1/plm/documents/{id}/decide` | `api.v1.plm.documents.decide` | `Modules\Plm\Http\Controllers\DocumentController@decide` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm` |
| `POST` | `/api/v1/plm/documents/{id}/obsolete` | `api.v1.plm.documents.obsolete` | `Modules\Plm\Http\Controllers\DocumentController@obsolete` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm` |
| `POST` | `/api/v1/plm/documents/{id}/submit` | `api.v1.plm.documents.submit` | `Modules\Plm\Http\Controllers\DocumentController@submit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm` |
| `POST` | `/api/v1/plm/documents/{id}/versions` | `api.v1.plm.documents.versions.store` | `Modules\Plm\Http\Controllers\DocumentController@storeVersion` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm` |
| `GET|HEAD` | `/api/v1/plm/documents/{id}/versions/{version}/download` | `api.v1.plm.documents.versions.download` | `Modules\Plm\Http\Controllers\DocumentController@download` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm` |
| `GET|HEAD` | `/api/v1/plm/revisions` | `api.v1.plm.revisions.index` | `Modules\Plm\Http\Controllers\RevisionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm` |
| `POST` | `/api/v1/plm/revisions` | `api.v1.plm.revisions.store` | `Modules\Plm\Http\Controllers\RevisionController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm` |
| `GET|HEAD` | `/api/v1/plm/revisions/{id}` | `api.v1.plm.revisions.show` | `Modules\Plm\Http\Controllers\RevisionController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm` |
| `PUT` | `/api/v1/plm/revisions/{id}` | `api.v1.plm.revisions.update` | `Modules\Plm\Http\Controllers\RevisionController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm` |
| `DELETE` | `/api/v1/plm/revisions/{id}` | `api.v1.plm.revisions.destroy` | `Modules\Plm\Http\Controllers\RevisionController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm` |
| `GET|HEAD` | `/api/v1/plm/revisions/{id}/compliance` | `api.v1.plm.revisions.compliance.show` | `Modules\Plm\Http\Controllers\PlmEngineeringController@getCompliance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm` |
| `POST` | `/api/v1/plm/revisions/{id}/compliance` | `api.v1.plm.revisions.compliance.update` | `Modules\Plm\Http\Controllers\PlmEngineeringController@updateCompliance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm` |
| `POST` | `/api/v1/plm/revisions/{id}/obsolete` | `api.v1.plm.revisions.obsolete` | `Modules\Plm\Http\Controllers\RevisionController@obsolete` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm` |
| `POST` | `/api/v1/plm/revisions/{id}/release` | `api.v1.plm.revisions.release` | `Modules\Plm\Http\Controllers\RevisionController@release` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm` |
| `GET|HEAD` | `/api/v1/plm/revisions/{id}/viewer-manifest` | `api.v1.plm.revisions.viewer-manifest` | `Modules\Plm\Http\Controllers\PlmEngineeringController@viewerManifest` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm` |
| `GET|HEAD` | `/api/v1/plm/where-used/{itemId}` | `api.v1.plm.where-used.impact` | `Modules\Plm\Http\Controllers\PlmEngineeringController@whereUsedImpact` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/plm/bom-diff`

- **Route Name**: `api.v1.plm.bom-diff`
- **Action**: `Modules\Plm\Http\Controllers\PlmEngineeringController@bomDiff`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `from_revision_id`
  - `to_revision_id`
  - `from_bom_id`
  - `to_bom_id`
  - `revision_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $handler->handle(new GetBomRevisionDiffAndCostRollupQuery(tenantId: $this->tenantId(), fromRevisionId: $request->query('from_revision_id') !== null ? (string) $request->query('from_revision_id') : null, toRevisionId: $request->query('to_revision_id') !== null ? (string) $request->query('to_revision_id') : null, fromBomId: $request->query('from_bom_id') !== null ? (string) $request->query('from_bom_id') : null, toBomId: $request->query('to_bom_id') !== null ? (string) $request->query('to_bom_id') : null, revisionIdForEbomVsMbom: $request->query('revision_id') !== null ? (string)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PlmItemRevision::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/plm/cad-imports`

- **Route Name**: `api.v1.plm.cad-imports.index`
- **Action**: `Modules\Plm\Http\Controllers\PlmEngineeringController@listCadImports`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Plm\Http\Resources\CadImportSessionResource`
  - `id`: `$this->id`
  - `session_code`: `$this->session_code`
  - `product_id`: `$this->product_id`
  - `product`: `$this->whenLoaded('product', fn(): ?array => $this->product === null ? null : ['id' => $this->product->id, 'item_code' => $this->product->item_code, 'name' => $this->product->name])`
  - `target_revision_id`: `$this->target_revision_id`
  - `target_mbom_id`: `$this->target_mbom_id`
  - `cad_source_system`: `$this->cad_source_system`
  - `source_file_metadata`: `$this->source_file_metadata`
  - `parsed_part_list_json`: `$this->parsed_part_list_json`
  - `new_parts_to_create_count`: `$this->new_parts_to_create_count`
  - `created_parts_json`: `$this->created_parts_json ?? []`
  - `changed_quantities_diff_list`: `$this->changed_quantities_diff_list ?? []`
  - `removed_parts_list`: `$this->removed_parts_list ?? []`
  - `side_by_side_diff_json`: `$this->side_by_side_diff_json`
  - `cost_rollup_comparison_json`: `$this->cost_rollup_comparison_json`
  - `validation_warnings_json`: `$this->validation_warnings_json ?? []`
  - `status`: `$this->status`
  - `committed_at`: `$this->committed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PlmCadImportSession::class`
- **Eager Loading (`with`/`load`)**: `'product:id,item_code,name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/plm/cad-imports`

- **Route Name**: `api.v1.plm.cad-imports.store`
- **Action**: `Modules\Plm\Http\Controllers\PlmEngineeringController@importCad`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Plm\Http\Requests\CadImportRequest`
  - **Regole**:
    - `cad_source_system`: `['required', Rule::in(CadSourceSystem::values())]`
    - `product_code`: `['required', 'string', 'max:80']`
    - `revision_code`: `['sometimes', 'string', 'max:20']`
    - `bom_name`: `['nullable', 'string', 'max:160']`
    - `raw_payload`: `['nullable', 'string', 'max:500000']`
    - `payload_format`: `['nullable', Rule::in(['xml', 'csv', 'step', 'stp'])]`
    - `parts`: `['nullable', 'array', 'max:500']`
    - `parts.*.item_code`: `['required_with:parts', 'string', 'max:80']`
    - `parts.*.name`: `['nullable', 'string', 'max:160']`
    - `parts.*.quantity`: `['required_with:parts', 'numeric', 'gt:0']`
    - `parts.*.uom`: `['nullable', 'string', 'max:20']`
    - `parts.*.unit_cost`: `['nullable', 'numeric', 'gte:0']`
    - `parts.*.level`: `['nullable', 'integer', 'min:1', 'max:25']`
    - `parts.*.parent_code`: `['nullable', 'string', 'max:80']`
    - `parts.*.drawing_number`: `['nullable', 'string', 'max:80']`
    - `source_file_metadata`: `['nullable', 'array']`
    - `cad_attachments`: `['nullable', 'array', 'max:20']`
    - `auto_create_missing_parts`: `['sometimes', 'boolean']`
    - `commit_to_mbom`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Plm\Http\Resources\CadImportSessionResource`
  - `id`: `$this->id`
  - `session_code`: `$this->session_code`
  - `product_id`: `$this->product_id`
  - `product`: `$this->whenLoaded('product', fn(): ?array => $this->product === null ? null : ['id' => $this->product->id, 'item_code' => $this->product->item_code, 'name' => $this->product->name])`
  - `target_revision_id`: `$this->target_revision_id`
  - `target_mbom_id`: `$this->target_mbom_id`
  - `cad_source_system`: `$this->cad_source_system`
  - `source_file_metadata`: `$this->source_file_metadata`
  - `parsed_part_list_json`: `$this->parsed_part_list_json`
  - `new_parts_to_create_count`: `$this->new_parts_to_create_count`
  - `created_parts_json`: `$this->created_parts_json ?? []`
  - `changed_quantities_diff_list`: `$this->changed_quantities_diff_list ?? []`
  - `removed_parts_list`: `$this->removed_parts_list ?? []`
  - `side_by_side_diff_json`: `$this->side_by_side_diff_json`
  - `cost_rollup_comparison_json`: `$this->cost_rollup_comparison_json`
  - `validation_warnings_json`: `$this->validation_warnings_json ?? []`
  - `status`: `$this->status`
  - `committed_at`: `$this->committed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PlmCadImportSession::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/plm/cad-imports/{id}`

- **Route Name**: `api.v1.plm.cad-imports.show`
- **Action**: `Modules\Plm\Http\Controllers\PlmEngineeringController@showCadImport`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Plm\Http\Resources\CadImportSessionResource`
  - `id`: `$this->id`
  - `session_code`: `$this->session_code`
  - `product_id`: `$this->product_id`
  - `product`: `$this->whenLoaded('product', fn(): ?array => $this->product === null ? null : ['id' => $this->product->id, 'item_code' => $this->product->item_code, 'name' => $this->product->name])`
  - `target_revision_id`: `$this->target_revision_id`
  - `target_mbom_id`: `$this->target_mbom_id`
  - `cad_source_system`: `$this->cad_source_system`
  - `source_file_metadata`: `$this->source_file_metadata`
  - `parsed_part_list_json`: `$this->parsed_part_list_json`
  - `new_parts_to_create_count`: `$this->new_parts_to_create_count`
  - `created_parts_json`: `$this->created_parts_json ?? []`
  - `changed_quantities_diff_list`: `$this->changed_quantities_diff_list ?? []`
  - `removed_parts_list`: `$this->removed_parts_list ?? []`
  - `side_by_side_diff_json`: `$this->side_by_side_diff_json`
  - `cost_rollup_comparison_json`: `$this->cost_rollup_comparison_json`
  - `validation_warnings_json`: `$this->validation_warnings_json ?? []`
  - `status`: `$this->status`
  - `committed_at`: `$this->committed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $session`
- **Eager Loading (`with`/`load`)**: `['product:id,item_code,name', 'targetRevision', 'targetMbom']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/plm/cad-imports/{id}/commit`

- **Route Name**: `api.v1.plm.cad-imports.commit`
- **Action**: `Modules\Plm\Http\Controllers\PlmEngineeringController@commitCadImport`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Plm\Http\Resources\CadImportSessionResource`
  - `id`: `$this->id`
  - `session_code`: `$this->session_code`
  - `product_id`: `$this->product_id`
  - `product`: `$this->whenLoaded('product', fn(): ?array => $this->product === null ? null : ['id' => $this->product->id, 'item_code' => $this->product->item_code, 'name' => $this->product->name])`
  - `target_revision_id`: `$this->target_revision_id`
  - `target_mbom_id`: `$this->target_mbom_id`
  - `cad_source_system`: `$this->cad_source_system`
  - `source_file_metadata`: `$this->source_file_metadata`
  - `parsed_part_list_json`: `$this->parsed_part_list_json`
  - `new_parts_to_create_count`: `$this->new_parts_to_create_count`
  - `created_parts_json`: `$this->created_parts_json ?? []`
  - `changed_quantities_diff_list`: `$this->changed_quantities_diff_list ?? []`
  - `removed_parts_list`: `$this->removed_parts_list ?? []`
  - `side_by_side_diff_json`: `$this->side_by_side_diff_json`
  - `cost_rollup_comparison_json`: `$this->cost_rollup_comparison_json`
  - `validation_warnings_json`: `$this->validation_warnings_json ?? []`
  - `status`: `$this->status`
  - `committed_at`: `$this->committed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $session`
- **Eager Loading (`with`/`load`)**: `['product:id,item_code,name', 'targetRevision', 'targetMbom']`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($session->product_id !== null)`
  - Branch: `if ($item instanceof MfgItem && (string) $item->id !== (string) $session->product_id)`
  - Branch: `if ($components !== [])`
  - Branch: `if ($existing instanceof MfgBom)`
  - Branch: `else (ramo negativo di `$existing instanceof MfgBom`)`
  - Branch: `if ($session->targetRevision instanceof PlmItemRevision)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/plm/change-orders`

- **Route Name**: `api.v1.plm.change-orders.index`
- **Action**: `Modules\Plm\Http\Controllers\ChangeOrderController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', 'in:' . implode(',', PlmChangeOrder::Statuses)]`
  - `priority`: `['nullable', 'in:' . implode(',', PlmChangeOrder::Priorities)]`
  - `change_type`: `['nullable', 'in:' . implode(',', PlmChangeOrder::ChangeTypes)]`
  - `search`: `['nullable', 'string', 'max:100']`
  - `awaiting_me`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Plm\Http\Resources\ChangeOrderResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `reason`: `$this->reason`
  - `change_type`: `$this->change_type`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `workflow_stage`: `$this->workflow_stage ?? $this->workflowStageEnum()->value`
  - `change_reason`: `$this->change_reason ?? $this->changeReasonEnum()->value`
  - `is_safety_immediate_cutover`: `(bool) $this->is_safety_immediate_cutover`
  - `existing_stock_disposition_rule`: `$this->existing_stock_disposition_rule ?? $this->dispositionRuleEnum()->value`
  - `effective_date_or_lot_cutover`: `$this->effective_date_or_lot_cutover`
  - `lot_serial_cutover_code`: `$this->lot_serial_cutover_code`
  - `approvals_matrix_json`: `$this->approvals_matrix_json`
  - `ecn_number`: `$this->ecn_number`
  - `ecn_released_at`: `$this->ecn_released_at?->toIso8601String()`
  - `cutover_summary_json`: `$this->cutover_summary_json`
  - `requested_by`: `$this->requested_by`
  - `effective_date`: `$this->effective_date?->toDateString()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `implemented_at`: `$this->implemented_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `notes`: `$this->notes`
  - `approvals`: `$this->whenLoaded('approvals', fn(): array => $this->approvals->map(static fn($approval): array => ['id' => $approval->id, 'approver_id' => $approval->approver_id, 'approver_name' => $approval->relationLoaded('approver') ? $approval->approver?->name : null, 'sequence' => $approval->sequence, 'status' => $approval->status, 'department' => $approval->department, 'actor_role' => $approval->actor_role, 'sign_off_hash' => $approval->sign_off_hash, 'decided_at' => $approval->decided_at?->toIso8601String(), 'comment' => $approval->comment])->all())`
  - `affected_items`: `$this->whenLoaded('affectedItems', fn(): array => $this->affectedItems->map(static fn($affected): array => ['id' => $affected->id, 'mfg_item_id' => $affected->mfg_item_id, 'item_code' => $affected->relationLoaded('item') ? $affected->item?->item_code : null, 'item_name' => $affected->relationLoaded('item') ? $affected->item?->name : null, 'to_revision' => $affected->to_revision, 'change_summary' => $affected->change_summary, 'disposition_rule' => $affected->disposition_rule, 'cutover_mode' => $affected->cutover_mode, 'effective_date' => $affected->effective_date?->toDateString(), 'lot_serial_cutover' => $affected->lot_serial_cutover, 'quarantined_lots_count' => $affected->quarantined_lots_count, 'mes_drawings_obsoleted_count' => $affected->mes_drawings_obsoleted_count])->all())`
  - `affected_boms`: `$this->whenLoaded('affectedBoms', fn(): array => $this->affectedBoms->map(static fn($affected): array => ['id' => $affected->id, 'bom_id' => $affected->bom_id, 'bom_number' => $affected->relationLoaded('bom') ? $affected->bom?->bom_number : null, 'bom_name' => $affected->relationLoaded('bom') ? $affected->bom?->name : null, 'bom_revision' => $affected->relationLoaded('bom') ? $affected->bom?->revision : null, 'bom_status' => $affected->relationLoaded('bom') ? $affected->bom?->status : null, 'note' => $affected->note])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PlmChangeOrder::class`
- **Eager Loading (`with`/`load`)**: `['approvals.approver:id,name', 'affectedItems.item:id,item_code,name', 'affectedBoms.bom:id,bom_number,name,revision,status']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/plm/change-orders`

- **Route Name**: `api.v1.plm.change-orders.store`
- **Action**: `Modules\Plm\Http\Controllers\ChangeOrderController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Plm\Http\Requests\ChangeOrderRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['code' => ['required', 'string', 'max:40'], 'title' => ['required', 'string', 'max:160'], 'reason' => ['required', 'string', 'max:5000'], 'change_type' => ['sometimes', Rule::in(PlmChangeOrder::ChangeTypes)], 'priority' => ['sometimes', Rule::in(PlmChangeOrder::Priorities)], 'change_reason' => ['sometimes', Rule::in(ChangeReason::values())], 'is_safety_immediate_cutover' => ['sometimes', 'boolean'], 'existing_stock_disposition_rule' => ['sometimes', Rule::in(StockDispositionRule::values())], 'effective_date_or_lot_cutover' => ['nullable', 'string', 'max:120'], 'lot_serial_cutover_code' => ['nullable', 'string', 'max:80'], 'effective_date' => ['nullable', 'date_format:Y-m-d'], 'notes' => ['nullable', 'string', 'max:2000'], 'approvers' => ['sometimes', 'array', 'max:10'], 'approvers.*' => ['uuid', 'distinct', Rule::exists('tenant_user', 'user_id')->where('tenant_id', (string) app(TenantContext::class)->getTenantId())], 'affected_items' => ['sometimes', 'array', 'max:100'], 'affected_items.*.mfg_item_id' => ['required', 'uuid', $this->ownRow('mfg_items')], 'affected_items.*.to_revision' => ['required', 'string', 'max:20'], 'affected_items.*.change_summary' => ['nullable', 'string', 'max:2000'], 'affected_items.*.disposition_rule' => ['nullable', Rule::in(StockDispositionRule::values())], 'affected_items.*.cutover_mode' => ['nullable', 'string', 'max:40'], 'affected_items.*.effective_date' => ['nullable', 'date_format:Y-m-d'], 'affected_items.*.lot_serial_cutover' => ['nullable', 'string', 'max:80'], 'affected_boms' => ['sometimes', 'array', 'max:100'], 'affected_boms.*.bom_id' => ['required', 'uuid', $this->ownRow('mfg_boms')], 'affected_boms.*.note' => ['nullable', 'string', 'max:2000']]);`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Plm\Http\Resources\ChangeOrderResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `reason`: `$this->reason`
  - `change_type`: `$this->change_type`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `workflow_stage`: `$this->workflow_stage ?? $this->workflowStageEnum()->value`
  - `change_reason`: `$this->change_reason ?? $this->changeReasonEnum()->value`
  - `is_safety_immediate_cutover`: `(bool) $this->is_safety_immediate_cutover`
  - `existing_stock_disposition_rule`: `$this->existing_stock_disposition_rule ?? $this->dispositionRuleEnum()->value`
  - `effective_date_or_lot_cutover`: `$this->effective_date_or_lot_cutover`
  - `lot_serial_cutover_code`: `$this->lot_serial_cutover_code`
  - `approvals_matrix_json`: `$this->approvals_matrix_json`
  - `ecn_number`: `$this->ecn_number`
  - `ecn_released_at`: `$this->ecn_released_at?->toIso8601String()`
  - `cutover_summary_json`: `$this->cutover_summary_json`
  - `requested_by`: `$this->requested_by`
  - `effective_date`: `$this->effective_date?->toDateString()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `implemented_at`: `$this->implemented_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `notes`: `$this->notes`
  - `approvals`: `$this->whenLoaded('approvals', fn(): array => $this->approvals->map(static fn($approval): array => ['id' => $approval->id, 'approver_id' => $approval->approver_id, 'approver_name' => $approval->relationLoaded('approver') ? $approval->approver?->name : null, 'sequence' => $approval->sequence, 'status' => $approval->status, 'department' => $approval->department, 'actor_role' => $approval->actor_role, 'sign_off_hash' => $approval->sign_off_hash, 'decided_at' => $approval->decided_at?->toIso8601String(), 'comment' => $approval->comment])->all())`
  - `affected_items`: `$this->whenLoaded('affectedItems', fn(): array => $this->affectedItems->map(static fn($affected): array => ['id' => $affected->id, 'mfg_item_id' => $affected->mfg_item_id, 'item_code' => $affected->relationLoaded('item') ? $affected->item?->item_code : null, 'item_name' => $affected->relationLoaded('item') ? $affected->item?->name : null, 'to_revision' => $affected->to_revision, 'change_summary' => $affected->change_summary, 'disposition_rule' => $affected->disposition_rule, 'cutover_mode' => $affected->cutover_mode, 'effective_date' => $affected->effective_date?->toDateString(), 'lot_serial_cutover' => $affected->lot_serial_cutover, 'quarantined_lots_count' => $affected->quarantined_lots_count, 'mes_drawings_obsoleted_count' => $affected->mes_drawings_obsoleted_count])->all())`
  - `affected_boms`: `$this->whenLoaded('affectedBoms', fn(): array => $this->affectedBoms->map(static fn($affected): array => ['id' => $affected->id, 'bom_id' => $affected->bom_id, 'bom_number' => $affected->relationLoaded('bom') ? $affected->bom?->bom_number : null, 'bom_name' => $affected->relationLoaded('bom') ? $affected->bom?->name : null, 'bom_revision' => $affected->relationLoaded('bom') ? $affected->bom?->revision : null, 'bom_status' => $affected->relationLoaded('bom') ? $affected->bom?->status : null, 'note' => $affected->note])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PlmChangeOrder::class`
- **Service / Action Calls**: `$this->orders->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/plm/change-orders/{id}`

- **Route Name**: `api.v1.plm.change-orders.show`
- **Action**: `Modules\Plm\Http\Controllers\ChangeOrderController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Plm\Http\Resources\ChangeOrderResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `reason`: `$this->reason`
  - `change_type`: `$this->change_type`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `workflow_stage`: `$this->workflow_stage ?? $this->workflowStageEnum()->value`
  - `change_reason`: `$this->change_reason ?? $this->changeReasonEnum()->value`
  - `is_safety_immediate_cutover`: `(bool) $this->is_safety_immediate_cutover`
  - `existing_stock_disposition_rule`: `$this->existing_stock_disposition_rule ?? $this->dispositionRuleEnum()->value`
  - `effective_date_or_lot_cutover`: `$this->effective_date_or_lot_cutover`
  - `lot_serial_cutover_code`: `$this->lot_serial_cutover_code`
  - `approvals_matrix_json`: `$this->approvals_matrix_json`
  - `ecn_number`: `$this->ecn_number`
  - `ecn_released_at`: `$this->ecn_released_at?->toIso8601String()`
  - `cutover_summary_json`: `$this->cutover_summary_json`
  - `requested_by`: `$this->requested_by`
  - `effective_date`: `$this->effective_date?->toDateString()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `implemented_at`: `$this->implemented_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `notes`: `$this->notes`
  - `approvals`: `$this->whenLoaded('approvals', fn(): array => $this->approvals->map(static fn($approval): array => ['id' => $approval->id, 'approver_id' => $approval->approver_id, 'approver_name' => $approval->relationLoaded('approver') ? $approval->approver?->name : null, 'sequence' => $approval->sequence, 'status' => $approval->status, 'department' => $approval->department, 'actor_role' => $approval->actor_role, 'sign_off_hash' => $approval->sign_off_hash, 'decided_at' => $approval->decided_at?->toIso8601String(), 'comment' => $approval->comment])->all())`
  - `affected_items`: `$this->whenLoaded('affectedItems', fn(): array => $this->affectedItems->map(static fn($affected): array => ['id' => $affected->id, 'mfg_item_id' => $affected->mfg_item_id, 'item_code' => $affected->relationLoaded('item') ? $affected->item?->item_code : null, 'item_name' => $affected->relationLoaded('item') ? $affected->item?->name : null, 'to_revision' => $affected->to_revision, 'change_summary' => $affected->change_summary, 'disposition_rule' => $affected->disposition_rule, 'cutover_mode' => $affected->cutover_mode, 'effective_date' => $affected->effective_date?->toDateString(), 'lot_serial_cutover' => $affected->lot_serial_cutover, 'quarantined_lots_count' => $affected->quarantined_lots_count, 'mes_drawings_obsoleted_count' => $affected->mes_drawings_obsoleted_count])->all())`
  - `affected_boms`: `$this->whenLoaded('affectedBoms', fn(): array => $this->affectedBoms->map(static fn($affected): array => ['id' => $affected->id, 'bom_id' => $affected->bom_id, 'bom_number' => $affected->relationLoaded('bom') ? $affected->bom?->bom_number : null, 'bom_name' => $affected->relationLoaded('bom') ? $affected->bom?->name : null, 'bom_revision' => $affected->relationLoaded('bom') ? $affected->bom?->revision : null, 'bom_status' => $affected->relationLoaded('bom') ? $affected->bom?->status : null, 'note' => $affected->note])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $order`
- **Service / Action Calls**: `$this->orders->loaded()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/plm/change-orders/{id}`

- **Route Name**: `api.v1.plm.change-orders.update`
- **Action**: `Modules\Plm\Http\Controllers\ChangeOrderController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Plm\Http\Requests\ChangeOrderRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['code' => ['required', 'string', 'max:40'], 'title' => ['required', 'string', 'max:160'], 'reason' => ['required', 'string', 'max:5000'], 'change_type' => ['sometimes', Rule::in(PlmChangeOrder::ChangeTypes)], 'priority' => ['sometimes', Rule::in(PlmChangeOrder::Priorities)], 'change_reason' => ['sometimes', Rule::in(ChangeReason::values())], 'is_safety_immediate_cutover' => ['sometimes', 'boolean'], 'existing_stock_disposition_rule' => ['sometimes', Rule::in(StockDispositionRule::values())], 'effective_date_or_lot_cutover' => ['nullable', 'string', 'max:120'], 'lot_serial_cutover_code' => ['nullable', 'string', 'max:80'], 'effective_date' => ['nullable', 'date_format:Y-m-d'], 'notes' => ['nullable', 'string', 'max:2000'], 'approvers' => ['sometimes', 'array', 'max:10'], 'approvers.*' => ['uuid', 'distinct', Rule::exists('tenant_user', 'user_id')->where('tenant_id', (string) app(TenantContext::class)->getTenantId())], 'affected_items' => ['sometimes', 'array', 'max:100'], 'affected_items.*.mfg_item_id' => ['required', 'uuid', $this->ownRow('mfg_items')], 'affected_items.*.to_revision' => ['required', 'string', 'max:20'], 'affected_items.*.change_summary' => ['nullable', 'string', 'max:2000'], 'affected_items.*.disposition_rule' => ['nullable', Rule::in(StockDispositionRule::values())], 'affected_items.*.cutover_mode' => ['nullable', 'string', 'max:40'], 'affected_items.*.effective_date' => ['nullable', 'date_format:Y-m-d'], 'affected_items.*.lot_serial_cutover' => ['nullable', 'string', 'max:80'], 'affected_boms' => ['sometimes', 'array', 'max:100'], 'affected_boms.*.bom_id' => ['required', 'uuid', $this->ownRow('mfg_boms')], 'affected_boms.*.note' => ['nullable', 'string', 'max:2000']]);`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Plm\Http\Resources\ChangeOrderResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `reason`: `$this->reason`
  - `change_type`: `$this->change_type`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `workflow_stage`: `$this->workflow_stage ?? $this->workflowStageEnum()->value`
  - `change_reason`: `$this->change_reason ?? $this->changeReasonEnum()->value`
  - `is_safety_immediate_cutover`: `(bool) $this->is_safety_immediate_cutover`
  - `existing_stock_disposition_rule`: `$this->existing_stock_disposition_rule ?? $this->dispositionRuleEnum()->value`
  - `effective_date_or_lot_cutover`: `$this->effective_date_or_lot_cutover`
  - `lot_serial_cutover_code`: `$this->lot_serial_cutover_code`
  - `approvals_matrix_json`: `$this->approvals_matrix_json`
  - `ecn_number`: `$this->ecn_number`
  - `ecn_released_at`: `$this->ecn_released_at?->toIso8601String()`
  - `cutover_summary_json`: `$this->cutover_summary_json`
  - `requested_by`: `$this->requested_by`
  - `effective_date`: `$this->effective_date?->toDateString()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `implemented_at`: `$this->implemented_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `notes`: `$this->notes`
  - `approvals`: `$this->whenLoaded('approvals', fn(): array => $this->approvals->map(static fn($approval): array => ['id' => $approval->id, 'approver_id' => $approval->approver_id, 'approver_name' => $approval->relationLoaded('approver') ? $approval->approver?->name : null, 'sequence' => $approval->sequence, 'status' => $approval->status, 'department' => $approval->department, 'actor_role' => $approval->actor_role, 'sign_off_hash' => $approval->sign_off_hash, 'decided_at' => $approval->decided_at?->toIso8601String(), 'comment' => $approval->comment])->all())`
  - `affected_items`: `$this->whenLoaded('affectedItems', fn(): array => $this->affectedItems->map(static fn($affected): array => ['id' => $affected->id, 'mfg_item_id' => $affected->mfg_item_id, 'item_code' => $affected->relationLoaded('item') ? $affected->item?->item_code : null, 'item_name' => $affected->relationLoaded('item') ? $affected->item?->name : null, 'to_revision' => $affected->to_revision, 'change_summary' => $affected->change_summary, 'disposition_rule' => $affected->disposition_rule, 'cutover_mode' => $affected->cutover_mode, 'effective_date' => $affected->effective_date?->toDateString(), 'lot_serial_cutover' => $affected->lot_serial_cutover, 'quarantined_lots_count' => $affected->quarantined_lots_count, 'mes_drawings_obsoleted_count' => $affected->mes_drawings_obsoleted_count])->all())`
  - `affected_boms`: `$this->whenLoaded('affectedBoms', fn(): array => $this->affectedBoms->map(static fn($affected): array => ['id' => $affected->id, 'bom_id' => $affected->bom_id, 'bom_number' => $affected->relationLoaded('bom') ? $affected->bom?->bom_number : null, 'bom_name' => $affected->relationLoaded('bom') ? $affected->bom?->name : null, 'bom_revision' => $affected->relationLoaded('bom') ? $affected->bom?->revision : null, 'bom_status' => $affected->relationLoaded('bom') ? $affected->bom?->status : null, 'note' => $affected->note])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $order`
- **Service / Action Calls**: `$this->orders->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/plm/change-orders/{id}`

- **Route Name**: `api.v1.plm.change-orders.destroy`
- **Action**: `Modules\Plm\Http\Controllers\ChangeOrderController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $order`
- **Service / Action Calls**: `$this->orders->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/plm/change-orders/{id}/advance-stage`

- **Route Name**: `api.v1.plm.change-orders.advance-stage`
- **Action**: `Modules\Plm\Http\Controllers\PlmEngineeringController@advanceStage`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `workflow_stage`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Plm\Http\Resources\ChangeOrderResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `reason`: `$this->reason`
  - `change_type`: `$this->change_type`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `workflow_stage`: `$this->workflow_stage ?? $this->workflowStageEnum()->value`
  - `change_reason`: `$this->change_reason ?? $this->changeReasonEnum()->value`
  - `is_safety_immediate_cutover`: `(bool) $this->is_safety_immediate_cutover`
  - `existing_stock_disposition_rule`: `$this->existing_stock_disposition_rule ?? $this->dispositionRuleEnum()->value`
  - `effective_date_or_lot_cutover`: `$this->effective_date_or_lot_cutover`
  - `lot_serial_cutover_code`: `$this->lot_serial_cutover_code`
  - `approvals_matrix_json`: `$this->approvals_matrix_json`
  - `ecn_number`: `$this->ecn_number`
  - `ecn_released_at`: `$this->ecn_released_at?->toIso8601String()`
  - `cutover_summary_json`: `$this->cutover_summary_json`
  - `requested_by`: `$this->requested_by`
  - `effective_date`: `$this->effective_date?->toDateString()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `implemented_at`: `$this->implemented_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `notes`: `$this->notes`
  - `approvals`: `$this->whenLoaded('approvals', fn(): array => $this->approvals->map(static fn($approval): array => ['id' => $approval->id, 'approver_id' => $approval->approver_id, 'approver_name' => $approval->relationLoaded('approver') ? $approval->approver?->name : null, 'sequence' => $approval->sequence, 'status' => $approval->status, 'department' => $approval->department, 'actor_role' => $approval->actor_role, 'sign_off_hash' => $approval->sign_off_hash, 'decided_at' => $approval->decided_at?->toIso8601String(), 'comment' => $approval->comment])->all())`
  - `affected_items`: `$this->whenLoaded('affectedItems', fn(): array => $this->affectedItems->map(static fn($affected): array => ['id' => $affected->id, 'mfg_item_id' => $affected->mfg_item_id, 'item_code' => $affected->relationLoaded('item') ? $affected->item?->item_code : null, 'item_name' => $affected->relationLoaded('item') ? $affected->item?->name : null, 'to_revision' => $affected->to_revision, 'change_summary' => $affected->change_summary, 'disposition_rule' => $affected->disposition_rule, 'cutover_mode' => $affected->cutover_mode, 'effective_date' => $affected->effective_date?->toDateString(), 'lot_serial_cutover' => $affected->lot_serial_cutover, 'quarantined_lots_count' => $affected->quarantined_lots_count, 'mes_drawings_obsoleted_count' => $affected->mes_drawings_obsoleted_count])->all())`
  - `affected_boms`: `$this->whenLoaded('affectedBoms', fn(): array => $this->affectedBoms->map(static fn($affected): array => ['id' => $affected->id, 'bom_id' => $affected->bom_id, 'bom_number' => $affected->relationLoaded('bom') ? $affected->bom?->bom_number : null, 'bom_name' => $affected->relationLoaded('bom') ? $affected->bom?->name : null, 'bom_revision' => $affected->relationLoaded('bom') ? $affected->bom?->revision : null, 'bom_status' => $affected->relationLoaded('bom') ? $affected->bom?->status : null, 'note' => $affected->note])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $order`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/plm/change-orders/{id}/cancel`

- **Route Name**: `api.v1.plm.change-orders.cancel`
- **Action**: `Modules\Plm\Http\Controllers\ChangeOrderController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Plm\Http\Resources\ChangeOrderResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `reason`: `$this->reason`
  - `change_type`: `$this->change_type`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `workflow_stage`: `$this->workflow_stage ?? $this->workflowStageEnum()->value`
  - `change_reason`: `$this->change_reason ?? $this->changeReasonEnum()->value`
  - `is_safety_immediate_cutover`: `(bool) $this->is_safety_immediate_cutover`
  - `existing_stock_disposition_rule`: `$this->existing_stock_disposition_rule ?? $this->dispositionRuleEnum()->value`
  - `effective_date_or_lot_cutover`: `$this->effective_date_or_lot_cutover`
  - `lot_serial_cutover_code`: `$this->lot_serial_cutover_code`
  - `approvals_matrix_json`: `$this->approvals_matrix_json`
  - `ecn_number`: `$this->ecn_number`
  - `ecn_released_at`: `$this->ecn_released_at?->toIso8601String()`
  - `cutover_summary_json`: `$this->cutover_summary_json`
  - `requested_by`: `$this->requested_by`
  - `effective_date`: `$this->effective_date?->toDateString()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `implemented_at`: `$this->implemented_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `notes`: `$this->notes`
  - `approvals`: `$this->whenLoaded('approvals', fn(): array => $this->approvals->map(static fn($approval): array => ['id' => $approval->id, 'approver_id' => $approval->approver_id, 'approver_name' => $approval->relationLoaded('approver') ? $approval->approver?->name : null, 'sequence' => $approval->sequence, 'status' => $approval->status, 'department' => $approval->department, 'actor_role' => $approval->actor_role, 'sign_off_hash' => $approval->sign_off_hash, 'decided_at' => $approval->decided_at?->toIso8601String(), 'comment' => $approval->comment])->all())`
  - `affected_items`: `$this->whenLoaded('affectedItems', fn(): array => $this->affectedItems->map(static fn($affected): array => ['id' => $affected->id, 'mfg_item_id' => $affected->mfg_item_id, 'item_code' => $affected->relationLoaded('item') ? $affected->item?->item_code : null, 'item_name' => $affected->relationLoaded('item') ? $affected->item?->name : null, 'to_revision' => $affected->to_revision, 'change_summary' => $affected->change_summary, 'disposition_rule' => $affected->disposition_rule, 'cutover_mode' => $affected->cutover_mode, 'effective_date' => $affected->effective_date?->toDateString(), 'lot_serial_cutover' => $affected->lot_serial_cutover, 'quarantined_lots_count' => $affected->quarantined_lots_count, 'mes_drawings_obsoleted_count' => $affected->mes_drawings_obsoleted_count])->all())`
  - `affected_boms`: `$this->whenLoaded('affectedBoms', fn(): array => $this->affectedBoms->map(static fn($affected): array => ['id' => $affected->id, 'bom_id' => $affected->bom_id, 'bom_number' => $affected->relationLoaded('bom') ? $affected->bom?->bom_number : null, 'bom_name' => $affected->relationLoaded('bom') ? $affected->bom?->name : null, 'bom_revision' => $affected->relationLoaded('bom') ? $affected->bom?->revision : null, 'bom_status' => $affected->relationLoaded('bom') ? $affected->bom?->status : null, 'note' => $affected->note])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $order`
- **Service / Action Calls**: `$this->orders->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/plm/change-orders/{id}/decide`

- **Route Name**: `api.v1.plm.change-orders.decide`
- **Action**: `Modules\Plm\Http\Controllers\ChangeOrderController@decide`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Plm\Http\Requests\DecisionRequest`
  - **Regole**:
    - `decision`: `['required', Rule::in(['approve', 'reject'])]`
    - `comment`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Plm\Http\Resources\ChangeOrderResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `reason`: `$this->reason`
  - `change_type`: `$this->change_type`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `workflow_stage`: `$this->workflow_stage ?? $this->workflowStageEnum()->value`
  - `change_reason`: `$this->change_reason ?? $this->changeReasonEnum()->value`
  - `is_safety_immediate_cutover`: `(bool) $this->is_safety_immediate_cutover`
  - `existing_stock_disposition_rule`: `$this->existing_stock_disposition_rule ?? $this->dispositionRuleEnum()->value`
  - `effective_date_or_lot_cutover`: `$this->effective_date_or_lot_cutover`
  - `lot_serial_cutover_code`: `$this->lot_serial_cutover_code`
  - `approvals_matrix_json`: `$this->approvals_matrix_json`
  - `ecn_number`: `$this->ecn_number`
  - `ecn_released_at`: `$this->ecn_released_at?->toIso8601String()`
  - `cutover_summary_json`: `$this->cutover_summary_json`
  - `requested_by`: `$this->requested_by`
  - `effective_date`: `$this->effective_date?->toDateString()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `implemented_at`: `$this->implemented_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `notes`: `$this->notes`
  - `approvals`: `$this->whenLoaded('approvals', fn(): array => $this->approvals->map(static fn($approval): array => ['id' => $approval->id, 'approver_id' => $approval->approver_id, 'approver_name' => $approval->relationLoaded('approver') ? $approval->approver?->name : null, 'sequence' => $approval->sequence, 'status' => $approval->status, 'department' => $approval->department, 'actor_role' => $approval->actor_role, 'sign_off_hash' => $approval->sign_off_hash, 'decided_at' => $approval->decided_at?->toIso8601String(), 'comment' => $approval->comment])->all())`
  - `affected_items`: `$this->whenLoaded('affectedItems', fn(): array => $this->affectedItems->map(static fn($affected): array => ['id' => $affected->id, 'mfg_item_id' => $affected->mfg_item_id, 'item_code' => $affected->relationLoaded('item') ? $affected->item?->item_code : null, 'item_name' => $affected->relationLoaded('item') ? $affected->item?->name : null, 'to_revision' => $affected->to_revision, 'change_summary' => $affected->change_summary, 'disposition_rule' => $affected->disposition_rule, 'cutover_mode' => $affected->cutover_mode, 'effective_date' => $affected->effective_date?->toDateString(), 'lot_serial_cutover' => $affected->lot_serial_cutover, 'quarantined_lots_count' => $affected->quarantined_lots_count, 'mes_drawings_obsoleted_count' => $affected->mes_drawings_obsoleted_count])->all())`
  - `affected_boms`: `$this->whenLoaded('affectedBoms', fn(): array => $this->affectedBoms->map(static fn($affected): array => ['id' => $affected->id, 'bom_id' => $affected->bom_id, 'bom_number' => $affected->relationLoaded('bom') ? $affected->bom?->bom_number : null, 'bom_name' => $affected->relationLoaded('bom') ? $affected->bom?->name : null, 'bom_revision' => $affected->relationLoaded('bom') ? $affected->bom?->revision : null, 'bom_status' => $affected->relationLoaded('bom') ? $affected->bom?->status : null, 'note' => $affected->note])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $order`
- **Service / Action Calls**: `$this->orders->decide()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/plm/change-orders/{id}/department-signoff`

- **Route Name**: `api.v1.plm.change-orders.department-signoff`
- **Action**: `Modules\Plm\Http\Controllers\PlmEngineeringController@departmentSignoff`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Plm\Http\Requests\DepartmentSignoffRequest`
  - **Regole**:
    - `department`: `['required', Rule::in(ApprovalDepartment::values())]`
    - `decision`: `['required', Rule::in(['approve', 'reject'])]`
    - `comment`: `['nullable', 'string', 'max:2000']`
    - `actor_role`: `['nullable', 'string', 'max:64']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Plm\Http\Resources\ChangeOrderResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `reason`: `$this->reason`
  - `change_type`: `$this->change_type`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `workflow_stage`: `$this->workflow_stage ?? $this->workflowStageEnum()->value`
  - `change_reason`: `$this->change_reason ?? $this->changeReasonEnum()->value`
  - `is_safety_immediate_cutover`: `(bool) $this->is_safety_immediate_cutover`
  - `existing_stock_disposition_rule`: `$this->existing_stock_disposition_rule ?? $this->dispositionRuleEnum()->value`
  - `effective_date_or_lot_cutover`: `$this->effective_date_or_lot_cutover`
  - `lot_serial_cutover_code`: `$this->lot_serial_cutover_code`
  - `approvals_matrix_json`: `$this->approvals_matrix_json`
  - `ecn_number`: `$this->ecn_number`
  - `ecn_released_at`: `$this->ecn_released_at?->toIso8601String()`
  - `cutover_summary_json`: `$this->cutover_summary_json`
  - `requested_by`: `$this->requested_by`
  - `effective_date`: `$this->effective_date?->toDateString()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `implemented_at`: `$this->implemented_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `notes`: `$this->notes`
  - `approvals`: `$this->whenLoaded('approvals', fn(): array => $this->approvals->map(static fn($approval): array => ['id' => $approval->id, 'approver_id' => $approval->approver_id, 'approver_name' => $approval->relationLoaded('approver') ? $approval->approver?->name : null, 'sequence' => $approval->sequence, 'status' => $approval->status, 'department' => $approval->department, 'actor_role' => $approval->actor_role, 'sign_off_hash' => $approval->sign_off_hash, 'decided_at' => $approval->decided_at?->toIso8601String(), 'comment' => $approval->comment])->all())`
  - `affected_items`: `$this->whenLoaded('affectedItems', fn(): array => $this->affectedItems->map(static fn($affected): array => ['id' => $affected->id, 'mfg_item_id' => $affected->mfg_item_id, 'item_code' => $affected->relationLoaded('item') ? $affected->item?->item_code : null, 'item_name' => $affected->relationLoaded('item') ? $affected->item?->name : null, 'to_revision' => $affected->to_revision, 'change_summary' => $affected->change_summary, 'disposition_rule' => $affected->disposition_rule, 'cutover_mode' => $affected->cutover_mode, 'effective_date' => $affected->effective_date?->toDateString(), 'lot_serial_cutover' => $affected->lot_serial_cutover, 'quarantined_lots_count' => $affected->quarantined_lots_count, 'mes_drawings_obsoleted_count' => $affected->mes_drawings_obsoleted_count])->all())`
  - `affected_boms`: `$this->whenLoaded('affectedBoms', fn(): array => $this->affectedBoms->map(static fn($affected): array => ['id' => $affected->id, 'bom_id' => $affected->bom_id, 'bom_number' => $affected->relationLoaded('bom') ? $affected->bom?->bom_number : null, 'bom_name' => $affected->relationLoaded('bom') ? $affected->bom?->name : null, 'bom_revision' => $affected->relationLoaded('bom') ? $affected->bom?->revision : null, 'bom_status' => $affected->relationLoaded('bom') ? $affected->bom?->status : null, 'note' => $affected->note])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $order`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/plm/change-orders/{id}/execute-cutover`

- **Route Name**: `api.v1.plm.change-orders.execute-cutover`
- **Action**: `Modules\Plm\Http\Controllers\PlmEngineeringController@executeCutover`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `force_immediate_safety_cutover` (default: `false`)
  - `lot_serial_cutover_code`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Plm\Http\Resources\ChangeOrderResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `reason`: `$this->reason`
  - `change_type`: `$this->change_type`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `workflow_stage`: `$this->workflow_stage ?? $this->workflowStageEnum()->value`
  - `change_reason`: `$this->change_reason ?? $this->changeReasonEnum()->value`
  - `is_safety_immediate_cutover`: `(bool) $this->is_safety_immediate_cutover`
  - `existing_stock_disposition_rule`: `$this->existing_stock_disposition_rule ?? $this->dispositionRuleEnum()->value`
  - `effective_date_or_lot_cutover`: `$this->effective_date_or_lot_cutover`
  - `lot_serial_cutover_code`: `$this->lot_serial_cutover_code`
  - `approvals_matrix_json`: `$this->approvals_matrix_json`
  - `ecn_number`: `$this->ecn_number`
  - `ecn_released_at`: `$this->ecn_released_at?->toIso8601String()`
  - `cutover_summary_json`: `$this->cutover_summary_json`
  - `requested_by`: `$this->requested_by`
  - `effective_date`: `$this->effective_date?->toDateString()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `implemented_at`: `$this->implemented_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `notes`: `$this->notes`
  - `approvals`: `$this->whenLoaded('approvals', fn(): array => $this->approvals->map(static fn($approval): array => ['id' => $approval->id, 'approver_id' => $approval->approver_id, 'approver_name' => $approval->relationLoaded('approver') ? $approval->approver?->name : null, 'sequence' => $approval->sequence, 'status' => $approval->status, 'department' => $approval->department, 'actor_role' => $approval->actor_role, 'sign_off_hash' => $approval->sign_off_hash, 'decided_at' => $approval->decided_at?->toIso8601String(), 'comment' => $approval->comment])->all())`
  - `affected_items`: `$this->whenLoaded('affectedItems', fn(): array => $this->affectedItems->map(static fn($affected): array => ['id' => $affected->id, 'mfg_item_id' => $affected->mfg_item_id, 'item_code' => $affected->relationLoaded('item') ? $affected->item?->item_code : null, 'item_name' => $affected->relationLoaded('item') ? $affected->item?->name : null, 'to_revision' => $affected->to_revision, 'change_summary' => $affected->change_summary, 'disposition_rule' => $affected->disposition_rule, 'cutover_mode' => $affected->cutover_mode, 'effective_date' => $affected->effective_date?->toDateString(), 'lot_serial_cutover' => $affected->lot_serial_cutover, 'quarantined_lots_count' => $affected->quarantined_lots_count, 'mes_drawings_obsoleted_count' => $affected->mes_drawings_obsoleted_count])->all())`
  - `affected_boms`: `$this->whenLoaded('affectedBoms', fn(): array => $this->affectedBoms->map(static fn($affected): array => ['id' => $affected->id, 'bom_id' => $affected->bom_id, 'bom_number' => $affected->relationLoaded('bom') ? $affected->bom?->bom_number : null, 'bom_name' => $affected->relationLoaded('bom') ? $affected->bom?->name : null, 'bom_revision' => $affected->relationLoaded('bom') ? $affected->bom?->revision : null, 'bom_status' => $affected->relationLoaded('bom') ? $affected->bom?->status : null, 'note' => $affected->note])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $order`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/plm/change-orders/{id}/implement`

- **Route Name**: `api.v1.plm.change-orders.implement`
- **Action**: `Modules\Plm\Http\Controllers\ChangeOrderController@implement`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Plm\Http\Resources\ChangeOrderResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `reason`: `$this->reason`
  - `change_type`: `$this->change_type`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `workflow_stage`: `$this->workflow_stage ?? $this->workflowStageEnum()->value`
  - `change_reason`: `$this->change_reason ?? $this->changeReasonEnum()->value`
  - `is_safety_immediate_cutover`: `(bool) $this->is_safety_immediate_cutover`
  - `existing_stock_disposition_rule`: `$this->existing_stock_disposition_rule ?? $this->dispositionRuleEnum()->value`
  - `effective_date_or_lot_cutover`: `$this->effective_date_or_lot_cutover`
  - `lot_serial_cutover_code`: `$this->lot_serial_cutover_code`
  - `approvals_matrix_json`: `$this->approvals_matrix_json`
  - `ecn_number`: `$this->ecn_number`
  - `ecn_released_at`: `$this->ecn_released_at?->toIso8601String()`
  - `cutover_summary_json`: `$this->cutover_summary_json`
  - `requested_by`: `$this->requested_by`
  - `effective_date`: `$this->effective_date?->toDateString()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `implemented_at`: `$this->implemented_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `notes`: `$this->notes`
  - `approvals`: `$this->whenLoaded('approvals', fn(): array => $this->approvals->map(static fn($approval): array => ['id' => $approval->id, 'approver_id' => $approval->approver_id, 'approver_name' => $approval->relationLoaded('approver') ? $approval->approver?->name : null, 'sequence' => $approval->sequence, 'status' => $approval->status, 'department' => $approval->department, 'actor_role' => $approval->actor_role, 'sign_off_hash' => $approval->sign_off_hash, 'decided_at' => $approval->decided_at?->toIso8601String(), 'comment' => $approval->comment])->all())`
  - `affected_items`: `$this->whenLoaded('affectedItems', fn(): array => $this->affectedItems->map(static fn($affected): array => ['id' => $affected->id, 'mfg_item_id' => $affected->mfg_item_id, 'item_code' => $affected->relationLoaded('item') ? $affected->item?->item_code : null, 'item_name' => $affected->relationLoaded('item') ? $affected->item?->name : null, 'to_revision' => $affected->to_revision, 'change_summary' => $affected->change_summary, 'disposition_rule' => $affected->disposition_rule, 'cutover_mode' => $affected->cutover_mode, 'effective_date' => $affected->effective_date?->toDateString(), 'lot_serial_cutover' => $affected->lot_serial_cutover, 'quarantined_lots_count' => $affected->quarantined_lots_count, 'mes_drawings_obsoleted_count' => $affected->mes_drawings_obsoleted_count])->all())`
  - `affected_boms`: `$this->whenLoaded('affectedBoms', fn(): array => $this->affectedBoms->map(static fn($affected): array => ['id' => $affected->id, 'bom_id' => $affected->bom_id, 'bom_number' => $affected->relationLoaded('bom') ? $affected->bom?->bom_number : null, 'bom_name' => $affected->relationLoaded('bom') ? $affected->bom?->name : null, 'bom_revision' => $affected->relationLoaded('bom') ? $affected->bom?->revision : null, 'bom_status' => $affected->relationLoaded('bom') ? $affected->bom?->status : null, 'note' => $affected->note])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $order`
- **Service / Action Calls**: `$this->orders->implement()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/plm/change-orders/{id}/submit`

- **Route Name**: `api.v1.plm.change-orders.submit`
- **Action**: `Modules\Plm\Http\Controllers\ChangeOrderController@submit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Plm\Http\Resources\ChangeOrderResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `reason`: `$this->reason`
  - `change_type`: `$this->change_type`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `workflow_stage`: `$this->workflow_stage ?? $this->workflowStageEnum()->value`
  - `change_reason`: `$this->change_reason ?? $this->changeReasonEnum()->value`
  - `is_safety_immediate_cutover`: `(bool) $this->is_safety_immediate_cutover`
  - `existing_stock_disposition_rule`: `$this->existing_stock_disposition_rule ?? $this->dispositionRuleEnum()->value`
  - `effective_date_or_lot_cutover`: `$this->effective_date_or_lot_cutover`
  - `lot_serial_cutover_code`: `$this->lot_serial_cutover_code`
  - `approvals_matrix_json`: `$this->approvals_matrix_json`
  - `ecn_number`: `$this->ecn_number`
  - `ecn_released_at`: `$this->ecn_released_at?->toIso8601String()`
  - `cutover_summary_json`: `$this->cutover_summary_json`
  - `requested_by`: `$this->requested_by`
  - `effective_date`: `$this->effective_date?->toDateString()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `implemented_at`: `$this->implemented_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `notes`: `$this->notes`
  - `approvals`: `$this->whenLoaded('approvals', fn(): array => $this->approvals->map(static fn($approval): array => ['id' => $approval->id, 'approver_id' => $approval->approver_id, 'approver_name' => $approval->relationLoaded('approver') ? $approval->approver?->name : null, 'sequence' => $approval->sequence, 'status' => $approval->status, 'department' => $approval->department, 'actor_role' => $approval->actor_role, 'sign_off_hash' => $approval->sign_off_hash, 'decided_at' => $approval->decided_at?->toIso8601String(), 'comment' => $approval->comment])->all())`
  - `affected_items`: `$this->whenLoaded('affectedItems', fn(): array => $this->affectedItems->map(static fn($affected): array => ['id' => $affected->id, 'mfg_item_id' => $affected->mfg_item_id, 'item_code' => $affected->relationLoaded('item') ? $affected->item?->item_code : null, 'item_name' => $affected->relationLoaded('item') ? $affected->item?->name : null, 'to_revision' => $affected->to_revision, 'change_summary' => $affected->change_summary, 'disposition_rule' => $affected->disposition_rule, 'cutover_mode' => $affected->cutover_mode, 'effective_date' => $affected->effective_date?->toDateString(), 'lot_serial_cutover' => $affected->lot_serial_cutover, 'quarantined_lots_count' => $affected->quarantined_lots_count, 'mes_drawings_obsoleted_count' => $affected->mes_drawings_obsoleted_count])->all())`
  - `affected_boms`: `$this->whenLoaded('affectedBoms', fn(): array => $this->affectedBoms->map(static fn($affected): array => ['id' => $affected->id, 'bom_id' => $affected->bom_id, 'bom_number' => $affected->relationLoaded('bom') ? $affected->bom?->bom_number : null, 'bom_name' => $affected->relationLoaded('bom') ? $affected->bom?->name : null, 'bom_revision' => $affected->relationLoaded('bom') ? $affected->bom?->revision : null, 'bom_status' => $affected->relationLoaded('bom') ? $affected->bom?->status : null, 'note' => $affected->note])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $order`
- **Service / Action Calls**: `$this->orders->submit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/plm/dictionary`

- **Route Name**: `api.v1.plm.dictionary`
- **Action**: `Modules\Plm\Http\Controllers\PlmEngineeringController@dictionary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `locale`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => ['locale' => $normalized, 'translations' => $dictionary, 'enums' => ['lifecycle_states' => RevisionLifecycleState::values(), 'workflow_stages' => EcoWorkflowStage::values(), 'change_reasons' => ChangeReason::values(), 'stock_disposition_rules' => StockDispositionRule::values(), 'approval_departments' => ApprovalDepartment::values(), 'cad_source_systems' => CadSourceSystem::values(), 'document_categories' => PlmDocument::Categories, 'document_statuses' => PlmDocument::Statuses, 'document_extensions' => PlmDocument::Extensions]]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($normalized === 'de-CH')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/plm/documents`

- **Route Name**: `api.v1.plm.documents.index`
- **Action**: `Modules\Plm\Http\Controllers\DocumentController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `mfg_item_id`: `['nullable', 'uuid']`
  - `revision_id`: `['nullable', 'uuid']`
  - `category`: `['nullable', 'in:' . implode(',', PlmDocument::Categories)]`
  - `status`: `['nullable', 'in:' . implode(',', PlmDocument::Statuses)]`
  - `search`: `['nullable', 'string', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Plm\Http\Resources\DocumentResource`
  - `id`: `$this->id`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `item`: `$this->whenLoaded('item', fn(): ?array => $this->item === null ? null : ['id' => $this->item->id, 'item_code' => $this->item->item_code, 'name' => $this->item->name])`
  - `revision_id`: `$this->revision_id`
  - `revision`: `$this->whenLoaded('revision', fn(): ?array => $this->revision === null ? null : ['id' => $this->revision->id, 'revision' => $this->revision->revision, 'status' => $this->revision->status])`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `category`: `$this->category`
  - `status`: `$this->status`
  - `description`: `$this->description`
  - `current_version`: `$this->current_version`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_comment`: `$this->decision_comment`
  - `audit_trail`: `$this->audit_trail_json ?? []`
  - `versions`: `$this->whenLoaded('versions', fn(): array => $this->versions->map(static fn(PlmDocumentVersion $version): array => ['version' => $version->version, 'file_name' => $version->file_name, 'extension' => $version->extension, 'mime_type' => $version->mime_type, 'size_bytes' => $version->size_bytes, 'checksum_sha256' => $version->checksum_sha256, 'change_note' => $version->change_note, 'uploaded_by' => $version->uploaded_by, 'previewable' => in_array($version->extension, PlmDocument::Previewable, true), 'created_at' => $version->created_at?->toIso8601String()])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PlmDocument::class`
- **Eager Loading (`with`/`load`)**: `['item:id,item_code,name', 'revision:id,revision,status']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/plm/documents`

- **Route Name**: `api.v1.plm.documents.store`
- **Action**: `Modules\Plm\Http\Controllers\DocumentController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Plm\Http\Requests\DocumentRequest`
  - **Regole**:
    - `mfg_item_id`: `$create ? ['required', 'uuid', $this->ownRow('mfg_items')] : ['prohibited']`
    - `revision_id`: `$create ? ['nullable', 'uuid', $this->ownRow('plm_item_revisions')] : ['prohibited']`
    - `code`: `$create ? ['required', 'string', 'max:60', 'regex:/^[A-Za-z0-9._\/-]+$/'] : ['prohibited']`
    - `title`: `[$create ? 'required' : 'sometimes', 'string', 'max:190']`
    - `category`: `[$create ? 'required' : 'sometimes', 'string', 'in:' . implode(',', PlmDocument::Categories)]`
    - `description`: `['nullable', 'string', 'max:5000']`
    - `change_note`: `['nullable', 'string', 'max:2000']`
    - `file`: `$create ? ['required', 'file', 'max:51200'] : ['prohibited']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Plm\Http\Resources\DocumentResource`
  - `id`: `$this->id`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `item`: `$this->whenLoaded('item', fn(): ?array => $this->item === null ? null : ['id' => $this->item->id, 'item_code' => $this->item->item_code, 'name' => $this->item->name])`
  - `revision_id`: `$this->revision_id`
  - `revision`: `$this->whenLoaded('revision', fn(): ?array => $this->revision === null ? null : ['id' => $this->revision->id, 'revision' => $this->revision->revision, 'status' => $this->revision->status])`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `category`: `$this->category`
  - `status`: `$this->status`
  - `description`: `$this->description`
  - `current_version`: `$this->current_version`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_comment`: `$this->decision_comment`
  - `audit_trail`: `$this->audit_trail_json ?? []`
  - `versions`: `$this->whenLoaded('versions', fn(): array => $this->versions->map(static fn(PlmDocumentVersion $version): array => ['version' => $version->version, 'file_name' => $version->file_name, 'extension' => $version->extension, 'mime_type' => $version->mime_type, 'size_bytes' => $version->size_bytes, 'checksum_sha256' => $version->checksum_sha256, 'change_note' => $version->change_note, 'uploaded_by' => $version->uploaded_by, 'previewable' => in_array($version->extension, PlmDocument::Previewable, true), 'created_at' => $version->created_at?->toIso8601String()])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PlmDocument::class`
- **Eager Loading (`with`/`load`)**: `['item:id,item_code,name', 'revision:id,revision,status']`
- **Service / Action Calls**: `$this->documents->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/plm/documents-compare`

- **Route Name**: `api.v1.plm.documents.compare`
- **Action**: `Modules\Plm\Http\Controllers\DocumentController@compare`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `from_revision_id`: `['required', 'uuid']`
  - `to_revision_id`: `['required', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->documents->compare($from, $to)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PlmDocument::class`
- **Service / Action Calls**: `$this->documents->compare()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/plm/documents/{id}`

- **Route Name**: `api.v1.plm.documents.show`
- **Action**: `Modules\Plm\Http\Controllers\DocumentController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Plm\Http\Resources\DocumentResource`
  - `id`: `$this->id`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `item`: `$this->whenLoaded('item', fn(): ?array => $this->item === null ? null : ['id' => $this->item->id, 'item_code' => $this->item->item_code, 'name' => $this->item->name])`
  - `revision_id`: `$this->revision_id`
  - `revision`: `$this->whenLoaded('revision', fn(): ?array => $this->revision === null ? null : ['id' => $this->revision->id, 'revision' => $this->revision->revision, 'status' => $this->revision->status])`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `category`: `$this->category`
  - `status`: `$this->status`
  - `description`: `$this->description`
  - `current_version`: `$this->current_version`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_comment`: `$this->decision_comment`
  - `audit_trail`: `$this->audit_trail_json ?? []`
  - `versions`: `$this->whenLoaded('versions', fn(): array => $this->versions->map(static fn(PlmDocumentVersion $version): array => ['version' => $version->version, 'file_name' => $version->file_name, 'extension' => $version->extension, 'mime_type' => $version->mime_type, 'size_bytes' => $version->size_bytes, 'checksum_sha256' => $version->checksum_sha256, 'change_note' => $version->change_note, 'uploaded_by' => $version->uploaded_by, 'previewable' => in_array($version->extension, PlmDocument::Previewable, true), 'created_at' => $version->created_at?->toIso8601String()])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $document`
- **Eager Loading (`with`/`load`)**: `['item:id,item_code,name', 'revision:id,revision,status', 'versions']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/plm/documents/{id}`

- **Route Name**: `api.v1.plm.documents.update`
- **Action**: `Modules\Plm\Http\Controllers\DocumentController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Plm\Http\Requests\DocumentRequest`
  - **Regole**:
    - `mfg_item_id`: `$create ? ['required', 'uuid', $this->ownRow('mfg_items')] : ['prohibited']`
    - `revision_id`: `$create ? ['nullable', 'uuid', $this->ownRow('plm_item_revisions')] : ['prohibited']`
    - `code`: `$create ? ['required', 'string', 'max:60', 'regex:/^[A-Za-z0-9._\/-]+$/'] : ['prohibited']`
    - `title`: `[$create ? 'required' : 'sometimes', 'string', 'max:190']`
    - `category`: `[$create ? 'required' : 'sometimes', 'string', 'in:' . implode(',', PlmDocument::Categories)]`
    - `description`: `['nullable', 'string', 'max:5000']`
    - `change_note`: `['nullable', 'string', 'max:2000']`
    - `file`: `$create ? ['required', 'file', 'max:51200'] : ['prohibited']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Plm\Http\Resources\DocumentResource`
  - `id`: `$this->id`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `item`: `$this->whenLoaded('item', fn(): ?array => $this->item === null ? null : ['id' => $this->item->id, 'item_code' => $this->item->item_code, 'name' => $this->item->name])`
  - `revision_id`: `$this->revision_id`
  - `revision`: `$this->whenLoaded('revision', fn(): ?array => $this->revision === null ? null : ['id' => $this->revision->id, 'revision' => $this->revision->revision, 'status' => $this->revision->status])`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `category`: `$this->category`
  - `status`: `$this->status`
  - `description`: `$this->description`
  - `current_version`: `$this->current_version`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_comment`: `$this->decision_comment`
  - `audit_trail`: `$this->audit_trail_json ?? []`
  - `versions`: `$this->whenLoaded('versions', fn(): array => $this->versions->map(static fn(PlmDocumentVersion $version): array => ['version' => $version->version, 'file_name' => $version->file_name, 'extension' => $version->extension, 'mime_type' => $version->mime_type, 'size_bytes' => $version->size_bytes, 'checksum_sha256' => $version->checksum_sha256, 'change_note' => $version->change_note, 'uploaded_by' => $version->uploaded_by, 'previewable' => in_array($version->extension, PlmDocument::Previewable, true), 'created_at' => $version->created_at?->toIso8601String()])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $document`
- **Eager Loading (`with`/`load`)**: `['item:id,item_code,name', 'revision:id,revision,status', 'versions']`
- **Service / Action Calls**: `$this->documents->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/plm/documents/{id}`

- **Route Name**: `api.v1.plm.documents.destroy`
- **Action**: `Modules\Plm\Http\Controllers\DocumentController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $document`
- **Service / Action Calls**: `$this->documents->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/plm/documents/{id}/decide`

- **Route Name**: `api.v1.plm.documents.decide`
- **Action**: `Modules\Plm\Http\Controllers\DocumentController@decide`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Plm\Http\Requests\DecisionRequest`
  - **Regole**:
    - `decision`: `['required', Rule::in(['approve', 'reject'])]`
    - `comment`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Plm\Http\Resources\DocumentResource`
  - `id`: `$this->id`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `item`: `$this->whenLoaded('item', fn(): ?array => $this->item === null ? null : ['id' => $this->item->id, 'item_code' => $this->item->item_code, 'name' => $this->item->name])`
  - `revision_id`: `$this->revision_id`
  - `revision`: `$this->whenLoaded('revision', fn(): ?array => $this->revision === null ? null : ['id' => $this->revision->id, 'revision' => $this->revision->revision, 'status' => $this->revision->status])`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `category`: `$this->category`
  - `status`: `$this->status`
  - `description`: `$this->description`
  - `current_version`: `$this->current_version`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_comment`: `$this->decision_comment`
  - `audit_trail`: `$this->audit_trail_json ?? []`
  - `versions`: `$this->whenLoaded('versions', fn(): array => $this->versions->map(static fn(PlmDocumentVersion $version): array => ['version' => $version->version, 'file_name' => $version->file_name, 'extension' => $version->extension, 'mime_type' => $version->mime_type, 'size_bytes' => $version->size_bytes, 'checksum_sha256' => $version->checksum_sha256, 'change_note' => $version->change_note, 'uploaded_by' => $version->uploaded_by, 'previewable' => in_array($version->extension, PlmDocument::Previewable, true), 'created_at' => $version->created_at?->toIso8601String()])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approveDocument', $document`
- **Eager Loading (`with`/`load`)**: `'versions'`
- **Service / Action Calls**: `$this->documents->decide()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/plm/documents/{id}/obsolete`

- **Route Name**: `api.v1.plm.documents.obsolete`
- **Action**: `Modules\Plm\Http\Controllers\DocumentController@obsolete`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Plm\Http\Resources\DocumentResource`
  - `id`: `$this->id`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `item`: `$this->whenLoaded('item', fn(): ?array => $this->item === null ? null : ['id' => $this->item->id, 'item_code' => $this->item->item_code, 'name' => $this->item->name])`
  - `revision_id`: `$this->revision_id`
  - `revision`: `$this->whenLoaded('revision', fn(): ?array => $this->revision === null ? null : ['id' => $this->revision->id, 'revision' => $this->revision->revision, 'status' => $this->revision->status])`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `category`: `$this->category`
  - `status`: `$this->status`
  - `description`: `$this->description`
  - `current_version`: `$this->current_version`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_comment`: `$this->decision_comment`
  - `audit_trail`: `$this->audit_trail_json ?? []`
  - `versions`: `$this->whenLoaded('versions', fn(): array => $this->versions->map(static fn(PlmDocumentVersion $version): array => ['version' => $version->version, 'file_name' => $version->file_name, 'extension' => $version->extension, 'mime_type' => $version->mime_type, 'size_bytes' => $version->size_bytes, 'checksum_sha256' => $version->checksum_sha256, 'change_note' => $version->change_note, 'uploaded_by' => $version->uploaded_by, 'previewable' => in_array($version->extension, PlmDocument::Previewable, true), 'created_at' => $version->created_at?->toIso8601String()])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approveDocument', $document`
- **Eager Loading (`with`/`load`)**: `'versions'`
- **Service / Action Calls**: `$this->documents->obsolete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/plm/documents/{id}/submit`

- **Route Name**: `api.v1.plm.documents.submit`
- **Action**: `Modules\Plm\Http\Controllers\DocumentController@submit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Plm\Http\Resources\DocumentResource`
  - `id`: `$this->id`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `item`: `$this->whenLoaded('item', fn(): ?array => $this->item === null ? null : ['id' => $this->item->id, 'item_code' => $this->item->item_code, 'name' => $this->item->name])`
  - `revision_id`: `$this->revision_id`
  - `revision`: `$this->whenLoaded('revision', fn(): ?array => $this->revision === null ? null : ['id' => $this->revision->id, 'revision' => $this->revision->revision, 'status' => $this->revision->status])`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `category`: `$this->category`
  - `status`: `$this->status`
  - `description`: `$this->description`
  - `current_version`: `$this->current_version`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_comment`: `$this->decision_comment`
  - `audit_trail`: `$this->audit_trail_json ?? []`
  - `versions`: `$this->whenLoaded('versions', fn(): array => $this->versions->map(static fn(PlmDocumentVersion $version): array => ['version' => $version->version, 'file_name' => $version->file_name, 'extension' => $version->extension, 'mime_type' => $version->mime_type, 'size_bytes' => $version->size_bytes, 'checksum_sha256' => $version->checksum_sha256, 'change_note' => $version->change_note, 'uploaded_by' => $version->uploaded_by, 'previewable' => in_array($version->extension, PlmDocument::Previewable, true), 'created_at' => $version->created_at?->toIso8601String()])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $document`
- **Eager Loading (`with`/`load`)**: `'versions'`
- **Service / Action Calls**: `$this->documents->submit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/plm/documents/{id}/versions`

- **Route Name**: `api.v1.plm.documents.versions.store`
- **Action**: `Modules\Plm\Http\Controllers\DocumentController@storeVersion`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Plm\Http\Requests\DocumentVersionRequest`
  - **Regole**:
    - `file`: `['required', 'file', 'max:51200']`
    - `change_note`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Plm\Http\Resources\DocumentResource`
  - `id`: `$this->id`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `item`: `$this->whenLoaded('item', fn(): ?array => $this->item === null ? null : ['id' => $this->item->id, 'item_code' => $this->item->item_code, 'name' => $this->item->name])`
  - `revision_id`: `$this->revision_id`
  - `revision`: `$this->whenLoaded('revision', fn(): ?array => $this->revision === null ? null : ['id' => $this->revision->id, 'revision' => $this->revision->revision, 'status' => $this->revision->status])`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `category`: `$this->category`
  - `status`: `$this->status`
  - `description`: `$this->description`
  - `current_version`: `$this->current_version`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_comment`: `$this->decision_comment`
  - `audit_trail`: `$this->audit_trail_json ?? []`
  - `versions`: `$this->whenLoaded('versions', fn(): array => $this->versions->map(static fn(PlmDocumentVersion $version): array => ['version' => $version->version, 'file_name' => $version->file_name, 'extension' => $version->extension, 'mime_type' => $version->mime_type, 'size_bytes' => $version->size_bytes, 'checksum_sha256' => $version->checksum_sha256, 'change_note' => $version->change_note, 'uploaded_by' => $version->uploaded_by, 'previewable' => in_array($version->extension, PlmDocument::Previewable, true), 'created_at' => $version->created_at?->toIso8601String()])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $document`
- **Eager Loading (`with`/`load`)**: `['item:id,item_code,name', 'revision:id,revision,status']`
- **Service / Action Calls**: `$this->documents->addVersion()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/plm/documents/{id}/versions/{version}/download`

- **Route Name**: `api.v1.plm.documents.versions.download`
- **Action**: `Modules\Plm\Http\Controllers\DocumentController@download`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm`

#### Parametri di Route e Query String
- **Route Params**: `id`, `version`
- **Query/Input Estratti**:
  - `inline`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $document`
- **Service / Action Calls**: `$this->documents->version()`, `$this->documents->contents()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/plm/revisions`

- **Route Name**: `api.v1.plm.revisions.index`
- **Action**: `Modules\Plm\Http\Controllers\RevisionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `mfg_item_id`: `['nullable', 'uuid']`
  - `status`: `['nullable', 'in:' . implode(',', PlmItemRevision::Statuses)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Plm\Http\Resources\RevisionResource`
  - `id`: `$this->id`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `item`: `$this->whenLoaded('item', fn(): ?array => $this->item === null ? null : ['id' => $this->item->id, 'item_code' => $this->item->item_code, 'name' => $this->item->name])`
  - `revision`: `$this->revision`
  - `status`: `$this->status`
  - `lifecycle_state`: `$this->lifecycle_state ?? $this->lifecycleStateEnum()->value`
  - `parent_revision_id`: `$this->parent_revision_id`
  - `engineering_part_number`: `$this->engineering_part_number`
  - `description`: `$this->description`
  - `ebom_structure_json`: `$this->ebom_structure_json`
  - `mbom_id`: `$this->mbom_id`
  - `routing_id`: `$this->routing_id`
  - `cad_drawing_pdf_and_step_file_ids`: `$this->cad_drawing_pdf_and_step_file_ids ?? []`
  - `rohs_and_reach_compliant`: `(bool) $this->rohs_and_reach_compliant`
  - `conflict_minerals_compliant`: `(bool) $this->conflict_minerals_compliant`
  - `technical_file_ref`: `$this->technical_file_ref`
  - `regulatory_metadata_json`: `$this->regulatory_metadata_json`
  - `mes_drawing_obsolete_watermark`: `$this->isObsoleteForMes()`
  - `superseded_by_revision_id`: `$this->superseded_by_revision_id`
  - `change_summary`: `$this->change_summary`
  - `change_order_id`: `$this->change_order_id`
  - `effective_from`: `$this->effective_from?->toDateString()`
  - `released_at`: `$this->released_at?->toIso8601String()`
  - `obsoleted_at`: `$this->obsoleted_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PlmItemRevision::class`
- **Eager Loading (`with`/`load`)**: `'item:id,item_code,name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/plm/revisions`

- **Route Name**: `api.v1.plm.revisions.store`
- **Action**: `Modules\Plm\Http\Controllers\RevisionController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Plm\Http\Requests\RevisionRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['revision' => ['required', 'string', 'max:20'], 'parent_revision_id' => ['nullable', 'uuid', $this->ownRow('plm_item_revisions')], 'engineering_part_number' => ['nullable', 'string', 'max:80'], 'description' => ['nullable', 'string', 'max:5000'], 'lifecycle_state' => ['sometimes', Rule::in(RevisionLifecycleState::values())], 'ebom_structure_json' => ['nullable', 'array'], 'mbom_id' => ['nullable', 'uuid', $this->ownRow('mfg_boms')], 'routing_id' => ['nullable', 'uuid', $this->ownRow('mfg_routings')], 'cad_drawing_pdf_and_step_file_ids' => ['nullable', 'array'], 'rohs_and_reach_compliant' => ['sometimes', 'boolean'], 'conflict_minerals_compliant' => ['sometimes', 'boolean'], 'technical_file_ref' => ['nullable', 'string', 'max:120'], 'change_summary' => ['nullable', 'string', 'max:2000'], 'effective_from' => ['nullable', 'date_format:Y-m-d']]);
return $this->isMethod('POST') ? ['mfg_item_id' => ['required', 'uuid', $this->ownRow('mfg_items')], ...$rules] : $rules;`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Plm\Http\Resources\RevisionResource`
  - `id`: `$this->id`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `item`: `$this->whenLoaded('item', fn(): ?array => $this->item === null ? null : ['id' => $this->item->id, 'item_code' => $this->item->item_code, 'name' => $this->item->name])`
  - `revision`: `$this->revision`
  - `status`: `$this->status`
  - `lifecycle_state`: `$this->lifecycle_state ?? $this->lifecycleStateEnum()->value`
  - `parent_revision_id`: `$this->parent_revision_id`
  - `engineering_part_number`: `$this->engineering_part_number`
  - `description`: `$this->description`
  - `ebom_structure_json`: `$this->ebom_structure_json`
  - `mbom_id`: `$this->mbom_id`
  - `routing_id`: `$this->routing_id`
  - `cad_drawing_pdf_and_step_file_ids`: `$this->cad_drawing_pdf_and_step_file_ids ?? []`
  - `rohs_and_reach_compliant`: `(bool) $this->rohs_and_reach_compliant`
  - `conflict_minerals_compliant`: `(bool) $this->conflict_minerals_compliant`
  - `technical_file_ref`: `$this->technical_file_ref`
  - `regulatory_metadata_json`: `$this->regulatory_metadata_json`
  - `mes_drawing_obsolete_watermark`: `$this->isObsoleteForMes()`
  - `superseded_by_revision_id`: `$this->superseded_by_revision_id`
  - `change_summary`: `$this->change_summary`
  - `change_order_id`: `$this->change_order_id`
  - `effective_from`: `$this->effective_from?->toDateString()`
  - `released_at`: `$this->released_at?->toIso8601String()`
  - `obsoleted_at`: `$this->obsoleted_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PlmItemRevision::class`
- **Eager Loading (`with`/`load`)**: `'item:id,item_code,name'`
- **Service / Action Calls**: `$this->revisions->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/plm/revisions/{id}`

- **Route Name**: `api.v1.plm.revisions.show`
- **Action**: `Modules\Plm\Http\Controllers\RevisionController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Plm\Http\Resources\RevisionResource`
  - `id`: `$this->id`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `item`: `$this->whenLoaded('item', fn(): ?array => $this->item === null ? null : ['id' => $this->item->id, 'item_code' => $this->item->item_code, 'name' => $this->item->name])`
  - `revision`: `$this->revision`
  - `status`: `$this->status`
  - `lifecycle_state`: `$this->lifecycle_state ?? $this->lifecycleStateEnum()->value`
  - `parent_revision_id`: `$this->parent_revision_id`
  - `engineering_part_number`: `$this->engineering_part_number`
  - `description`: `$this->description`
  - `ebom_structure_json`: `$this->ebom_structure_json`
  - `mbom_id`: `$this->mbom_id`
  - `routing_id`: `$this->routing_id`
  - `cad_drawing_pdf_and_step_file_ids`: `$this->cad_drawing_pdf_and_step_file_ids ?? []`
  - `rohs_and_reach_compliant`: `(bool) $this->rohs_and_reach_compliant`
  - `conflict_minerals_compliant`: `(bool) $this->conflict_minerals_compliant`
  - `technical_file_ref`: `$this->technical_file_ref`
  - `regulatory_metadata_json`: `$this->regulatory_metadata_json`
  - `mes_drawing_obsolete_watermark`: `$this->isObsoleteForMes()`
  - `superseded_by_revision_id`: `$this->superseded_by_revision_id`
  - `change_summary`: `$this->change_summary`
  - `change_order_id`: `$this->change_order_id`
  - `effective_from`: `$this->effective_from?->toDateString()`
  - `released_at`: `$this->released_at?->toIso8601String()`
  - `obsoleted_at`: `$this->obsoleted_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $revision`
- **Eager Loading (`with`/`load`)**: `'item:id,item_code,name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/plm/revisions/{id}`

- **Route Name**: `api.v1.plm.revisions.update`
- **Action**: `Modules\Plm\Http\Controllers\RevisionController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Plm\Http\Requests\RevisionRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['revision' => ['required', 'string', 'max:20'], 'parent_revision_id' => ['nullable', 'uuid', $this->ownRow('plm_item_revisions')], 'engineering_part_number' => ['nullable', 'string', 'max:80'], 'description' => ['nullable', 'string', 'max:5000'], 'lifecycle_state' => ['sometimes', Rule::in(RevisionLifecycleState::values())], 'ebom_structure_json' => ['nullable', 'array'], 'mbom_id' => ['nullable', 'uuid', $this->ownRow('mfg_boms')], 'routing_id' => ['nullable', 'uuid', $this->ownRow('mfg_routings')], 'cad_drawing_pdf_and_step_file_ids' => ['nullable', 'array'], 'rohs_and_reach_compliant' => ['sometimes', 'boolean'], 'conflict_minerals_compliant' => ['sometimes', 'boolean'], 'technical_file_ref' => ['nullable', 'string', 'max:120'], 'change_summary' => ['nullable', 'string', 'max:2000'], 'effective_from' => ['nullable', 'date_format:Y-m-d']]);
return $this->isMethod('POST') ? ['mfg_item_id' => ['required', 'uuid', $this->ownRow('mfg_items')], ...$rules] : $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Plm\Http\Resources\RevisionResource`
  - `id`: `$this->id`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `item`: `$this->whenLoaded('item', fn(): ?array => $this->item === null ? null : ['id' => $this->item->id, 'item_code' => $this->item->item_code, 'name' => $this->item->name])`
  - `revision`: `$this->revision`
  - `status`: `$this->status`
  - `lifecycle_state`: `$this->lifecycle_state ?? $this->lifecycleStateEnum()->value`
  - `parent_revision_id`: `$this->parent_revision_id`
  - `engineering_part_number`: `$this->engineering_part_number`
  - `description`: `$this->description`
  - `ebom_structure_json`: `$this->ebom_structure_json`
  - `mbom_id`: `$this->mbom_id`
  - `routing_id`: `$this->routing_id`
  - `cad_drawing_pdf_and_step_file_ids`: `$this->cad_drawing_pdf_and_step_file_ids ?? []`
  - `rohs_and_reach_compliant`: `(bool) $this->rohs_and_reach_compliant`
  - `conflict_minerals_compliant`: `(bool) $this->conflict_minerals_compliant`
  - `technical_file_ref`: `$this->technical_file_ref`
  - `regulatory_metadata_json`: `$this->regulatory_metadata_json`
  - `mes_drawing_obsolete_watermark`: `$this->isObsoleteForMes()`
  - `superseded_by_revision_id`: `$this->superseded_by_revision_id`
  - `change_summary`: `$this->change_summary`
  - `change_order_id`: `$this->change_order_id`
  - `effective_from`: `$this->effective_from?->toDateString()`
  - `released_at`: `$this->released_at?->toIso8601String()`
  - `obsoleted_at`: `$this->obsoleted_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $revision`
- **Eager Loading (`with`/`load`)**: `'item:id,item_code,name'`
- **Service / Action Calls**: `$this->revisions->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/plm/revisions/{id}`

- **Route Name**: `api.v1.plm.revisions.destroy`
- **Action**: `Modules\Plm\Http\Controllers\RevisionController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $revision`
- **Service / Action Calls**: `$this->revisions->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/plm/revisions/{id}/compliance`

- **Route Name**: `api.v1.plm.revisions.compliance.show`
- **Action**: `Modules\Plm\Http\Controllers\PlmEngineeringController@getCompliance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `strategy`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $strategy->evaluateDossierAndBomCompliance($revision)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $revision`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/plm/revisions/{id}/compliance`

- **Route Name**: `api.v1.plm.revisions.compliance.update`
- **Action**: `Modules\Plm\Http\Controllers\PlmEngineeringController@updateCompliance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Plm\Http\Requests\ComplianceUpdateRequest`
  - **Regole**:
    - `strategy_code`: `['sometimes', 'string', 'max:60']`
    - `dossier_code`: `['nullable', 'string', 'max:60']`
    - `machinery_directive_ref`: `['nullable', 'string', 'max:120']`
    - `ce_declaration_status`: `['sometimes', 'string', 'max:24']`
    - `ukca_declaration_status`: `['sometimes', 'string', 'max:24']`
    - `omacch_mra_ch_eu_compliant`: `['sometimes', 'boolean']`
    - `rohs_and_reach_compliant`: `['sometimes', 'boolean']`
    - `conflict_minerals_compliant`: `['sometimes', 'boolean']`
    - `technical_file_ref`: `['nullable', 'string', 'max:120']`
    - `checklist_items_json`: `['nullable', 'array']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $strategy->evaluateDossierAndBomCompliance($revision->refresh())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $revision`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/plm/revisions/{id}/obsolete`

- **Route Name**: `api.v1.plm.revisions.obsolete`
- **Action**: `Modules\Plm\Http\Controllers\RevisionController@obsolete`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Plm\Http\Resources\RevisionResource`
  - `id`: `$this->id`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `item`: `$this->whenLoaded('item', fn(): ?array => $this->item === null ? null : ['id' => $this->item->id, 'item_code' => $this->item->item_code, 'name' => $this->item->name])`
  - `revision`: `$this->revision`
  - `status`: `$this->status`
  - `lifecycle_state`: `$this->lifecycle_state ?? $this->lifecycleStateEnum()->value`
  - `parent_revision_id`: `$this->parent_revision_id`
  - `engineering_part_number`: `$this->engineering_part_number`
  - `description`: `$this->description`
  - `ebom_structure_json`: `$this->ebom_structure_json`
  - `mbom_id`: `$this->mbom_id`
  - `routing_id`: `$this->routing_id`
  - `cad_drawing_pdf_and_step_file_ids`: `$this->cad_drawing_pdf_and_step_file_ids ?? []`
  - `rohs_and_reach_compliant`: `(bool) $this->rohs_and_reach_compliant`
  - `conflict_minerals_compliant`: `(bool) $this->conflict_minerals_compliant`
  - `technical_file_ref`: `$this->technical_file_ref`
  - `regulatory_metadata_json`: `$this->regulatory_metadata_json`
  - `mes_drawing_obsolete_watermark`: `$this->isObsoleteForMes()`
  - `superseded_by_revision_id`: `$this->superseded_by_revision_id`
  - `change_summary`: `$this->change_summary`
  - `change_order_id`: `$this->change_order_id`
  - `effective_from`: `$this->effective_from?->toDateString()`
  - `released_at`: `$this->released_at?->toIso8601String()`
  - `obsoleted_at`: `$this->obsoleted_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $revision`
- **Service / Action Calls**: `$this->revisions->obsolete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/plm/revisions/{id}/release`

- **Route Name**: `api.v1.plm.revisions.release`
- **Action**: `Modules\Plm\Http\Controllers\RevisionController@release`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Plm\Http\Resources\RevisionResource`
  - `id`: `$this->id`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `item`: `$this->whenLoaded('item', fn(): ?array => $this->item === null ? null : ['id' => $this->item->id, 'item_code' => $this->item->item_code, 'name' => $this->item->name])`
  - `revision`: `$this->revision`
  - `status`: `$this->status`
  - `lifecycle_state`: `$this->lifecycle_state ?? $this->lifecycleStateEnum()->value`
  - `parent_revision_id`: `$this->parent_revision_id`
  - `engineering_part_number`: `$this->engineering_part_number`
  - `description`: `$this->description`
  - `ebom_structure_json`: `$this->ebom_structure_json`
  - `mbom_id`: `$this->mbom_id`
  - `routing_id`: `$this->routing_id`
  - `cad_drawing_pdf_and_step_file_ids`: `$this->cad_drawing_pdf_and_step_file_ids ?? []`
  - `rohs_and_reach_compliant`: `(bool) $this->rohs_and_reach_compliant`
  - `conflict_minerals_compliant`: `(bool) $this->conflict_minerals_compliant`
  - `technical_file_ref`: `$this->technical_file_ref`
  - `regulatory_metadata_json`: `$this->regulatory_metadata_json`
  - `mes_drawing_obsolete_watermark`: `$this->isObsoleteForMes()`
  - `superseded_by_revision_id`: `$this->superseded_by_revision_id`
  - `change_summary`: `$this->change_summary`
  - `change_order_id`: `$this->change_order_id`
  - `effective_from`: `$this->effective_from?->toDateString()`
  - `released_at`: `$this->released_at?->toIso8601String()`
  - `obsoleted_at`: `$this->obsoleted_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $revision`
- **Service / Action Calls**: `$this->revisions->release()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/plm/revisions/{id}/viewer-manifest`

- **Route Name**: `api.v1.plm.revisions.viewer-manifest`
- **Action**: `Modules\Plm\Http\Controllers\PlmEngineeringController@viewerManifest`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => ['revision_id' => (string) $revision->id, 'item_code' => $revision->item->item_code ?? $revision->engineering_part_number, 'item_name' => $revision->item->name ?? $revision->description, 'revision_code' => $revision->revision, 'lifecycle_state' => $revision->lifecycle_state ?? $revision->lifecycleStateEnum()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $revision`
- **Eager Loading (`with`/`load`)**: `'item:id,item_code,name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/plm/where-used/{itemId}`

- **Route Name**: `api.v1.plm.where-used.impact`
- **Action**: `Modules\Plm\Http\Controllers\PlmEngineeringController@whereUsedImpact`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plm`

#### Parametri di Route e Query String
- **Route Params**: `itemId`
- **Query/Input Estratti**:
  - `date`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $handler->handle(new GetWhereUsedImpactQuery(tenantId: $this->tenantId(), mfgItemId: $itemId, date: $request->query('date') !== null ? (string) $request->query('date') : null))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PlmItemRevision::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

