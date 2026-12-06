# Modulo: GOVERNANCE

Totale endpoint: **56**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/governance/actions` | `api.v1.governance.actions.index` | `Modules\Governance\Http\Controllers\ActionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `GET|HEAD` | `/api/v1/governance/actions/{id}` | `api.v1.governance.actions.show` | `Modules\Governance\Http\Controllers\ActionController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `PUT` | `/api/v1/governance/actions/{id}` | `api.v1.governance.actions.update` | `Modules\Governance\Http\Controllers\ActionController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `POST` | `/api/v1/governance/actions/{id}/transition` | `api.v1.governance.actions.transition` | `Modules\Governance\Http\Controllers\ActionController@transition` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `GET|HEAD` | `/api/v1/governance/audit-plans` | `api.v1.governance.audit-plans.index` | `Modules\Governance\Http\Controllers\AuditPlanController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `POST` | `/api/v1/governance/audit-plans` | `api.v1.governance.audit-plans.store` | `Modules\Governance\Http\Controllers\AuditPlanController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `GET|HEAD` | `/api/v1/governance/audit-plans/{id}` | `api.v1.governance.audit-plans.show` | `Modules\Governance\Http\Controllers\AuditPlanController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `PUT` | `/api/v1/governance/audit-plans/{id}` | `api.v1.governance.audit-plans.update` | `Modules\Governance\Http\Controllers\AuditPlanController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `POST` | `/api/v1/governance/audit-plans/{id}/transition` | `api.v1.governance.audit-plans.transition` | `Modules\Governance\Http\Controllers\AuditPlanController@transition` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `GET|HEAD` | `/api/v1/governance/audits` | `api.v1.governance.audits.index` | `Modules\Governance\Http\Controllers\AuditController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `POST` | `/api/v1/governance/audits` | `api.v1.governance.audits.store` | `Modules\Governance\Http\Controllers\AuditController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `GET|HEAD` | `/api/v1/governance/audits/{id}` | `api.v1.governance.audits.show` | `Modules\Governance\Http\Controllers\AuditController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `PUT` | `/api/v1/governance/audits/{id}` | `api.v1.governance.audits.update` | `Modules\Governance\Http\Controllers\AuditController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `POST` | `/api/v1/governance/audits/{id}/transition` | `api.v1.governance.audits.transition` | `Modules\Governance\Http\Controllers\AuditController@transition` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `GET|HEAD` | `/api/v1/governance/controls` | `api.v1.governance.controls.index` | `Modules\Governance\Http\Controllers\ControlController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `POST` | `/api/v1/governance/controls` | `api.v1.governance.controls.store` | `Modules\Governance\Http\Controllers\ControlController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `GET|HEAD` | `/api/v1/governance/controls/{id}` | `api.v1.governance.controls.show` | `Modules\Governance\Http\Controllers\ControlController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `PUT` | `/api/v1/governance/controls/{id}` | `api.v1.governance.controls.update` | `Modules\Governance\Http\Controllers\ControlController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `GET|HEAD` | `/api/v1/governance/controls/{id}/tests` | `api.v1.governance.controls.tests.index` | `Modules\Governance\Http\Controllers\ControlController@tests` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `POST` | `/api/v1/governance/controls/{id}/tests` | `api.v1.governance.controls.tests.store` | `Modules\Governance\Http\Controllers\ControlController@recordTest` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `GET|HEAD` | `/api/v1/governance/dashboard` | `api.v1.governance.dashboard` | `Modules\Governance\Http\Controllers\DashboardController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `GET|HEAD` | `/api/v1/governance/findings` | `api.v1.governance.findings.index` | `Modules\Governance\Http\Controllers\FindingController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `POST` | `/api/v1/governance/findings` | `api.v1.governance.findings.store` | `Modules\Governance\Http\Controllers\FindingController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `GET|HEAD` | `/api/v1/governance/findings/{id}` | `api.v1.governance.findings.show` | `Modules\Governance\Http\Controllers\FindingController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `PUT` | `/api/v1/governance/findings/{id}` | `api.v1.governance.findings.update` | `Modules\Governance\Http\Controllers\FindingController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `POST` | `/api/v1/governance/findings/{id}/actions` | `api.v1.governance.findings.actions.store` | `Modules\Governance\Http\Controllers\FindingController@storeAction` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `POST` | `/api/v1/governance/findings/{id}/transition` | `api.v1.governance.findings.transition` | `Modules\Governance\Http\Controllers\FindingController@transition` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `GET|HEAD` | `/api/v1/governance/members` | `api.v1.governance.members` | `Modules\Governance\Http\Controllers\DashboardController@members` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `GET|HEAD` | `/api/v1/governance/obligations` | `api.v1.governance.obligations.index` | `Modules\Governance\Http\Controllers\ObligationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `POST` | `/api/v1/governance/obligations` | `api.v1.governance.obligations.store` | `Modules\Governance\Http\Controllers\ObligationController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `POST` | `/api/v1/governance/obligations/seed-templates` | `api.v1.governance.obligations.seed-templates` | `Modules\Governance\Http\Controllers\ObligationController@seedTemplates` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `GET|HEAD` | `/api/v1/governance/obligations/templates` | `api.v1.governance.obligations.templates` | `Modules\Governance\Http\Controllers\ObligationController@templates` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `GET|HEAD` | `/api/v1/governance/obligations/{id}` | `api.v1.governance.obligations.show` | `Modules\Governance\Http\Controllers\ObligationController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `PUT` | `/api/v1/governance/obligations/{id}` | `api.v1.governance.obligations.update` | `Modules\Governance\Http\Controllers\ObligationController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `POST` | `/api/v1/governance/obligations/{id}/complete` | `api.v1.governance.obligations.complete` | `Modules\Governance\Http\Controllers\ObligationController@complete` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `POST` | `/api/v1/governance/obligations/{id}/transition` | `api.v1.governance.obligations.transition` | `Modules\Governance\Http\Controllers\ObligationController@transition` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `GET|HEAD` | `/api/v1/governance/risks` | `api.v1.governance.risks.index` | `Modules\Governance\Http\Controllers\RiskController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `POST` | `/api/v1/governance/risks` | `api.v1.governance.risks.store` | `Modules\Governance\Http\Controllers\RiskController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `GET|HEAD` | `/api/v1/governance/risks/{id}` | `api.v1.governance.risks.show` | `Modules\Governance\Http\Controllers\RiskController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `PUT` | `/api/v1/governance/risks/{id}` | `api.v1.governance.risks.update` | `Modules\Governance\Http\Controllers\RiskController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `DELETE` | `/api/v1/governance/risks/{id}` | `api.v1.governance.risks.destroy` | `Modules\Governance\Http\Controllers\RiskController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `PUT` | `/api/v1/governance/risks/{id}/controls` | `api.v1.governance.risks.controls` | `Modules\Governance\Http\Controllers\RiskController@syncControls` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `POST` | `/api/v1/governance/risks/{id}/transition` | `api.v1.governance.risks.transition` | `Modules\Governance\Http\Controllers\RiskController@transition` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `POST` | `/api/v1/governance/sod/check` | `api.v1.governance.sod.check` | `Modules\Governance\Http\Controllers\SegregationOfDutiesController@check` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `GET|HEAD` | `/api/v1/governance/sod/document-rules` | `api.v1.governance.sod.document-rules.index` | `Modules\Governance\Http\Controllers\SodDocumentRuleController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `PUT` | `/api/v1/governance/sod/document-rules/{documentType}` | `api.v1.governance.sod.document-rules.update` | `Modules\Governance\Http\Controllers\SodDocumentRuleController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `GET|HEAD` | `/api/v1/governance/sod/exceptions` | `api.v1.governance.sod.exceptions.index` | `Modules\Governance\Http\Controllers\SegregationOfDutiesController@exceptions` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `POST` | `/api/v1/governance/sod/exceptions` | `api.v1.governance.sod.exceptions.store` | `Modules\Governance\Http\Controllers\SegregationOfDutiesController@storeException` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `POST` | `/api/v1/governance/sod/exceptions/{id}/revoke` | `api.v1.governance.sod.exceptions.revoke` | `Modules\Governance\Http\Controllers\SegregationOfDutiesController@revokeException` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `GET|HEAD` | `/api/v1/governance/sod/rules` | `api.v1.governance.sod.rules.index` | `Modules\Governance\Http\Controllers\SegregationOfDutiesController@rules` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `POST` | `/api/v1/governance/sod/rules` | `api.v1.governance.sod.rules.store` | `Modules\Governance\Http\Controllers\SegregationOfDutiesController@storeRule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `POST` | `/api/v1/governance/sod/rules/seed-defaults` | `api.v1.governance.sod.rules.seed-defaults` | `Modules\Governance\Http\Controllers\SegregationOfDutiesController@seedDefaults` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `PUT` | `/api/v1/governance/sod/rules/{id}` | `api.v1.governance.sod.rules.update` | `Modules\Governance\Http\Controllers\SegregationOfDutiesController@updateRule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `DELETE` | `/api/v1/governance/sod/rules/{id}` | `api.v1.governance.sod.rules.destroy` | `Modules\Governance\Http\Controllers\SegregationOfDutiesController@destroyRule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `POST` | `/api/v1/governance/sod/scan` | `api.v1.governance.sod.scan` | `Modules\Governance\Http\Controllers\SegregationOfDutiesController@scan` | `api, Illuminate\Routing\Middleware\ThrottleRequests:10,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |
| `GET|HEAD` | `/api/v1/governance/sod/violations` | `api.v1.governance.sod.violations.index` | `Modules\Governance\Http\Controllers\SegregationOfDutiesController@violations` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/governance/actions`

- **Route Name**: `api.v1.governance.actions.index`
- **Action**: `Modules\Governance\Http\Controllers\ActionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`
  - `finding_id`
  - `owner_id`
  - `mine`
  - `overdue`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Governance\Http\Resources\ActionResource`
  - `id`: `$this->id`
  - `finding_id`: `$this->finding_id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `owner_id`: `$this->owner_id`
  - `owner`: `$members->reference($this->owner_id)`
  - `due_date`: `$this->due_date->toDateString()`
  - `status`: `$this->status`
  - `is_overdue`: `$this->isOverdue()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `completed_by`: `$members->reference($this->completed_by)`
  - `completion_notes`: `$this->completion_notes`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `verified_by`: `$members->reference($this->verified_by)`
  - `verification_notes`: `$this->verification_notes`
  - `finding`: `$this->whenLoaded('finding', fn() => ['id' => $this->finding->id, 'code' => $this->finding->code, 'title' => $this->finding->title, 'severity' => $this->finding->severity])`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', GovAction::class`
- **Eager Loading (`with`/`load`)**: `'finding:id,code,title,severity'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/governance/actions/{id}`

- **Route Name**: `api.v1.governance.actions.show`
- **Action**: `Modules\Governance\Http\Controllers\ActionController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Governance\Http\Resources\ActionResource`
  - `id`: `$this->id`
  - `finding_id`: `$this->finding_id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `owner_id`: `$this->owner_id`
  - `owner`: `$members->reference($this->owner_id)`
  - `due_date`: `$this->due_date->toDateString()`
  - `status`: `$this->status`
  - `is_overdue`: `$this->isOverdue()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `completed_by`: `$members->reference($this->completed_by)`
  - `completion_notes`: `$this->completion_notes`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `verified_by`: `$members->reference($this->verified_by)`
  - `verification_notes`: `$this->verification_notes`
  - `finding`: `$this->whenLoaded('finding', fn() => ['id' => $this->finding->id, 'code' => $this->finding->code, 'title' => $this->finding->title, 'severity' => $this->finding->severity])`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $action`
- **Eager Loading (`with`/`load`)**: `'finding:id,code,title,severity'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/governance/actions/{id}`

- **Route Name**: `api.v1.governance.actions.update`
- **Action**: `Modules\Governance\Http\Controllers\ActionController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Governance\Http\Requests\ActionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `[$presence, 'string', 'max:190']`
    - `description`: `['nullable', 'string', 'max:4000']`
    - `owner_id`: `[$presence, 'uuid', $this->tenantMember()]`
    - `due_date`: `[$presence, 'date_format:Y-m-d', 'after_or_equal:today']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Governance\Http\Resources\ActionResource`
  - `id`: `$this->id`
  - `finding_id`: `$this->finding_id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `owner_id`: `$this->owner_id`
  - `owner`: `$members->reference($this->owner_id)`
  - `due_date`: `$this->due_date->toDateString()`
  - `status`: `$this->status`
  - `is_overdue`: `$this->isOverdue()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `completed_by`: `$members->reference($this->completed_by)`
  - `completion_notes`: `$this->completion_notes`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `verified_by`: `$members->reference($this->verified_by)`
  - `verification_notes`: `$this->verification_notes`
  - `finding`: `$this->whenLoaded('finding', fn() => ['id' => $this->finding->id, 'code' => $this->finding->code, 'title' => $this->finding->title, 'severity' => $this->finding->severity])`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $action`
- **Service / Action Calls**: `$this->actions->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/governance/actions/{id}/transition`

- **Route Name**: `api.v1.governance.actions.transition`
- **Action**: `Modules\Governance\Http\Controllers\ActionController@transition`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Governance\Http\Requests\TransitionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['required', 'string', 'max:30']`
    - `notes`: `['nullable', 'string', 'max:4000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Governance\Http\Resources\ActionResource`
  - `id`: `$this->id`
  - `finding_id`: `$this->finding_id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `owner_id`: `$this->owner_id`
  - `owner`: `$members->reference($this->owner_id)`
  - `due_date`: `$this->due_date->toDateString()`
  - `status`: `$this->status`
  - `is_overdue`: `$this->isOverdue()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `completed_by`: `$members->reference($this->completed_by)`
  - `completion_notes`: `$this->completion_notes`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `verified_by`: `$members->reference($this->verified_by)`
  - `verification_notes`: `$this->verification_notes`
  - `finding`: `$this->whenLoaded('finding', fn() => ['id' => $this->finding->id, 'code' => $this->finding->code, 'title' => $this->finding->title, 'severity' => $this->finding->severity])`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $action`; `'progress', $action`
- **Service / Action Calls**: `$this->actions->transition()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($to === 'verified' || $to === 'in_progress' && $action->status === 'completed')`
  - Branch: `else (ramo negativo di `$to === 'verified' || $to === 'in_progress' && $action->status === 'completed'`)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/governance/audit-plans`

- **Route Name**: `api.v1.governance.audit-plans.index`
- **Action**: `Modules\Governance\Http\Controllers\AuditPlanController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Governance\Http\Resources\AuditPlanResource`
  - `id`: `$this->id`
  - `year`: `$this->year`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `status`: `$this->status`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `approved_by`: `app(GovernanceMembers::class)->reference($this->approved_by)`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `audits_count`: `$this->whenCounted('audits')`
  - `audits`: `$this->whenLoaded('audits', fn() => AuditResource::collection($this->audits)->resolve($request))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Governance\Http\Resources\AuditResource`**:
    - `id`: `$this->id`
    - `audit_plan_id`: `$this->audit_plan_id`
    - `code`: `$this->code`
    - `title`: `$this->title`
    - `audit_type`: `$this->audit_type`
    - `scope`: `$this->scope`
    - `objectives`: `$this->objectives`
    - `lead_auditor_id`: `$this->lead_auditor_id`
    - `lead_auditor`: `$members->reference($this->lead_auditor_id)`
    - `team_member_ids`: `$this->team_member_ids ?? []`
    - `planned_start`: `$this->planned_start->toDateString()`
    - `planned_end`: `$this->planned_end->toDateString()`
    - `actual_start`: `$this->actual_start?->toDateString()`
    - `actual_end`: `$this->actual_end?->toDateString()`
    - `status`: `$this->status`
    - `conclusion`: `$this->conclusion`
    - `is_late_to_start`: `$this->isLateToStart()`
    - `findings_count`: `$this->whenCounted('findings')`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', GovAuditPlan::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/governance/audit-plans`

- **Route Name**: `api.v1.governance.audit-plans.store`
- **Action**: `Modules\Governance\Http\Controllers\AuditPlanController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Governance\Http\Requests\AuditPlanRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `[$this->isMethod('POST') ? 'required' : 'sometimes', 'integer', 'between:2000,2100', $unique]`
    - `title`: `[$this->isMethod('POST') ? 'required' : 'sometimes', 'string', 'max:190']`
    - `description`: `['nullable', 'string', 'max:4000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Governance\Http\Resources\AuditPlanResource`
  - `id`: `$this->id`
  - `year`: `$this->year`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `status`: `$this->status`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `approved_by`: `app(GovernanceMembers::class)->reference($this->approved_by)`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `audits_count`: `$this->whenCounted('audits')`
  - `audits`: `$this->whenLoaded('audits', fn() => AuditResource::collection($this->audits)->resolve($request))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Governance\Http\Resources\AuditResource`**:
    - `id`: `$this->id`
    - `audit_plan_id`: `$this->audit_plan_id`
    - `code`: `$this->code`
    - `title`: `$this->title`
    - `audit_type`: `$this->audit_type`
    - `scope`: `$this->scope`
    - `objectives`: `$this->objectives`
    - `lead_auditor_id`: `$this->lead_auditor_id`
    - `lead_auditor`: `$members->reference($this->lead_auditor_id)`
    - `team_member_ids`: `$this->team_member_ids ?? []`
    - `planned_start`: `$this->planned_start->toDateString()`
    - `planned_end`: `$this->planned_end->toDateString()`
    - `actual_start`: `$this->actual_start?->toDateString()`
    - `actual_end`: `$this->actual_end?->toDateString()`
    - `status`: `$this->status`
    - `conclusion`: `$this->conclusion`
    - `is_late_to_start`: `$this->isLateToStart()`
    - `findings_count`: `$this->whenCounted('findings')`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', GovAuditPlan::class`
- **Service / Action Calls**: `$this->audits->createPlan()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/governance/audit-plans/{id}`

- **Route Name**: `api.v1.governance.audit-plans.show`
- **Action**: `Modules\Governance\Http\Controllers\AuditPlanController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Governance\Http\Resources\AuditPlanResource`
  - `id`: `$this->id`
  - `year`: `$this->year`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `status`: `$this->status`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `approved_by`: `app(GovernanceMembers::class)->reference($this->approved_by)`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `audits_count`: `$this->whenCounted('audits')`
  - `audits`: `$this->whenLoaded('audits', fn() => AuditResource::collection($this->audits)->resolve($request))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Governance\Http\Resources\AuditResource`**:
    - `id`: `$this->id`
    - `audit_plan_id`: `$this->audit_plan_id`
    - `code`: `$this->code`
    - `title`: `$this->title`
    - `audit_type`: `$this->audit_type`
    - `scope`: `$this->scope`
    - `objectives`: `$this->objectives`
    - `lead_auditor_id`: `$this->lead_auditor_id`
    - `lead_auditor`: `$members->reference($this->lead_auditor_id)`
    - `team_member_ids`: `$this->team_member_ids ?? []`
    - `planned_start`: `$this->planned_start->toDateString()`
    - `planned_end`: `$this->planned_end->toDateString()`
    - `actual_start`: `$this->actual_start?->toDateString()`
    - `actual_end`: `$this->actual_end?->toDateString()`
    - `status`: `$this->status`
    - `conclusion`: `$this->conclusion`
    - `is_late_to_start`: `$this->isLateToStart()`
    - `findings_count`: `$this->whenCounted('findings')`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $plan`
- **Eager Loading (`with`/`load`)**: `'audits'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/governance/audit-plans/{id}`

- **Route Name**: `api.v1.governance.audit-plans.update`
- **Action**: `Modules\Governance\Http\Controllers\AuditPlanController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Governance\Http\Requests\AuditPlanRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `[$this->isMethod('POST') ? 'required' : 'sometimes', 'integer', 'between:2000,2100', $unique]`
    - `title`: `[$this->isMethod('POST') ? 'required' : 'sometimes', 'string', 'max:190']`
    - `description`: `['nullable', 'string', 'max:4000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Governance\Http\Resources\AuditPlanResource`
  - `id`: `$this->id`
  - `year`: `$this->year`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `status`: `$this->status`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `approved_by`: `app(GovernanceMembers::class)->reference($this->approved_by)`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `audits_count`: `$this->whenCounted('audits')`
  - `audits`: `$this->whenLoaded('audits', fn() => AuditResource::collection($this->audits)->resolve($request))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Governance\Http\Resources\AuditResource`**:
    - `id`: `$this->id`
    - `audit_plan_id`: `$this->audit_plan_id`
    - `code`: `$this->code`
    - `title`: `$this->title`
    - `audit_type`: `$this->audit_type`
    - `scope`: `$this->scope`
    - `objectives`: `$this->objectives`
    - `lead_auditor_id`: `$this->lead_auditor_id`
    - `lead_auditor`: `$members->reference($this->lead_auditor_id)`
    - `team_member_ids`: `$this->team_member_ids ?? []`
    - `planned_start`: `$this->planned_start->toDateString()`
    - `planned_end`: `$this->planned_end->toDateString()`
    - `actual_start`: `$this->actual_start?->toDateString()`
    - `actual_end`: `$this->actual_end?->toDateString()`
    - `status`: `$this->status`
    - `conclusion`: `$this->conclusion`
    - `is_late_to_start`: `$this->isLateToStart()`
    - `findings_count`: `$this->whenCounted('findings')`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $plan`
- **Service / Action Calls**: `$this->audits->updatePlan()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/governance/audit-plans/{id}/transition`

- **Route Name**: `api.v1.governance.audit-plans.transition`
- **Action**: `Modules\Governance\Http\Controllers\AuditPlanController@transition`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Governance\Http\Requests\TransitionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['required', 'string', 'max:30']`
    - `notes`: `['nullable', 'string', 'max:4000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Governance\Http\Resources\AuditPlanResource`
  - `id`: `$this->id`
  - `year`: `$this->year`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `status`: `$this->status`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `approved_by`: `app(GovernanceMembers::class)->reference($this->approved_by)`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `audits_count`: `$this->whenCounted('audits')`
  - `audits`: `$this->whenLoaded('audits', fn() => AuditResource::collection($this->audits)->resolve($request))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Governance\Http\Resources\AuditResource`**:
    - `id`: `$this->id`
    - `audit_plan_id`: `$this->audit_plan_id`
    - `code`: `$this->code`
    - `title`: `$this->title`
    - `audit_type`: `$this->audit_type`
    - `scope`: `$this->scope`
    - `objectives`: `$this->objectives`
    - `lead_auditor_id`: `$this->lead_auditor_id`
    - `lead_auditor`: `$members->reference($this->lead_auditor_id)`
    - `team_member_ids`: `$this->team_member_ids ?? []`
    - `planned_start`: `$this->planned_start->toDateString()`
    - `planned_end`: `$this->planned_end->toDateString()`
    - `actual_start`: `$this->actual_start?->toDateString()`
    - `actual_end`: `$this->actual_end?->toDateString()`
    - `status`: `$this->status`
    - `conclusion`: `$this->conclusion`
    - `is_late_to_start`: `$this->isLateToStart()`
    - `findings_count`: `$this->whenCounted('findings')`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $plan`
- **Service / Action Calls**: `$this->audits->transitionPlan()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/governance/audits`

- **Route Name**: `api.v1.governance.audits.index`
- **Action**: `Modules\Governance\Http\Controllers\AuditController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`
  - `audit_plan_id`
  - `audit_type`
  - `late`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Governance\Http\Resources\AuditResource`
  - `id`: `$this->id`
  - `audit_plan_id`: `$this->audit_plan_id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `audit_type`: `$this->audit_type`
  - `scope`: `$this->scope`
  - `objectives`: `$this->objectives`
  - `lead_auditor_id`: `$this->lead_auditor_id`
  - `lead_auditor`: `$members->reference($this->lead_auditor_id)`
  - `team_member_ids`: `$this->team_member_ids ?? []`
  - `planned_start`: `$this->planned_start->toDateString()`
  - `planned_end`: `$this->planned_end->toDateString()`
  - `actual_start`: `$this->actual_start?->toDateString()`
  - `actual_end`: `$this->actual_end?->toDateString()`
  - `status`: `$this->status`
  - `conclusion`: `$this->conclusion`
  - `is_late_to_start`: `$this->isLateToStart()`
  - `findings_count`: `$this->whenCounted('findings')`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', GovAudit::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/governance/audits`

- **Route Name**: `api.v1.governance.audits.store`
- **Action**: `Modules\Governance\Http\Controllers\AuditController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Governance\Http\Requests\AuditRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `audit_plan_id`: `['nullable', 'uuid', $this->tenantOwns('gov_audit_plans')]`
    - `title`: `[$presence, 'string', 'max:190']`
    - `audit_type`: `[$presence, Rule::in(GovAudit::Types)]`
    - `scope`: `[$presence, 'string', 'max:4000']`
    - `objectives`: `['nullable', 'string', 'max:4000']`
    - `lead_auditor_id`: `[$presence, 'uuid', $this->tenantMember()]`
    - `team_member_ids`: `['nullable', 'array', 'max:30']`
    - `team_member_ids.*`: `['uuid', 'distinct', $this->tenantMember()]`
    - `planned_start`: `[$presence, 'date_format:Y-m-d']`
    - `planned_end`: `[$presence, 'date_format:Y-m-d', 'after_or_equal:planned_start']`
    - `conclusion`: `['nullable', 'string', 'max:8000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Governance\Http\Resources\AuditResource`
  - `id`: `$this->id`
  - `audit_plan_id`: `$this->audit_plan_id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `audit_type`: `$this->audit_type`
  - `scope`: `$this->scope`
  - `objectives`: `$this->objectives`
  - `lead_auditor_id`: `$this->lead_auditor_id`
  - `lead_auditor`: `$members->reference($this->lead_auditor_id)`
  - `team_member_ids`: `$this->team_member_ids ?? []`
  - `planned_start`: `$this->planned_start->toDateString()`
  - `planned_end`: `$this->planned_end->toDateString()`
  - `actual_start`: `$this->actual_start?->toDateString()`
  - `actual_end`: `$this->actual_end?->toDateString()`
  - `status`: `$this->status`
  - `conclusion`: `$this->conclusion`
  - `is_late_to_start`: `$this->isLateToStart()`
  - `findings_count`: `$this->whenCounted('findings')`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', GovAudit::class`
- **Service / Action Calls**: `$this->audits->createAudit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/governance/audits/{id}`

- **Route Name**: `api.v1.governance.audits.show`
- **Action**: `Modules\Governance\Http\Controllers\AuditController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Governance\Http\Resources\AuditResource`
  - `id`: `$this->id`
  - `audit_plan_id`: `$this->audit_plan_id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `audit_type`: `$this->audit_type`
  - `scope`: `$this->scope`
  - `objectives`: `$this->objectives`
  - `lead_auditor_id`: `$this->lead_auditor_id`
  - `lead_auditor`: `$members->reference($this->lead_auditor_id)`
  - `team_member_ids`: `$this->team_member_ids ?? []`
  - `planned_start`: `$this->planned_start->toDateString()`
  - `planned_end`: `$this->planned_end->toDateString()`
  - `actual_start`: `$this->actual_start?->toDateString()`
  - `actual_end`: `$this->actual_end?->toDateString()`
  - `status`: `$this->status`
  - `conclusion`: `$this->conclusion`
  - `is_late_to_start`: `$this->isLateToStart()`
  - `findings_count`: `$this->whenCounted('findings')`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $audit`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/governance/audits/{id}`

- **Route Name**: `api.v1.governance.audits.update`
- **Action**: `Modules\Governance\Http\Controllers\AuditController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Governance\Http\Requests\AuditRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `audit_plan_id`: `['nullable', 'uuid', $this->tenantOwns('gov_audit_plans')]`
    - `title`: `[$presence, 'string', 'max:190']`
    - `audit_type`: `[$presence, Rule::in(GovAudit::Types)]`
    - `scope`: `[$presence, 'string', 'max:4000']`
    - `objectives`: `['nullable', 'string', 'max:4000']`
    - `lead_auditor_id`: `[$presence, 'uuid', $this->tenantMember()]`
    - `team_member_ids`: `['nullable', 'array', 'max:30']`
    - `team_member_ids.*`: `['uuid', 'distinct', $this->tenantMember()]`
    - `planned_start`: `[$presence, 'date_format:Y-m-d']`
    - `planned_end`: `[$presence, 'date_format:Y-m-d', 'after_or_equal:planned_start']`
    - `conclusion`: `['nullable', 'string', 'max:8000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Governance\Http\Resources\AuditResource`
  - `id`: `$this->id`
  - `audit_plan_id`: `$this->audit_plan_id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `audit_type`: `$this->audit_type`
  - `scope`: `$this->scope`
  - `objectives`: `$this->objectives`
  - `lead_auditor_id`: `$this->lead_auditor_id`
  - `lead_auditor`: `$members->reference($this->lead_auditor_id)`
  - `team_member_ids`: `$this->team_member_ids ?? []`
  - `planned_start`: `$this->planned_start->toDateString()`
  - `planned_end`: `$this->planned_end->toDateString()`
  - `actual_start`: `$this->actual_start?->toDateString()`
  - `actual_end`: `$this->actual_end?->toDateString()`
  - `status`: `$this->status`
  - `conclusion`: `$this->conclusion`
  - `is_late_to_start`: `$this->isLateToStart()`
  - `findings_count`: `$this->whenCounted('findings')`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $audit`
- **Service / Action Calls**: `$this->audits->updateAudit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/governance/audits/{id}/transition`

- **Route Name**: `api.v1.governance.audits.transition`
- **Action**: `Modules\Governance\Http\Controllers\AuditController@transition`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Governance\Http\Requests\TransitionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['required', 'string', 'max:30']`
    - `notes`: `['nullable', 'string', 'max:4000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Governance\Http\Resources\AuditResource`
  - `id`: `$this->id`
  - `audit_plan_id`: `$this->audit_plan_id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `audit_type`: `$this->audit_type`
  - `scope`: `$this->scope`
  - `objectives`: `$this->objectives`
  - `lead_auditor_id`: `$this->lead_auditor_id`
  - `lead_auditor`: `$members->reference($this->lead_auditor_id)`
  - `team_member_ids`: `$this->team_member_ids ?? []`
  - `planned_start`: `$this->planned_start->toDateString()`
  - `planned_end`: `$this->planned_end->toDateString()`
  - `actual_start`: `$this->actual_start?->toDateString()`
  - `actual_end`: `$this->actual_end?->toDateString()`
  - `status`: `$this->status`
  - `conclusion`: `$this->conclusion`
  - `is_late_to_start`: `$this->isLateToStart()`
  - `findings_count`: `$this->whenCounted('findings')`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $audit`
- **Service / Action Calls**: `$this->audits->transitionAudit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/governance/controls`

- **Route Name**: `api.v1.governance.controls.index`
- **Action**: `Modules\Governance\Http\Controllers\ControlController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`
  - `control_type`
  - `frequency`
  - `owner_id`
  - `risk_id`
  - `test_overdue`
  - `search`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Governance\Http\Resources\ControlResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `control_type`: `$this->control_type`
  - `frequency`: `$this->frequency`
  - `framework_reference`: `$this->framework_reference`
  - `owner_id`: `$this->owner_id`
  - `owner`: `app(GovernanceMembers::class)->reference($this->owner_id)`
  - `status`: `$this->status`
  - `last_tested_at`: `$this->last_tested_at?->toDateString()`
  - `last_test_result`: `$this->last_test_result`
  - `next_test_due_date`: `$this->next_test_due_date?->toDateString()`
  - `is_test_overdue`: `$this->isTestOverdue()`
  - `risk_ids`: `$this->whenLoaded('risks', fn() => $this->risks->pluck('id')->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', GovControl::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/governance/controls`

- **Route Name**: `api.v1.governance.controls.store`
- **Action**: `Modules\Governance\Http\Controllers\ControlController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Governance\Http\Requests\ControlRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `[$presence, 'string', 'max:190']`
    - `description`: `['nullable', 'string', 'max:4000']`
    - `control_type`: `[$presence, Rule::in(GovControl::Types)]`
    - `frequency`: `[$presence, Rule::in(GovControl::Frequencies)]`
    - `framework_reference`: `['nullable', 'string', 'max:120']`
    - `owner_id`: `['nullable', 'uuid', $this->tenantMember()]`
    - `status`: `['sometimes', Rule::in(GovControl::Statuses)]`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Governance\Http\Resources\ControlResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `control_type`: `$this->control_type`
  - `frequency`: `$this->frequency`
  - `framework_reference`: `$this->framework_reference`
  - `owner_id`: `$this->owner_id`
  - `owner`: `app(GovernanceMembers::class)->reference($this->owner_id)`
  - `status`: `$this->status`
  - `last_tested_at`: `$this->last_tested_at?->toDateString()`
  - `last_test_result`: `$this->last_test_result`
  - `next_test_due_date`: `$this->next_test_due_date?->toDateString()`
  - `is_test_overdue`: `$this->isTestOverdue()`
  - `risk_ids`: `$this->whenLoaded('risks', fn() => $this->risks->pluck('id')->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', GovControl::class`
- **Service / Action Calls**: `$this->controls->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/governance/controls/{id}`

- **Route Name**: `api.v1.governance.controls.show`
- **Action**: `Modules\Governance\Http\Controllers\ControlController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Governance\Http\Resources\ControlResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `control_type`: `$this->control_type`
  - `frequency`: `$this->frequency`
  - `framework_reference`: `$this->framework_reference`
  - `owner_id`: `$this->owner_id`
  - `owner`: `app(GovernanceMembers::class)->reference($this->owner_id)`
  - `status`: `$this->status`
  - `last_tested_at`: `$this->last_tested_at?->toDateString()`
  - `last_test_result`: `$this->last_test_result`
  - `next_test_due_date`: `$this->next_test_due_date?->toDateString()`
  - `is_test_overdue`: `$this->isTestOverdue()`
  - `risk_ids`: `$this->whenLoaded('risks', fn() => $this->risks->pluck('id')->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $control`
- **Eager Loading (`with`/`load`)**: `'risks'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/governance/controls/{id}`

- **Route Name**: `api.v1.governance.controls.update`
- **Action**: `Modules\Governance\Http\Controllers\ControlController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Governance\Http\Requests\ControlRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `[$presence, 'string', 'max:190']`
    - `description`: `['nullable', 'string', 'max:4000']`
    - `control_type`: `[$presence, Rule::in(GovControl::Types)]`
    - `frequency`: `[$presence, Rule::in(GovControl::Frequencies)]`
    - `framework_reference`: `['nullable', 'string', 'max:120']`
    - `owner_id`: `['nullable', 'uuid', $this->tenantMember()]`
    - `status`: `['sometimes', Rule::in(GovControl::Statuses)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Governance\Http\Resources\ControlResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `control_type`: `$this->control_type`
  - `frequency`: `$this->frequency`
  - `framework_reference`: `$this->framework_reference`
  - `owner_id`: `$this->owner_id`
  - `owner`: `app(GovernanceMembers::class)->reference($this->owner_id)`
  - `status`: `$this->status`
  - `last_tested_at`: `$this->last_tested_at?->toDateString()`
  - `last_test_result`: `$this->last_test_result`
  - `next_test_due_date`: `$this->next_test_due_date?->toDateString()`
  - `is_test_overdue`: `$this->isTestOverdue()`
  - `risk_ids`: `$this->whenLoaded('risks', fn() => $this->risks->pluck('id')->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $control`
- **Service / Action Calls**: `$this->controls->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/governance/controls/{id}/tests`

- **Route Name**: `api.v1.governance.controls.tests.index`
- **Action**: `Modules\Governance\Http\Controllers\ControlController@tests`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Governance\Http\Resources\ControlTestResource`
  - `id`: `$this->id`
  - `control_id`: `$this->control_id`
  - `tested_on`: `$this->tested_on->toDateString()`
  - `tester_id`: `$this->tester_id`
  - `tester`: `app(GovernanceMembers::class)->reference($this->tester_id)`
  - `result`: `$this->result`
  - `sample_size`: `$this->sample_size`
  - `exceptions_found`: `$this->exceptions_found`
  - `notes`: `$this->notes`
  - `evidence_document_ids`: `$this->evidence_document_ids ?? []`
  - `finding_id`: `$this->finding_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $control`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/governance/controls/{id}/tests`

- **Route Name**: `api.v1.governance.controls.tests.store`
- **Action**: `Modules\Governance\Http\Controllers\ControlController@recordTest`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Governance\Http\Requests\ControlTestRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `tested_on`: `['required', 'date_format:Y-m-d', 'before_or_equal:today']`
    - `result`: `['required', Rule::in(GovControlTestRun::Results)]`
    - `sample_size`: `['nullable', 'integer', 'min:1', 'max:1000000']`
    - `exceptions_found`: `['nullable', 'integer', 'min:0', 'max:1000000', 'lte:sample_size']`
    - `notes`: `['nullable', 'string', 'max:4000']`
    - `evidence_document_ids`: `['nullable', 'array', 'max:20']`
    - `evidence_document_ids.*`: `['uuid', 'distinct', Rule::exists('dms_documents', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->whereNull('deleted_at'))]`
    - `raise_finding`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Governance\Http\Resources\ControlTestResource`
  - `id`: `$this->id`
  - `control_id`: `$this->control_id`
  - `tested_on`: `$this->tested_on->toDateString()`
  - `tester_id`: `$this->tester_id`
  - `tester`: `app(GovernanceMembers::class)->reference($this->tester_id)`
  - `result`: `$this->result`
  - `sample_size`: `$this->sample_size`
  - `exceptions_found`: `$this->exceptions_found`
  - `notes`: `$this->notes`
  - `evidence_document_ids`: `$this->evidence_document_ids ?? []`
  - `finding_id`: `$this->finding_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'progress', $control`
- **Service / Action Calls**: `$this->controls->recordTest()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/governance/dashboard`

- **Route Name**: `api.v1.governance.dashboard`
- **Action**: `Modules\Governance\Http\Controllers\DashboardController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `basis`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $dashboard->summary($basis)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', GovRisk::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/governance/findings`

- **Route Name**: `api.v1.governance.findings.index`
- **Action**: `Modules\Governance\Http\Controllers\FindingController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`
  - `severity`
  - `source`
  - `audit_id`
  - `control_id`
  - `owner_id`
  - `open`
  - `overdue`
  - `search`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Governance\Http\Resources\FindingResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `audit_id`: `$this->audit_id`
  - `control_id`: `$this->control_id`
  - `risk_id`: `$this->risk_id`
  - `source`: `$this->source`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `severity`: `$this->severity`
  - `recommendation`: `$this->recommendation`
  - `owner_id`: `$this->owner_id`
  - `owner`: `$members->reference($this->owner_id)`
  - `status`: `$this->status`
  - `accepted_reason`: `$this->accepted_reason`
  - `accepted_at`: `$this->accepted_at?->toIso8601String()`
  - `accepted_by`: `$members->reference($this->accepted_by)`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `closed_by`: `$members->reference($this->closed_by)`
  - `closure_notes`: `$this->closure_notes`
  - `actions_count`: `$this->whenCounted('actions')`
  - `actions`: `$this->whenLoaded('actions', fn() => ActionResource::collection($this->actions)->resolve($request))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Governance\Http\Resources\ActionResource`**:
    - `id`: `$this->id`
    - `finding_id`: `$this->finding_id`
    - `code`: `$this->code`
    - `title`: `$this->title`
    - `description`: `$this->description`
    - `owner_id`: `$this->owner_id`
    - `owner`: `$members->reference($this->owner_id)`
    - `due_date`: `$this->due_date->toDateString()`
    - `status`: `$this->status`
    - `is_overdue`: `$this->isOverdue()`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
    - `completed_by`: `$members->reference($this->completed_by)`
    - `completion_notes`: `$this->completion_notes`
    - `verified_at`: `$this->verified_at?->toIso8601String()`
    - `verified_by`: `$members->reference($this->verified_by)`
    - `verification_notes`: `$this->verification_notes`
    - `finding`: `$this->whenLoaded('finding', fn() => ['id' => $this->finding->id, 'code' => $this->finding->code, 'title' => $this->finding->title, 'severity' => $this->finding->severity])`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', GovFinding::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/governance/findings`

- **Route Name**: `api.v1.governance.findings.store`
- **Action**: `Modules\Governance\Http\Controllers\FindingController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Governance\Http\Requests\FindingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `source`: `[$presence, Rule::in(GovFinding::Sources)]`
    - `audit_id`: `['nullable', 'uuid', 'required_if:source,audit', $this->tenantOwns('gov_audits')]`
    - `control_id`: `['nullable', 'uuid', 'required_if:source,control_test', $this->tenantOwns('gov_controls')]`
    - `risk_id`: `['nullable', 'uuid', $this->tenantOwns('gov_risks')]`
    - `title`: `[$presence, 'string', 'max:190']`
    - `description`: `['nullable', 'string', 'max:4000']`
    - `severity`: `[$presence, Rule::in(GovFinding::Severities)]`
    - `recommendation`: `['nullable', 'string', 'max:4000']`
    - `owner_id`: `['nullable', 'uuid', $this->tenantMember()]`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Governance\Http\Resources\FindingResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `audit_id`: `$this->audit_id`
  - `control_id`: `$this->control_id`
  - `risk_id`: `$this->risk_id`
  - `source`: `$this->source`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `severity`: `$this->severity`
  - `recommendation`: `$this->recommendation`
  - `owner_id`: `$this->owner_id`
  - `owner`: `$members->reference($this->owner_id)`
  - `status`: `$this->status`
  - `accepted_reason`: `$this->accepted_reason`
  - `accepted_at`: `$this->accepted_at?->toIso8601String()`
  - `accepted_by`: `$members->reference($this->accepted_by)`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `closed_by`: `$members->reference($this->closed_by)`
  - `closure_notes`: `$this->closure_notes`
  - `actions_count`: `$this->whenCounted('actions')`
  - `actions`: `$this->whenLoaded('actions', fn() => ActionResource::collection($this->actions)->resolve($request))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Governance\Http\Resources\ActionResource`**:
    - `id`: `$this->id`
    - `finding_id`: `$this->finding_id`
    - `code`: `$this->code`
    - `title`: `$this->title`
    - `description`: `$this->description`
    - `owner_id`: `$this->owner_id`
    - `owner`: `$members->reference($this->owner_id)`
    - `due_date`: `$this->due_date->toDateString()`
    - `status`: `$this->status`
    - `is_overdue`: `$this->isOverdue()`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
    - `completed_by`: `$members->reference($this->completed_by)`
    - `completion_notes`: `$this->completion_notes`
    - `verified_at`: `$this->verified_at?->toIso8601String()`
    - `verified_by`: `$members->reference($this->verified_by)`
    - `verification_notes`: `$this->verification_notes`
    - `finding`: `$this->whenLoaded('finding', fn() => ['id' => $this->finding->id, 'code' => $this->finding->code, 'title' => $this->finding->title, 'severity' => $this->finding->severity])`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', GovFinding::class`
- **Service / Action Calls**: `$this->findings->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/governance/findings/{id}`

- **Route Name**: `api.v1.governance.findings.show`
- **Action**: `Modules\Governance\Http\Controllers\FindingController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Governance\Http\Resources\FindingResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `audit_id`: `$this->audit_id`
  - `control_id`: `$this->control_id`
  - `risk_id`: `$this->risk_id`
  - `source`: `$this->source`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `severity`: `$this->severity`
  - `recommendation`: `$this->recommendation`
  - `owner_id`: `$this->owner_id`
  - `owner`: `$members->reference($this->owner_id)`
  - `status`: `$this->status`
  - `accepted_reason`: `$this->accepted_reason`
  - `accepted_at`: `$this->accepted_at?->toIso8601String()`
  - `accepted_by`: `$members->reference($this->accepted_by)`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `closed_by`: `$members->reference($this->closed_by)`
  - `closure_notes`: `$this->closure_notes`
  - `actions_count`: `$this->whenCounted('actions')`
  - `actions`: `$this->whenLoaded('actions', fn() => ActionResource::collection($this->actions)->resolve($request))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Governance\Http\Resources\ActionResource`**:
    - `id`: `$this->id`
    - `finding_id`: `$this->finding_id`
    - `code`: `$this->code`
    - `title`: `$this->title`
    - `description`: `$this->description`
    - `owner_id`: `$this->owner_id`
    - `owner`: `$members->reference($this->owner_id)`
    - `due_date`: `$this->due_date->toDateString()`
    - `status`: `$this->status`
    - `is_overdue`: `$this->isOverdue()`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
    - `completed_by`: `$members->reference($this->completed_by)`
    - `completion_notes`: `$this->completion_notes`
    - `verified_at`: `$this->verified_at?->toIso8601String()`
    - `verified_by`: `$members->reference($this->verified_by)`
    - `verification_notes`: `$this->verification_notes`
    - `finding`: `$this->whenLoaded('finding', fn() => ['id' => $this->finding->id, 'code' => $this->finding->code, 'title' => $this->finding->title, 'severity' => $this->finding->severity])`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $finding`
- **Eager Loading (`with`/`load`)**: `['actions' => static fn($query) => $query->orderBy('due_date')->orderBy('code')]`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/governance/findings/{id}`

- **Route Name**: `api.v1.governance.findings.update`
- **Action**: `Modules\Governance\Http\Controllers\FindingController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Governance\Http\Requests\FindingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `source`: `[$presence, Rule::in(GovFinding::Sources)]`
    - `audit_id`: `['nullable', 'uuid', 'required_if:source,audit', $this->tenantOwns('gov_audits')]`
    - `control_id`: `['nullable', 'uuid', 'required_if:source,control_test', $this->tenantOwns('gov_controls')]`
    - `risk_id`: `['nullable', 'uuid', $this->tenantOwns('gov_risks')]`
    - `title`: `[$presence, 'string', 'max:190']`
    - `description`: `['nullable', 'string', 'max:4000']`
    - `severity`: `[$presence, Rule::in(GovFinding::Severities)]`
    - `recommendation`: `['nullable', 'string', 'max:4000']`
    - `owner_id`: `['nullable', 'uuid', $this->tenantMember()]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Governance\Http\Resources\FindingResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `audit_id`: `$this->audit_id`
  - `control_id`: `$this->control_id`
  - `risk_id`: `$this->risk_id`
  - `source`: `$this->source`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `severity`: `$this->severity`
  - `recommendation`: `$this->recommendation`
  - `owner_id`: `$this->owner_id`
  - `owner`: `$members->reference($this->owner_id)`
  - `status`: `$this->status`
  - `accepted_reason`: `$this->accepted_reason`
  - `accepted_at`: `$this->accepted_at?->toIso8601String()`
  - `accepted_by`: `$members->reference($this->accepted_by)`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `closed_by`: `$members->reference($this->closed_by)`
  - `closure_notes`: `$this->closure_notes`
  - `actions_count`: `$this->whenCounted('actions')`
  - `actions`: `$this->whenLoaded('actions', fn() => ActionResource::collection($this->actions)->resolve($request))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Governance\Http\Resources\ActionResource`**:
    - `id`: `$this->id`
    - `finding_id`: `$this->finding_id`
    - `code`: `$this->code`
    - `title`: `$this->title`
    - `description`: `$this->description`
    - `owner_id`: `$this->owner_id`
    - `owner`: `$members->reference($this->owner_id)`
    - `due_date`: `$this->due_date->toDateString()`
    - `status`: `$this->status`
    - `is_overdue`: `$this->isOverdue()`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
    - `completed_by`: `$members->reference($this->completed_by)`
    - `completion_notes`: `$this->completion_notes`
    - `verified_at`: `$this->verified_at?->toIso8601String()`
    - `verified_by`: `$members->reference($this->verified_by)`
    - `verification_notes`: `$this->verification_notes`
    - `finding`: `$this->whenLoaded('finding', fn() => ['id' => $this->finding->id, 'code' => $this->finding->code, 'title' => $this->finding->title, 'severity' => $this->finding->severity])`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $finding`
- **Service / Action Calls**: `$this->findings->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/governance/findings/{id}/actions`

- **Route Name**: `api.v1.governance.findings.actions.store`
- **Action**: `Modules\Governance\Http\Controllers\FindingController@storeAction`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Governance\Http\Requests\ActionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `[$presence, 'string', 'max:190']`
    - `description`: `['nullable', 'string', 'max:4000']`
    - `owner_id`: `[$presence, 'uuid', $this->tenantMember()]`
    - `due_date`: `[$presence, 'date_format:Y-m-d', 'after_or_equal:today']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Governance\Http\Resources\ActionResource`
  - `id`: `$this->id`
  - `finding_id`: `$this->finding_id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `owner_id`: `$this->owner_id`
  - `owner`: `$members->reference($this->owner_id)`
  - `due_date`: `$this->due_date->toDateString()`
  - `status`: `$this->status`
  - `is_overdue`: `$this->isOverdue()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `completed_by`: `$members->reference($this->completed_by)`
  - `completion_notes`: `$this->completion_notes`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `verified_by`: `$members->reference($this->verified_by)`
  - `verification_notes`: `$this->verification_notes`
  - `finding`: `$this->whenLoaded('finding', fn() => ['id' => $this->finding->id, 'code' => $this->finding->code, 'title' => $this->finding->title, 'severity' => $this->finding->severity])`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $finding`
- **Service / Action Calls**: `$this->actions->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/governance/findings/{id}/transition`

- **Route Name**: `api.v1.governance.findings.transition`
- **Action**: `Modules\Governance\Http\Controllers\FindingController@transition`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Governance\Http\Requests\TransitionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['required', 'string', 'max:30']`
    - `notes`: `['nullable', 'string', 'max:4000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Governance\Http\Resources\FindingResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `audit_id`: `$this->audit_id`
  - `control_id`: `$this->control_id`
  - `risk_id`: `$this->risk_id`
  - `source`: `$this->source`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `severity`: `$this->severity`
  - `recommendation`: `$this->recommendation`
  - `owner_id`: `$this->owner_id`
  - `owner`: `$members->reference($this->owner_id)`
  - `status`: `$this->status`
  - `accepted_reason`: `$this->accepted_reason`
  - `accepted_at`: `$this->accepted_at?->toIso8601String()`
  - `accepted_by`: `$members->reference($this->accepted_by)`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `closed_by`: `$members->reference($this->closed_by)`
  - `closure_notes`: `$this->closure_notes`
  - `actions_count`: `$this->whenCounted('actions')`
  - `actions`: `$this->whenLoaded('actions', fn() => ActionResource::collection($this->actions)->resolve($request))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Governance\Http\Resources\ActionResource`**:
    - `id`: `$this->id`
    - `finding_id`: `$this->finding_id`
    - `code`: `$this->code`
    - `title`: `$this->title`
    - `description`: `$this->description`
    - `owner_id`: `$this->owner_id`
    - `owner`: `$members->reference($this->owner_id)`
    - `due_date`: `$this->due_date->toDateString()`
    - `status`: `$this->status`
    - `is_overdue`: `$this->isOverdue()`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
    - `completed_by`: `$members->reference($this->completed_by)`
    - `completion_notes`: `$this->completion_notes`
    - `verified_at`: `$this->verified_at?->toIso8601String()`
    - `verified_by`: `$members->reference($this->verified_by)`
    - `verification_notes`: `$this->verification_notes`
    - `finding`: `$this->whenLoaded('finding', fn() => ['id' => $this->finding->id, 'code' => $this->finding->code, 'title' => $this->finding->title, 'severity' => $this->finding->severity])`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $finding`; `'approve', $finding`
- **Service / Action Calls**: `$this->findings->transition()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($to === 'risk_accepted' || $to === 'closed' && in_array($finding->severity, ['high', 'critical'], true))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/governance/members`

- **Route Name**: `api.v1.governance.members`
- **Action**: `Modules\Governance\Http\Controllers\DashboardController@members`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $members->all()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', GovRisk::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/governance/obligations`

- **Route Name**: `api.v1.governance.obligations.index`
- **Action**: `Modules\Governance\Http\Controllers\ObligationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `framework`
  - `jurisdiction`
  - `status`
  - `owner_id`
  - `overdue`
  - `due_within_days`
  - `search`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Governance\Http\Resources\ObligationResource`
  - `id`: `$this->id`
  - `template_key`: `$this->template_key`
  - `framework`: `$this->framework`
  - `jurisdiction`: `$this->jurisdiction`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `legal_reference`: `$this->legal_reference`
  - `recurrence`: `$this->recurrence`
  - `due_date`: `$this->due_date->toDateString()`
  - `reminder_days`: `$this->reminder_days`
  - `owner_id`: `$this->owner_id`
  - `owner`: `$members->reference($this->owner_id)`
  - `status`: `$this->status`
  - `is_overdue`: `$this->isOverdue()`
  - `is_due_soon`: `$this->isDueSoon()`
  - `last_completed_at`: `$this->last_completed_at?->toDateString()`
  - `last_completed_by`: `$members->reference($this->last_completed_by)`
  - `evidence_document_id`: `$this->evidence_document_id`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', GovObligation::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/governance/obligations`

- **Route Name**: `api.v1.governance.obligations.store`
- **Action**: `Modules\Governance\Http\Controllers\ObligationController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Governance\Http\Requests\ObligationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `framework`: `[$presence, Rule::in(GovObligation::Frameworks)]`
    - `jurisdiction`: `[$presence, Rule::in(GovObligation::Jurisdictions)]`
    - `title`: `[$presence, 'string', 'max:190']`
    - `description`: `['nullable', 'string', 'max:4000']`
    - `legal_reference`: `['nullable', 'string', 'max:190']`
    - `recurrence`: `[$presence, Rule::in(GovObligation::Recurrences)]`
    - `due_date`: `[$presence, 'date_format:Y-m-d']`
    - `reminder_days`: `['nullable', 'integer', 'between:0,365']`
    - `owner_id`: `['nullable', 'uuid', $this->tenantMember()]`
    - `evidence_document_id`: `['nullable', 'uuid', Rule::exists('dms_documents', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->whereNull('deleted_at'))]`
    - `notes`: `['nullable', 'string', 'max:4000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Governance\Http\Resources\ObligationResource`
  - `id`: `$this->id`
  - `template_key`: `$this->template_key`
  - `framework`: `$this->framework`
  - `jurisdiction`: `$this->jurisdiction`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `legal_reference`: `$this->legal_reference`
  - `recurrence`: `$this->recurrence`
  - `due_date`: `$this->due_date->toDateString()`
  - `reminder_days`: `$this->reminder_days`
  - `owner_id`: `$this->owner_id`
  - `owner`: `$members->reference($this->owner_id)`
  - `status`: `$this->status`
  - `is_overdue`: `$this->isOverdue()`
  - `is_due_soon`: `$this->isDueSoon()`
  - `last_completed_at`: `$this->last_completed_at?->toDateString()`
  - `last_completed_by`: `$members->reference($this->last_completed_by)`
  - `evidence_document_id`: `$this->evidence_document_id`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', GovObligation::class`
- **Service / Action Calls**: `$this->obligations->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/governance/obligations/seed-templates`

- **Route Name**: `api.v1.governance.obligations.seed-templates`
- **Action**: `Modules\Governance\Http\Controllers\ObligationController@seedTemplates`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Governance\Http\Requests\SeedObligationTemplatesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `frameworks`: `['required', 'array', 'min:1']`
    - `frameworks.*`: `['distinct', Rule::in(array_diff(GovObligation::Frameworks, ['other']))]`
    - `first_due_date`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:today']`
    - `owner_id`: `['nullable', 'uuid', $this->tenantMember()]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->obligations->seedTemplates($this->tenantId(), array_values($validated['frameworks']), $validated['first_due_date'] ?? null, $validated['owner_id'] ?? null)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', GovObligation::class`
- **Service / Action Calls**: `$this->obligations->seedTemplates()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/governance/obligations/templates`

- **Route Name**: `api.v1.governance.obligations.templates`
- **Action**: `Modules\Governance\Http\Controllers\ObligationController@templates`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => array_map(static fn(array $template): array => $template + ['already_seeded' => in_array($template['key'], $existing, true)], ComplianceTemplates::all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', GovObligation::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/governance/obligations/{id}`

- **Route Name**: `api.v1.governance.obligations.show`
- **Action**: `Modules\Governance\Http\Controllers\ObligationController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Governance\Http\Resources\ObligationResource`
  - `id`: `$this->id`
  - `template_key`: `$this->template_key`
  - `framework`: `$this->framework`
  - `jurisdiction`: `$this->jurisdiction`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `legal_reference`: `$this->legal_reference`
  - `recurrence`: `$this->recurrence`
  - `due_date`: `$this->due_date->toDateString()`
  - `reminder_days`: `$this->reminder_days`
  - `owner_id`: `$this->owner_id`
  - `owner`: `$members->reference($this->owner_id)`
  - `status`: `$this->status`
  - `is_overdue`: `$this->isOverdue()`
  - `is_due_soon`: `$this->isDueSoon()`
  - `last_completed_at`: `$this->last_completed_at?->toDateString()`
  - `last_completed_by`: `$members->reference($this->last_completed_by)`
  - `evidence_document_id`: `$this->evidence_document_id`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $obligation`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/governance/obligations/{id}`

- **Route Name**: `api.v1.governance.obligations.update`
- **Action**: `Modules\Governance\Http\Controllers\ObligationController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Governance\Http\Requests\ObligationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `framework`: `[$presence, Rule::in(GovObligation::Frameworks)]`
    - `jurisdiction`: `[$presence, Rule::in(GovObligation::Jurisdictions)]`
    - `title`: `[$presence, 'string', 'max:190']`
    - `description`: `['nullable', 'string', 'max:4000']`
    - `legal_reference`: `['nullable', 'string', 'max:190']`
    - `recurrence`: `[$presence, Rule::in(GovObligation::Recurrences)]`
    - `due_date`: `[$presence, 'date_format:Y-m-d']`
    - `reminder_days`: `['nullable', 'integer', 'between:0,365']`
    - `owner_id`: `['nullable', 'uuid', $this->tenantMember()]`
    - `evidence_document_id`: `['nullable', 'uuid', Rule::exists('dms_documents', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->whereNull('deleted_at'))]`
    - `notes`: `['nullable', 'string', 'max:4000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Governance\Http\Resources\ObligationResource`
  - `id`: `$this->id`
  - `template_key`: `$this->template_key`
  - `framework`: `$this->framework`
  - `jurisdiction`: `$this->jurisdiction`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `legal_reference`: `$this->legal_reference`
  - `recurrence`: `$this->recurrence`
  - `due_date`: `$this->due_date->toDateString()`
  - `reminder_days`: `$this->reminder_days`
  - `owner_id`: `$this->owner_id`
  - `owner`: `$members->reference($this->owner_id)`
  - `status`: `$this->status`
  - `is_overdue`: `$this->isOverdue()`
  - `is_due_soon`: `$this->isDueSoon()`
  - `last_completed_at`: `$this->last_completed_at?->toDateString()`
  - `last_completed_by`: `$members->reference($this->last_completed_by)`
  - `evidence_document_id`: `$this->evidence_document_id`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $obligation`
- **Service / Action Calls**: `$this->obligations->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/governance/obligations/{id}/complete`

- **Route Name**: `api.v1.governance.obligations.complete`
- **Action**: `Modules\Governance\Http\Controllers\ObligationController@complete`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Governance\Http\Requests\ObligationCompleteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `completed_on`: `['nullable', 'date_format:Y-m-d', 'before_or_equal:today']`
    - `evidence_document_id`: `['nullable', 'uuid', Rule::exists('dms_documents', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->whereNull('deleted_at'))]`
    - `notes`: `['nullable', 'string', 'max:4000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Governance\Http\Resources\ObligationResource`
  - `id`: `$this->id`
  - `template_key`: `$this->template_key`
  - `framework`: `$this->framework`
  - `jurisdiction`: `$this->jurisdiction`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `legal_reference`: `$this->legal_reference`
  - `recurrence`: `$this->recurrence`
  - `due_date`: `$this->due_date->toDateString()`
  - `reminder_days`: `$this->reminder_days`
  - `owner_id`: `$this->owner_id`
  - `owner`: `$members->reference($this->owner_id)`
  - `status`: `$this->status`
  - `is_overdue`: `$this->isOverdue()`
  - `is_due_soon`: `$this->isDueSoon()`
  - `last_completed_at`: `$this->last_completed_at?->toDateString()`
  - `last_completed_by`: `$members->reference($this->last_completed_by)`
  - `evidence_document_id`: `$this->evidence_document_id`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'progress', $obligation`
- **Service / Action Calls**: `$this->obligations->complete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/governance/obligations/{id}/transition`

- **Route Name**: `api.v1.governance.obligations.transition`
- **Action**: `Modules\Governance\Http\Controllers\ObligationController@transition`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Governance\Http\Requests\TransitionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['required', 'string', 'max:30']`
    - `notes`: `['nullable', 'string', 'max:4000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Governance\Http\Resources\ObligationResource`
  - `id`: `$this->id`
  - `template_key`: `$this->template_key`
  - `framework`: `$this->framework`
  - `jurisdiction`: `$this->jurisdiction`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `legal_reference`: `$this->legal_reference`
  - `recurrence`: `$this->recurrence`
  - `due_date`: `$this->due_date->toDateString()`
  - `reminder_days`: `$this->reminder_days`
  - `owner_id`: `$this->owner_id`
  - `owner`: `$members->reference($this->owner_id)`
  - `status`: `$this->status`
  - `is_overdue`: `$this->isOverdue()`
  - `is_due_soon`: `$this->isDueSoon()`
  - `last_completed_at`: `$this->last_completed_at?->toDateString()`
  - `last_completed_by`: `$members->reference($this->last_completed_by)`
  - `evidence_document_id`: `$this->evidence_document_id`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $obligation`
- **Service / Action Calls**: `$this->obligations->transition()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/governance/risks`

- **Route Name**: `api.v1.governance.risks.index`
- **Action**: `Modules\Governance\Http\Controllers\RiskController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`
  - `category`
  - `owner_id`
  - `rating`
  - `review_overdue`
  - `search`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Governance\Http\Resources\RiskResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `category`: `$this->category`
  - `likelihood`: `$this->likelihood`
  - `impact`: `$this->impact`
  - `inherent_score`: `$this->inherent_score`
  - `inherent_rating`: `GovRisk::ratingOf($this->inherent_score)`
  - `residual_likelihood`: `$this->residual_likelihood`
  - `residual_impact`: `$this->residual_impact`
  - `residual_score`: `$this->residual_score`
  - `residual_rating`: `$this->residual_score === null ? null : GovRisk::ratingOf($this->residual_score)`
  - `treatment`: `$this->treatment`
  - `treatment_notes`: `$this->treatment_notes`
  - `owner_id`: `$this->owner_id`
  - `owner`: `app(GovernanceMembers::class)->reference($this->owner_id)`
  - `status`: `$this->status`
  - `next_review_date`: `$this->next_review_date?->toDateString()`
  - `is_review_overdue`: `$this->isReviewOverdue()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `controls`: `$this->whenLoaded('controls', fn() => ControlResource::collection($this->controls)->resolve($request))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Governance\Http\Resources\ControlResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `title`: `$this->title`
    - `description`: `$this->description`
    - `control_type`: `$this->control_type`
    - `frequency`: `$this->frequency`
    - `framework_reference`: `$this->framework_reference`
    - `owner_id`: `$this->owner_id`
    - `owner`: `app(GovernanceMembers::class)->reference($this->owner_id)`
    - `status`: `$this->status`
    - `last_tested_at`: `$this->last_tested_at?->toDateString()`
    - `last_test_result`: `$this->last_test_result`
    - `next_test_due_date`: `$this->next_test_due_date?->toDateString()`
    - `is_test_overdue`: `$this->isTestOverdue()`
    - `risk_ids`: `$this->whenLoaded('risks', fn() => $this->risks->pluck('id')->values()->all())`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', GovRisk::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/governance/risks`

- **Route Name**: `api.v1.governance.risks.store`
- **Action**: `Modules\Governance\Http\Controllers\RiskController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Governance\Http\Requests\RiskRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `[$presence, 'string', 'max:190']`
    - `description`: `['nullable', 'string', 'max:4000']`
    - `category`: `[$presence, Rule::in(GovRisk::Categories)]`
    - `likelihood`: `[$presence, 'integer', 'between:1,5']`
    - `impact`: `[$presence, 'integer', 'between:1,5']`
    - `residual_likelihood`: `['nullable', 'integer', 'between:1,5', 'required_with:residual_impact']`
    - `residual_impact`: `['nullable', 'integer', 'between:1,5', 'required_with:residual_likelihood']`
    - `treatment`: `['nullable', Rule::in(GovRisk::Treatments)]`
    - `treatment_notes`: `['nullable', 'string', 'max:4000']`
    - `owner_id`: `['nullable', 'uuid', $this->tenantMember()]`
    - `next_review_date`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Governance\Http\Resources\RiskResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `category`: `$this->category`
  - `likelihood`: `$this->likelihood`
  - `impact`: `$this->impact`
  - `inherent_score`: `$this->inherent_score`
  - `inherent_rating`: `GovRisk::ratingOf($this->inherent_score)`
  - `residual_likelihood`: `$this->residual_likelihood`
  - `residual_impact`: `$this->residual_impact`
  - `residual_score`: `$this->residual_score`
  - `residual_rating`: `$this->residual_score === null ? null : GovRisk::ratingOf($this->residual_score)`
  - `treatment`: `$this->treatment`
  - `treatment_notes`: `$this->treatment_notes`
  - `owner_id`: `$this->owner_id`
  - `owner`: `app(GovernanceMembers::class)->reference($this->owner_id)`
  - `status`: `$this->status`
  - `next_review_date`: `$this->next_review_date?->toDateString()`
  - `is_review_overdue`: `$this->isReviewOverdue()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `controls`: `$this->whenLoaded('controls', fn() => ControlResource::collection($this->controls)->resolve($request))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Governance\Http\Resources\ControlResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `title`: `$this->title`
    - `description`: `$this->description`
    - `control_type`: `$this->control_type`
    - `frequency`: `$this->frequency`
    - `framework_reference`: `$this->framework_reference`
    - `owner_id`: `$this->owner_id`
    - `owner`: `app(GovernanceMembers::class)->reference($this->owner_id)`
    - `status`: `$this->status`
    - `last_tested_at`: `$this->last_tested_at?->toDateString()`
    - `last_test_result`: `$this->last_test_result`
    - `next_test_due_date`: `$this->next_test_due_date?->toDateString()`
    - `is_test_overdue`: `$this->isTestOverdue()`
    - `risk_ids`: `$this->whenLoaded('risks', fn() => $this->risks->pluck('id')->values()->all())`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', GovRisk::class`
- **Service / Action Calls**: `$this->risks->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/governance/risks/{id}`

- **Route Name**: `api.v1.governance.risks.show`
- **Action**: `Modules\Governance\Http\Controllers\RiskController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Governance\Http\Resources\RiskResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `category`: `$this->category`
  - `likelihood`: `$this->likelihood`
  - `impact`: `$this->impact`
  - `inherent_score`: `$this->inherent_score`
  - `inherent_rating`: `GovRisk::ratingOf($this->inherent_score)`
  - `residual_likelihood`: `$this->residual_likelihood`
  - `residual_impact`: `$this->residual_impact`
  - `residual_score`: `$this->residual_score`
  - `residual_rating`: `$this->residual_score === null ? null : GovRisk::ratingOf($this->residual_score)`
  - `treatment`: `$this->treatment`
  - `treatment_notes`: `$this->treatment_notes`
  - `owner_id`: `$this->owner_id`
  - `owner`: `app(GovernanceMembers::class)->reference($this->owner_id)`
  - `status`: `$this->status`
  - `next_review_date`: `$this->next_review_date?->toDateString()`
  - `is_review_overdue`: `$this->isReviewOverdue()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `controls`: `$this->whenLoaded('controls', fn() => ControlResource::collection($this->controls)->resolve($request))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Governance\Http\Resources\ControlResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `title`: `$this->title`
    - `description`: `$this->description`
    - `control_type`: `$this->control_type`
    - `frequency`: `$this->frequency`
    - `framework_reference`: `$this->framework_reference`
    - `owner_id`: `$this->owner_id`
    - `owner`: `app(GovernanceMembers::class)->reference($this->owner_id)`
    - `status`: `$this->status`
    - `last_tested_at`: `$this->last_tested_at?->toDateString()`
    - `last_test_result`: `$this->last_test_result`
    - `next_test_due_date`: `$this->next_test_due_date?->toDateString()`
    - `is_test_overdue`: `$this->isTestOverdue()`
    - `risk_ids`: `$this->whenLoaded('risks', fn() => $this->risks->pluck('id')->values()->all())`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $risk`
- **Eager Loading (`with`/`load`)**: `'controls'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/governance/risks/{id}`

- **Route Name**: `api.v1.governance.risks.update`
- **Action**: `Modules\Governance\Http\Controllers\RiskController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Governance\Http\Requests\RiskRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `[$presence, 'string', 'max:190']`
    - `description`: `['nullable', 'string', 'max:4000']`
    - `category`: `[$presence, Rule::in(GovRisk::Categories)]`
    - `likelihood`: `[$presence, 'integer', 'between:1,5']`
    - `impact`: `[$presence, 'integer', 'between:1,5']`
    - `residual_likelihood`: `['nullable', 'integer', 'between:1,5', 'required_with:residual_impact']`
    - `residual_impact`: `['nullable', 'integer', 'between:1,5', 'required_with:residual_likelihood']`
    - `treatment`: `['nullable', Rule::in(GovRisk::Treatments)]`
    - `treatment_notes`: `['nullable', 'string', 'max:4000']`
    - `owner_id`: `['nullable', 'uuid', $this->tenantMember()]`
    - `next_review_date`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Governance\Http\Resources\RiskResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `category`: `$this->category`
  - `likelihood`: `$this->likelihood`
  - `impact`: `$this->impact`
  - `inherent_score`: `$this->inherent_score`
  - `inherent_rating`: `GovRisk::ratingOf($this->inherent_score)`
  - `residual_likelihood`: `$this->residual_likelihood`
  - `residual_impact`: `$this->residual_impact`
  - `residual_score`: `$this->residual_score`
  - `residual_rating`: `$this->residual_score === null ? null : GovRisk::ratingOf($this->residual_score)`
  - `treatment`: `$this->treatment`
  - `treatment_notes`: `$this->treatment_notes`
  - `owner_id`: `$this->owner_id`
  - `owner`: `app(GovernanceMembers::class)->reference($this->owner_id)`
  - `status`: `$this->status`
  - `next_review_date`: `$this->next_review_date?->toDateString()`
  - `is_review_overdue`: `$this->isReviewOverdue()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `controls`: `$this->whenLoaded('controls', fn() => ControlResource::collection($this->controls)->resolve($request))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Governance\Http\Resources\ControlResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `title`: `$this->title`
    - `description`: `$this->description`
    - `control_type`: `$this->control_type`
    - `frequency`: `$this->frequency`
    - `framework_reference`: `$this->framework_reference`
    - `owner_id`: `$this->owner_id`
    - `owner`: `app(GovernanceMembers::class)->reference($this->owner_id)`
    - `status`: `$this->status`
    - `last_tested_at`: `$this->last_tested_at?->toDateString()`
    - `last_test_result`: `$this->last_test_result`
    - `next_test_due_date`: `$this->next_test_due_date?->toDateString()`
    - `is_test_overdue`: `$this->isTestOverdue()`
    - `risk_ids`: `$this->whenLoaded('risks', fn() => $this->risks->pluck('id')->values()->all())`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $risk`
- **Service / Action Calls**: `$this->risks->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/governance/risks/{id}`

- **Route Name**: `api.v1.governance.risks.destroy`
- **Action**: `Modules\Governance\Http\Controllers\RiskController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $risk`
- **Service / Action Calls**: `$this->risks->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `PUT /api/v1/governance/risks/{id}/controls`

- **Route Name**: `api.v1.governance.risks.controls`
- **Action**: `Modules\Governance\Http\Controllers\RiskController@syncControls`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Governance\Http\Requests\RiskControlsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `control_ids`: `['present', 'array', 'max:100']`
    - `control_ids.*`: `['uuid', 'distinct', $this->tenantOwns('gov_controls')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Governance\Http\Resources\RiskResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `category`: `$this->category`
  - `likelihood`: `$this->likelihood`
  - `impact`: `$this->impact`
  - `inherent_score`: `$this->inherent_score`
  - `inherent_rating`: `GovRisk::ratingOf($this->inherent_score)`
  - `residual_likelihood`: `$this->residual_likelihood`
  - `residual_impact`: `$this->residual_impact`
  - `residual_score`: `$this->residual_score`
  - `residual_rating`: `$this->residual_score === null ? null : GovRisk::ratingOf($this->residual_score)`
  - `treatment`: `$this->treatment`
  - `treatment_notes`: `$this->treatment_notes`
  - `owner_id`: `$this->owner_id`
  - `owner`: `app(GovernanceMembers::class)->reference($this->owner_id)`
  - `status`: `$this->status`
  - `next_review_date`: `$this->next_review_date?->toDateString()`
  - `is_review_overdue`: `$this->isReviewOverdue()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `controls`: `$this->whenLoaded('controls', fn() => ControlResource::collection($this->controls)->resolve($request))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Governance\Http\Resources\ControlResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `title`: `$this->title`
    - `description`: `$this->description`
    - `control_type`: `$this->control_type`
    - `frequency`: `$this->frequency`
    - `framework_reference`: `$this->framework_reference`
    - `owner_id`: `$this->owner_id`
    - `owner`: `app(GovernanceMembers::class)->reference($this->owner_id)`
    - `status`: `$this->status`
    - `last_tested_at`: `$this->last_tested_at?->toDateString()`
    - `last_test_result`: `$this->last_test_result`
    - `next_test_due_date`: `$this->next_test_due_date?->toDateString()`
    - `is_test_overdue`: `$this->isTestOverdue()`
    - `risk_ids`: `$this->whenLoaded('risks', fn() => $this->risks->pluck('id')->values()->all())`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $risk`
- **Eager Loading (`with`/`load`)**: `'controls'`
- **Service / Action Calls**: `$this->risks->syncControls()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/governance/risks/{id}/transition`

- **Route Name**: `api.v1.governance.risks.transition`
- **Action**: `Modules\Governance\Http\Controllers\RiskController@transition`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Governance\Http\Requests\TransitionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['required', 'string', 'max:30']`
    - `notes`: `['nullable', 'string', 'max:4000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Governance\Http\Resources\RiskResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `category`: `$this->category`
  - `likelihood`: `$this->likelihood`
  - `impact`: `$this->impact`
  - `inherent_score`: `$this->inherent_score`
  - `inherent_rating`: `GovRisk::ratingOf($this->inherent_score)`
  - `residual_likelihood`: `$this->residual_likelihood`
  - `residual_impact`: `$this->residual_impact`
  - `residual_score`: `$this->residual_score`
  - `residual_rating`: `$this->residual_score === null ? null : GovRisk::ratingOf($this->residual_score)`
  - `treatment`: `$this->treatment`
  - `treatment_notes`: `$this->treatment_notes`
  - `owner_id`: `$this->owner_id`
  - `owner`: `app(GovernanceMembers::class)->reference($this->owner_id)`
  - `status`: `$this->status`
  - `next_review_date`: `$this->next_review_date?->toDateString()`
  - `is_review_overdue`: `$this->isReviewOverdue()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `controls`: `$this->whenLoaded('controls', fn() => ControlResource::collection($this->controls)->resolve($request))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Governance\Http\Resources\ControlResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `title`: `$this->title`
    - `description`: `$this->description`
    - `control_type`: `$this->control_type`
    - `frequency`: `$this->frequency`
    - `framework_reference`: `$this->framework_reference`
    - `owner_id`: `$this->owner_id`
    - `owner`: `app(GovernanceMembers::class)->reference($this->owner_id)`
    - `status`: `$this->status`
    - `last_tested_at`: `$this->last_tested_at?->toDateString()`
    - `last_test_result`: `$this->last_test_result`
    - `next_test_due_date`: `$this->next_test_due_date?->toDateString()`
    - `is_test_overdue`: `$this->isTestOverdue()`
    - `risk_ids`: `$this->whenLoaded('risks', fn() => $this->risks->pluck('id')->values()->all())`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $risk`; `'approve', $risk`
- **Service / Action Calls**: `$this->risks->transition()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($to === 'accepted')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/governance/sod/check`

- **Route Name**: `api.v1.governance.sod.check`
- **Action**: `Modules\Governance\Http\Controllers\SegregationOfDutiesController@check`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `user_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Governance\Http\Requests\SodCheckRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `role`: `['required', 'string', 'max:50']`
    - `permissions`: `['sometimes', 'array', 'max:100']`
    - `permissions.*`: `['string', 'max:120']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => ['blocked' => collect($conflicts)->contains(static fn(array $conflict): bool => $conflict['severity'] === 'block' && !$conflict['excepted']), 'conflicts' => $conflicts]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', GovSodRule::class`
- **Service / Action Calls**: `$this->sod->activeException()`, `$this->sod->conflictsOf()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/governance/sod/document-rules`

- **Route Name**: `api.v1.governance.sod.document-rules.index`
- **Action**: `Modules\Governance\Http\Controllers\SodDocumentRuleController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Governance\Http\Resources\SodDocumentRuleResource`
  - `document_type`: `$this->resource['document_type']`
  - `severity`: `$this->resource['severity']`
  - `is_active`: `$this->resource['is_active']`
  - `configured`: `$this->resource['configured']`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', GovSodRule::class`
- **Service / Action Calls**: `$this->documents->rulesOf()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/governance/sod/document-rules/{documentType}`

- **Route Name**: `api.v1.governance.sod.document-rules.update`
- **Action**: `Modules\Governance\Http\Controllers\SodDocumentRuleController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: `documentType`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Governance\Http\Requests\SodDocumentRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `severity`: `['required', Rule::in(GovSodDocumentRule::Severities)]`
    - `is_active`: `['required', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Governance\Http\Resources\SodDocumentRuleResource`
  - `document_type`: `$this->resource['document_type']`
  - `severity`: `$this->resource['severity']`
  - `is_active`: `$this->resource['is_active']`
  - `configured`: `$this->resource['configured']`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', GovSodRule::class`
- **Service / Action Calls**: `$this->documents->configure()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/governance/sod/exceptions`

- **Route Name**: `api.v1.governance.sod.exceptions.index`
- **Action**: `Modules\Governance\Http\Controllers\SegregationOfDutiesController@exceptions`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `user_id`
  - `rule_id`
  - `active`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Governance\Http\Resources\SodExceptionResource`
  - `id`: `$this->id`
  - `rule_id`: `$this->rule_id`
  - `rule_code`: `$this->whenLoaded('rule', fn() => $this->rule->code)`
  - `user_id`: `$this->user_id`
  - `user`: `app(GovernanceMembers::class)->reference($this->user_id)`
  - `justification`: `$this->justification`
  - `approved_by`: `$this->approved_by`
  - `approver`: `app(GovernanceMembers::class)->reference($this->approved_by)`
  - `expires_at`: `$this->expires_at->toDateString()`
  - `status`: `$this->isActive() ? 'active' : ($this->status === 'revoked' ? 'revoked' : 'expired')`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', GovSodRule::class`
- **Eager Loading (`with`/`load`)**: `'rule'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/governance/sod/exceptions`

- **Route Name**: `api.v1.governance.sod.exceptions.store`
- **Action**: `Modules\Governance\Http\Controllers\SegregationOfDutiesController@storeException`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Governance\Http\Requests\SodExceptionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `rule_id`: `['required', 'uuid', $this->tenantOwns('gov_sod_rules')]`
    - `user_id`: `['required', 'uuid', $this->tenantMember()]`
    - `justification`: `['required', 'string', 'min:10', 'max:4000']`
    - `expires_at`: `['required', 'date_format:Y-m-d', 'after:today', 'before_or_equal:' . now()->addYear()->toDateString()]`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Governance\Http\Resources\SodExceptionResource`
  - `id`: `$this->id`
  - `rule_id`: `$this->rule_id`
  - `rule_code`: `$this->whenLoaded('rule', fn() => $this->rule->code)`
  - `user_id`: `$this->user_id`
  - `user`: `app(GovernanceMembers::class)->reference($this->user_id)`
  - `justification`: `$this->justification`
  - `approved_by`: `$this->approved_by`
  - `approver`: `app(GovernanceMembers::class)->reference($this->approved_by)`
  - `expires_at`: `$this->expires_at->toDateString()`
  - `status`: `$this->isActive() ? 'active' : ($this->status === 'revoked' ? 'revoked' : 'expired')`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', new GovSodException(['tenant_id' => $this->tenantId(`
- **Eager Loading (`with`/`load`)**: `'rule'`
- **Service / Action Calls**: `$this->sod->grantException()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/governance/sod/exceptions/{id}/revoke`

- **Route Name**: `api.v1.governance.sod.exceptions.revoke`
- **Action**: `Modules\Governance\Http\Controllers\SegregationOfDutiesController@revokeException`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Governance\Http\Resources\SodExceptionResource`
  - `id`: `$this->id`
  - `rule_id`: `$this->rule_id`
  - `rule_code`: `$this->whenLoaded('rule', fn() => $this->rule->code)`
  - `user_id`: `$this->user_id`
  - `user`: `app(GovernanceMembers::class)->reference($this->user_id)`
  - `justification`: `$this->justification`
  - `approved_by`: `$this->approved_by`
  - `approver`: `app(GovernanceMembers::class)->reference($this->approved_by)`
  - `expires_at`: `$this->expires_at->toDateString()`
  - `status`: `$this->isActive() ? 'active' : ($this->status === 'revoked' ? 'revoked' : 'expired')`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $exception`
- **Eager Loading (`with`/`load`)**: `'rule'`
- **Service / Action Calls**: `$this->sod->revokeException()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/governance/sod/rules`

- **Route Name**: `api.v1.governance.sod.rules.index`
- **Action**: `Modules\Governance\Http\Controllers\SegregationOfDutiesController@rules`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `severity`
  - `is_active`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Governance\Http\Resources\SodRuleResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `duties_a`: `$this->duties_a`
  - `duties_b`: `$this->duties_b`
  - `severity`: `$this->severity`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', GovSodRule::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/governance/sod/rules`

- **Route Name**: `api.v1.governance.sod.rules.store`
- **Action**: `Modules\Governance\Http\Controllers\SegregationOfDutiesController@storeRule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Governance\Http\Requests\SodRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `$this->isMethod('POST') ? ['required', 'string', 'max:30', 'regex:/^[A-Z0-9-]+$/'] : ['prohibited']`
    - `title`: `[$presence, 'string', 'max:190']`
    - `description`: `['nullable', 'string', 'max:4000']`
    - `duties_a`: `[$presence, 'array', 'min:1', 'max:20']`
    - `duties_a.*`: `['required', ...$duty]`
    - `duties_b`: `[$presence, 'array', 'min:1', 'max:20']`
    - `duties_b.*`: `['required', ...$duty]`
    - `severity`: `['sometimes', Rule::in(GovSodRule::Severities)]`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Governance\Http\Resources\SodRuleResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `duties_a`: `$this->duties_a`
  - `duties_b`: `$this->duties_b`
  - `severity`: `$this->severity`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', GovSodRule::class`
- **Service / Action Calls**: `$this->sod->createRule()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (GovSodRule::withTrashed()->where('tenant_id', $tenantId)->where('code', $data['code'])->exists())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/governance/sod/rules/seed-defaults`

- **Route Name**: `api.v1.governance.sod.rules.seed-defaults`
- **Action**: `Modules\Governance\Http\Controllers\SegregationOfDutiesController@seedDefaults`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->sod->seedDefaults($this->tenantId())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', GovSodRule::class`
- **Service / Action Calls**: `$this->sod->seedDefaults()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/governance/sod/rules/{id}`

- **Route Name**: `api.v1.governance.sod.rules.update`
- **Action**: `Modules\Governance\Http\Controllers\SegregationOfDutiesController@updateRule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Governance\Http\Requests\SodRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `$this->isMethod('POST') ? ['required', 'string', 'max:30', 'regex:/^[A-Z0-9-]+$/'] : ['prohibited']`
    - `title`: `[$presence, 'string', 'max:190']`
    - `description`: `['nullable', 'string', 'max:4000']`
    - `duties_a`: `[$presence, 'array', 'min:1', 'max:20']`
    - `duties_a.*`: `['required', ...$duty]`
    - `duties_b`: `[$presence, 'array', 'min:1', 'max:20']`
    - `duties_b.*`: `['required', ...$duty]`
    - `severity`: `['sometimes', Rule::in(GovSodRule::Severities)]`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Governance\Http\Resources\SodRuleResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `duties_a`: `$this->duties_a`
  - `duties_b`: `$this->duties_b`
  - `severity`: `$this->severity`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $rule`
- **Service / Action Calls**: `$this->sod->updateRule()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/governance/sod/rules/{id}`

- **Route Name**: `api.v1.governance.sod.rules.destroy`
- **Action**: `Modules\Governance\Http\Controllers\SegregationOfDutiesController@destroyRule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $rule`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/governance/sod/scan`

- **Route Name**: `api.v1.governance.sod.scan`
- **Action**: `Modules\Governance\Http\Controllers\SegregationOfDutiesController@scan`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:10,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->sod->scan($this->tenantId())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', GovSodRule::class`
- **Service / Action Calls**: `$this->sod->scan()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/governance/sod/violations`

- **Route Name**: `api.v1.governance.sod.violations.index`
- **Action**: `Modules\Governance\Http\Controllers\SegregationOfDutiesController@violations`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:governance`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`
  - `rule_id`
  - `user_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Governance\Http\Resources\SodViolationResource`
  - `id`: `$this->id`
  - `rule_id`: `$this->rule_id`
  - `rule_code`: `$this->whenLoaded('rule', fn() => $this->rule->code)`
  - `rule_title`: `$this->whenLoaded('rule', fn() => $this->rule->title)`
  - `severity`: `$this->whenLoaded('rule', fn() => $this->rule->severity)`
  - `user_id`: `$this->user_id`
  - `user`: `app(GovernanceMembers::class)->reference($this->user_id)`
  - `duty_a`: `$this->duty_a`
  - `duty_b`: `$this->duty_b`
  - `status`: `$this->status`
  - `exception_id`: `$this->exception_id`
  - `detected_at`: `$this->detected_at->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', GovSodRule::class`
- **Eager Loading (`with`/`load`)**: `'rule'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

