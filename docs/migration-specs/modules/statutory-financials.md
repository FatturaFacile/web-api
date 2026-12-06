# Modulo: STATUTORY FINANCIALS

Totale endpoint: **22**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/statutory-financials/dossiers` | `statutory-financials.dossiers.index` | `Modules\StatutoryFinancials\Http\Controllers\DossierController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statutory_financials` |
| `POST` | `/api/v1/statutory-financials/dossiers` | `statutory-financials.dossiers.store` | `Modules\StatutoryFinancials\Http\Controllers\DossierController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statutory_financials` |
| `GET|HEAD` | `/api/v1/statutory-financials/dossiers/{id}` | `statutory-financials.dossiers.show` | `Modules\StatutoryFinancials\Http\Controllers\DossierController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statutory_financials` |
| `PUT` | `/api/v1/statutory-financials/dossiers/{id}` | `statutory-financials.dossiers.update` | `Modules\StatutoryFinancials\Http\Controllers\DossierController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statutory_financials` |
| `DELETE` | `/api/v1/statutory-financials/dossiers/{id}` | `statutory-financials.dossiers.destroy` | `Modules\StatutoryFinancials\Http\Controllers\DossierController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statutory_financials` |
| `GET|HEAD` | `/api/v1/statutory-financials/dossiers/{id}/artifacts/{artifactId}/download` | `statutory-financials.package.download` | `Modules\StatutoryFinancials\Http\Controllers\PackageController@download` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statutory_financials` |
| `POST` | `/api/v1/statutory-financials/dossiers/{id}/artifacts/{artifactId}/verify` | `statutory-financials.package.verify` | `Modules\StatutoryFinancials\Http\Controllers\PackageController@verify` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statutory_financials` |
| `POST` | `/api/v1/statutory-financials/dossiers/{id}/cash-flow` | `statutory-financials.statements.cash-flow` | `Modules\StatutoryFinancials\Http\Controllers\StatementController@cashFlow` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statutory_financials` |
| `GET|HEAD` | `/api/v1/statutory-financials/dossiers/{id}/eligibility` | `statutory-financials.dossiers.eligibility` | `Modules\StatutoryFinancials\Http\Controllers\DossierController@eligibility` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statutory_financials` |
| `POST` | `/api/v1/statutory-financials/dossiers/{id}/generate` | `statutory-financials.statements.generate` | `Modules\StatutoryFinancials\Http\Controllers\StatementController@generate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statutory_financials` |
| `GET|HEAD` | `/api/v1/statutory-financials/dossiers/{id}/indicators` | `statutory-financials.indicators.show` | `Modules\StatutoryFinancials\Http\Controllers\IndicatorController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statutory_financials` |
| `POST` | `/api/v1/statutory-financials/dossiers/{id}/indicators` | `statutory-financials.indicators.compute` | `Modules\StatutoryFinancials\Http\Controllers\IndicatorController@compute` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statutory_financials` |
| `POST` | `/api/v1/statutory-financials/dossiers/{id}/indicators/simulate` | `statutory-financials.indicators.simulate` | `Modules\StatutoryFinancials\Http\Controllers\IndicatorController@simulate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statutory_financials` |
| `GET|HEAD` | `/api/v1/statutory-financials/dossiers/{id}/notes` | `statutory-financials.notes.show` | `Modules\StatutoryFinancials\Http\Controllers\NotesController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statutory_financials` |
| `PUT` | `/api/v1/statutory-financials/dossiers/{id}/notes` | `statutory-financials.notes.update` | `Modules\StatutoryFinancials\Http\Controllers\NotesController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statutory_financials` |
| `POST` | `/api/v1/statutory-financials/dossiers/{id}/notes/populate` | `statutory-financials.notes.populate` | `Modules\StatutoryFinancials\Http\Controllers\NotesController@populate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statutory_financials` |
| `GET|HEAD` | `/api/v1/statutory-financials/dossiers/{id}/package` | `statutory-financials.package.show` | `Modules\StatutoryFinancials\Http\Controllers\PackageController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statutory_financials` |
| `POST` | `/api/v1/statutory-financials/dossiers/{id}/pdfa` | `statutory-financials.package.pdfa` | `Modules\StatutoryFinancials\Http\Controllers\PackageController@generatePdfA` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statutory_financials` |
| `GET|HEAD` | `/api/v1/statutory-financials/dossiers/{id}/preview` | `statutory-financials.statements.preview` | `Modules\StatutoryFinancials\Http\Controllers\StatementController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statutory_financials` |
| `POST` | `/api/v1/statutory-financials/dossiers/{id}/transition` | `statutory-financials.dossiers.transition` | `Modules\StatutoryFinancials\Http\Controllers\DossierController@transition` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statutory_financials` |
| `POST` | `/api/v1/statutory-financials/dossiers/{id}/xbrl/export` | `statutory-financials.package.xbrl` | `Modules\StatutoryFinancials\Http\Controllers\PackageController@exportXbrl` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statutory_financials` |
| `GET|HEAD` | `/api/v1/statutory-financials/lookups` | `statutory-financials.lookups` | `Modules\StatutoryFinancials\Http\Controllers\LookupController@lookups` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statutory_financials` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/statutory-financials/dossiers`

- **Route Name**: `statutory-financials.dossiers.index`
- **Action**: `Modules\StatutoryFinancials\Http\Controllers\DossierController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statutory_financials`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `status`
  - `fiscal_year_id`
  - `standard`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\StatutoryFinancials\Http\Requests\ListDossiersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['sometimes', Rule::in(DossierStatus::values())]`
    - `fiscal_year_id`: `['sometimes', 'uuid']`
    - `standard`: `['sometimes', Rule::in(AccountingStandard::values())]`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`
    - `locale`: `['sometimes', Rule::in(['it', 'en', 'de', 'fr'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/statutory-financials/dossiers`

- **Route Name**: `statutory-financials.dossiers.store`
- **Action**: `Modules\StatutoryFinancials\Http\Controllers\DossierController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statutory_financials`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\StatutoryFinancials\Http\Requests\StoreDossierRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `fiscal_year_id`: `[$required, 'uuid']`
    - `comparative_prior_year_id`: `['sometimes', 'nullable', 'uuid']`
    - `title`: `['sometimes', 'nullable', 'string', 'max:160']`
    - `accounting_standard`: `[$required, Rule::in(AccountingStandard::values())]`
    - `rounding_to_unit_mode`: `['sometimes', Rule::in(RoundingMode::values())]`
    - `income_statement_method`: `['sometimes', Rule::in(IncomeStatementMethod::values())]`
    - `cash_flow_method`: `['sometimes', Rule::in(CashFlowMethod::values())]`
    - `locale`: `['sometimes', Rule::in(['it', 'en', 'de', 'fr'])]`
    - `currency`: `['sometimes', 'string', 'size:3']`
    - `share_capital`: `['sometimes', 'nullable', 'numeric', 'min:0']`
    - `options`: `['sometimes', 'nullable', 'array']`
    - `options.cogs_allocation`: `['sometimes', 'array']`
    - `options.cogs_allocation.personnel`: `['sometimes', 'numeric', 'min:0', 'max:100']`
    - `options.cogs_allocation.other_opex`: `['sometimes', 'numeric', 'min:0', 'max:100']`
    - `options.cogs_allocation.depr`: `['sometimes', 'numeric', 'min:0', 'max:100']`
    - `dividends`: `['sometimes', 'nullable', 'numeric', 'min:0']`
    - `other_reserves`: `['sometimes', 'nullable', 'numeric', 'min:0']`
    - `carried_forward`: `['sometimes', 'nullable', 'numeric']`
    - `hidden_reserves_config`: `['sometimes', 'nullable', 'array']`
    - `hidden_reserves_config.enabled`: `['sometimes', 'boolean']`
    - `hidden_reserves_config.tax_rate_percent`: `['sometimes', 'numeric', 'min:0', 'max:100']`
    - `hidden_reserves_config.reserves_created`: `['sometimes', 'numeric', 'min:0']`
    - `hidden_reserves_config.reserves_released`: `['sometimes', 'numeric', 'min:0']`
    - `hidden_reserves_config.items`: `['sometimes', 'array', 'max:50']`
    - `hidden_reserves_config.items.*.label`: `['required_with:hidden_reserves_config.items', 'string', 'max:160']`
    - `hidden_reserves_config.items.*.book_value`: `['required_with:hidden_reserves_config.items', 'numeric']`
    - `hidden_reserves_config.items.*.fer_value`: `['required_with:hidden_reserves_config.items', 'numeric']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\StatutoryFinancials\Http\Resources\DossierResource`
  - `id`: `$this->id`
  - `title`: `$this->title`
  - `fiscal_year_id`: `$this->fiscal_year_id`
  - `fiscal_year`: `$year === null ? null : ['id' => $year->id, 'year_code' => $year->year_code, 'start_date' => $year->start_date?->toDateString(), 'end_date' => $year->end_date?->toDateString()]`
  - `comparative_prior_year_id`: `$this->comparative_prior_year_id`
  - `accounting_standard`: `$this->accounting_standard->value`
  - `status`: `$this->status->value`
  - `rounding_to_unit_mode`: `$this->rounding_to_unit_mode->value`
  - `income_statement_method`: `$this->income_statement_method->value`
  - `cash_flow_method`: `$this->cash_flow_method->value`
  - `locale`: `$this->locale`
  - `currency`: `$this->currency`
  - `has_statements`: `$this->balance_sheet_lines !== null`
  - `validation_status`: `$package?->validation_status`
  - `net_result`: `$this->income_statement_lines['net_result'] ?? null`
  - `generated_at`: `$this->generated_at?->toIso8601String()`
  - `validated_at`: `$this->validated_at?->toIso8601String()`
  - `locked_at`: `$this->locked_at?->toIso8601String()`
  - `filed_at`: `$this->filed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'fiscalYear'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/statutory-financials/dossiers/{id}`

- **Route Name**: `statutory-financials.dossiers.show`
- **Action**: `Modules\StatutoryFinancials\Http\Controllers\DossierController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statutory_financials`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\StatutoryFinancials\Http\Resources\DossierDetailResource`
  - `__raw__`: `array_merge($summary, ['share_capital' => $this->share_capital, 'options' => $this->options ?? new \stdClass(), 'statements' => ['balance_sheet' => $this->statement($this->balance_sheet_lines, $definitions, $locale), 'income_statement' => $this->statement($this->income_statement_lines, $definitions, $locale), 'cash_flow' => $this->statement($this->cash_flow_statement, $definitions, $locale)], 'quadrature' => $quadrature === [] ? null : ['scale' => $quadrature['scale'] ?? 2, 'rounding_reserve' => $quadrature['rounding_reserve'] ?? '0', 'rounding_income' => $quadrature['rounding_income'] ?? '0', 'rounding_cost' => $quadrature['rounding_cost'] ?? '0', 'balance_sheet_residual' => $quadrature['balance_sheet_residual'] ?? '0', 'income_statement_residual' => $quadrature['income_statement_residual'] ?? '0', 'reserve_line_code' => $quadrature['codes']['bs_reserve'] ?? null, 'income_line_code' => $quadrature['codes']['is_round_income'] ?? null, 'cost_line_code' => $quadrature['codes']['is_round_cost'] ?? null], 'reclassification' => ['bifront' => array_map(static fn(array $row): array => $row + ['line_label' => ($definitions[$row['line']] ?? null)?->label($locale)], (array) ($report['bifront'] ?? [])), 'unmapped' => array_map(static fn(array $row): array => $row + ['line_label' => ($definitions[$row['line']] ?? null)?->label($locale)], (array) ($report['unmapped'] ?? [])), 'warnings' => $warnings], 'eligibility' => $this->eligibility, 'profit_allocation_proposal' => $this->profit_allocation_proposal, 'hidden_reserves_config' => $this->hidden_reserves_config, 'cash_flow_statement' => $this->cash_flow_statement === null ? null : ['method' => $this->cash_flow_statement['method'], 'reconciled' => $this->cash_flow_statement['reconciled'] ?? null, 'standard_label' => $this->cash_flow_statement['standard_label'] ?? null], 'notes' => $this->relationLoaded('notes') && $this->notes !== null ? (new NotesResource($this->notes))->toArray($request) : null, 'package' => $this->relationLoaded('package') && $this->package !== null ? (new PackageResource($this->package))->toArray($request) : null, 'artifacts' => $this->relationLoaded('artifacts') ? ArtifactResource::collection($this->artifacts)->toArray($request) : [], 'filing_reference' => $this->filing_reference])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/statutory-financials/dossiers/{id}`

- **Route Name**: `statutory-financials.dossiers.update`
- **Action**: `Modules\StatutoryFinancials\Http\Controllers\DossierController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statutory_financials`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\StatutoryFinancials\Http\Requests\StoreDossierRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `fiscal_year_id`: `[$required, 'uuid']`
    - `comparative_prior_year_id`: `['sometimes', 'nullable', 'uuid']`
    - `title`: `['sometimes', 'nullable', 'string', 'max:160']`
    - `accounting_standard`: `[$required, Rule::in(AccountingStandard::values())]`
    - `rounding_to_unit_mode`: `['sometimes', Rule::in(RoundingMode::values())]`
    - `income_statement_method`: `['sometimes', Rule::in(IncomeStatementMethod::values())]`
    - `cash_flow_method`: `['sometimes', Rule::in(CashFlowMethod::values())]`
    - `locale`: `['sometimes', Rule::in(['it', 'en', 'de', 'fr'])]`
    - `currency`: `['sometimes', 'string', 'size:3']`
    - `share_capital`: `['sometimes', 'nullable', 'numeric', 'min:0']`
    - `options`: `['sometimes', 'nullable', 'array']`
    - `options.cogs_allocation`: `['sometimes', 'array']`
    - `options.cogs_allocation.personnel`: `['sometimes', 'numeric', 'min:0', 'max:100']`
    - `options.cogs_allocation.other_opex`: `['sometimes', 'numeric', 'min:0', 'max:100']`
    - `options.cogs_allocation.depr`: `['sometimes', 'numeric', 'min:0', 'max:100']`
    - `dividends`: `['sometimes', 'nullable', 'numeric', 'min:0']`
    - `other_reserves`: `['sometimes', 'nullable', 'numeric', 'min:0']`
    - `carried_forward`: `['sometimes', 'nullable', 'numeric']`
    - `hidden_reserves_config`: `['sometimes', 'nullable', 'array']`
    - `hidden_reserves_config.enabled`: `['sometimes', 'boolean']`
    - `hidden_reserves_config.tax_rate_percent`: `['sometimes', 'numeric', 'min:0', 'max:100']`
    - `hidden_reserves_config.reserves_created`: `['sometimes', 'numeric', 'min:0']`
    - `hidden_reserves_config.reserves_released`: `['sometimes', 'numeric', 'min:0']`
    - `hidden_reserves_config.items`: `['sometimes', 'array', 'max:50']`
    - `hidden_reserves_config.items.*.label`: `['required_with:hidden_reserves_config.items', 'string', 'max:160']`
    - `hidden_reserves_config.items.*.book_value`: `['required_with:hidden_reserves_config.items', 'numeric']`
    - `hidden_reserves_config.items.*.fer_value`: `['required_with:hidden_reserves_config.items', 'numeric']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\StatutoryFinancials\Http\Resources\DossierResource`
  - `id`: `$this->id`
  - `title`: `$this->title`
  - `fiscal_year_id`: `$this->fiscal_year_id`
  - `fiscal_year`: `$year === null ? null : ['id' => $year->id, 'year_code' => $year->year_code, 'start_date' => $year->start_date?->toDateString(), 'end_date' => $year->end_date?->toDateString()]`
  - `comparative_prior_year_id`: `$this->comparative_prior_year_id`
  - `accounting_standard`: `$this->accounting_standard->value`
  - `status`: `$this->status->value`
  - `rounding_to_unit_mode`: `$this->rounding_to_unit_mode->value`
  - `income_statement_method`: `$this->income_statement_method->value`
  - `cash_flow_method`: `$this->cash_flow_method->value`
  - `locale`: `$this->locale`
  - `currency`: `$this->currency`
  - `has_statements`: `$this->balance_sheet_lines !== null`
  - `validation_status`: `$package?->validation_status`
  - `net_result`: `$this->income_statement_lines['net_result'] ?? null`
  - `generated_at`: `$this->generated_at?->toIso8601String()`
  - `validated_at`: `$this->validated_at?->toIso8601String()`
  - `locked_at`: `$this->locked_at?->toIso8601String()`
  - `filed_at`: `$this->filed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'fiscalYear'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/statutory-financials/dossiers/{id}`

- **Route Name**: `statutory-financials.dossiers.destroy`
- **Action**: `Modules\StatutoryFinancials\Http\Controllers\DossierController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statutory_financials`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/statutory-financials/dossiers/{id}/artifacts/{artifactId}/download`

- **Route Name**: `statutory-financials.package.download`
- **Action**: `Modules\StatutoryFinancials\Http\Controllers\PackageController@download`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statutory_financials`

#### Parametri di Route e Query String
- **Route Params**: `id`, `artifactId`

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

### `POST /api/v1/statutory-financials/dossiers/{id}/artifacts/{artifactId}/verify`

- **Route Name**: `statutory-financials.package.verify`
- **Action**: `Modules\StatutoryFinancials\Http\Controllers\PackageController@verify`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statutory_financials`

#### Parametri di Route e Query String
- **Route Params**: `id`, `artifactId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\StatutoryFinancials\Http\Resources\ArtifactResource`
  - `id`: `$this->id`
  - `dossier_id`: `$this->dossier_id`
  - `kind`: `$this->kind`
  - `file_name`: `$this->file_name`
  - `mime_type`: `$this->mime_type`
  - `size_bytes`: `$this->size_bytes`
  - `sha256`: `$this->sha256`
  - `pdfa_conformance`: `$this->pdfa_conformance`
  - `verification`: `$this->verification`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/statutory-financials/dossiers/{id}/cash-flow`

- **Route Name**: `statutory-financials.statements.cash-flow`
- **Action**: `Modules\StatutoryFinancials\Http\Controllers\StatementController@cashFlow`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statutory_financials`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `method`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\StatutoryFinancials\Http\Requests\GenerateCashFlowRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `method`: `['nullable', Rule::in(CashFlowMethod::values())]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\StatutoryFinancials\Http\Resources\DossierDetailResource`
  - `__raw__`: `array_merge($summary, ['share_capital' => $this->share_capital, 'options' => $this->options ?? new \stdClass(), 'statements' => ['balance_sheet' => $this->statement($this->balance_sheet_lines, $definitions, $locale), 'income_statement' => $this->statement($this->income_statement_lines, $definitions, $locale), 'cash_flow' => $this->statement($this->cash_flow_statement, $definitions, $locale)], 'quadrature' => $quadrature === [] ? null : ['scale' => $quadrature['scale'] ?? 2, 'rounding_reserve' => $quadrature['rounding_reserve'] ?? '0', 'rounding_income' => $quadrature['rounding_income'] ?? '0', 'rounding_cost' => $quadrature['rounding_cost'] ?? '0', 'balance_sheet_residual' => $quadrature['balance_sheet_residual'] ?? '0', 'income_statement_residual' => $quadrature['income_statement_residual'] ?? '0', 'reserve_line_code' => $quadrature['codes']['bs_reserve'] ?? null, 'income_line_code' => $quadrature['codes']['is_round_income'] ?? null, 'cost_line_code' => $quadrature['codes']['is_round_cost'] ?? null], 'reclassification' => ['bifront' => array_map(static fn(array $row): array => $row + ['line_label' => ($definitions[$row['line']] ?? null)?->label($locale)], (array) ($report['bifront'] ?? [])), 'unmapped' => array_map(static fn(array $row): array => $row + ['line_label' => ($definitions[$row['line']] ?? null)?->label($locale)], (array) ($report['unmapped'] ?? [])), 'warnings' => $warnings], 'eligibility' => $this->eligibility, 'profit_allocation_proposal' => $this->profit_allocation_proposal, 'hidden_reserves_config' => $this->hidden_reserves_config, 'cash_flow_statement' => $this->cash_flow_statement === null ? null : ['method' => $this->cash_flow_statement['method'], 'reconciled' => $this->cash_flow_statement['reconciled'] ?? null, 'standard_label' => $this->cash_flow_statement['standard_label'] ?? null], 'notes' => $this->relationLoaded('notes') && $this->notes !== null ? (new NotesResource($this->notes))->toArray($request) : null, 'package' => $this->relationLoaded('package') && $this->package !== null ? (new PackageResource($this->package))->toArray($request) : null, 'artifacts' => $this->relationLoaded('artifacts') ? ArtifactResource::collection($this->artifacts)->toArray($request) : [], 'filing_reference' => $this->filing_reference])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/statutory-financials/dossiers/{id}/eligibility`

- **Route Name**: `statutory-financials.dossiers.eligibility`
- **Action**: `Modules\StatutoryFinancials\Http\Controllers\DossierController@eligibility`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statutory_financials`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `standard`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\StatutoryFinancials\Http\Requests\ListDossiersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['sometimes', Rule::in(DossierStatus::values())]`
    - `fiscal_year_id`: `['sometimes', 'uuid']`
    - `standard`: `['sometimes', Rule::in(AccountingStandard::values())]`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`
    - `locale`: `['sometimes', Rule::in(['it', 'en', 'de', 'fr'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($handler->handle(new CheckEligibilityQuery($id, $request->input('standard'))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/statutory-financials/dossiers/{id}/generate`

- **Route Name**: `statutory-financials.statements.generate`
- **Action**: `Modules\StatutoryFinancials\Http\Controllers\StatementController@generate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statutory_financials`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\StatutoryFinancials\Http\Resources\DossierDetailResource`
  - `__raw__`: `array_merge($summary, ['share_capital' => $this->share_capital, 'options' => $this->options ?? new \stdClass(), 'statements' => ['balance_sheet' => $this->statement($this->balance_sheet_lines, $definitions, $locale), 'income_statement' => $this->statement($this->income_statement_lines, $definitions, $locale), 'cash_flow' => $this->statement($this->cash_flow_statement, $definitions, $locale)], 'quadrature' => $quadrature === [] ? null : ['scale' => $quadrature['scale'] ?? 2, 'rounding_reserve' => $quadrature['rounding_reserve'] ?? '0', 'rounding_income' => $quadrature['rounding_income'] ?? '0', 'rounding_cost' => $quadrature['rounding_cost'] ?? '0', 'balance_sheet_residual' => $quadrature['balance_sheet_residual'] ?? '0', 'income_statement_residual' => $quadrature['income_statement_residual'] ?? '0', 'reserve_line_code' => $quadrature['codes']['bs_reserve'] ?? null, 'income_line_code' => $quadrature['codes']['is_round_income'] ?? null, 'cost_line_code' => $quadrature['codes']['is_round_cost'] ?? null], 'reclassification' => ['bifront' => array_map(static fn(array $row): array => $row + ['line_label' => ($definitions[$row['line']] ?? null)?->label($locale)], (array) ($report['bifront'] ?? [])), 'unmapped' => array_map(static fn(array $row): array => $row + ['line_label' => ($definitions[$row['line']] ?? null)?->label($locale)], (array) ($report['unmapped'] ?? [])), 'warnings' => $warnings], 'eligibility' => $this->eligibility, 'profit_allocation_proposal' => $this->profit_allocation_proposal, 'hidden_reserves_config' => $this->hidden_reserves_config, 'cash_flow_statement' => $this->cash_flow_statement === null ? null : ['method' => $this->cash_flow_statement['method'], 'reconciled' => $this->cash_flow_statement['reconciled'] ?? null, 'standard_label' => $this->cash_flow_statement['standard_label'] ?? null], 'notes' => $this->relationLoaded('notes') && $this->notes !== null ? (new NotesResource($this->notes))->toArray($request) : null, 'package' => $this->relationLoaded('package') && $this->package !== null ? (new PackageResource($this->package))->toArray($request) : null, 'artifacts' => $this->relationLoaded('artifacts') ? ArtifactResource::collection($this->artifacts)->toArray($request) : [], 'filing_reference' => $this->filing_reference])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/statutory-financials/dossiers/{id}/indicators`

- **Route Name**: `statutory-financials.indicators.show`
- **Action**: `Modules\StatutoryFinancials\Http\Controllers\IndicatorController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statutory_financials`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($handler->handle(new SimulateCrisisIndicatorsQuery($id)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/statutory-financials/dossiers/{id}/indicators`

- **Route Name**: `statutory-financials.indicators.compute`
- **Action**: `Modules\StatutoryFinancials\Http\Controllers\IndicatorController@compute`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statutory_financials`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\StatutoryFinancials\Http\Requests\WhatIfRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `what_if`: `['sometimes', 'array']`
    - `what_if.ebitda_change_percent`: `['sometimes', 'nullable', 'numeric', 'min:-100', 'max:1000']`
    - `what_if.revenue_change_percent`: `['sometimes', 'nullable', 'numeric', 'min:-100', 'max:1000']`
    - `what_if.debt_service_change_percent`: `['sometimes', 'nullable', 'numeric', 'min:-100', 'max:1000']`
    - `what_if.extra_liquidity`: `['sometimes', 'nullable', 'numeric']`
    - `what_if.expected_cash_flow_6m`: `['sometimes', 'nullable', 'numeric']`
    - `what_if.debt_service_6m`: `['sometimes', 'nullable', 'numeric', 'min:0']`
    - `what_if.opening_liquidity`: `['sometimes', 'nullable', 'numeric']`
    - `persist`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($handler->handle(new ComputeFinancialRatiosCommand($id, $request->whatIf(), true, $this->userId())), $this->message('indicators_computed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/statutory-financials/dossiers/{id}/indicators/simulate`

- **Route Name**: `statutory-financials.indicators.simulate`
- **Action**: `Modules\StatutoryFinancials\Http\Controllers\IndicatorController@simulate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statutory_financials`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\StatutoryFinancials\Http\Requests\WhatIfRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `what_if`: `['sometimes', 'array']`
    - `what_if.ebitda_change_percent`: `['sometimes', 'nullable', 'numeric', 'min:-100', 'max:1000']`
    - `what_if.revenue_change_percent`: `['sometimes', 'nullable', 'numeric', 'min:-100', 'max:1000']`
    - `what_if.debt_service_change_percent`: `['sometimes', 'nullable', 'numeric', 'min:-100', 'max:1000']`
    - `what_if.extra_liquidity`: `['sometimes', 'nullable', 'numeric']`
    - `what_if.expected_cash_flow_6m`: `['sometimes', 'nullable', 'numeric']`
    - `what_if.debt_service_6m`: `['sometimes', 'nullable', 'numeric', 'min:0']`
    - `what_if.opening_liquidity`: `['sometimes', 'nullable', 'numeric']`
    - `persist`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($handler->handle(new SimulateCrisisIndicatorsQuery($id, $request->whatIf())))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/statutory-financials/dossiers/{id}/notes`

- **Route Name**: `statutory-financials.notes.show`
- **Action**: `Modules\StatutoryFinancials\Http\Controllers\NotesController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statutory_financials`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\StatutoryFinancials\Http\Resources\NotesResource`
  - `id`: `$this->id`
  - `dossier_id`: `$this->dossier_id`
  - `taxonomy_version`: `$this->taxonomy_version`
  - `quantitative_tables`: `$this->quantitative_tables ?? new \stdClass()`
  - `narrative_text_sections`: `$this->narrative_text_sections ?? []`
  - `sources`: `$this->sources ?? new \stdClass()`
  - `populated_at`: `$this->populated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/statutory-financials/dossiers/{id}/notes`

- **Route Name**: `statutory-financials.notes.update`
- **Action**: `Modules\StatutoryFinancials\Http\Controllers\NotesController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statutory_financials`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `tables`
  - `sections`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\StatutoryFinancials\Http\Requests\UpdateNotesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `tables`: `['sometimes', 'array']`
    - `tables.*`: `['array']`
    - `sections`: `['sometimes', 'array', 'max:60']`
    - `sections.*.key`: `['required_with:sections', 'string', 'max:100']`
    - `sections.*.title`: `['sometimes', 'string', 'max:200']`
    - `sections.*.body`: `['required_with:sections', 'string', 'max:20000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\StatutoryFinancials\Http\Resources\NotesResource`
  - `id`: `$this->id`
  - `dossier_id`: `$this->dossier_id`
  - `taxonomy_version`: `$this->taxonomy_version`
  - `quantitative_tables`: `$this->quantitative_tables ?? new \stdClass()`
  - `narrative_text_sections`: `$this->narrative_text_sections ?? []`
  - `sources`: `$this->sources ?? new \stdClass()`
  - `populated_at`: `$this->populated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/statutory-financials/dossiers/{id}/notes/populate`

- **Route Name**: `statutory-financials.notes.populate`
- **Action**: `Modules\StatutoryFinancials\Http\Controllers\NotesController@populate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statutory_financials`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `overwrite_narrative`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\StatutoryFinancials\Http\Requests\PopulateNotesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `overwrite_narrative`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\StatutoryFinancials\Http\Resources\NotesResource`
  - `id`: `$this->id`
  - `dossier_id`: `$this->dossier_id`
  - `taxonomy_version`: `$this->taxonomy_version`
  - `quantitative_tables`: `$this->quantitative_tables ?? new \stdClass()`
  - `narrative_text_sections`: `$this->narrative_text_sections ?? []`
  - `sources`: `$this->sources ?? new \stdClass()`
  - `populated_at`: `$this->populated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/statutory-financials/dossiers/{id}/package`

- **Route Name**: `statutory-financials.package.show`
- **Action**: `Modules\StatutoryFinancials\Http\Controllers\PackageController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statutory_financials`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\StatutoryFinancials\Http\Resources\ArtifactResource`
  - `id`: `$this->id`
  - `dossier_id`: `$this->dossier_id`
  - `kind`: `$this->kind`
  - `file_name`: `$this->file_name`
  - `mime_type`: `$this->mime_type`
  - `size_bytes`: `$this->size_bytes`
  - `sha256`: `$this->sha256`
  - `pdfa_conformance`: `$this->pdfa_conformance`
  - `verification`: `$this->verification`
  - `created_at`: `$this->created_at?->toIso8601String()`
- **JsonResource**: `Modules\StatutoryFinancials\Http\Resources\PackageResource`
  - `id`: `$this->id`
  - `dossier_id`: `$this->dossier_id`
  - `generated_xbrl_instance_file_id`: `$this->generated_xbrl_instance_file_id`
  - `tebeni_validation_report`: `$this->tebeni_validation_report`
  - `validation_status`: `$this->validation_status`
  - `management_report_pdf_a_id`: `$this->management_report_pdf_a_id`
  - `shareholders_minutes_pdf_a_id`: `$this->shareholders_minutes_pdf_a_id`
  - `board_minutes_pdf_a_id`: `$this->board_minutes_pdf_a_id`
  - `dossier_pdf_a_id`: `$this->dossier_pdf_a_id`
  - `financial_ratios_crisi_impresa`: `$this->financial_ratios_crisi_impresa`
  - `exported_at`: `$this->exported_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/statutory-financials/dossiers/{id}/pdfa`

- **Route Name**: `statutory-financials.package.pdfa`
- **Action**: `Modules\StatutoryFinancials\Http\Controllers\PackageController@generatePdfA`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statutory_financials`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `kinds`
  - `meeting` (default: `[]`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\StatutoryFinancials\Http\Requests\GeneratePdfARequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `kinds`: `['required', 'array', 'min:1']`
    - `kinds.*`: `['string', Rule::in(['management_report', 'board_minutes', 'shareholders_minutes', 'dossier'])]`
    - `meeting`: `['sometimes', 'array']`
    - `meeting.meeting_date`: `['sometimes', 'string', 'max:40']`
    - `meeting.meeting_place`: `['sometimes', 'nullable', 'string', 'max:160']`
    - `meeting.chair`: `['sometimes', 'nullable', 'string', 'max:160']`
    - `meeting.secretary`: `['sometimes', 'nullable', 'string', 'max:160']`
    - `meeting.attendees`: `['sometimes', 'array', 'max:60']`
    - `meeting.attendees.*`: `['string', 'max:160']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\StatutoryFinancials\Http\Resources\ArtifactResource`
  - `id`: `$this->id`
  - `dossier_id`: `$this->dossier_id`
  - `kind`: `$this->kind`
  - `file_name`: `$this->file_name`
  - `mime_type`: `$this->mime_type`
  - `size_bytes`: `$this->size_bytes`
  - `sha256`: `$this->sha256`
  - `pdfa_conformance`: `$this->pdfa_conformance`
  - `verification`: `$this->verification`
  - `created_at`: `$this->created_at?->toIso8601String()`
- **JsonResource**: `Modules\StatutoryFinancials\Http\Resources\PackageResource`
  - `id`: `$this->id`
  - `dossier_id`: `$this->dossier_id`
  - `generated_xbrl_instance_file_id`: `$this->generated_xbrl_instance_file_id`
  - `tebeni_validation_report`: `$this->tebeni_validation_report`
  - `validation_status`: `$this->validation_status`
  - `management_report_pdf_a_id`: `$this->management_report_pdf_a_id`
  - `shareholders_minutes_pdf_a_id`: `$this->shareholders_minutes_pdf_a_id`
  - `board_minutes_pdf_a_id`: `$this->board_minutes_pdf_a_id`
  - `dossier_pdf_a_id`: `$this->dossier_pdf_a_id`
  - `financial_ratios_crisi_impresa`: `$this->financial_ratios_crisi_impresa`
  - `exported_at`: `$this->exported_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/statutory-financials/dossiers/{id}/preview`

- **Route Name**: `statutory-financials.statements.preview`
- **Action**: `Modules\StatutoryFinancials\Http\Controllers\StatementController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statutory_financials`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($handler->handle(new GetMinisterialPreviewQuery($id)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/statutory-financials/dossiers/{id}/transition`

- **Route Name**: `statutory-financials.dossiers.transition`
- **Action**: `Modules\StatutoryFinancials\Http\Controllers\DossierController@transition`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statutory_financials`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `target`
  - `reference`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\StatutoryFinancials\Http\Requests\TransitionDossierRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `target`: `['required', Rule::in(['locked', 'filed', 'draft'])]`
    - `reference`: `['nullable', 'string', 'max:120']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\StatutoryFinancials\Http\Resources\DossierResource`
  - `id`: `$this->id`
  - `title`: `$this->title`
  - `fiscal_year_id`: `$this->fiscal_year_id`
  - `fiscal_year`: `$year === null ? null : ['id' => $year->id, 'year_code' => $year->year_code, 'start_date' => $year->start_date?->toDateString(), 'end_date' => $year->end_date?->toDateString()]`
  - `comparative_prior_year_id`: `$this->comparative_prior_year_id`
  - `accounting_standard`: `$this->accounting_standard->value`
  - `status`: `$this->status->value`
  - `rounding_to_unit_mode`: `$this->rounding_to_unit_mode->value`
  - `income_statement_method`: `$this->income_statement_method->value`
  - `cash_flow_method`: `$this->cash_flow_method->value`
  - `locale`: `$this->locale`
  - `currency`: `$this->currency`
  - `has_statements`: `$this->balance_sheet_lines !== null`
  - `validation_status`: `$package?->validation_status`
  - `net_result`: `$this->income_statement_lines['net_result'] ?? null`
  - `generated_at`: `$this->generated_at?->toIso8601String()`
  - `validated_at`: `$this->validated_at?->toIso8601String()`
  - `locked_at`: `$this->locked_at?->toIso8601String()`
  - `filed_at`: `$this->filed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'fiscalYear'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/statutory-financials/dossiers/{id}/xbrl/export`

- **Route Name**: `statutory-financials.package.xbrl`
- **Action**: `Modules\StatutoryFinancials\Http\Controllers\PackageController@exportXbrl`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statutory_financials`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\StatutoryFinancials\Http\Resources\PackageResource`
  - `id`: `$this->id`
  - `dossier_id`: `$this->dossier_id`
  - `generated_xbrl_instance_file_id`: `$this->generated_xbrl_instance_file_id`
  - `tebeni_validation_report`: `$this->tebeni_validation_report`
  - `validation_status`: `$this->validation_status`
  - `management_report_pdf_a_id`: `$this->management_report_pdf_a_id`
  - `shareholders_minutes_pdf_a_id`: `$this->shareholders_minutes_pdf_a_id`
  - `board_minutes_pdf_a_id`: `$this->board_minutes_pdf_a_id`
  - `dossier_pdf_a_id`: `$this->dossier_pdf_a_id`
  - `financial_ratios_crisi_impresa`: `$this->financial_ratios_crisi_impresa`
  - `exported_at`: `$this->exported_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/statutory-financials/lookups`

- **Route Name**: `statutory-financials.lookups`
- **Action**: `Modules\StatutoryFinancials\Http\Controllers\LookupController@lookups`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statutory_financials`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `locale` (default: `app(`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\StatutoryFinancials\Http\Requests\ListDossiersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['sometimes', Rule::in(DossierStatus::values())]`
    - `fiscal_year_id`: `['sometimes', 'uuid']`
    - `standard`: `['sometimes', Rule::in(AccountingStandard::values())]`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`
    - `locale`: `['sometimes', Rule::in(['it', 'en', 'de', 'fr'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new GetLookupsQuery((string) $request->input('locale', app()->getLocale()))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

