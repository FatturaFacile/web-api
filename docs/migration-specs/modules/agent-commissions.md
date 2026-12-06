# Modulo: AGENT COMMISSIONS

Totale endpoint: **35**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/agent-commissions/agents` | `agent-commissions.agents.index` | `Modules\AgentCommissions\Http\Controllers\AgentController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions` |
| `POST` | `/api/v1/agent-commissions/agents` | `agent-commissions.agents.store` | `Modules\AgentCommissions\Http\Controllers\AgentController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions` |
| `GET|HEAD` | `/api/v1/agent-commissions/agents/{id}` | `agent-commissions.agents.show` | `Modules\AgentCommissions\Http\Controllers\AgentController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions` |
| `PUT` | `/api/v1/agent-commissions/agents/{id}` | `agent-commissions.agents.update` | `Modules\AgentCommissions\Http\Controllers\AgentController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions` |
| `DELETE` | `/api/v1/agent-commissions/agents/{id}` | `agent-commissions.agents.destroy` | `Modules\AgentCommissions\Http\Controllers\AgentController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions` |
| `GET|HEAD` | `/api/v1/agent-commissions/enasarco/overview` | `agent-commissions.enasarco.overview` | `Modules\AgentCommissions\Http\Controllers\EnasarcoController@overview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions` |
| `GET|HEAD` | `/api/v1/agent-commissions/exports/cu` | `agent-commissions.exports.cu` | `Modules\AgentCommissions\Http\Controllers\ExportController@cu` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions` |
| `GET|HEAD` | `/api/v1/agent-commissions/exports/enasarco` | `agent-commissions.exports.enasarco` | `Modules\AgentCommissions\Http\Controllers\ExportController@enasarco` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions` |
| `GET|HEAD` | `/api/v1/agent-commissions/fiscal-parameters` | `agent-commissions.fiscal-parameters.index` | `Modules\AgentCommissions\Http\Controllers\FiscalParameterController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions` |
| `PUT` | `/api/v1/agent-commissions/fiscal-parameters` | `agent-commissions.fiscal-parameters.save` | `Modules\AgentCommissions\Http\Controllers\FiscalParameterController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions` |
| `DELETE` | `/api/v1/agent-commissions/fiscal-parameters/{id}` | `agent-commissions.fiscal-parameters.destroy` | `Modules\AgentCommissions\Http\Controllers\FiscalParameterController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions` |
| `GET|HEAD` | `/api/v1/agent-commissions/ledger` | `agent-commissions.ledger.index` | `Modules\AgentCommissions\Http\Controllers\LedgerController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions` |
| `GET|HEAD` | `/api/v1/agent-commissions/ledger/{id}` | `agent-commissions.ledger.show` | `Modules\AgentCommissions\Http\Controllers\LedgerController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions` |
| `GET|HEAD` | `/api/v1/agent-commissions/lookups` | `agent-commissions.lookups` | `Modules\AgentCommissions\Http\Controllers\LookupController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions` |
| `GET|HEAD` | `/api/v1/agent-commissions/representatives/available` | `agent-commissions.representatives.available` | `Modules\AgentCommissions\Http\Controllers\AgentController@representatives` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions` |
| `GET|HEAD` | `/api/v1/agent-commissions/rules` | `agent-commissions.rules.index` | `Modules\AgentCommissions\Http\Controllers\CommissionRuleController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions` |
| `POST` | `/api/v1/agent-commissions/rules` | `agent-commissions.rules.store` | `Modules\AgentCommissions\Http\Controllers\CommissionRuleController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions` |
| `GET|HEAD` | `/api/v1/agent-commissions/rules/resolve` | `agent-commissions.rules.resolve` | `Modules\AgentCommissions\Http\Controllers\CommissionRuleController@resolve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions` |
| `PUT` | `/api/v1/agent-commissions/rules/{id}` | `agent-commissions.rules.update` | `Modules\AgentCommissions\Http\Controllers\CommissionRuleController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions` |
| `DELETE` | `/api/v1/agent-commissions/rules/{id}` | `agent-commissions.rules.destroy` | `Modules\AgentCommissions\Http\Controllers\CommissionRuleController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions` |
| `GET|HEAD` | `/api/v1/agent-commissions/statements` | `agent-commissions.statements.index` | `Modules\AgentCommissions\Http\Controllers\StatementController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions` |
| `POST` | `/api/v1/agent-commissions/statements` | `agent-commissions.statements.store` | `Modules\AgentCommissions\Http\Controllers\StatementController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions` |
| `POST` | `/api/v1/agent-commissions/statements/preview` | `agent-commissions.statements.preview` | `Modules\AgentCommissions\Http\Controllers\StatementController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions` |
| `GET|HEAD` | `/api/v1/agent-commissions/statements/{id}` | `agent-commissions.statements.show` | `Modules\AgentCommissions\Http\Controllers\StatementController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions` |
| `POST` | `/api/v1/agent-commissions/statements/{id}/approve` | `agent-commissions.statements.approve` | `Modules\AgentCommissions\Http\Controllers\StatementController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions` |
| `POST` | `/api/v1/agent-commissions/statements/{id}/pay` | `agent-commissions.statements.pay` | `Modules\AgentCommissions\Http\Controllers\StatementController@pay` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions` |
| `GET|HEAD` | `/api/v1/agent-commissions/statements/{id}/pdf` | `agent-commissions.statements.pdf` | `Modules\AgentCommissions\Http\Controllers\StatementController@pdf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions` |
| `POST` | `/api/v1/agent-commissions/statements/{id}/self-billing` | `agent-commissions.statements.self-billing` | `Modules\AgentCommissions\Http\Controllers\StatementController@selfBilling` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions` |
| `POST` | `/api/v1/agent-commissions/statements/{id}/send` | `agent-commissions.statements.send` | `Modules\AgentCommissions\Http\Controllers\StatementController@send` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions` |
| `POST` | `/api/v1/agent-commissions/statements/{id}/void` | `agent-commissions.statements.void` | `Modules\AgentCommissions\Http\Controllers\StatementController@void` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions` |
| `POST` | `/api/v1/agent-commissions/sync` | `agent-commissions.sync` | `Modules\AgentCommissions\Http\Controllers\LedgerController@sync` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions` |
| `GET|HEAD` | `/api/v1/agent-commissions/zones` | `agent-commissions.zones.index` | `Modules\AgentCommissions\Http\Controllers\ZoneController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions` |
| `POST` | `/api/v1/agent-commissions/zones` | `agent-commissions.zones.store` | `Modules\AgentCommissions\Http\Controllers\ZoneController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions` |
| `PUT` | `/api/v1/agent-commissions/zones/{id}` | `agent-commissions.zones.update` | `Modules\AgentCommissions\Http\Controllers\ZoneController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions` |
| `DELETE` | `/api/v1/agent-commissions/zones/{id}` | `agent-commissions.zones.destroy` | `Modules\AgentCommissions\Http\Controllers\ZoneController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/agent-commissions/agents`

- **Route Name**: `agent-commissions.agents.index`
- **Action**: `Modules\AgentCommissions\Http\Controllers\AgentController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\AgentCommissions\Http\Resources\AgentProfileResource`
  - `id`: `$this->id`
  - `sales_representative_id`: `$this->sales_representative_id`
  - `representative`: `$this->whenLoaded('representative', fn(): ?array => $this->representative === null ? null : ['id' => $this->representative->id, 'rep_code' => $this->representative->rep_code, 'name' => $this->representative->name, 'email' => $this->representative->email, 'default_commission_rate' => (string) $this->representative->default_commission_rate])`
  - `agent_type`: `$this->agent_type`
  - `fiscal_regime`: `$this->fiscal_regime`
  - `enasarco_mandate`: `$this->enasarco_mandate`
  - `parent_agent_profile_id`: `$this->parent_agent_profile_id`
  - `parent_name`: `$this->whenLoaded('parent', fn(): ?string => $this->parent?->representative?->name)`
  - `parent_split_mode`: `$this->parent_split_mode`
  - `parent_split_value`: `$this->parent_split_value === null ? null : (string) $this->parent_split_value`
  - `accrual_basis`: `$this->accrual_basis`
  - `default_rate`: `$this->default_rate === null ? null : (string) $this->default_rate`
  - `settlement_channel`: `$this->settlement_channel`
  - `has_own_organization`: `(bool) $this->has_own_organization`
  - `vat_applies`: `(bool) $this->vat_applies`
  - `firr_enabled`: `(bool) $this->firr_enabled`
  - `enasarco_registration_number`: `$this->enasarco_registration_number`
  - `tax_code`: `$this->tax_code`
  - `vat_number`: `$this->vat_number`
  - `contract_start`: `$this->contract_start?->toDateString()`
  - `contract_end`: `$this->contract_end?->toDateString()`
  - `notes`: `$this->notes`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registry->agents()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/agent-commissions/agents`

- **Route Name**: `agent-commissions.agents.store`
- **Action**: `Modules\AgentCommissions\Http\Controllers\AgentController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AgentCommissions\Http\Requests\SaveAgentProfileRequest`
  - `authorize()`: `return Gate::allows('manage', AgentProfile::class);`
  - **Regole**:
    - `sales_representative_id`: `[$creating ? 'required' : 'prohibited', 'uuid', Rule::exists('sales_representatives', 'id')->where('tenant_id', $tenantId), Rule::unique('agc_agent_profiles', 'sales_representative_id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `agent_type`: `[$creating ? 'required' : 'sometimes', Rule::enum(AgentType::class)]`
    - `fiscal_regime`: `[$creating ? 'required' : 'sometimes', Rule::enum(FiscalRegime::class)]`
    - `enasarco_mandate`: `['nullable', Rule::enum(EnasarcoMandate::class)]`
    - `parent_agent_profile_id`: `['nullable', 'uuid', Rule::exists('agc_agent_profiles', 'id')->where('tenant_id', $tenantId)]`
    - `parent_split_mode`: `['nullable', 'required_with:parent_agent_profile_id', Rule::enum(SplitMode::class)]`
    - `parent_split_value`: `['nullable', 'required_with:parent_agent_profile_id', 'numeric', 'min:0', 'max:100']`
    - `accrual_basis`: `['sometimes', Rule::enum(AccrualBasis::class)]`
    - `default_rate`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `settlement_channel`: `['sometimes', Rule::enum(SettlementChannel::class)]`
    - `has_own_organization`: `['sometimes', 'boolean']`
    - `vat_applies`: `['sometimes', 'boolean']`
    - `firr_enabled`: `['sometimes', 'boolean']`
    - `enasarco_registration_number`: `['nullable', 'string', 'max:40']`
    - `tax_code`: `['nullable', 'string', 'max:32']`
    - `vat_number`: `['nullable', 'string', 'max:32']`
    - `contract_start`: `['nullable', 'date']`
    - `contract_end`: `['nullable', 'date', Rule::when($this->filled('contract_start'), ['after_or_equal:contract_start'])]`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\AgentCommissions\Http\Resources\AgentProfileResource`
  - `id`: `$this->id`
  - `sales_representative_id`: `$this->sales_representative_id`
  - `representative`: `$this->whenLoaded('representative', fn(): ?array => $this->representative === null ? null : ['id' => $this->representative->id, 'rep_code' => $this->representative->rep_code, 'name' => $this->representative->name, 'email' => $this->representative->email, 'default_commission_rate' => (string) $this->representative->default_commission_rate])`
  - `agent_type`: `$this->agent_type`
  - `fiscal_regime`: `$this->fiscal_regime`
  - `enasarco_mandate`: `$this->enasarco_mandate`
  - `parent_agent_profile_id`: `$this->parent_agent_profile_id`
  - `parent_name`: `$this->whenLoaded('parent', fn(): ?string => $this->parent?->representative?->name)`
  - `parent_split_mode`: `$this->parent_split_mode`
  - `parent_split_value`: `$this->parent_split_value === null ? null : (string) $this->parent_split_value`
  - `accrual_basis`: `$this->accrual_basis`
  - `default_rate`: `$this->default_rate === null ? null : (string) $this->default_rate`
  - `settlement_channel`: `$this->settlement_channel`
  - `has_own_organization`: `(bool) $this->has_own_organization`
  - `vat_applies`: `(bool) $this->vat_applies`
  - `firr_enabled`: `(bool) $this->firr_enabled`
  - `enasarco_registration_number`: `$this->enasarco_registration_number`
  - `tax_code`: `$this->tax_code`
  - `vat_number`: `$this->vat_number`
  - `contract_start`: `$this->contract_start?->toDateString()`
  - `contract_end`: `$this->contract_end?->toDateString()`
  - `notes`: `$this->notes`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registry->createAgent()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/agent-commissions/agents/{id}`

- **Route Name**: `agent-commissions.agents.show`
- **Action**: `Modules\AgentCommissions\Http\Controllers\AgentController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\AgentCommissions\Http\Resources\AgentProfileResource`
  - `id`: `$this->id`
  - `sales_representative_id`: `$this->sales_representative_id`
  - `representative`: `$this->whenLoaded('representative', fn(): ?array => $this->representative === null ? null : ['id' => $this->representative->id, 'rep_code' => $this->representative->rep_code, 'name' => $this->representative->name, 'email' => $this->representative->email, 'default_commission_rate' => (string) $this->representative->default_commission_rate])`
  - `agent_type`: `$this->agent_type`
  - `fiscal_regime`: `$this->fiscal_regime`
  - `enasarco_mandate`: `$this->enasarco_mandate`
  - `parent_agent_profile_id`: `$this->parent_agent_profile_id`
  - `parent_name`: `$this->whenLoaded('parent', fn(): ?string => $this->parent?->representative?->name)`
  - `parent_split_mode`: `$this->parent_split_mode`
  - `parent_split_value`: `$this->parent_split_value === null ? null : (string) $this->parent_split_value`
  - `accrual_basis`: `$this->accrual_basis`
  - `default_rate`: `$this->default_rate === null ? null : (string) $this->default_rate`
  - `settlement_channel`: `$this->settlement_channel`
  - `has_own_organization`: `(bool) $this->has_own_organization`
  - `vat_applies`: `(bool) $this->vat_applies`
  - `firr_enabled`: `(bool) $this->firr_enabled`
  - `enasarco_registration_number`: `$this->enasarco_registration_number`
  - `tax_code`: `$this->tax_code`
  - `vat_number`: `$this->vat_number`
  - `contract_start`: `$this->contract_start?->toDateString()`
  - `contract_end`: `$this->contract_end?->toDateString()`
  - `notes`: `$this->notes`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['representative', 'parent.representative']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/agent-commissions/agents/{id}`

- **Route Name**: `agent-commissions.agents.update`
- **Action**: `Modules\AgentCommissions\Http\Controllers\AgentController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AgentCommissions\Http\Requests\SaveAgentProfileRequest`
  - `authorize()`: `return Gate::allows('manage', AgentProfile::class);`
  - **Regole**:
    - `sales_representative_id`: `[$creating ? 'required' : 'prohibited', 'uuid', Rule::exists('sales_representatives', 'id')->where('tenant_id', $tenantId), Rule::unique('agc_agent_profiles', 'sales_representative_id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `agent_type`: `[$creating ? 'required' : 'sometimes', Rule::enum(AgentType::class)]`
    - `fiscal_regime`: `[$creating ? 'required' : 'sometimes', Rule::enum(FiscalRegime::class)]`
    - `enasarco_mandate`: `['nullable', Rule::enum(EnasarcoMandate::class)]`
    - `parent_agent_profile_id`: `['nullable', 'uuid', Rule::exists('agc_agent_profiles', 'id')->where('tenant_id', $tenantId)]`
    - `parent_split_mode`: `['nullable', 'required_with:parent_agent_profile_id', Rule::enum(SplitMode::class)]`
    - `parent_split_value`: `['nullable', 'required_with:parent_agent_profile_id', 'numeric', 'min:0', 'max:100']`
    - `accrual_basis`: `['sometimes', Rule::enum(AccrualBasis::class)]`
    - `default_rate`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `settlement_channel`: `['sometimes', Rule::enum(SettlementChannel::class)]`
    - `has_own_organization`: `['sometimes', 'boolean']`
    - `vat_applies`: `['sometimes', 'boolean']`
    - `firr_enabled`: `['sometimes', 'boolean']`
    - `enasarco_registration_number`: `['nullable', 'string', 'max:40']`
    - `tax_code`: `['nullable', 'string', 'max:32']`
    - `vat_number`: `['nullable', 'string', 'max:32']`
    - `contract_start`: `['nullable', 'date']`
    - `contract_end`: `['nullable', 'date', Rule::when($this->filled('contract_start'), ['after_or_equal:contract_start'])]`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AgentCommissions\Http\Resources\AgentProfileResource`
  - `id`: `$this->id`
  - `sales_representative_id`: `$this->sales_representative_id`
  - `representative`: `$this->whenLoaded('representative', fn(): ?array => $this->representative === null ? null : ['id' => $this->representative->id, 'rep_code' => $this->representative->rep_code, 'name' => $this->representative->name, 'email' => $this->representative->email, 'default_commission_rate' => (string) $this->representative->default_commission_rate])`
  - `agent_type`: `$this->agent_type`
  - `fiscal_regime`: `$this->fiscal_regime`
  - `enasarco_mandate`: `$this->enasarco_mandate`
  - `parent_agent_profile_id`: `$this->parent_agent_profile_id`
  - `parent_name`: `$this->whenLoaded('parent', fn(): ?string => $this->parent?->representative?->name)`
  - `parent_split_mode`: `$this->parent_split_mode`
  - `parent_split_value`: `$this->parent_split_value === null ? null : (string) $this->parent_split_value`
  - `accrual_basis`: `$this->accrual_basis`
  - `default_rate`: `$this->default_rate === null ? null : (string) $this->default_rate`
  - `settlement_channel`: `$this->settlement_channel`
  - `has_own_organization`: `(bool) $this->has_own_organization`
  - `vat_applies`: `(bool) $this->vat_applies`
  - `firr_enabled`: `(bool) $this->firr_enabled`
  - `enasarco_registration_number`: `$this->enasarco_registration_number`
  - `tax_code`: `$this->tax_code`
  - `vat_number`: `$this->vat_number`
  - `contract_start`: `$this->contract_start?->toDateString()`
  - `contract_end`: `$this->contract_end?->toDateString()`
  - `notes`: `$this->notes`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registry->updateAgent()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/agent-commissions/agents/{id}`

- **Route Name**: `agent-commissions.agents.destroy`
- **Action**: `Modules\AgentCommissions\Http\Controllers\AgentController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registry->deleteAgent()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/agent-commissions/enasarco/overview`

- **Route Name**: `agent-commissions.enasarco.overview`
- **Action**: `Modules\AgentCommissions\Http\Controllers\EnasarcoController@overview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AgentCommissions\Http\Requests\EnasarcoOverviewRequest`
  - `authorize()`: `return Gate::allows('viewAny', AgentYearBalance::class);`
  - **Regole**:
    - `year`: `['nullable', 'integer', 'min:2000', 'max:2100']`
    - `agent_profile_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->overview->handle(new GetEnasarcoOverviewQuery($this->tenantId(), $year, $request->validated('agent_profile_id'))), 'OK', 200, ['year' => $year])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->overview->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/agent-commissions/exports/cu`

- **Route Name**: `agent-commissions.exports.cu`
- **Action**: `Modules\AgentCommissions\Http\Controllers\ExportController@cu`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AgentCommissions\Http\Requests\ExportRequest`
  - `authorize()`: `return Gate::allows('settle', Statement::class);`
  - **Regole**:
    - `year`: `['required', 'integer', 'min:2000', 'max:2100']`
    - `quarter`: `['nullable', 'integer', 'min:1', 'max:4']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->exports->cuCsv()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/agent-commissions/exports/enasarco`

- **Route Name**: `agent-commissions.exports.enasarco`
- **Action**: `Modules\AgentCommissions\Http\Controllers\ExportController@enasarco`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AgentCommissions\Http\Requests\ExportRequest`
  - `authorize()`: `return Gate::allows('settle', Statement::class);`
  - **Regole**:
    - `year`: `['required', 'integer', 'min:2000', 'max:2100']`
    - `quarter`: `['nullable', 'integer', 'min:1', 'max:4']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->exports->enasarcoCsv()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/agent-commissions/fiscal-parameters`

- **Route Name**: `agent-commissions.fiscal-parameters.index`
- **Action**: `Modules\AgentCommissions\Http\Controllers\FiscalParameterController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\AgentCommissions\Http\Resources\FiscalParameterResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `mandate_type`: `$this->mandate_type`
  - `year`: `$this->year`
  - `value`: `$this->value === null ? null : (string) $this->value`
  - `payload`: `$this->payload`
  - `label_key`: `$this->label_key`
  - `is_override`: `$this->tenant_id !== null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registry->fiscalParameters()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/agent-commissions/fiscal-parameters`

- **Route Name**: `agent-commissions.fiscal-parameters.save`
- **Action**: `Modules\AgentCommissions\Http\Controllers\FiscalParameterController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AgentCommissions\Http\Requests\SaveFiscalOverrideRequest`
  - `authorize()`: `return Gate::allows('settle', FiscalParameter::class);`
  - **Regole**:
    - `code`: `['required', 'string', 'max:60', Rule::in(self::codes())]`
    - `mandate_type`: `['nullable', Rule::enum(EnasarcoMandate::class)]`
    - `year`: `['nullable', 'integer', 'min:2000', 'max:2100']`
    - `value`: `['nullable', 'numeric']`
    - `payload`: `['nullable', 'array']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\AgentCommissions\Http\Resources\FiscalParameterResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `mandate_type`: `$this->mandate_type`
  - `year`: `$this->year`
  - `value`: `$this->value === null ? null : (string) $this->value`
  - `payload`: `$this->payload`
  - `label_key`: `$this->label_key`
  - `is_override`: `$this->tenant_id !== null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registry->saveFiscalOverride()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/agent-commissions/fiscal-parameters/{id}`

- **Route Name**: `agent-commissions.fiscal-parameters.destroy`
- **Action**: `Modules\AgentCommissions\Http\Controllers\FiscalParameterController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registry->deleteFiscalOverride()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/agent-commissions/ledger`

- **Route Name**: `agent-commissions.ledger.index`
- **Action**: `Modules\AgentCommissions\Http\Controllers\LedgerController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AgentCommissions\Http\Requests\LedgerIndexRequest`
  - `authorize()`: `return Gate::allows('viewAny', CommissionEntry::class);`
  - **Regole**:
    - `agent_profile_id`: `['nullable', 'uuid']`
    - `status`: `['nullable', 'string', 'max:30']`
    - `accrual_basis`: `['nullable', 'in:invoiced,collected']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date']`
    - `search`: `['nullable', 'string', 'max:60']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\AgentCommissions\Http\Resources\CommissionEntryResource`
  - `id`: `$this->id`
  - `agent_profile_id`: `$this->agent_profile_id`
  - `agent_name`: `$this->whenLoaded('agent', fn(): ?string => $this->agent?->representative?->name)`
  - `role`: `$this->role`
  - `invoice_id`: `$this->invoice_id`
  - `invoice_number`: `$this->whenLoaded('invoice', fn(): ?string => $this->invoice?->invoice_number)`
  - `invoice_date`: `$this->whenLoaded('invoice', fn(): ?string => $this->invoice?->date === null ? null : (string) $this->invoice->date->toDateString())`
  - `rule_id`: `$this->rule_id`
  - `accrual_basis`: `$this->accrual_basis`
  - `currency`: `$this->currency`
  - `accrued_on`: `$this->accrued_on->toDateString()`
  - `base_amount`: `(string) $this->base_amount`
  - `rate`: `$this->rate === null ? null : (string) $this->rate`
  - `commission_amount`: `(string) $this->commission_amount`
  - `credited_amount`: `(string) $this->credited_amount`
  - `effective_amount`: `Dec::round($effective)`
  - `eligible_amount`: `(string) $this->eligible_amount`
  - `settled_amount`: `(string) $this->settled_amount`
  - `payable_amount`: `Dec::round(Dec::sub((string) $this->eligible_amount, (string) $this->settled_amount))`
  - `blocked_amount`: `$collected && $locked ? Dec::round(Dec::max('0', Dec::sub($effective, (string) $this->eligible_amount))) : '0.00'`
  - `collected_ratio`: `(string) $this->collected_ratio`
  - `reconciled_ratio`: `(string) $this->reconciled_ratio`
  - `status`: `$this->status`
  - `movements`: `$this->whenLoaded('movements', fn(): array => $this->movements->map(static fn($movement): array => ['kind' => $movement->kind, 'amount' => (string) $movement->amount, 'occurred_on' => $movement->occurred_on->toDateString(), 'note' => $movement->note])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->list->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/agent-commissions/ledger/{id}`

- **Route Name**: `agent-commissions.ledger.show`
- **Action**: `Modules\AgentCommissions\Http\Controllers\LedgerController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\AgentCommissions\Http\Resources\CommissionEntryResource`
  - `id`: `$this->id`
  - `agent_profile_id`: `$this->agent_profile_id`
  - `agent_name`: `$this->whenLoaded('agent', fn(): ?string => $this->agent?->representative?->name)`
  - `role`: `$this->role`
  - `invoice_id`: `$this->invoice_id`
  - `invoice_number`: `$this->whenLoaded('invoice', fn(): ?string => $this->invoice?->invoice_number)`
  - `invoice_date`: `$this->whenLoaded('invoice', fn(): ?string => $this->invoice?->date === null ? null : (string) $this->invoice->date->toDateString())`
  - `rule_id`: `$this->rule_id`
  - `accrual_basis`: `$this->accrual_basis`
  - `currency`: `$this->currency`
  - `accrued_on`: `$this->accrued_on->toDateString()`
  - `base_amount`: `(string) $this->base_amount`
  - `rate`: `$this->rate === null ? null : (string) $this->rate`
  - `commission_amount`: `(string) $this->commission_amount`
  - `credited_amount`: `(string) $this->credited_amount`
  - `effective_amount`: `Dec::round($effective)`
  - `eligible_amount`: `(string) $this->eligible_amount`
  - `settled_amount`: `(string) $this->settled_amount`
  - `payable_amount`: `Dec::round(Dec::sub((string) $this->eligible_amount, (string) $this->settled_amount))`
  - `blocked_amount`: `$collected && $locked ? Dec::round(Dec::max('0', Dec::sub($effective, (string) $this->eligible_amount))) : '0.00'`
  - `collected_ratio`: `(string) $this->collected_ratio`
  - `reconciled_ratio`: `(string) $this->reconciled_ratio`
  - `status`: `$this->status`
  - `movements`: `$this->whenLoaded('movements', fn(): array => $this->movements->map(static fn($movement): array => ['kind' => $movement->kind, 'amount' => (string) $movement->amount, 'occurred_on' => $movement->occurred_on->toDateString(), 'note' => $movement->note])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['agent.representative:id,name', 'invoice:id,invoice_number,date,contact_id', 'movements']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/agent-commissions/lookups`

- **Route Name**: `agent-commissions.lookups`
- **Action**: `Modules\AgentCommissions\Http\Controllers\LookupController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['agent_types' => AgentType::values(), 'fiscal_regimes' => FiscalRegime::values(), 'enasarco_mandates' => EnasarcoMandate::values(), 'accrual_bases' => AccrualBasis::values(), 'rate_types' => RateType::values(), 'split_modes' => SplitMode::values(), 'settlement_channels' => SettlementChannel::values(), 'period_types' => PeriodType::values(), 'statement_statuses' => StatementStatus::values(), 'entry_statuses' => EntryStatus::values()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/agent-commissions/representatives/available`

- **Route Name**: `agent-commissions.representatives.available`
- **Action**: `Modules\AgentCommissions\Http\Controllers\AgentController@representatives`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->registry->availableRepresentatives()->map(static fn($rep): array => ['id' => $rep->id, 'rep_code' => $rep->rep_code, 'name' => $rep->name, 'email' => $rep->email, 'default_commission_rate' => (string) $rep->default_commission_rate])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registry->availableRepresentatives()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/agent-commissions/rules`

- **Route Name**: `agent-commissions.rules.index`
- **Action**: `Modules\AgentCommissions\Http\Controllers\CommissionRuleController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\AgentCommissions\Http\Resources\CommissionRuleResource`
  - `id`: `$this->id`
  - `agent_profile_id`: `$this->agent_profile_id`
  - `name`: `$this->name`
  - `product_category_id`: `$this->product_category_id`
  - `customer_id`: `$this->customer_id`
  - `zone_id`: `$this->zone_id`
  - `zone`: `$this->whenLoaded('zone', fn(): ?array => $this->zone === null ? null : ['id' => $this->zone->id, 'code' => $this->zone->code, 'name' => $this->zone->name])`
  - `rate_type`: `$this->rate_type`
  - `rate`: `(string) $this->rate`
  - `fixed_amount`: `$this->fixed_amount === null ? null : (string) $this->fixed_amount`
  - `accrual_basis`: `$this->accrual_basis`
  - `priority`: `(int) $this->priority`
  - `valid_from`: `$this->valid_from?->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `is_active`: `(bool) $this->is_active`
  - `tiers`: `$this->whenLoaded('tiers', fn(): array => $this->tiers->map(static fn($tier): array => ['threshold_from' => (string) $tier->threshold_from, 'threshold_to' => $tier->threshold_to === null ? null : (string) $tier->threshold_to, 'rate' => (string) $tier->rate])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registry->rules()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/agent-commissions/rules`

- **Route Name**: `agent-commissions.rules.store`
- **Action**: `Modules\AgentCommissions\Http\Controllers\CommissionRuleController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AgentCommissions\Http\Requests\SaveCommissionRuleRequest`
  - `authorize()`: `return Gate::allows('manage', CommissionRule::class);`
  - **Regole**:
    - `agent_profile_id`: `['nullable', 'uuid', Rule::exists('agc_agent_profiles', 'id')->where('tenant_id', $tenantId)]`
    - `name`: `[$creating ? 'required' : 'sometimes', 'string', 'max:160']`
    - `product_category_id`: `['nullable', 'uuid', Rule::exists('product_categories', 'id')->where('tenant_id', $tenantId)]`
    - `customer_id`: `['nullable', 'uuid', Rule::exists('contacts', 'id')->where('tenant_id', $tenantId)]`
    - `zone_id`: `['nullable', 'uuid', Rule::exists('agc_zones', 'id')->where('tenant_id', $tenantId)]`
    - `rate_type`: `[$creating ? 'required' : 'sometimes', Rule::enum(RateType::class)]`
    - `rate`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `fixed_amount`: `['nullable', 'numeric', 'min:0']`
    - `accrual_basis`: `['nullable', Rule::enum(AccrualBasis::class)]`
    - `priority`: `['sometimes', 'integer', 'min:1', 'max:100000']`
    - `valid_from`: `['nullable', 'date']`
    - `valid_to`: `['nullable', 'date', 'after_or_equal:valid_from']`
    - `is_active`: `['sometimes', 'boolean']`
    - `tiers`: `['nullable', 'array', 'max:20']`
    - `tiers.*.threshold_from`: `['required_with:tiers', 'numeric', 'min:0']`
    - `tiers.*.threshold_to`: `['nullable', 'numeric', 'gt:tiers.*.threshold_from']`
    - `tiers.*.rate`: `['required_with:tiers', 'numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\AgentCommissions\Http\Resources\CommissionRuleResource`
  - `id`: `$this->id`
  - `agent_profile_id`: `$this->agent_profile_id`
  - `name`: `$this->name`
  - `product_category_id`: `$this->product_category_id`
  - `customer_id`: `$this->customer_id`
  - `zone_id`: `$this->zone_id`
  - `zone`: `$this->whenLoaded('zone', fn(): ?array => $this->zone === null ? null : ['id' => $this->zone->id, 'code' => $this->zone->code, 'name' => $this->zone->name])`
  - `rate_type`: `$this->rate_type`
  - `rate`: `(string) $this->rate`
  - `fixed_amount`: `$this->fixed_amount === null ? null : (string) $this->fixed_amount`
  - `accrual_basis`: `$this->accrual_basis`
  - `priority`: `(int) $this->priority`
  - `valid_from`: `$this->valid_from?->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `is_active`: `(bool) $this->is_active`
  - `tiers`: `$this->whenLoaded('tiers', fn(): array => $this->tiers->map(static fn($tier): array => ['threshold_from' => (string) $tier->threshold_from, 'threshold_to' => $tier->threshold_to === null ? null : (string) $tier->threshold_to, 'rate' => (string) $tier->rate])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registry->createRule()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/agent-commissions/rules/resolve`

- **Route Name**: `agent-commissions.rules.resolve`
- **Action**: `Modules\AgentCommissions\Http\Controllers\CommissionRuleController@resolve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AgentCommissions\Http\Requests\ResolveRuleRequest`
  - `authorize()`: `return Gate::allows('viewAny', CommissionRule::class);`
  - **Regole**:
    - `agent_profile_id`: `['required', 'uuid']`
    - `customer_id`: `['nullable', 'uuid']`
    - `product_category_id`: `['nullable', 'uuid']`
    - `date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\AgentCommissions\Http\Resources\CommissionRuleResource`
  - `id`: `$this->id`
  - `agent_profile_id`: `$this->agent_profile_id`
  - `name`: `$this->name`
  - `product_category_id`: `$this->product_category_id`
  - `customer_id`: `$this->customer_id`
  - `zone_id`: `$this->zone_id`
  - `zone`: `$this->whenLoaded('zone', fn(): ?array => $this->zone === null ? null : ['id' => $this->zone->id, 'code' => $this->zone->code, 'name' => $this->zone->name])`
  - `rate_type`: `$this->rate_type`
  - `rate`: `(string) $this->rate`
  - `fixed_amount`: `$this->fixed_amount === null ? null : (string) $this->fixed_amount`
  - `accrual_basis`: `$this->accrual_basis`
  - `priority`: `(int) $this->priority`
  - `valid_from`: `$this->valid_from?->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `is_active`: `(bool) $this->is_active`
  - `tiers`: `$this->whenLoaded('tiers', fn(): array => $this->tiers->map(static fn($tier): array => ['threshold_from' => (string) $tier->threshold_from, 'threshold_to' => $tier->threshold_to === null ? null : (string) $tier->threshold_to, 'rate' => (string) $tier->rate])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->resolver->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/agent-commissions/rules/{id}`

- **Route Name**: `agent-commissions.rules.update`
- **Action**: `Modules\AgentCommissions\Http\Controllers\CommissionRuleController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AgentCommissions\Http\Requests\SaveCommissionRuleRequest`
  - `authorize()`: `return Gate::allows('manage', CommissionRule::class);`
  - **Regole**:
    - `agent_profile_id`: `['nullable', 'uuid', Rule::exists('agc_agent_profiles', 'id')->where('tenant_id', $tenantId)]`
    - `name`: `[$creating ? 'required' : 'sometimes', 'string', 'max:160']`
    - `product_category_id`: `['nullable', 'uuid', Rule::exists('product_categories', 'id')->where('tenant_id', $tenantId)]`
    - `customer_id`: `['nullable', 'uuid', Rule::exists('contacts', 'id')->where('tenant_id', $tenantId)]`
    - `zone_id`: `['nullable', 'uuid', Rule::exists('agc_zones', 'id')->where('tenant_id', $tenantId)]`
    - `rate_type`: `[$creating ? 'required' : 'sometimes', Rule::enum(RateType::class)]`
    - `rate`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `fixed_amount`: `['nullable', 'numeric', 'min:0']`
    - `accrual_basis`: `['nullable', Rule::enum(AccrualBasis::class)]`
    - `priority`: `['sometimes', 'integer', 'min:1', 'max:100000']`
    - `valid_from`: `['nullable', 'date']`
    - `valid_to`: `['nullable', 'date', 'after_or_equal:valid_from']`
    - `is_active`: `['sometimes', 'boolean']`
    - `tiers`: `['nullable', 'array', 'max:20']`
    - `tiers.*.threshold_from`: `['required_with:tiers', 'numeric', 'min:0']`
    - `tiers.*.threshold_to`: `['nullable', 'numeric', 'gt:tiers.*.threshold_from']`
    - `tiers.*.rate`: `['required_with:tiers', 'numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AgentCommissions\Http\Resources\CommissionRuleResource`
  - `id`: `$this->id`
  - `agent_profile_id`: `$this->agent_profile_id`
  - `name`: `$this->name`
  - `product_category_id`: `$this->product_category_id`
  - `customer_id`: `$this->customer_id`
  - `zone_id`: `$this->zone_id`
  - `zone`: `$this->whenLoaded('zone', fn(): ?array => $this->zone === null ? null : ['id' => $this->zone->id, 'code' => $this->zone->code, 'name' => $this->zone->name])`
  - `rate_type`: `$this->rate_type`
  - `rate`: `(string) $this->rate`
  - `fixed_amount`: `$this->fixed_amount === null ? null : (string) $this->fixed_amount`
  - `accrual_basis`: `$this->accrual_basis`
  - `priority`: `(int) $this->priority`
  - `valid_from`: `$this->valid_from?->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `is_active`: `(bool) $this->is_active`
  - `tiers`: `$this->whenLoaded('tiers', fn(): array => $this->tiers->map(static fn($tier): array => ['threshold_from' => (string) $tier->threshold_from, 'threshold_to' => $tier->threshold_to === null ? null : (string) $tier->threshold_to, 'rate' => (string) $tier->rate])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'tiers'`
- **Service / Action Calls**: `$this->registry->updateRule()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/agent-commissions/rules/{id}`

- **Route Name**: `agent-commissions.rules.destroy`
- **Action**: `Modules\AgentCommissions\Http\Controllers\CommissionRuleController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registry->deleteRule()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/agent-commissions/statements`

- **Route Name**: `agent-commissions.statements.index`
- **Action**: `Modules\AgentCommissions\Http\Controllers\StatementController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AgentCommissions\Http\Requests\StatementIndexRequest`
  - `authorize()`: `return Gate::allows('viewAny', Statement::class);`
  - **Regole**:
    - `agent_profile_id`: `['nullable', 'uuid']`
    - `status`: `['nullable', 'string', 'max:20']`
    - `year`: `['nullable', 'integer', 'min:2000', 'max:2100']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\AgentCommissions\Http\Resources\StatementResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `agent_profile_id`: `$this->agent_profile_id`
  - `agent_name`: `$this->whenLoaded('agent', fn(): ?string => $this->agent?->representative?->name)`
  - `agent_email`: `$this->whenLoaded('agent', fn(): ?string => $this->agent?->representative?->email)`
  - `settlement_channel`: `$this->whenLoaded('agent', fn(): ?string => $this->agent?->settlement_channel)`
  - `period_type`: `$this->period_type`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `status`: `$this->status`
  - `currency`: `$this->currency`
  - `base_total`: `(string) $this->base_total`
  - `own_commission_total`: `(string) $this->own_commission_total`
  - `override_commission_total`: `(string) $this->override_commission_total`
  - `clawback_total`: `(string) $this->clawback_total`
  - `gross_commission`: `(string) $this->gross_commission`
  - `enasarco_base`: `(string) $this->enasarco_base`
  - `enasarco_agent`: `(string) $this->enasarco_agent`
  - `enasarco_company`: `(string) $this->enasarco_company`
  - `firr_accrual`: `(string) $this->firr_accrual`
  - `withholding_base`: `(string) $this->withholding_base`
  - `withholding_amount`: `(string) $this->withholding_amount`
  - `vat_amount`: `(string) $this->vat_amount`
  - `net_payable`: `(string) $this->net_payable`
  - `blocked_amount`: `(string) $this->blocked_amount`
  - `massimale_reached`: `(bool) $this->massimale_reached`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `self_billing_number`: `$this->self_billing_number`
  - `self_billing_date`: `$this->self_billing_date?->toDateString()`
  - `self_billing_payload`: `$this->self_billing_payload`
  - `paid_at`: `$this->paid_at?->toIso8601String()`
  - `payment_reference`: `$this->payment_reference`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `sent_to`: `$this->sent_to`
  - `sent_count`: `(int) $this->sent_count`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn($line): array => ['id' => $line->id, 'entry_id' => $line->entry_id, 'invoice_id' => $line->invoice_id, 'invoice_number' => $line->invoice_number, 'invoice_date' => $line->invoice_date?->toDateString(), 'customer_name' => $line->customer_name, 'role' => $line->role, 'accrual_basis' => $line->accrual_basis, 'base_amount' => (string) $line->base_amount, 'rate' => $line->rate === null ? null : (string) $line->rate, 'commission_amount' => (string) $line->commission_amount])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->list->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/agent-commissions/statements`

- **Route Name**: `agent-commissions.statements.store`
- **Action**: `Modules\AgentCommissions\Http\Controllers\StatementController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AgentCommissions\Http\Requests\GenerateStatementRequest`
  - `authorize()`: `return Gate::allows('manage', Statement::class);`
  - **Regole**:
    - `agent_profile_id`: `['required', 'uuid', Rule::exists('agc_agent_profiles', 'id')->where('tenant_id', $tenantId)]`
    - `period_start`: `['required', 'date']`
    - `period_end`: `['required', 'date', 'after_or_equal:period_start']`
    - `period_type`: `['sometimes', Rule::enum(PeriodType::class)]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\AgentCommissions\Http\Resources\StatementResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `agent_profile_id`: `$this->agent_profile_id`
  - `agent_name`: `$this->whenLoaded('agent', fn(): ?string => $this->agent?->representative?->name)`
  - `agent_email`: `$this->whenLoaded('agent', fn(): ?string => $this->agent?->representative?->email)`
  - `settlement_channel`: `$this->whenLoaded('agent', fn(): ?string => $this->agent?->settlement_channel)`
  - `period_type`: `$this->period_type`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `status`: `$this->status`
  - `currency`: `$this->currency`
  - `base_total`: `(string) $this->base_total`
  - `own_commission_total`: `(string) $this->own_commission_total`
  - `override_commission_total`: `(string) $this->override_commission_total`
  - `clawback_total`: `(string) $this->clawback_total`
  - `gross_commission`: `(string) $this->gross_commission`
  - `enasarco_base`: `(string) $this->enasarco_base`
  - `enasarco_agent`: `(string) $this->enasarco_agent`
  - `enasarco_company`: `(string) $this->enasarco_company`
  - `firr_accrual`: `(string) $this->firr_accrual`
  - `withholding_base`: `(string) $this->withholding_base`
  - `withholding_amount`: `(string) $this->withholding_amount`
  - `vat_amount`: `(string) $this->vat_amount`
  - `net_payable`: `(string) $this->net_payable`
  - `blocked_amount`: `(string) $this->blocked_amount`
  - `massimale_reached`: `(bool) $this->massimale_reached`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `self_billing_number`: `$this->self_billing_number`
  - `self_billing_date`: `$this->self_billing_date?->toDateString()`
  - `self_billing_payload`: `$this->self_billing_payload`
  - `paid_at`: `$this->paid_at?->toIso8601String()`
  - `payment_reference`: `$this->payment_reference`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `sent_to`: `$this->sent_to`
  - `sent_count`: `(int) $this->sent_count`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn($line): array => ['id' => $line->id, 'entry_id' => $line->entry_id, 'invoice_id' => $line->invoice_id, 'invoice_number' => $line->invoice_number, 'invoice_date' => $line->invoice_date?->toDateString(), 'customer_name' => $line->customer_name, 'role' => $line->role, 'accrual_basis' => $line->accrual_basis, 'base_amount' => (string) $line->base_amount, 'rate' => $line->rate === null ? null : (string) $line->rate, 'commission_amount' => (string) $line->commission_amount])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->generate->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/agent-commissions/statements/preview`

- **Route Name**: `agent-commissions.statements.preview`
- **Action**: `Modules\AgentCommissions\Http\Controllers\StatementController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AgentCommissions\Http\Requests\GenerateStatementRequest`
  - `authorize()`: `return Gate::allows('manage', Statement::class);`
  - **Regole**:
    - `agent_profile_id`: `['required', 'uuid', Rule::exists('agc_agent_profiles', 'id')->where('tenant_id', $tenantId)]`
    - `period_start`: `['required', 'date']`
    - `period_end`: `['required', 'date', 'after_or_equal:period_start']`
    - `period_type`: `['sometimes', Rule::enum(PeriodType::class)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->preview->handle(new PreviewStatementQuery($this->tenantId(), (string) $request->validated('agent_profile_id'), (string) $request->validated('period_start'), (string) $request->validated('period_end'))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->preview->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/agent-commissions/statements/{id}`

- **Route Name**: `agent-commissions.statements.show`
- **Action**: `Modules\AgentCommissions\Http\Controllers\StatementController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\AgentCommissions\Http\Resources\StatementResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `agent_profile_id`: `$this->agent_profile_id`
  - `agent_name`: `$this->whenLoaded('agent', fn(): ?string => $this->agent?->representative?->name)`
  - `agent_email`: `$this->whenLoaded('agent', fn(): ?string => $this->agent?->representative?->email)`
  - `settlement_channel`: `$this->whenLoaded('agent', fn(): ?string => $this->agent?->settlement_channel)`
  - `period_type`: `$this->period_type`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `status`: `$this->status`
  - `currency`: `$this->currency`
  - `base_total`: `(string) $this->base_total`
  - `own_commission_total`: `(string) $this->own_commission_total`
  - `override_commission_total`: `(string) $this->override_commission_total`
  - `clawback_total`: `(string) $this->clawback_total`
  - `gross_commission`: `(string) $this->gross_commission`
  - `enasarco_base`: `(string) $this->enasarco_base`
  - `enasarco_agent`: `(string) $this->enasarco_agent`
  - `enasarco_company`: `(string) $this->enasarco_company`
  - `firr_accrual`: `(string) $this->firr_accrual`
  - `withholding_base`: `(string) $this->withholding_base`
  - `withholding_amount`: `(string) $this->withholding_amount`
  - `vat_amount`: `(string) $this->vat_amount`
  - `net_payable`: `(string) $this->net_payable`
  - `blocked_amount`: `(string) $this->blocked_amount`
  - `massimale_reached`: `(bool) $this->massimale_reached`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `self_billing_number`: `$this->self_billing_number`
  - `self_billing_date`: `$this->self_billing_date?->toDateString()`
  - `self_billing_payload`: `$this->self_billing_payload`
  - `paid_at`: `$this->paid_at?->toIso8601String()`
  - `payment_reference`: `$this->payment_reference`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `sent_to`: `$this->sent_to`
  - `sent_count`: `(int) $this->sent_count`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn($line): array => ['id' => $line->id, 'entry_id' => $line->entry_id, 'invoice_id' => $line->invoice_id, 'invoice_number' => $line->invoice_number, 'invoice_date' => $line->invoice_date?->toDateString(), 'customer_name' => $line->customer_name, 'role' => $line->role, 'accrual_basis' => $line->accrual_basis, 'base_amount' => (string) $line->base_amount, 'rate' => $line->rate === null ? null : (string) $line->rate, 'commission_amount' => (string) $line->commission_amount])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->get->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/agent-commissions/statements/{id}/approve`

- **Route Name**: `agent-commissions.statements.approve`
- **Action**: `Modules\AgentCommissions\Http\Controllers\StatementController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AgentCommissions\Http\Requests\StatementActionRequest`
  - `authorize()`: `return Gate::allows('settle', Statement::class);`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AgentCommissions\Http\Resources\StatementResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `agent_profile_id`: `$this->agent_profile_id`
  - `agent_name`: `$this->whenLoaded('agent', fn(): ?string => $this->agent?->representative?->name)`
  - `agent_email`: `$this->whenLoaded('agent', fn(): ?string => $this->agent?->representative?->email)`
  - `settlement_channel`: `$this->whenLoaded('agent', fn(): ?string => $this->agent?->settlement_channel)`
  - `period_type`: `$this->period_type`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `status`: `$this->status`
  - `currency`: `$this->currency`
  - `base_total`: `(string) $this->base_total`
  - `own_commission_total`: `(string) $this->own_commission_total`
  - `override_commission_total`: `(string) $this->override_commission_total`
  - `clawback_total`: `(string) $this->clawback_total`
  - `gross_commission`: `(string) $this->gross_commission`
  - `enasarco_base`: `(string) $this->enasarco_base`
  - `enasarco_agent`: `(string) $this->enasarco_agent`
  - `enasarco_company`: `(string) $this->enasarco_company`
  - `firr_accrual`: `(string) $this->firr_accrual`
  - `withholding_base`: `(string) $this->withholding_base`
  - `withholding_amount`: `(string) $this->withholding_amount`
  - `vat_amount`: `(string) $this->vat_amount`
  - `net_payable`: `(string) $this->net_payable`
  - `blocked_amount`: `(string) $this->blocked_amount`
  - `massimale_reached`: `(bool) $this->massimale_reached`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `self_billing_number`: `$this->self_billing_number`
  - `self_billing_date`: `$this->self_billing_date?->toDateString()`
  - `self_billing_payload`: `$this->self_billing_payload`
  - `paid_at`: `$this->paid_at?->toIso8601String()`
  - `payment_reference`: `$this->payment_reference`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `sent_to`: `$this->sent_to`
  - `sent_count`: `(int) $this->sent_count`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn($line): array => ['id' => $line->id, 'entry_id' => $line->entry_id, 'invoice_id' => $line->invoice_id, 'invoice_number' => $line->invoice_number, 'invoice_date' => $line->invoice_date?->toDateString(), 'customer_name' => $line->customer_name, 'role' => $line->role, 'accrual_basis' => $line->accrual_basis, 'base_amount' => (string) $line->base_amount, 'rate' => $line->rate === null ? null : (string) $line->rate, 'commission_amount' => (string) $line->commission_amount])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Service / Action Calls**: `$this->approve->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/agent-commissions/statements/{id}/pay`

- **Route Name**: `agent-commissions.statements.pay`
- **Action**: `Modules\AgentCommissions\Http\Controllers\StatementController@pay`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AgentCommissions\Http\Requests\PayStatementRequest`
  - `authorize()`: `return Gate::allows('settle', Statement::class);`
  - **Regole**:
    - `reference`: `['nullable', 'string', 'max:120']`
    - `paid_on`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AgentCommissions\Http\Resources\StatementResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `agent_profile_id`: `$this->agent_profile_id`
  - `agent_name`: `$this->whenLoaded('agent', fn(): ?string => $this->agent?->representative?->name)`
  - `agent_email`: `$this->whenLoaded('agent', fn(): ?string => $this->agent?->representative?->email)`
  - `settlement_channel`: `$this->whenLoaded('agent', fn(): ?string => $this->agent?->settlement_channel)`
  - `period_type`: `$this->period_type`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `status`: `$this->status`
  - `currency`: `$this->currency`
  - `base_total`: `(string) $this->base_total`
  - `own_commission_total`: `(string) $this->own_commission_total`
  - `override_commission_total`: `(string) $this->override_commission_total`
  - `clawback_total`: `(string) $this->clawback_total`
  - `gross_commission`: `(string) $this->gross_commission`
  - `enasarco_base`: `(string) $this->enasarco_base`
  - `enasarco_agent`: `(string) $this->enasarco_agent`
  - `enasarco_company`: `(string) $this->enasarco_company`
  - `firr_accrual`: `(string) $this->firr_accrual`
  - `withholding_base`: `(string) $this->withholding_base`
  - `withholding_amount`: `(string) $this->withholding_amount`
  - `vat_amount`: `(string) $this->vat_amount`
  - `net_payable`: `(string) $this->net_payable`
  - `blocked_amount`: `(string) $this->blocked_amount`
  - `massimale_reached`: `(bool) $this->massimale_reached`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `self_billing_number`: `$this->self_billing_number`
  - `self_billing_date`: `$this->self_billing_date?->toDateString()`
  - `self_billing_payload`: `$this->self_billing_payload`
  - `paid_at`: `$this->paid_at?->toIso8601String()`
  - `payment_reference`: `$this->payment_reference`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `sent_to`: `$this->sent_to`
  - `sent_count`: `(int) $this->sent_count`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn($line): array => ['id' => $line->id, 'entry_id' => $line->entry_id, 'invoice_id' => $line->invoice_id, 'invoice_number' => $line->invoice_number, 'invoice_date' => $line->invoice_date?->toDateString(), 'customer_name' => $line->customer_name, 'role' => $line->role, 'accrual_basis' => $line->accrual_basis, 'base_amount' => (string) $line->base_amount, 'rate' => $line->rate === null ? null : (string) $line->rate, 'commission_amount' => (string) $line->commission_amount])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->pay->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/agent-commissions/statements/{id}/pdf`

- **Route Name**: `agent-commissions.statements.pdf`
- **Action**: `Modules\AgentCommissions\Http\Controllers\StatementController@pdf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->get->handle()`, `$this->renderer->pdf()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/agent-commissions/statements/{id}/self-billing`

- **Route Name**: `agent-commissions.statements.self-billing`
- **Action**: `Modules\AgentCommissions\Http\Controllers\StatementController@selfBilling`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AgentCommissions\Http\Requests\SelfBillingRequest`
  - `authorize()`: `return Gate::allows('settle', Statement::class);`
  - **Regole**:
    - `date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AgentCommissions\Http\Resources\StatementResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `agent_profile_id`: `$this->agent_profile_id`
  - `agent_name`: `$this->whenLoaded('agent', fn(): ?string => $this->agent?->representative?->name)`
  - `agent_email`: `$this->whenLoaded('agent', fn(): ?string => $this->agent?->representative?->email)`
  - `settlement_channel`: `$this->whenLoaded('agent', fn(): ?string => $this->agent?->settlement_channel)`
  - `period_type`: `$this->period_type`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `status`: `$this->status`
  - `currency`: `$this->currency`
  - `base_total`: `(string) $this->base_total`
  - `own_commission_total`: `(string) $this->own_commission_total`
  - `override_commission_total`: `(string) $this->override_commission_total`
  - `clawback_total`: `(string) $this->clawback_total`
  - `gross_commission`: `(string) $this->gross_commission`
  - `enasarco_base`: `(string) $this->enasarco_base`
  - `enasarco_agent`: `(string) $this->enasarco_agent`
  - `enasarco_company`: `(string) $this->enasarco_company`
  - `firr_accrual`: `(string) $this->firr_accrual`
  - `withholding_base`: `(string) $this->withholding_base`
  - `withholding_amount`: `(string) $this->withholding_amount`
  - `vat_amount`: `(string) $this->vat_amount`
  - `net_payable`: `(string) $this->net_payable`
  - `blocked_amount`: `(string) $this->blocked_amount`
  - `massimale_reached`: `(bool) $this->massimale_reached`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `self_billing_number`: `$this->self_billing_number`
  - `self_billing_date`: `$this->self_billing_date?->toDateString()`
  - `self_billing_payload`: `$this->self_billing_payload`
  - `paid_at`: `$this->paid_at?->toIso8601String()`
  - `payment_reference`: `$this->payment_reference`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `sent_to`: `$this->sent_to`
  - `sent_count`: `(int) $this->sent_count`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn($line): array => ['id' => $line->id, 'entry_id' => $line->entry_id, 'invoice_id' => $line->invoice_id, 'invoice_number' => $line->invoice_number, 'invoice_date' => $line->invoice_date?->toDateString(), 'customer_name' => $line->customer_name, 'role' => $line->role, 'accrual_basis' => $line->accrual_basis, 'base_amount' => (string) $line->base_amount, 'rate' => $line->rate === null ? null : (string) $line->rate, 'commission_amount' => (string) $line->commission_amount])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->selfBilling->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/agent-commissions/statements/{id}/send`

- **Route Name**: `agent-commissions.statements.send`
- **Action**: `Modules\AgentCommissions\Http\Controllers\StatementController@send`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AgentCommissions\Http\Requests\SendStatementRequest`
  - `authorize()`: `return Gate::allows('settle', Statement::class);`
  - **Regole**:
    - `recipient`: `['nullable', 'email', 'max:190']`
    - `locale`: `['nullable', 'string', 'in:it,en,de,fr']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AgentCommissions\Http\Resources\StatementResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `agent_profile_id`: `$this->agent_profile_id`
  - `agent_name`: `$this->whenLoaded('agent', fn(): ?string => $this->agent?->representative?->name)`
  - `agent_email`: `$this->whenLoaded('agent', fn(): ?string => $this->agent?->representative?->email)`
  - `settlement_channel`: `$this->whenLoaded('agent', fn(): ?string => $this->agent?->settlement_channel)`
  - `period_type`: `$this->period_type`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `status`: `$this->status`
  - `currency`: `$this->currency`
  - `base_total`: `(string) $this->base_total`
  - `own_commission_total`: `(string) $this->own_commission_total`
  - `override_commission_total`: `(string) $this->override_commission_total`
  - `clawback_total`: `(string) $this->clawback_total`
  - `gross_commission`: `(string) $this->gross_commission`
  - `enasarco_base`: `(string) $this->enasarco_base`
  - `enasarco_agent`: `(string) $this->enasarco_agent`
  - `enasarco_company`: `(string) $this->enasarco_company`
  - `firr_accrual`: `(string) $this->firr_accrual`
  - `withholding_base`: `(string) $this->withholding_base`
  - `withholding_amount`: `(string) $this->withholding_amount`
  - `vat_amount`: `(string) $this->vat_amount`
  - `net_payable`: `(string) $this->net_payable`
  - `blocked_amount`: `(string) $this->blocked_amount`
  - `massimale_reached`: `(bool) $this->massimale_reached`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `self_billing_number`: `$this->self_billing_number`
  - `self_billing_date`: `$this->self_billing_date?->toDateString()`
  - `self_billing_payload`: `$this->self_billing_payload`
  - `paid_at`: `$this->paid_at?->toIso8601String()`
  - `payment_reference`: `$this->payment_reference`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `sent_to`: `$this->sent_to`
  - `sent_count`: `(int) $this->sent_count`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn($line): array => ['id' => $line->id, 'entry_id' => $line->entry_id, 'invoice_id' => $line->invoice_id, 'invoice_number' => $line->invoice_number, 'invoice_date' => $line->invoice_date?->toDateString(), 'customer_name' => $line->customer_name, 'role' => $line->role, 'accrual_basis' => $line->accrual_basis, 'base_amount' => (string) $line->base_amount, 'rate' => $line->rate === null ? null : (string) $line->rate, 'commission_amount' => (string) $line->commission_amount])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->send->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/agent-commissions/statements/{id}/void`

- **Route Name**: `agent-commissions.statements.void`
- **Action**: `Modules\AgentCommissions\Http\Controllers\StatementController@void`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AgentCommissions\Http\Requests\StatementActionRequest`
  - `authorize()`: `return Gate::allows('settle', Statement::class);`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AgentCommissions\Http\Resources\StatementResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `agent_profile_id`: `$this->agent_profile_id`
  - `agent_name`: `$this->whenLoaded('agent', fn(): ?string => $this->agent?->representative?->name)`
  - `agent_email`: `$this->whenLoaded('agent', fn(): ?string => $this->agent?->representative?->email)`
  - `settlement_channel`: `$this->whenLoaded('agent', fn(): ?string => $this->agent?->settlement_channel)`
  - `period_type`: `$this->period_type`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `status`: `$this->status`
  - `currency`: `$this->currency`
  - `base_total`: `(string) $this->base_total`
  - `own_commission_total`: `(string) $this->own_commission_total`
  - `override_commission_total`: `(string) $this->override_commission_total`
  - `clawback_total`: `(string) $this->clawback_total`
  - `gross_commission`: `(string) $this->gross_commission`
  - `enasarco_base`: `(string) $this->enasarco_base`
  - `enasarco_agent`: `(string) $this->enasarco_agent`
  - `enasarco_company`: `(string) $this->enasarco_company`
  - `firr_accrual`: `(string) $this->firr_accrual`
  - `withholding_base`: `(string) $this->withholding_base`
  - `withholding_amount`: `(string) $this->withholding_amount`
  - `vat_amount`: `(string) $this->vat_amount`
  - `net_payable`: `(string) $this->net_payable`
  - `blocked_amount`: `(string) $this->blocked_amount`
  - `massimale_reached`: `(bool) $this->massimale_reached`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `self_billing_number`: `$this->self_billing_number`
  - `self_billing_date`: `$this->self_billing_date?->toDateString()`
  - `self_billing_payload`: `$this->self_billing_payload`
  - `paid_at`: `$this->paid_at?->toIso8601String()`
  - `payment_reference`: `$this->payment_reference`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `sent_to`: `$this->sent_to`
  - `sent_count`: `(int) $this->sent_count`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn($line): array => ['id' => $line->id, 'entry_id' => $line->entry_id, 'invoice_id' => $line->invoice_id, 'invoice_number' => $line->invoice_number, 'invoice_date' => $line->invoice_date?->toDateString(), 'customer_name' => $line->customer_name, 'role' => $line->role, 'accrual_basis' => $line->accrual_basis, 'base_amount' => (string) $line->base_amount, 'rate' => $line->rate === null ? null : (string) $line->rate, 'commission_amount' => (string) $line->commission_amount])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->void->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/agent-commissions/sync`

- **Route Name**: `agent-commissions.sync`
- **Action**: `Modules\AgentCommissions\Http\Controllers\LedgerController@sync`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AgentCommissions\Http\Requests\SyncCommissionsRequest`
  - `authorize()`: `return Gate::allows('manage', CommissionEntry::class);`
  - **Regole**:
    - `from`: `['nullable', 'date', 'required_with:to']`
    - `to`: `['nullable', 'date', 'after_or_equal:from', 'required_with:from']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($result, $this->message('synced'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sync->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/agent-commissions/zones`

- **Route Name**: `agent-commissions.zones.index`
- **Action**: `Modules\AgentCommissions\Http\Controllers\ZoneController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\AgentCommissions\Http\Resources\ZoneResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `country`: `$this->country`
  - `regions`: `$this->regions ?? []`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registry->zones()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/agent-commissions/zones`

- **Route Name**: `agent-commissions.zones.store`
- **Action**: `Modules\AgentCommissions\Http\Controllers\ZoneController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AgentCommissions\Http\Requests\SaveZoneRequest`
  - `authorize()`: `return Gate::allows('manage', Zone::class);`
  - **Regole**:
    - `code`: `[$creating ? 'required' : 'sometimes', 'string', 'max:40', $unique]`
    - `name`: `[$creating ? 'required' : 'sometimes', 'string', 'max:160']`
    - `country`: `['nullable', 'string', 'size:2']`
    - `regions`: `['nullable', 'array', 'max:200']`
    - `regions.*`: `['string', 'max:20']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\AgentCommissions\Http\Resources\ZoneResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `country`: `$this->country`
  - `regions`: `$this->regions ?? []`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registry->saveZone()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/agent-commissions/zones/{id}`

- **Route Name**: `agent-commissions.zones.update`
- **Action**: `Modules\AgentCommissions\Http\Controllers\ZoneController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AgentCommissions\Http\Requests\SaveZoneRequest`
  - `authorize()`: `return Gate::allows('manage', Zone::class);`
  - **Regole**:
    - `code`: `[$creating ? 'required' : 'sometimes', 'string', 'max:40', $unique]`
    - `name`: `[$creating ? 'required' : 'sometimes', 'string', 'max:160']`
    - `country`: `['nullable', 'string', 'size:2']`
    - `regions`: `['nullable', 'array', 'max:200']`
    - `regions.*`: `['string', 'max:20']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AgentCommissions\Http\Resources\ZoneResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `country`: `$this->country`
  - `regions`: `$this->regions ?? []`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registry->saveZone()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/agent-commissions/zones/{id}`

- **Route Name**: `agent-commissions.zones.destroy`
- **Action**: `Modules\AgentCommissions\Http\Controllers\ZoneController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:agent_commissions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registry->deleteZone()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

