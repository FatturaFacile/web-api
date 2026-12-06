# Modulo: TIME TRAVEL

Totale endpoint: **5**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/time-travel/audit-integrity` | `time-travel.audit-integrity` | `Modules\TimeTravel\Http\Controllers\TimeTravelController@auditIntegrity` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:time_travel` |
| `POST` | `/api/v1/time-travel/checkpoints/generate` | `time-travel.checkpoints.generate` | `Modules\TimeTravel\Http\Controllers\TimeTravelController@generateCheckpoints` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:time_travel` |
| `GET|HEAD` | `/api/v1/time-travel/cut-off-diff` | `time-travel.cut-off-diff` | `Modules\TimeTravel\Http\Controllers\TimeTravelController@cutOffDiff` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:time_travel` |
| `GET|HEAD` | `/api/v1/time-travel/state` | `time-travel.state` | `Modules\TimeTravel\Http\Controllers\TimeTravelController@state` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:time_travel` |
| `POST` | `/api/v1/time-travel/what-if-replay` | `time-travel.what-if-replay` | `Modules\TimeTravel\Http\Controllers\TimeTravelController@whatIfReplay` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:time_travel` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/time-travel/audit-integrity`

- **Route Name**: `time-travel.audit-integrity`
- **Action**: `Modules\TimeTravel\Http\Controllers\TimeTravelController@auditIntegrity`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:time_travel`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TimeTravel\Http\Requests\AuditIntegrityRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `from_date`: `['required', 'date_format:Y-m-d']`
    - `to_date`: `['required', 'date_format:Y-m-d', 'after_or_equal:from_date']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\TimeTravel\Http\Resources\IntegrityProofResource`
  - `__raw__`: `$proof->toArray()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/time-travel/checkpoints/generate`

- **Route Name**: `time-travel.checkpoints.generate`
- **Action**: `Modules\TimeTravel\Http\Controllers\TimeTravelController@generateCheckpoints`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:time_travel`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TimeTravel\Http\Requests\GenerateCheckpointsRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `aggregate_type`: `['nullable', 'string', Rule::in(AggregateType::values())]`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\TimeTravel\Http\Resources\CheckpointResource`
  - `id`: `$checkpoint->id`
  - `aggregate_type`: `$checkpoint->aggregateType->value`
  - `valid_at`: `Instant::iso($checkpoint->validAt)`
  - `recorded_at`: `Instant::iso($checkpoint->recordedAt)`
  - `event_count`: `$checkpoint->eventCount`
  - `merkle_root`: `$checkpoint->merkleRoot`
  - `last_sequence_number`: `$checkpoint->lastSequenceNumber`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/time-travel/cut-off-diff`

- **Route Name**: `time-travel.cut-off-diff`
- **Action**: `Modules\TimeTravel\Http\Controllers\TimeTravelController@cutOffDiff`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:time_travel`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TimeTravel\Http\Requests\CutOffDiffRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `domain`: `['required', 'string', Rule::in(QueryDomain::values())]`
    - `valid_at`: `['required', 'date']`
    - `known_at_from`: `['required', 'date']`
    - `known_at_to`: `['required', 'date', 'after_or_equal:known_at_from']`
    - `account_id`: `['nullable', 'string', 'max:64', Rule::requiredIf(fn(): bool => $this->input('domain') === QueryDomain::AccountLedger->value)]`
    - `ledger_type`: `['nullable', 'string', 'max:32']`
    - `partner_type`: `['nullable', 'string', Rule::in(['customer', 'supplier'])]`
    - `partner_id`: `['nullable', 'string', 'max:64']`
    - `warehouse_id`: `['nullable', 'string', 'max:64']`
    - `item_id`: `['nullable', 'string', 'max:64']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\TimeTravel\Http\Resources\CutOffDiffResource`
  - `__raw__`: `$comparison->toArray()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/time-travel/state`

- **Route Name**: `time-travel.state`
- **Action**: `Modules\TimeTravel\Http\Controllers\TimeTravelController@state`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:time_travel`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TimeTravel\Http\Requests\StateRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `domain`: `['required', 'string', Rule::in(QueryDomain::values())]`
    - `valid_at`: `['required', 'date']`
    - `known_at`: `['required', 'date']`
    - `account_id`: `['nullable', 'string', 'max:64', Rule::requiredIf(fn(): bool => $this->input('domain') === QueryDomain::AccountLedger->value)]`
    - `ledger_type`: `['nullable', 'string', 'max:32']`
    - `partner_type`: `['nullable', 'string', Rule::in(['customer', 'supplier'])]`
    - `partner_id`: `['nullable', 'string', 'max:64']`
    - `warehouse_id`: `['nullable', 'string', 'max:64']`
    - `item_id`: `['nullable', 'string', 'max:64']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\TimeTravel\Http\Resources\StateResource`
  - `domain`: `$state['domain']`
  - `coordinate`: `$state['coordinate']`
  - `rows`: `$state['rows']`
  - `totals`: `$state['totals']`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/time-travel/what-if-replay`

- **Route Name**: `time-travel.what-if-replay`
- **Action**: `Modules\TimeTravel\Http\Controllers\TimeTravelController@whatIfReplay`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:time_travel`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TimeTravel\Http\Requests\WhatIfReplayRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `valid_at`: `['required', 'date']`
    - `known_at`: `['required', 'date']`
    - `valuation_method`: `['required', 'string', Rule::in(ValuationMethod::values())]`
    - `warehouse_id`: `['nullable', 'string', 'max:64']`
    - `item_id`: `['nullable', 'string', 'max:64']`
    - `simulation_name`: `['nullable', 'string', 'max:160']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\TimeTravel\Http\Resources\WhatIfRunResource`
  - `id`: `$this->id`
  - `simulation_name`: `$this->simulation_name`
  - `valuation_method`: `$this->valuation_method`
  - `target_valid_at`: `Instant::iso(Instant::from((string) $this->target_valid_at))`
  - `target_known_at`: `Instant::iso(Instant::from((string) $this->target_known_at))`
  - `baseline_summary`: `$this->baseline_summary`
  - `simulated_summary`: `$this->simulated_summary`
  - `delta_summary`: `$this->delta_summary`
  - `items`: `$this->items ?? []`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

