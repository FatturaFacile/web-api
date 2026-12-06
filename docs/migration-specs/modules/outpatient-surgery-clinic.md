# Modulo: OUTPATIENT SURGERY CLINIC

Totale endpoint: **42**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/surgery-clinic/billing/profile` | `surgery-clinic.billing.profile` | `Modules\OutpatientSurgeryClinic\Http\Controllers\BillingController@profile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic` |
| `PUT` | `/api/v1/surgery-clinic/billing/profile` | `surgery-clinic.billing.profile.update` | `Modules\OutpatientSurgeryClinic\Http\Controllers\BillingController@updateProfile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic` |
| `GET|HEAD` | `/api/v1/surgery-clinic/board` | `surgery-clinic.board` | `Modules\OutpatientSurgeryClinic\Http\Controllers\DictionaryController@board` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic` |
| `GET|HEAD` | `/api/v1/surgery-clinic/claims/{id}/payload` | `surgery-clinic.claims.payload` | `Modules\OutpatientSurgeryClinic\Http\Controllers\BillingController@payload` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic` |
| `GET|HEAD` | `/api/v1/surgery-clinic/dashboard` | `surgery-clinic.dashboard` | `Modules\OutpatientSurgeryClinic\Http\Controllers\DictionaryController@dashboard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic` |
| `GET|HEAD` | `/api/v1/surgery-clinic/dictionary` | `surgery-clinic.dictionary.alias` | `Modules\OutpatientSurgeryClinic\Http\Controllers\DictionaryController@dictionary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic` |
| `GET|HEAD` | `/api/v1/surgery-clinic/doctor-portal` | `surgery-clinic.doctor-portal` | `Modules\OutpatientSurgeryClinic\Http\Controllers\FeeController@portal` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic_doctor` |
| `GET|HEAD` | `/api/v1/surgery-clinic/doctor-portal/dictionary` | `surgery-clinic.doctor-portal.dictionary` | `Modules\OutpatientSurgeryClinic\Http\Controllers\DictionaryController@doctorDictionary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic_doctor` |
| `GET|HEAD` | `/api/v1/surgery-clinic/fees/overview` | `surgery-clinic.fees.overview` | `Modules\OutpatientSurgeryClinic\Http\Controllers\FeeController@overview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic` |
| `POST` | `/api/v1/surgery-clinic/fees/reconcile` | `surgery-clinic.fees.reconcile` | `Modules\OutpatientSurgeryClinic\Http\Controllers\FeeController@reconcile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic` |
| `POST` | `/api/v1/surgery-clinic/fees/settle/{staffId}` | `surgery-clinic.fees.settle` | `Modules\OutpatientSurgeryClinic\Http\Controllers\FeeController@settle` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic` |
| `GET|HEAD` | `/api/v1/surgery-clinic/fees/settlements` | `surgery-clinic.fees.settlements` | `Modules\OutpatientSurgeryClinic\Http\Controllers\FeeController@settlements` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic` |
| `GET|HEAD` | `/api/v1/surgery-clinic/fees/splits` | `surgery-clinic.fees.splits` | `Modules\OutpatientSurgeryClinic\Http\Controllers\FeeController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic` |
| `GET|HEAD` | `/api/v1/surgery-clinic/kits/{id}/cycles` | `surgery-clinic.kits.cycles` | `Modules\OutpatientSurgeryClinic\Http\Controllers\MasterDataController@cycles` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic` |
| `POST` | `/api/v1/surgery-clinic/kits/{id}/sterilize` | `surgery-clinic.kits.sterilize` | `Modules\OutpatientSurgeryClinic\Http\Controllers\MasterDataController@sterilize` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic` |
| `GET|HEAD` | `/api/v1/surgery-clinic/master/{entity}` | `surgery-clinic.master.index` | `Modules\OutpatientSurgeryClinic\Http\Controllers\MasterDataController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic` |
| `POST` | `/api/v1/surgery-clinic/master/{entity}` | `surgery-clinic.master.store` | `Modules\OutpatientSurgeryClinic\Http\Controllers\MasterDataController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic` |
| `PUT` | `/api/v1/surgery-clinic/master/{entity}/{id}` | `surgery-clinic.master.update` | `Modules\OutpatientSurgeryClinic\Http\Controllers\MasterDataController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic` |
| `DELETE` | `/api/v1/surgery-clinic/master/{entity}/{id}` | `surgery-clinic.master.destroy` | `Modules\OutpatientSurgeryClinic\Http\Controllers\MasterDataController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic` |
| `GET|HEAD` | `/api/v1/surgery-clinic/narcotics-register` | `surgery-clinic.narcotics-register` | `Modules\OutpatientSurgeryClinic\Http\Controllers\SafetyController@register` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic` |
| `GET|HEAD` | `/api/v1/surgery-clinic/procedures` | `surgery-clinic.procedures.index` | `Modules\OutpatientSurgeryClinic\Http\Controllers\ProcedureController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic` |
| `POST` | `/api/v1/surgery-clinic/procedures` | `surgery-clinic.procedures.store` | `Modules\OutpatientSurgeryClinic\Http\Controllers\ProcedureController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic` |
| `POST` | `/api/v1/surgery-clinic/procedures/availability` | `surgery-clinic.procedures.availability` | `Modules\OutpatientSurgeryClinic\Http\Controllers\ProcedureController@availability` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic` |
| `GET|HEAD` | `/api/v1/surgery-clinic/procedures/{id}` | `surgery-clinic.procedures.show` | `Modules\OutpatientSurgeryClinic\Http\Controllers\ProcedureController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic` |
| `PUT` | `/api/v1/surgery-clinic/procedures/{id}` | `surgery-clinic.procedures.update` | `Modules\OutpatientSurgeryClinic\Http\Controllers\ProcedureController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic` |
| `POST` | `/api/v1/surgery-clinic/procedures/{id}/advance` | `surgery-clinic.procedures.advance` | `Modules\OutpatientSurgeryClinic\Http\Controllers\ProcedureController@advance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic` |
| `PUT` | `/api/v1/surgery-clinic/procedures/{id}/anesthesia` | `surgery-clinic.procedures.anesthesia` | `Modules\OutpatientSurgeryClinic\Http\Controllers\ProcedureController@anesthesia` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic` |
| `POST` | `/api/v1/surgery-clinic/procedures/{id}/billing/export` | `surgery-clinic.billing.export` | `Modules\OutpatientSurgeryClinic\Http\Controllers\BillingController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic` |
| `POST` | `/api/v1/surgery-clinic/procedures/{id}/billing/invoice` | `surgery-clinic.billing.invoice` | `Modules\OutpatientSurgeryClinic\Http\Controllers\BillingController@invoice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic` |
| `POST` | `/api/v1/surgery-clinic/procedures/{id}/billing/preview` | `surgery-clinic.billing.preview` | `Modules\OutpatientSurgeryClinic\Http\Controllers\BillingController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic` |
| `POST` | `/api/v1/surgery-clinic/procedures/{id}/billing/split` | `surgery-clinic.billing.split` | `Modules\OutpatientSurgeryClinic\Http\Controllers\BillingController@split` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic` |
| `POST` | `/api/v1/surgery-clinic/procedures/{id}/cancel` | `surgery-clinic.procedures.cancel` | `Modules\OutpatientSurgeryClinic\Http\Controllers\ProcedureController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic` |
| `GET|HEAD` | `/api/v1/surgery-clinic/procedures/{id}/checklists` | `surgery-clinic.checklists.index` | `Modules\OutpatientSurgeryClinic\Http\Controllers\SafetyController@checklists` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic` |
| `POST` | `/api/v1/surgery-clinic/procedures/{id}/checklists/{phase}/complete` | `surgery-clinic.checklists.complete` | `Modules\OutpatientSurgeryClinic\Http\Controllers\SafetyController@complete` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic` |
| `GET|HEAD` | `/api/v1/surgery-clinic/procedures/{id}/claims` | `surgery-clinic.claims.index` | `Modules\OutpatientSurgeryClinic\Http\Controllers\BillingController@claims` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic` |
| `POST` | `/api/v1/surgery-clinic/procedures/{id}/counts` | `surgery-clinic.procedures.counts` | `Modules\OutpatientSurgeryClinic\Http\Controllers\ProcedureController@counts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic` |
| `GET|HEAD` | `/api/v1/surgery-clinic/procedures/{id}/drugs` | `surgery-clinic.drugs.index` | `Modules\OutpatientSurgeryClinic\Http\Controllers\SafetyController@drugs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic` |
| `POST` | `/api/v1/surgery-clinic/procedures/{id}/drugs` | `surgery-clinic.drugs.store` | `Modules\OutpatientSurgeryClinic\Http\Controllers\SafetyController@administer` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic` |
| `POST` | `/api/v1/surgery-clinic/procedures/{id}/fees/calculate` | `surgery-clinic.fees.calculate` | `Modules\OutpatientSurgeryClinic\Http\Controllers\FeeController@calculate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic` |
| `GET|HEAD` | `/api/v1/surgery-clinic/procedures/{id}/implants` | `surgery-clinic.implants.index` | `Modules\OutpatientSurgeryClinic\Http\Controllers\SafetyController@implants` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic` |
| `POST` | `/api/v1/surgery-clinic/procedures/{id}/implants` | `surgery-clinic.implants.store` | `Modules\OutpatientSurgeryClinic\Http\Controllers\SafetyController@logImplant` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic` |
| `GET|HEAD` | `/api/v1/verticals/surgery-clinic/dictionary` | `surgery-clinic.dictionary` | `Modules\OutpatientSurgeryClinic\Http\Controllers\DictionaryController@dictionary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/surgery-clinic/billing/profile`

- **Route Name**: `surgery-clinic.billing.profile`
- **Action**: `Modules\OutpatientSurgeryClinic\Http\Controllers\BillingController@profile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\OutpatientSurgeryClinic\Http\Resources\BillingProfileResource`
  - `id`: `$this->id`
  - `zsr_number`: `$this->zsr_number`
  - `gln`: `$this->gln`
  - `canton`: `$this->canton`
  - `structure_code`: `$this->structure_code`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/surgery-clinic/billing/profile`

- **Route Name**: `surgery-clinic.billing.profile.update`
- **Action**: `Modules\OutpatientSurgeryClinic\Http\Controllers\BillingController@updateProfile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OutpatientSurgeryClinic\Http\Requests\BillingProfileRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `zsr_number`: `['nullable', 'string', 'max:20']`
    - `gln`: `['nullable', 'string', 'max:20']`
    - `canton`: `['nullable', 'string', 'size:2']`
    - `structure_code`: `['nullable', 'string', 'max:20']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\OutpatientSurgeryClinic\Http\Resources\BillingProfileResource`
  - `id`: `$this->id`
  - `zsr_number`: `$this->zsr_number`
  - `gln`: `$this->gln`
  - `canton`: `$this->canton`
  - `structure_code`: `$this->structure_code`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/surgery-clinic/board`

- **Route Name**: `surgery-clinic.board`
- **Action**: `Modules\OutpatientSurgeryClinic\Http\Controllers\DictionaryController@board`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `date`
  - `days` (default: `1`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($queries->board(is_string($date) ? $date : null, (int) $request->query('days', 1)), $this->message('board_loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/surgery-clinic/claims/{id}/payload`

- **Route Name**: `surgery-clinic.claims.payload`
- **Action**: `Modules\OutpatientSurgeryClinic\Http\Controllers\BillingController@payload`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($claim->xml_payload === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/surgery-clinic/dashboard`

- **Route Name**: `surgery-clinic.dashboard`
- **Action**: `Modules\OutpatientSurgeryClinic\Http\Controllers\DictionaryController@dashboard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($queries->dashboard(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/surgery-clinic/dictionary`

- **Route Name**: `surgery-clinic.dictionary.alias`
- **Action**: `Modules\OutpatientSurgeryClinic\Http\Controllers\DictionaryController@dictionary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['locale' => $locale, 'texts' => $dictionary->texts($locale), 'catalogs' => $queries->catalogs()], $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/surgery-clinic/doctor-portal`

- **Route Name**: `surgery-clinic.doctor-portal`
- **Action**: `Modules\OutpatientSurgeryClinic\Http\Controllers\FeeController@portal`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic_doctor`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `staff_member_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\OutpatientSurgeryClinic\Http\Resources\ProcedureResource`
  - `id`: `$this->id`
  - `procedure_code`: `$this->procedure_code`
  - `patient_reference`: `$this->patient_reference`
  - `patient_name`: `$this->patient_name`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `care_setting`: `$this->care_setting->value`
  - `tariff_system`: `$this->tariff_system`
  - `tariff_code`: `$this->tariff_code`
  - `procedure_name`: `$this->procedure_name`
  - `status`: `$this->status->value`
  - `operating_room_id`: `$this->operating_room_id`
  - `recovery_room_id`: `$this->recovery_room_id`
  - `lead_surgeon_id`: `$this->lead_surgeon_id`
  - `assistant_surgeon_id`: `$this->assistant_surgeon_id`
  - `anesthesiologist_id`: `$this->anesthesiologist_id`
  - `scrub_nurse_id`: `$this->scrub_nurse_id`
  - `sterile_instrument_kit_id`: `$this->sterile_instrument_kit_id`
  - `prep_start_at`: `$this->prep_start_at->toIso8601String()`
  - `surgery_start_at`: `$this->surgery_start_at->toIso8601String()`
  - `surgery_end_at`: `$this->surgery_end_at->toIso8601String()`
  - `blocked_until_at`: `$this->blocked_until_at->toIso8601String()`
  - `recovery_start_at`: `$this->recovery_start_at?->toIso8601String()`
  - `recovery_end_at`: `$this->recovery_end_at?->toIso8601String()`
  - `prep_minutes`: `$this->prep_minutes`
  - `duration_minutes`: `$this->duration_minutes`
  - `turnover_minutes`: `$this->turnover_minutes`
  - `sanitization_minutes`: `$this->sanitization_minutes`
  - `recovery_minutes`: `$this->recovery_minutes`
  - `counts`: `['gauze_initial' => $this->gauze_count_initial, 'gauze_final' => $this->gauze_count_final, 'instruments_initial' => $this->instrument_count_initial, 'instruments_final' => $this->instrument_count_final, 'reconciled' => $this->counts_reconciled, 'mismatch' => $this->gauze_count_final !== null && !$this->counts_reconciled]`
  - `incision_at`: `$this->incision_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `billable_amount`: `(float) $this->billable_amount`
  - `room_rental_amount`: `(float) $this->room_rental_amount`
  - `materials_amount`: `(float) $this->materials_amount`
  - `currency`: `$this->currency`
  - `invoice_id`: `$this->invoice_id`
  - `customer_id`: `$this->customer_id`
  - `team`: `['lead_surgeon' => $this->whenLoaded('leadSurgeon', fn() => $this->leadSurgeon->name), 'assistant_surgeon' => $this->whenLoaded('assistantSurgeon', fn() => $this->assistantSurgeon?->name), 'anesthesiologist' => $this->whenLoaded('anesthesiologist', fn() => $this->anesthesiologist->name), 'scrub_nurse' => $this->whenLoaded('scrubNurse', fn() => $this->scrubNurse->name)]`
  - `operating_room`: `$this->whenLoaded('operatingRoom', fn() => ['id' => (string) $this->operatingRoom->id, 'code' => $this->operatingRoom->code, 'name' => $this->operatingRoom->name])`
  - `recovery_room`: `$this->whenLoaded('recoveryRoom', fn() => $this->recoveryRoom === null ? null : ['id' => (string) $this->recoveryRoom->id, 'code' => $this->recoveryRoom->code, 'name' => $this->recoveryRoom->name])`
  - `kit`: `$this->whenLoaded('kit', fn() => $this->kit === null ? null : ['id' => (string) $this->kit->id, 'code' => $this->kit->code, 'name' => $this->kit->name, 'status' => $this->kit->status->value])`
  - `patient_birth_date`: `$this->when($detail, fn() => $this->patient_birth_date)`
  - `patient_insurance_number`: `$this->when($detail, fn() => $this->patient_insurance_number)`
  - `clinical_notes`: `$this->when($detail, fn() => $this->clinical_notes)`
  - `anesthesia_record`: `$this->when($detail, fn() => $this->anesthesia_record === null ? null : json_decode($this->anesthesia_record, true))`
  - `checklists`: `$this->whenLoaded('checklists', fn() => ChecklistResource::collection($this->checklists))`
  - `implants`: `$this->whenLoaded('implants', fn() => ImplantLogResource::collection($this->implants))`
  - `drugs`: `$this->whenLoaded('drugs', fn() => DrugAdministrationResource::collection($this->drugs))`
  - `claims`: `$this->whenLoaded('claims', fn() => ClaimResource::collection($this->claims))`
  - `fee_splits`: `$this->whenLoaded('feeSplits', fn() => FeeSplitResource::collection($this->feeSplits))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\OutpatientSurgeryClinic\Http\Resources\ChecklistResource`**:
    - `id`: `$this->id`
    - `surgical_procedure_id`: `$this->surgical_procedure_id`
    - `phase`: `$this->phase->value`
    - `items`: `$this->items`
    - `status`: `$this->status->value`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
    - `signed_by`: `$this->signed_by`
    - `signature_hash`: `$this->signature_hash`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\OutpatientSurgeryClinic\Http\Resources\ImplantLogResource`**:
    - `id`: `$this->id`
    - `surgical_procedure_id`: `$this->surgical_procedure_id`
    - `udi_barcode`: `$this->udi_barcode`
    - `gtin`: `$this->gtin`
    - `lot_number`: `$this->lot_number`
    - `serial_number`: `$this->serial_number`
    - `expiry_date`: `$this->expiry_date?->toDateString()`
    - `device_name`: `$this->device_name`
    - `manufacturer`: `$this->manufacturer`
    - `quantity`: `(int) $this->quantity`
    - `implanted_at`: `$this->implanted_at->toIso8601String()`
    - `is_consignment`: `(bool) $this->is_consignment`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\OutpatientSurgeryClinic\Http\Resources\DrugAdministrationResource`**:
    - `id`: `$this->id`
    - `surgical_procedure_id`: `$this->surgical_procedure_id`
    - `drug_name`: `$this->drug_name`
    - `atc_code`: `$this->atc_code`
    - `lot_number`: `$this->lot_number`
    - `quantity`: `(float) $this->quantity`
    - `wasted_quantity`: `(float) $this->wasted_quantity`
    - `unit`: `$this->unit`
    - `route`: `$this->route->value`
    - `is_narcotic`: `(bool) $this->is_narcotic`
    - `register_number`: `$this->register_number === null ? null : (int) $this->register_number`
    - `administered_by_id`: `$this->administered_by_id`
    - `witness_id`: `$this->witness_id`
    - `administered_at`: `$this->administered_at->toIso8601String()`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `administered_by`: `$this->whenLoaded('administeredBy', fn() => $this->administeredBy->name)`
    - `witness`: `$this->whenLoaded('witness', fn() => $this->witness?->name)`
  - **Nested Resource `Modules\OutpatientSurgeryClinic\Http\Resources\ClaimResource`**:
    - `id`: `$this->id`
    - `surgical_procedure_id`: `$this->surgical_procedure_id`
    - `clinic_payer_convention_id`: `$this->clinic_payer_convention_id`
    - `sequence`: `(int) $this->sequence`
    - `payer_type`: `$this->payer_type->value`
    - `payer_name`: `$this->payer_name`
    - `gross_amount`: `(float) $this->gross_amount`
    - `covered_amount`: `(float) $this->covered_amount`
    - `deductible_amount`: `(float) $this->deductible_amount`
    - `copay_amount`: `(float) $this->copay_amount`
    - `excess_amount`: `(float) $this->excess_amount`
    - `patient_amount`: `(float) $this->patient_amount`
    - `coverage_rules`: `$this->coverage_rules`
    - `currency`: `$this->currency`
    - `status`: `$this->status->value`
    - `flow_type`: `$this->flow_type?->value`
    - `xml_checksum`: `$this->xml_checksum`
    - `protocol`: `$this->protocol`
    - `invoice_id`: `$this->invoice_id`
    - `has_payload`: `$this->xml_payload !== null`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\OutpatientSurgeryClinic\Http\Resources\FeeSplitResource`**:
    - `id`: `$this->id`
    - `surgical_procedure_id`: `$this->surgical_procedure_id`
    - `clinic_staff_member_id`: `$this->clinic_staff_member_id`
    - `role`: `$this->role->value`
    - `rule_type`: `$this->rule_type->value`
    - `rule_value`: `(float) $this->rule_value`
    - `gross_amount`: `(float) $this->gross_amount`
    - `room_rental_deduction`: `(float) $this->room_rental_deduction`
    - `materials_deduction`: `(float) $this->materials_deduction`
    - `accrued_amount`: `(float) $this->accrued_amount`
    - `collected_amount`: `(float) $this->collected_amount`
    - `settled_amount`: `(float) $this->settled_amount`
    - `status`: `$this->status->value`
    - `currency`: `$this->currency`
    - `liquidatable_amount`: `max(0.0, round((float) $this->collected_amount - (float) $this->settled_amount, 2))`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `staff_member`: `$this->whenLoaded('staffMember', fn() => $this->staffMember === null ? null : ['id' => (string) $this->staffMember->id, 'name' => $this->staffMember->name])`
    - `procedure`: `$this->whenLoaded('procedure', fn() => ['id' => (string) $this->procedure->id, 'procedure_code' => $this->procedure->procedure_code, 'procedure_name' => $this->procedure->procedure_name, 'surgery_start_at' => $this->procedure->surgery_start_at->toIso8601String(), 'invoice_id' => $this->procedure->invoice_id])`
- **JsonResource**: `Modules\OutpatientSurgeryClinic\Http\Resources\FeeSplitResource`
  - `id`: `$this->id`
  - `surgical_procedure_id`: `$this->surgical_procedure_id`
  - `clinic_staff_member_id`: `$this->clinic_staff_member_id`
  - `role`: `$this->role->value`
  - `rule_type`: `$this->rule_type->value`
  - `rule_value`: `(float) $this->rule_value`
  - `gross_amount`: `(float) $this->gross_amount`
  - `room_rental_deduction`: `(float) $this->room_rental_deduction`
  - `materials_deduction`: `(float) $this->materials_deduction`
  - `accrued_amount`: `(float) $this->accrued_amount`
  - `collected_amount`: `(float) $this->collected_amount`
  - `settled_amount`: `(float) $this->settled_amount`
  - `status`: `$this->status->value`
  - `currency`: `$this->currency`
  - `liquidatable_amount`: `max(0.0, round((float) $this->collected_amount - (float) $this->settled_amount, 2))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `staff_member`: `$this->whenLoaded('staffMember', fn() => $this->staffMember === null ? null : ['id' => (string) $this->staffMember->id, 'name' => $this->staffMember->name])`
  - `procedure`: `$this->whenLoaded('procedure', fn() => ['id' => (string) $this->procedure->id, 'procedure_code' => $this->procedure->procedure_code, 'procedure_name' => $this->procedure->procedure_name, 'surgery_start_at' => $this->procedure->surgery_start_at->toIso8601String(), 'invoice_id' => $this->procedure->invoice_id])`
- **JsonResource**: `Modules\OutpatientSurgeryClinic\Http\Resources\SettlementResource`
  - `id`: `$this->id`
  - `clinic_staff_member_id`: `$this->clinic_staff_member_id`
  - `statement_number`: `$this->statement_number`
  - `total_amount`: `(float) $this->total_amount`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `settled_on`: `$this->settled_on->toDateString()`
  - `settled_by`: `$this->settled_by`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `items`: `$this->whenLoaded('items', fn() => $this->items->map(fn($item): array => ['id' => (string) $item->id, 'doctor_fee_split_id' => (string) $item->doctor_fee_split_id, 'amount' => (float) $item->amount])->values()->all())`
  - `staff_member`: `$this->whenLoaded('staffMember', fn() => $this->staffMember->name)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($member === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/surgery-clinic/doctor-portal/dictionary`

- **Route Name**: `surgery-clinic.doctor-portal.dictionary`
- **Action**: `Modules\OutpatientSurgeryClinic\Http\Controllers\DictionaryController@doctorDictionary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic_doctor`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['locale' => $locale, 'texts' => $dictionary->texts($locale), 'catalogs' => []], $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/surgery-clinic/fees/overview`

- **Route Name**: `surgery-clinic.fees.overview`
- **Action**: `Modules\OutpatientSurgeryClinic\Http\Controllers\FeeController@overview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($queries->feeOverview(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/surgery-clinic/fees/reconcile`

- **Route Name**: `surgery-clinic.fees.reconcile`
- **Action**: `Modules\OutpatientSurgeryClinic\Http\Controllers\FeeController@reconcile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OutpatientSurgeryClinic\Http\Requests\ActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['changed' => $handler->handle(new ReconcileFeesCommand(null))], $this->message('fees_reconciled'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/surgery-clinic/fees/settle/{staffId}`

- **Route Name**: `surgery-clinic.fees.settle`
- **Action**: `Modules\OutpatientSurgeryClinic\Http\Controllers\FeeController@settle`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic`

#### Parametri di Route e Query String
- **Route Params**: `staffId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OutpatientSurgeryClinic\Http\Requests\ActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\OutpatientSurgeryClinic\Http\Resources\SettlementResource`
  - `id`: `$this->id`
  - `clinic_staff_member_id`: `$this->clinic_staff_member_id`
  - `statement_number`: `$this->statement_number`
  - `total_amount`: `(float) $this->total_amount`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `settled_on`: `$this->settled_on->toDateString()`
  - `settled_by`: `$this->settled_by`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `items`: `$this->whenLoaded('items', fn() => $this->items->map(fn($item): array => ['id' => (string) $item->id, 'doctor_fee_split_id' => (string) $item->doctor_fee_split_id, 'amount' => (float) $item->amount])->values()->all())`
  - `staff_member`: `$this->whenLoaded('staffMember', fn() => $this->staffMember->name)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/surgery-clinic/fees/settlements`

- **Route Name**: `surgery-clinic.fees.settlements`
- **Action**: `Modules\OutpatientSurgeryClinic\Http\Controllers\FeeController@settlements`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `staff_member_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\OutpatientSurgeryClinic\Http\Resources\SettlementResource`
  - `id`: `$this->id`
  - `clinic_staff_member_id`: `$this->clinic_staff_member_id`
  - `statement_number`: `$this->statement_number`
  - `total_amount`: `(float) $this->total_amount`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `settled_on`: `$this->settled_on->toDateString()`
  - `settled_by`: `$this->settled_by`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `items`: `$this->whenLoaded('items', fn() => $this->items->map(fn($item): array => ['id' => (string) $item->id, 'doctor_fee_split_id' => (string) $item->doctor_fee_split_id, 'amount' => (float) $item->amount])->values()->all())`
  - `staff_member`: `$this->whenLoaded('staffMember', fn() => $this->staffMember->name)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/surgery-clinic/fees/splits`

- **Route Name**: `surgery-clinic.fees.splits`
- **Action**: `Modules\OutpatientSurgeryClinic\Http\Controllers\FeeController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($page->items() !== [])`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/surgery-clinic/kits/{id}/cycles`

- **Route Name**: `surgery-clinic.kits.cycles`
- **Action**: `Modules\OutpatientSurgeryClinic\Http\Controllers\MasterDataController@cycles`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\OutpatientSurgeryClinic\Http\Resources\KitCycleResource`
  - `id`: `$this->id`
  - `sterile_instrument_kit_id`: `$this->sterile_instrument_kit_id`
  - `autoclave_ref`: `$this->autoclave_ref`
  - `cycle_type`: `$this->cycle_type`
  - `temperature_celsius`: `$this->temperature_celsius === null ? null : (float) $this->temperature_celsius`
  - `duration_minutes`: `$this->duration_minutes === null ? null : (int) $this->duration_minutes`
  - `started_at`: `$this->started_at->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `passed`: `(bool) $this->passed`
  - `biological_indicator_lot`: `$this->biological_indicator_lot`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/surgery-clinic/kits/{id}/sterilize`

- **Route Name**: `surgery-clinic.kits.sterilize`
- **Action**: `Modules\OutpatientSurgeryClinic\Http\Controllers\MasterDataController@sterilize`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OutpatientSurgeryClinic\Http\Requests\SterilizeKitRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `autoclave_ref`: `['required', 'string', 'max:60']`
    - `cycle_type`: `['nullable', 'string', 'max:30']`
    - `temperature_celsius`: `['nullable', 'numeric', 'min:0', 'max:200']`
    - `duration_minutes`: `['nullable', 'integer', 'min:1', 'max:600']`
    - `started_at`: `['nullable', 'date']`
    - `completed_at`: `['nullable', 'date']`
    - `passed`: `['nullable', 'boolean']`
    - `biological_indicator_lot`: `['nullable', 'string', 'max:60']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\OutpatientSurgeryClinic\Http\Resources\KitCycleResource`
  - `id`: `$this->id`
  - `sterile_instrument_kit_id`: `$this->sterile_instrument_kit_id`
  - `autoclave_ref`: `$this->autoclave_ref`
  - `cycle_type`: `$this->cycle_type`
  - `temperature_celsius`: `$this->temperature_celsius === null ? null : (float) $this->temperature_celsius`
  - `duration_minutes`: `$this->duration_minutes === null ? null : (int) $this->duration_minutes`
  - `started_at`: `$this->started_at->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `passed`: `(bool) $this->passed`
  - `biological_indicator_lot`: `$this->biological_indicator_lot`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/surgery-clinic/master/{entity}`

- **Route Name**: `surgery-clinic.master.index`
- **Action**: `Modules\OutpatientSurgeryClinic\Http\Controllers\MasterDataController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic`

#### Parametri di Route e Query String
- **Route Params**: `entity`
- **Paginazione**: `page`, `per_page` (default 25, max 200).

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

### `POST /api/v1/surgery-clinic/master/{entity}`

- **Route Name**: `surgery-clinic.master.store`
- **Action**: `Modules\OutpatientSurgeryClinic\Http\Controllers\MasterDataController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic`

#### Parametri di Route e Query String
- **Route Params**: `entity`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OutpatientSurgeryClinic\Http\Requests\SaveMasterDataRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$required = $this->isMethod('POST') ? 'required' : 'sometimes';
$tenantId = app(TenantContext::class)->getTenantId();
$ignore = $this->route('id');
$unique = static fn(string $table, string $column) => Rule::unique($table, $column)->where(static fn($query) => $query->where('tenant_id', $tenantId)->whereNull('deleted_at'))->ignore($ignore);
return match ((string) $this->route('entity')) {
    'rooms' => ['code' => [$required, 'string', 'max:30', $unique('operating_rooms', 'code')], 'name' => [$required, 'string', 'max:120'], 'room_type' => [$required, Rule::enum(RoomType::class)], 'capabilities' => ['nullable', 'array', 'max:30'], 'capabilities.*' => ['string', 'max:60'], 'turnover_minutes' => ['nullable', 'integer', 'min:0', 'max:240'], 'sanitization_minutes' => ['nullable', 'integer', 'min:0', 'max:240'], 'is_active' => ['nullable', 'boolean']],
    'staff' => ['user_id' => ['nullable', 'uuid'], 'name' => [$required, 'string', 'max:160'], 'role' => [$required, Rule::enum(StaffRole::class)], 'license_number' => ['nullable', 'string', 'max:60'], 'email' => ['nullable', 'email', 'max:160'], 'is_active' => ['nullable', 'boolean']],
    'kits' => ['code' => [$required, 'string', 'max:40', $unique('sterile_instrument_kits', 'code')], 'name' => [$required, 'string', 'max:160'], 'instrument_count' => ['nullable', 'integer', 'min:0', 'max:2000']],
    'fee-rules' => ['role' => [$required, Rule::enum(FeeRole::class)->except([FeeRole::CLINIC])], 'tariff_code' => ['nullable', 'string', 'max:40'], 'rule_type' => [$required, Rule::enum(FeeRuleType::class)], 'rule_value' => [$required, 'numeric', 'min:0', 'max:10000000'], 'deduct_room_rental' => ['nullable', 'boolean'], 'deduct_materials' => ['nullable', 'boolean'], 'is_active' => ['nullable', 'boolean']],
    'payer-conventions' => ['code' => [$required, 'string', 'max:30', $unique('clinic_payer_conventions', 'code')], 'name' => [$required, 'string', 'max:120'], 'payer_type' => [$required, Rule::enum(PayerType::class)], 'jurisdiction' => [$required, Rule::enum(Jurisdiction::class)], 'coverage_percent' => ['nullable', 'numeric', 'min:0', 'max:100'], 'deductible_amount' => ['nullable', 'numeric', 'min:0', 'max:10000000'], 'copay_percent' => ['nullable', 'numeric', 'min:0', 'max:100'], 'ceiling_amount' => ['nullable', 'numeric', 'min:0', 'max:100000000'], 'is_active' => ['nullable', 'boolean']],
    'stock-lots' => ['gtin' => [$required, 'digits:14'], 'lot_number' => [$required, 'string', 'max:40'], 'serial_number' => ['nullable', 'string', 'max:40'], 'expiry_date' => ['nullable', 'date'], 'device_name' => [$required, 'string', 'max:200'], 'manufacturer' => [$required, 'string', 'max:160'], 'supplier' => ['nullable', 'string', 'max:160'], 'is_consignment' => ['nullable', 'boolean'], 'quantity_on_hand' => ['nullable', 'integer', 'min:0', 'max:100000'], 'unit_cost' => ['nullable', 'numeric', 'min:0', 'max:10000000']],
    default => [],
};`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **Inline Response**: `createdResponse(new $resource($service->create($entity, $request->validated())), $this->message('master_saved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/surgery-clinic/master/{entity}/{id}`

- **Route Name**: `surgery-clinic.master.update`
- **Action**: `Modules\OutpatientSurgeryClinic\Http\Controllers\MasterDataController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic`

#### Parametri di Route e Query String
- **Route Params**: `entity`, `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OutpatientSurgeryClinic\Http\Requests\SaveMasterDataRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$required = $this->isMethod('POST') ? 'required' : 'sometimes';
$tenantId = app(TenantContext::class)->getTenantId();
$ignore = $this->route('id');
$unique = static fn(string $table, string $column) => Rule::unique($table, $column)->where(static fn($query) => $query->where('tenant_id', $tenantId)->whereNull('deleted_at'))->ignore($ignore);
return match ((string) $this->route('entity')) {
    'rooms' => ['code' => [$required, 'string', 'max:30', $unique('operating_rooms', 'code')], 'name' => [$required, 'string', 'max:120'], 'room_type' => [$required, Rule::enum(RoomType::class)], 'capabilities' => ['nullable', 'array', 'max:30'], 'capabilities.*' => ['string', 'max:60'], 'turnover_minutes' => ['nullable', 'integer', 'min:0', 'max:240'], 'sanitization_minutes' => ['nullable', 'integer', 'min:0', 'max:240'], 'is_active' => ['nullable', 'boolean']],
    'staff' => ['user_id' => ['nullable', 'uuid'], 'name' => [$required, 'string', 'max:160'], 'role' => [$required, Rule::enum(StaffRole::class)], 'license_number' => ['nullable', 'string', 'max:60'], 'email' => ['nullable', 'email', 'max:160'], 'is_active' => ['nullable', 'boolean']],
    'kits' => ['code' => [$required, 'string', 'max:40', $unique('sterile_instrument_kits', 'code')], 'name' => [$required, 'string', 'max:160'], 'instrument_count' => ['nullable', 'integer', 'min:0', 'max:2000']],
    'fee-rules' => ['role' => [$required, Rule::enum(FeeRole::class)->except([FeeRole::CLINIC])], 'tariff_code' => ['nullable', 'string', 'max:40'], 'rule_type' => [$required, Rule::enum(FeeRuleType::class)], 'rule_value' => [$required, 'numeric', 'min:0', 'max:10000000'], 'deduct_room_rental' => ['nullable', 'boolean'], 'deduct_materials' => ['nullable', 'boolean'], 'is_active' => ['nullable', 'boolean']],
    'payer-conventions' => ['code' => [$required, 'string', 'max:30', $unique('clinic_payer_conventions', 'code')], 'name' => [$required, 'string', 'max:120'], 'payer_type' => [$required, Rule::enum(PayerType::class)], 'jurisdiction' => [$required, Rule::enum(Jurisdiction::class)], 'coverage_percent' => ['nullable', 'numeric', 'min:0', 'max:100'], 'deductible_amount' => ['nullable', 'numeric', 'min:0', 'max:10000000'], 'copay_percent' => ['nullable', 'numeric', 'min:0', 'max:100'], 'ceiling_amount' => ['nullable', 'numeric', 'min:0', 'max:100000000'], 'is_active' => ['nullable', 'boolean']],
    'stock-lots' => ['gtin' => [$required, 'digits:14'], 'lot_number' => [$required, 'string', 'max:40'], 'serial_number' => ['nullable', 'string', 'max:40'], 'expiry_date' => ['nullable', 'date'], 'device_name' => [$required, 'string', 'max:200'], 'manufacturer' => [$required, 'string', 'max:160'], 'supplier' => ['nullable', 'string', 'max:160'], 'is_consignment' => ['nullable', 'boolean'], 'quantity_on_hand' => ['nullable', 'integer', 'min:0', 'max:100000'], 'unit_cost' => ['nullable', 'numeric', 'min:0', 'max:10000000']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(new $resource($service->update($entity, $id, $request->validated())), $this->message('master_saved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/surgery-clinic/master/{entity}/{id}`

- **Route Name**: `surgery-clinic.master.destroy`
- **Action**: `Modules\OutpatientSurgeryClinic\Http\Controllers\MasterDataController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic`

#### Parametri di Route e Query String
- **Route Params**: `entity`, `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('master_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/surgery-clinic/narcotics-register`

- **Route Name**: `surgery-clinic.narcotics-register`
- **Action**: `Modules\OutpatientSurgeryClinic\Http\Controllers\SafetyController@register`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `from`
  - `to`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\OutpatientSurgeryClinic\Http\Resources\DrugAdministrationResource`
  - `id`: `$this->id`
  - `surgical_procedure_id`: `$this->surgical_procedure_id`
  - `drug_name`: `$this->drug_name`
  - `atc_code`: `$this->atc_code`
  - `lot_number`: `$this->lot_number`
  - `quantity`: `(float) $this->quantity`
  - `wasted_quantity`: `(float) $this->wasted_quantity`
  - `unit`: `$this->unit`
  - `route`: `$this->route->value`
  - `is_narcotic`: `(bool) $this->is_narcotic`
  - `register_number`: `$this->register_number === null ? null : (int) $this->register_number`
  - `administered_by_id`: `$this->administered_by_id`
  - `witness_id`: `$this->witness_id`
  - `administered_at`: `$this->administered_at->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `administered_by`: `$this->whenLoaded('administeredBy', fn() => $this->administeredBy->name)`
  - `witness`: `$this->whenLoaded('witness', fn() => $this->witness?->name)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/surgery-clinic/procedures`

- **Route Name**: `surgery-clinic.procedures.index`
- **Action**: `Modules\OutpatientSurgeryClinic\Http\Controllers\ProcedureController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic`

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

### `POST /api/v1/surgery-clinic/procedures`

- **Route Name**: `surgery-clinic.procedures.store`
- **Action**: `Modules\OutpatientSurgeryClinic\Http\Controllers\ProcedureController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OutpatientSurgeryClinic\Http\Requests\ScheduleProcedureRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `patient_name`: `['required', 'string', 'max:160']`
    - `patient_birth_date`: `['nullable', 'date', 'before:today']`
    - `patient_insurance_number`: `['nullable', 'string', 'max:40']`
    - `clinical_notes`: `['nullable', 'string', 'max:5000']`
    - `customer_id`: `['nullable', 'uuid']`
    - `jurisdiction`: `['nullable', Rule::enum(Jurisdiction::class)]`
    - `care_setting`: `['nullable', Rule::enum(CareSetting::class)]`
    - `tariff_system`: `['nullable', Rule::enum(TariffSystem::class)]`
    - `tariff_code`: `['nullable', 'string', 'max:40']`
    - `procedure_name`: `['required', 'string', 'max:200']`
    - `billable_amount`: `['nullable', 'numeric', 'min:0', 'max:10000000']`
    - `room_rental_amount`: `['nullable', 'numeric', 'min:0', 'max:10000000']`
    - `materials_amount`: `['nullable', 'numeric', 'min:0', 'max:10000000']`
    - `operating_room_id`: `['required', 'uuid']`
    - `recovery_room_id`: `['nullable', 'uuid']`
    - `lead_surgeon_id`: `['required', 'uuid']`
    - `assistant_surgeon_id`: `['nullable', 'uuid']`
    - `anesthesiologist_id`: `['required', 'uuid']`
    - `scrub_nurse_id`: `['required', 'uuid']`
    - `sterile_instrument_kit_id`: `['nullable', 'uuid']`
    - `surgery_start_at`: `['required', 'date']`
    - `duration_minutes`: `['required', 'integer', 'min:5', 'max:1440']`
    - `prep_minutes`: `['nullable', 'integer', 'min:0', 'max:240']`
    - `recovery_minutes`: `['nullable', 'integer', 'min:0', 'max:2880']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\OutpatientSurgeryClinic\Http\Resources\ProcedureResource`
  - `id`: `$this->id`
  - `procedure_code`: `$this->procedure_code`
  - `patient_reference`: `$this->patient_reference`
  - `patient_name`: `$this->patient_name`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `care_setting`: `$this->care_setting->value`
  - `tariff_system`: `$this->tariff_system`
  - `tariff_code`: `$this->tariff_code`
  - `procedure_name`: `$this->procedure_name`
  - `status`: `$this->status->value`
  - `operating_room_id`: `$this->operating_room_id`
  - `recovery_room_id`: `$this->recovery_room_id`
  - `lead_surgeon_id`: `$this->lead_surgeon_id`
  - `assistant_surgeon_id`: `$this->assistant_surgeon_id`
  - `anesthesiologist_id`: `$this->anesthesiologist_id`
  - `scrub_nurse_id`: `$this->scrub_nurse_id`
  - `sterile_instrument_kit_id`: `$this->sterile_instrument_kit_id`
  - `prep_start_at`: `$this->prep_start_at->toIso8601String()`
  - `surgery_start_at`: `$this->surgery_start_at->toIso8601String()`
  - `surgery_end_at`: `$this->surgery_end_at->toIso8601String()`
  - `blocked_until_at`: `$this->blocked_until_at->toIso8601String()`
  - `recovery_start_at`: `$this->recovery_start_at?->toIso8601String()`
  - `recovery_end_at`: `$this->recovery_end_at?->toIso8601String()`
  - `prep_minutes`: `$this->prep_minutes`
  - `duration_minutes`: `$this->duration_minutes`
  - `turnover_minutes`: `$this->turnover_minutes`
  - `sanitization_minutes`: `$this->sanitization_minutes`
  - `recovery_minutes`: `$this->recovery_minutes`
  - `counts`: `['gauze_initial' => $this->gauze_count_initial, 'gauze_final' => $this->gauze_count_final, 'instruments_initial' => $this->instrument_count_initial, 'instruments_final' => $this->instrument_count_final, 'reconciled' => $this->counts_reconciled, 'mismatch' => $this->gauze_count_final !== null && !$this->counts_reconciled]`
  - `incision_at`: `$this->incision_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `billable_amount`: `(float) $this->billable_amount`
  - `room_rental_amount`: `(float) $this->room_rental_amount`
  - `materials_amount`: `(float) $this->materials_amount`
  - `currency`: `$this->currency`
  - `invoice_id`: `$this->invoice_id`
  - `customer_id`: `$this->customer_id`
  - `team`: `['lead_surgeon' => $this->whenLoaded('leadSurgeon', fn() => $this->leadSurgeon->name), 'assistant_surgeon' => $this->whenLoaded('assistantSurgeon', fn() => $this->assistantSurgeon?->name), 'anesthesiologist' => $this->whenLoaded('anesthesiologist', fn() => $this->anesthesiologist->name), 'scrub_nurse' => $this->whenLoaded('scrubNurse', fn() => $this->scrubNurse->name)]`
  - `operating_room`: `$this->whenLoaded('operatingRoom', fn() => ['id' => (string) $this->operatingRoom->id, 'code' => $this->operatingRoom->code, 'name' => $this->operatingRoom->name])`
  - `recovery_room`: `$this->whenLoaded('recoveryRoom', fn() => $this->recoveryRoom === null ? null : ['id' => (string) $this->recoveryRoom->id, 'code' => $this->recoveryRoom->code, 'name' => $this->recoveryRoom->name])`
  - `kit`: `$this->whenLoaded('kit', fn() => $this->kit === null ? null : ['id' => (string) $this->kit->id, 'code' => $this->kit->code, 'name' => $this->kit->name, 'status' => $this->kit->status->value])`
  - `patient_birth_date`: `$this->when($detail, fn() => $this->patient_birth_date)`
  - `patient_insurance_number`: `$this->when($detail, fn() => $this->patient_insurance_number)`
  - `clinical_notes`: `$this->when($detail, fn() => $this->clinical_notes)`
  - `anesthesia_record`: `$this->when($detail, fn() => $this->anesthesia_record === null ? null : json_decode($this->anesthesia_record, true))`
  - `checklists`: `$this->whenLoaded('checklists', fn() => ChecklistResource::collection($this->checklists))`
  - `implants`: `$this->whenLoaded('implants', fn() => ImplantLogResource::collection($this->implants))`
  - `drugs`: `$this->whenLoaded('drugs', fn() => DrugAdministrationResource::collection($this->drugs))`
  - `claims`: `$this->whenLoaded('claims', fn() => ClaimResource::collection($this->claims))`
  - `fee_splits`: `$this->whenLoaded('feeSplits', fn() => FeeSplitResource::collection($this->feeSplits))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\OutpatientSurgeryClinic\Http\Resources\ChecklistResource`**:
    - `id`: `$this->id`
    - `surgical_procedure_id`: `$this->surgical_procedure_id`
    - `phase`: `$this->phase->value`
    - `items`: `$this->items`
    - `status`: `$this->status->value`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
    - `signed_by`: `$this->signed_by`
    - `signature_hash`: `$this->signature_hash`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\OutpatientSurgeryClinic\Http\Resources\ImplantLogResource`**:
    - `id`: `$this->id`
    - `surgical_procedure_id`: `$this->surgical_procedure_id`
    - `udi_barcode`: `$this->udi_barcode`
    - `gtin`: `$this->gtin`
    - `lot_number`: `$this->lot_number`
    - `serial_number`: `$this->serial_number`
    - `expiry_date`: `$this->expiry_date?->toDateString()`
    - `device_name`: `$this->device_name`
    - `manufacturer`: `$this->manufacturer`
    - `quantity`: `(int) $this->quantity`
    - `implanted_at`: `$this->implanted_at->toIso8601String()`
    - `is_consignment`: `(bool) $this->is_consignment`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\OutpatientSurgeryClinic\Http\Resources\DrugAdministrationResource`**:
    - `id`: `$this->id`
    - `surgical_procedure_id`: `$this->surgical_procedure_id`
    - `drug_name`: `$this->drug_name`
    - `atc_code`: `$this->atc_code`
    - `lot_number`: `$this->lot_number`
    - `quantity`: `(float) $this->quantity`
    - `wasted_quantity`: `(float) $this->wasted_quantity`
    - `unit`: `$this->unit`
    - `route`: `$this->route->value`
    - `is_narcotic`: `(bool) $this->is_narcotic`
    - `register_number`: `$this->register_number === null ? null : (int) $this->register_number`
    - `administered_by_id`: `$this->administered_by_id`
    - `witness_id`: `$this->witness_id`
    - `administered_at`: `$this->administered_at->toIso8601String()`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `administered_by`: `$this->whenLoaded('administeredBy', fn() => $this->administeredBy->name)`
    - `witness`: `$this->whenLoaded('witness', fn() => $this->witness?->name)`
  - **Nested Resource `Modules\OutpatientSurgeryClinic\Http\Resources\ClaimResource`**:
    - `id`: `$this->id`
    - `surgical_procedure_id`: `$this->surgical_procedure_id`
    - `clinic_payer_convention_id`: `$this->clinic_payer_convention_id`
    - `sequence`: `(int) $this->sequence`
    - `payer_type`: `$this->payer_type->value`
    - `payer_name`: `$this->payer_name`
    - `gross_amount`: `(float) $this->gross_amount`
    - `covered_amount`: `(float) $this->covered_amount`
    - `deductible_amount`: `(float) $this->deductible_amount`
    - `copay_amount`: `(float) $this->copay_amount`
    - `excess_amount`: `(float) $this->excess_amount`
    - `patient_amount`: `(float) $this->patient_amount`
    - `coverage_rules`: `$this->coverage_rules`
    - `currency`: `$this->currency`
    - `status`: `$this->status->value`
    - `flow_type`: `$this->flow_type?->value`
    - `xml_checksum`: `$this->xml_checksum`
    - `protocol`: `$this->protocol`
    - `invoice_id`: `$this->invoice_id`
    - `has_payload`: `$this->xml_payload !== null`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\OutpatientSurgeryClinic\Http\Resources\FeeSplitResource`**:
    - `id`: `$this->id`
    - `surgical_procedure_id`: `$this->surgical_procedure_id`
    - `clinic_staff_member_id`: `$this->clinic_staff_member_id`
    - `role`: `$this->role->value`
    - `rule_type`: `$this->rule_type->value`
    - `rule_value`: `(float) $this->rule_value`
    - `gross_amount`: `(float) $this->gross_amount`
    - `room_rental_deduction`: `(float) $this->room_rental_deduction`
    - `materials_deduction`: `(float) $this->materials_deduction`
    - `accrued_amount`: `(float) $this->accrued_amount`
    - `collected_amount`: `(float) $this->collected_amount`
    - `settled_amount`: `(float) $this->settled_amount`
    - `status`: `$this->status->value`
    - `currency`: `$this->currency`
    - `liquidatable_amount`: `max(0.0, round((float) $this->collected_amount - (float) $this->settled_amount, 2))`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `staff_member`: `$this->whenLoaded('staffMember', fn() => $this->staffMember === null ? null : ['id' => (string) $this->staffMember->id, 'name' => $this->staffMember->name])`
    - `procedure`: `$this->whenLoaded('procedure', fn() => ['id' => (string) $this->procedure->id, 'procedure_code' => $this->procedure->procedure_code, 'procedure_name' => $this->procedure->procedure_name, 'surgery_start_at' => $this->procedure->surgery_start_at->toIso8601String(), 'invoice_id' => $this->procedure->invoice_id])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/surgery-clinic/procedures/availability`

- **Route Name**: `surgery-clinic.procedures.availability`
- **Action**: `Modules\OutpatientSurgeryClinic\Http\Controllers\ProcedureController@availability`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `ignore_procedure_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OutpatientSurgeryClinic\Http\Requests\AvailabilityPreviewRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `operating_room_id`: `[$required, 'uuid']`
    - `recovery_room_id`: `['nullable', 'uuid']`
    - `lead_surgeon_id`: `[$required, 'uuid']`
    - `assistant_surgeon_id`: `['nullable', 'uuid']`
    - `anesthesiologist_id`: `[$required, 'uuid']`
    - `scrub_nurse_id`: `[$required, 'uuid']`
    - `sterile_instrument_kit_id`: `['nullable', 'uuid']`
    - `surgery_start_at`: `[$required, 'date']`
    - `duration_minutes`: `[$required, 'integer', 'min:5', 'max:1440']`
    - `prep_minutes`: `['nullable', 'integer', 'min:0', 'max:240']`
    - `recovery_minutes`: `['nullable', 'integer', 'min:0', 'max:2880']`
    - `ignore_procedure_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($planner->preview($request->validated(), $request->input('ignore_procedure_id')), $this->message('availability_checked'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/surgery-clinic/procedures/{id}`

- **Route Name**: `surgery-clinic.procedures.show`
- **Action**: `Modules\OutpatientSurgeryClinic\Http\Controllers\ProcedureController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\OutpatientSurgeryClinic\Http\Resources\ProcedureResource`
  - `id`: `$this->id`
  - `procedure_code`: `$this->procedure_code`
  - `patient_reference`: `$this->patient_reference`
  - `patient_name`: `$this->patient_name`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `care_setting`: `$this->care_setting->value`
  - `tariff_system`: `$this->tariff_system`
  - `tariff_code`: `$this->tariff_code`
  - `procedure_name`: `$this->procedure_name`
  - `status`: `$this->status->value`
  - `operating_room_id`: `$this->operating_room_id`
  - `recovery_room_id`: `$this->recovery_room_id`
  - `lead_surgeon_id`: `$this->lead_surgeon_id`
  - `assistant_surgeon_id`: `$this->assistant_surgeon_id`
  - `anesthesiologist_id`: `$this->anesthesiologist_id`
  - `scrub_nurse_id`: `$this->scrub_nurse_id`
  - `sterile_instrument_kit_id`: `$this->sterile_instrument_kit_id`
  - `prep_start_at`: `$this->prep_start_at->toIso8601String()`
  - `surgery_start_at`: `$this->surgery_start_at->toIso8601String()`
  - `surgery_end_at`: `$this->surgery_end_at->toIso8601String()`
  - `blocked_until_at`: `$this->blocked_until_at->toIso8601String()`
  - `recovery_start_at`: `$this->recovery_start_at?->toIso8601String()`
  - `recovery_end_at`: `$this->recovery_end_at?->toIso8601String()`
  - `prep_minutes`: `$this->prep_minutes`
  - `duration_minutes`: `$this->duration_minutes`
  - `turnover_minutes`: `$this->turnover_minutes`
  - `sanitization_minutes`: `$this->sanitization_minutes`
  - `recovery_minutes`: `$this->recovery_minutes`
  - `counts`: `['gauze_initial' => $this->gauze_count_initial, 'gauze_final' => $this->gauze_count_final, 'instruments_initial' => $this->instrument_count_initial, 'instruments_final' => $this->instrument_count_final, 'reconciled' => $this->counts_reconciled, 'mismatch' => $this->gauze_count_final !== null && !$this->counts_reconciled]`
  - `incision_at`: `$this->incision_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `billable_amount`: `(float) $this->billable_amount`
  - `room_rental_amount`: `(float) $this->room_rental_amount`
  - `materials_amount`: `(float) $this->materials_amount`
  - `currency`: `$this->currency`
  - `invoice_id`: `$this->invoice_id`
  - `customer_id`: `$this->customer_id`
  - `team`: `['lead_surgeon' => $this->whenLoaded('leadSurgeon', fn() => $this->leadSurgeon->name), 'assistant_surgeon' => $this->whenLoaded('assistantSurgeon', fn() => $this->assistantSurgeon?->name), 'anesthesiologist' => $this->whenLoaded('anesthesiologist', fn() => $this->anesthesiologist->name), 'scrub_nurse' => $this->whenLoaded('scrubNurse', fn() => $this->scrubNurse->name)]`
  - `operating_room`: `$this->whenLoaded('operatingRoom', fn() => ['id' => (string) $this->operatingRoom->id, 'code' => $this->operatingRoom->code, 'name' => $this->operatingRoom->name])`
  - `recovery_room`: `$this->whenLoaded('recoveryRoom', fn() => $this->recoveryRoom === null ? null : ['id' => (string) $this->recoveryRoom->id, 'code' => $this->recoveryRoom->code, 'name' => $this->recoveryRoom->name])`
  - `kit`: `$this->whenLoaded('kit', fn() => $this->kit === null ? null : ['id' => (string) $this->kit->id, 'code' => $this->kit->code, 'name' => $this->kit->name, 'status' => $this->kit->status->value])`
  - `patient_birth_date`: `$this->when($detail, fn() => $this->patient_birth_date)`
  - `patient_insurance_number`: `$this->when($detail, fn() => $this->patient_insurance_number)`
  - `clinical_notes`: `$this->when($detail, fn() => $this->clinical_notes)`
  - `anesthesia_record`: `$this->when($detail, fn() => $this->anesthesia_record === null ? null : json_decode($this->anesthesia_record, true))`
  - `checklists`: `$this->whenLoaded('checklists', fn() => ChecklistResource::collection($this->checklists))`
  - `implants`: `$this->whenLoaded('implants', fn() => ImplantLogResource::collection($this->implants))`
  - `drugs`: `$this->whenLoaded('drugs', fn() => DrugAdministrationResource::collection($this->drugs))`
  - `claims`: `$this->whenLoaded('claims', fn() => ClaimResource::collection($this->claims))`
  - `fee_splits`: `$this->whenLoaded('feeSplits', fn() => FeeSplitResource::collection($this->feeSplits))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\OutpatientSurgeryClinic\Http\Resources\ChecklistResource`**:
    - `id`: `$this->id`
    - `surgical_procedure_id`: `$this->surgical_procedure_id`
    - `phase`: `$this->phase->value`
    - `items`: `$this->items`
    - `status`: `$this->status->value`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
    - `signed_by`: `$this->signed_by`
    - `signature_hash`: `$this->signature_hash`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\OutpatientSurgeryClinic\Http\Resources\ImplantLogResource`**:
    - `id`: `$this->id`
    - `surgical_procedure_id`: `$this->surgical_procedure_id`
    - `udi_barcode`: `$this->udi_barcode`
    - `gtin`: `$this->gtin`
    - `lot_number`: `$this->lot_number`
    - `serial_number`: `$this->serial_number`
    - `expiry_date`: `$this->expiry_date?->toDateString()`
    - `device_name`: `$this->device_name`
    - `manufacturer`: `$this->manufacturer`
    - `quantity`: `(int) $this->quantity`
    - `implanted_at`: `$this->implanted_at->toIso8601String()`
    - `is_consignment`: `(bool) $this->is_consignment`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\OutpatientSurgeryClinic\Http\Resources\DrugAdministrationResource`**:
    - `id`: `$this->id`
    - `surgical_procedure_id`: `$this->surgical_procedure_id`
    - `drug_name`: `$this->drug_name`
    - `atc_code`: `$this->atc_code`
    - `lot_number`: `$this->lot_number`
    - `quantity`: `(float) $this->quantity`
    - `wasted_quantity`: `(float) $this->wasted_quantity`
    - `unit`: `$this->unit`
    - `route`: `$this->route->value`
    - `is_narcotic`: `(bool) $this->is_narcotic`
    - `register_number`: `$this->register_number === null ? null : (int) $this->register_number`
    - `administered_by_id`: `$this->administered_by_id`
    - `witness_id`: `$this->witness_id`
    - `administered_at`: `$this->administered_at->toIso8601String()`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `administered_by`: `$this->whenLoaded('administeredBy', fn() => $this->administeredBy->name)`
    - `witness`: `$this->whenLoaded('witness', fn() => $this->witness?->name)`
  - **Nested Resource `Modules\OutpatientSurgeryClinic\Http\Resources\ClaimResource`**:
    - `id`: `$this->id`
    - `surgical_procedure_id`: `$this->surgical_procedure_id`
    - `clinic_payer_convention_id`: `$this->clinic_payer_convention_id`
    - `sequence`: `(int) $this->sequence`
    - `payer_type`: `$this->payer_type->value`
    - `payer_name`: `$this->payer_name`
    - `gross_amount`: `(float) $this->gross_amount`
    - `covered_amount`: `(float) $this->covered_amount`
    - `deductible_amount`: `(float) $this->deductible_amount`
    - `copay_amount`: `(float) $this->copay_amount`
    - `excess_amount`: `(float) $this->excess_amount`
    - `patient_amount`: `(float) $this->patient_amount`
    - `coverage_rules`: `$this->coverage_rules`
    - `currency`: `$this->currency`
    - `status`: `$this->status->value`
    - `flow_type`: `$this->flow_type?->value`
    - `xml_checksum`: `$this->xml_checksum`
    - `protocol`: `$this->protocol`
    - `invoice_id`: `$this->invoice_id`
    - `has_payload`: `$this->xml_payload !== null`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\OutpatientSurgeryClinic\Http\Resources\FeeSplitResource`**:
    - `id`: `$this->id`
    - `surgical_procedure_id`: `$this->surgical_procedure_id`
    - `clinic_staff_member_id`: `$this->clinic_staff_member_id`
    - `role`: `$this->role->value`
    - `rule_type`: `$this->rule_type->value`
    - `rule_value`: `(float) $this->rule_value`
    - `gross_amount`: `(float) $this->gross_amount`
    - `room_rental_deduction`: `(float) $this->room_rental_deduction`
    - `materials_deduction`: `(float) $this->materials_deduction`
    - `accrued_amount`: `(float) $this->accrued_amount`
    - `collected_amount`: `(float) $this->collected_amount`
    - `settled_amount`: `(float) $this->settled_amount`
    - `status`: `$this->status->value`
    - `currency`: `$this->currency`
    - `liquidatable_amount`: `max(0.0, round((float) $this->collected_amount - (float) $this->settled_amount, 2))`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `staff_member`: `$this->whenLoaded('staffMember', fn() => $this->staffMember === null ? null : ['id' => (string) $this->staffMember->id, 'name' => $this->staffMember->name])`
    - `procedure`: `$this->whenLoaded('procedure', fn() => ['id' => (string) $this->procedure->id, 'procedure_code' => $this->procedure->procedure_code, 'procedure_name' => $this->procedure->procedure_name, 'surgery_start_at' => $this->procedure->surgery_start_at->toIso8601String(), 'invoice_id' => $this->procedure->invoice_id])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/surgery-clinic/procedures/{id}`

- **Route Name**: `surgery-clinic.procedures.update`
- **Action**: `Modules\OutpatientSurgeryClinic\Http\Controllers\ProcedureController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OutpatientSurgeryClinic\Http\Requests\RescheduleProcedureRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `operating_room_id`: `[$required, 'uuid']`
    - `recovery_room_id`: `['nullable', 'uuid']`
    - `lead_surgeon_id`: `[$required, 'uuid']`
    - `assistant_surgeon_id`: `['nullable', 'uuid']`
    - `anesthesiologist_id`: `[$required, 'uuid']`
    - `scrub_nurse_id`: `[$required, 'uuid']`
    - `sterile_instrument_kit_id`: `['nullable', 'uuid']`
    - `surgery_start_at`: `[$required, 'date']`
    - `duration_minutes`: `[$required, 'integer', 'min:5', 'max:1440']`
    - `prep_minutes`: `['nullable', 'integer', 'min:0', 'max:240']`
    - `recovery_minutes`: `['nullable', 'integer', 'min:0', 'max:2880']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\OutpatientSurgeryClinic\Http\Resources\ProcedureResource`
  - `id`: `$this->id`
  - `procedure_code`: `$this->procedure_code`
  - `patient_reference`: `$this->patient_reference`
  - `patient_name`: `$this->patient_name`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `care_setting`: `$this->care_setting->value`
  - `tariff_system`: `$this->tariff_system`
  - `tariff_code`: `$this->tariff_code`
  - `procedure_name`: `$this->procedure_name`
  - `status`: `$this->status->value`
  - `operating_room_id`: `$this->operating_room_id`
  - `recovery_room_id`: `$this->recovery_room_id`
  - `lead_surgeon_id`: `$this->lead_surgeon_id`
  - `assistant_surgeon_id`: `$this->assistant_surgeon_id`
  - `anesthesiologist_id`: `$this->anesthesiologist_id`
  - `scrub_nurse_id`: `$this->scrub_nurse_id`
  - `sterile_instrument_kit_id`: `$this->sterile_instrument_kit_id`
  - `prep_start_at`: `$this->prep_start_at->toIso8601String()`
  - `surgery_start_at`: `$this->surgery_start_at->toIso8601String()`
  - `surgery_end_at`: `$this->surgery_end_at->toIso8601String()`
  - `blocked_until_at`: `$this->blocked_until_at->toIso8601String()`
  - `recovery_start_at`: `$this->recovery_start_at?->toIso8601String()`
  - `recovery_end_at`: `$this->recovery_end_at?->toIso8601String()`
  - `prep_minutes`: `$this->prep_minutes`
  - `duration_minutes`: `$this->duration_minutes`
  - `turnover_minutes`: `$this->turnover_minutes`
  - `sanitization_minutes`: `$this->sanitization_minutes`
  - `recovery_minutes`: `$this->recovery_minutes`
  - `counts`: `['gauze_initial' => $this->gauze_count_initial, 'gauze_final' => $this->gauze_count_final, 'instruments_initial' => $this->instrument_count_initial, 'instruments_final' => $this->instrument_count_final, 'reconciled' => $this->counts_reconciled, 'mismatch' => $this->gauze_count_final !== null && !$this->counts_reconciled]`
  - `incision_at`: `$this->incision_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `billable_amount`: `(float) $this->billable_amount`
  - `room_rental_amount`: `(float) $this->room_rental_amount`
  - `materials_amount`: `(float) $this->materials_amount`
  - `currency`: `$this->currency`
  - `invoice_id`: `$this->invoice_id`
  - `customer_id`: `$this->customer_id`
  - `team`: `['lead_surgeon' => $this->whenLoaded('leadSurgeon', fn() => $this->leadSurgeon->name), 'assistant_surgeon' => $this->whenLoaded('assistantSurgeon', fn() => $this->assistantSurgeon?->name), 'anesthesiologist' => $this->whenLoaded('anesthesiologist', fn() => $this->anesthesiologist->name), 'scrub_nurse' => $this->whenLoaded('scrubNurse', fn() => $this->scrubNurse->name)]`
  - `operating_room`: `$this->whenLoaded('operatingRoom', fn() => ['id' => (string) $this->operatingRoom->id, 'code' => $this->operatingRoom->code, 'name' => $this->operatingRoom->name])`
  - `recovery_room`: `$this->whenLoaded('recoveryRoom', fn() => $this->recoveryRoom === null ? null : ['id' => (string) $this->recoveryRoom->id, 'code' => $this->recoveryRoom->code, 'name' => $this->recoveryRoom->name])`
  - `kit`: `$this->whenLoaded('kit', fn() => $this->kit === null ? null : ['id' => (string) $this->kit->id, 'code' => $this->kit->code, 'name' => $this->kit->name, 'status' => $this->kit->status->value])`
  - `patient_birth_date`: `$this->when($detail, fn() => $this->patient_birth_date)`
  - `patient_insurance_number`: `$this->when($detail, fn() => $this->patient_insurance_number)`
  - `clinical_notes`: `$this->when($detail, fn() => $this->clinical_notes)`
  - `anesthesia_record`: `$this->when($detail, fn() => $this->anesthesia_record === null ? null : json_decode($this->anesthesia_record, true))`
  - `checklists`: `$this->whenLoaded('checklists', fn() => ChecklistResource::collection($this->checklists))`
  - `implants`: `$this->whenLoaded('implants', fn() => ImplantLogResource::collection($this->implants))`
  - `drugs`: `$this->whenLoaded('drugs', fn() => DrugAdministrationResource::collection($this->drugs))`
  - `claims`: `$this->whenLoaded('claims', fn() => ClaimResource::collection($this->claims))`
  - `fee_splits`: `$this->whenLoaded('feeSplits', fn() => FeeSplitResource::collection($this->feeSplits))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\OutpatientSurgeryClinic\Http\Resources\ChecklistResource`**:
    - `id`: `$this->id`
    - `surgical_procedure_id`: `$this->surgical_procedure_id`
    - `phase`: `$this->phase->value`
    - `items`: `$this->items`
    - `status`: `$this->status->value`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
    - `signed_by`: `$this->signed_by`
    - `signature_hash`: `$this->signature_hash`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\OutpatientSurgeryClinic\Http\Resources\ImplantLogResource`**:
    - `id`: `$this->id`
    - `surgical_procedure_id`: `$this->surgical_procedure_id`
    - `udi_barcode`: `$this->udi_barcode`
    - `gtin`: `$this->gtin`
    - `lot_number`: `$this->lot_number`
    - `serial_number`: `$this->serial_number`
    - `expiry_date`: `$this->expiry_date?->toDateString()`
    - `device_name`: `$this->device_name`
    - `manufacturer`: `$this->manufacturer`
    - `quantity`: `(int) $this->quantity`
    - `implanted_at`: `$this->implanted_at->toIso8601String()`
    - `is_consignment`: `(bool) $this->is_consignment`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\OutpatientSurgeryClinic\Http\Resources\DrugAdministrationResource`**:
    - `id`: `$this->id`
    - `surgical_procedure_id`: `$this->surgical_procedure_id`
    - `drug_name`: `$this->drug_name`
    - `atc_code`: `$this->atc_code`
    - `lot_number`: `$this->lot_number`
    - `quantity`: `(float) $this->quantity`
    - `wasted_quantity`: `(float) $this->wasted_quantity`
    - `unit`: `$this->unit`
    - `route`: `$this->route->value`
    - `is_narcotic`: `(bool) $this->is_narcotic`
    - `register_number`: `$this->register_number === null ? null : (int) $this->register_number`
    - `administered_by_id`: `$this->administered_by_id`
    - `witness_id`: `$this->witness_id`
    - `administered_at`: `$this->administered_at->toIso8601String()`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `administered_by`: `$this->whenLoaded('administeredBy', fn() => $this->administeredBy->name)`
    - `witness`: `$this->whenLoaded('witness', fn() => $this->witness?->name)`
  - **Nested Resource `Modules\OutpatientSurgeryClinic\Http\Resources\ClaimResource`**:
    - `id`: `$this->id`
    - `surgical_procedure_id`: `$this->surgical_procedure_id`
    - `clinic_payer_convention_id`: `$this->clinic_payer_convention_id`
    - `sequence`: `(int) $this->sequence`
    - `payer_type`: `$this->payer_type->value`
    - `payer_name`: `$this->payer_name`
    - `gross_amount`: `(float) $this->gross_amount`
    - `covered_amount`: `(float) $this->covered_amount`
    - `deductible_amount`: `(float) $this->deductible_amount`
    - `copay_amount`: `(float) $this->copay_amount`
    - `excess_amount`: `(float) $this->excess_amount`
    - `patient_amount`: `(float) $this->patient_amount`
    - `coverage_rules`: `$this->coverage_rules`
    - `currency`: `$this->currency`
    - `status`: `$this->status->value`
    - `flow_type`: `$this->flow_type?->value`
    - `xml_checksum`: `$this->xml_checksum`
    - `protocol`: `$this->protocol`
    - `invoice_id`: `$this->invoice_id`
    - `has_payload`: `$this->xml_payload !== null`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\OutpatientSurgeryClinic\Http\Resources\FeeSplitResource`**:
    - `id`: `$this->id`
    - `surgical_procedure_id`: `$this->surgical_procedure_id`
    - `clinic_staff_member_id`: `$this->clinic_staff_member_id`
    - `role`: `$this->role->value`
    - `rule_type`: `$this->rule_type->value`
    - `rule_value`: `(float) $this->rule_value`
    - `gross_amount`: `(float) $this->gross_amount`
    - `room_rental_deduction`: `(float) $this->room_rental_deduction`
    - `materials_deduction`: `(float) $this->materials_deduction`
    - `accrued_amount`: `(float) $this->accrued_amount`
    - `collected_amount`: `(float) $this->collected_amount`
    - `settled_amount`: `(float) $this->settled_amount`
    - `status`: `$this->status->value`
    - `currency`: `$this->currency`
    - `liquidatable_amount`: `max(0.0, round((float) $this->collected_amount - (float) $this->settled_amount, 2))`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `staff_member`: `$this->whenLoaded('staffMember', fn() => $this->staffMember === null ? null : ['id' => (string) $this->staffMember->id, 'name' => $this->staffMember->name])`
    - `procedure`: `$this->whenLoaded('procedure', fn() => ['id' => (string) $this->procedure->id, 'procedure_code' => $this->procedure->procedure_code, 'procedure_name' => $this->procedure->procedure_name, 'surgery_start_at' => $this->procedure->surgery_start_at->toIso8601String(), 'invoice_id' => $this->procedure->invoice_id])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/surgery-clinic/procedures/{id}/advance`

- **Route Name**: `surgery-clinic.procedures.advance`
- **Action**: `Modules\OutpatientSurgeryClinic\Http\Controllers\ProcedureController@advance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OutpatientSurgeryClinic\Http\Requests\AdvanceProcedureRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `target`: `['required', 'string', 'in:checked_in,in_surgery,completed']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\OutpatientSurgeryClinic\Http\Resources\ProcedureResource`
  - `id`: `$this->id`
  - `procedure_code`: `$this->procedure_code`
  - `patient_reference`: `$this->patient_reference`
  - `patient_name`: `$this->patient_name`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `care_setting`: `$this->care_setting->value`
  - `tariff_system`: `$this->tariff_system`
  - `tariff_code`: `$this->tariff_code`
  - `procedure_name`: `$this->procedure_name`
  - `status`: `$this->status->value`
  - `operating_room_id`: `$this->operating_room_id`
  - `recovery_room_id`: `$this->recovery_room_id`
  - `lead_surgeon_id`: `$this->lead_surgeon_id`
  - `assistant_surgeon_id`: `$this->assistant_surgeon_id`
  - `anesthesiologist_id`: `$this->anesthesiologist_id`
  - `scrub_nurse_id`: `$this->scrub_nurse_id`
  - `sterile_instrument_kit_id`: `$this->sterile_instrument_kit_id`
  - `prep_start_at`: `$this->prep_start_at->toIso8601String()`
  - `surgery_start_at`: `$this->surgery_start_at->toIso8601String()`
  - `surgery_end_at`: `$this->surgery_end_at->toIso8601String()`
  - `blocked_until_at`: `$this->blocked_until_at->toIso8601String()`
  - `recovery_start_at`: `$this->recovery_start_at?->toIso8601String()`
  - `recovery_end_at`: `$this->recovery_end_at?->toIso8601String()`
  - `prep_minutes`: `$this->prep_minutes`
  - `duration_minutes`: `$this->duration_minutes`
  - `turnover_minutes`: `$this->turnover_minutes`
  - `sanitization_minutes`: `$this->sanitization_minutes`
  - `recovery_minutes`: `$this->recovery_minutes`
  - `counts`: `['gauze_initial' => $this->gauze_count_initial, 'gauze_final' => $this->gauze_count_final, 'instruments_initial' => $this->instrument_count_initial, 'instruments_final' => $this->instrument_count_final, 'reconciled' => $this->counts_reconciled, 'mismatch' => $this->gauze_count_final !== null && !$this->counts_reconciled]`
  - `incision_at`: `$this->incision_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `billable_amount`: `(float) $this->billable_amount`
  - `room_rental_amount`: `(float) $this->room_rental_amount`
  - `materials_amount`: `(float) $this->materials_amount`
  - `currency`: `$this->currency`
  - `invoice_id`: `$this->invoice_id`
  - `customer_id`: `$this->customer_id`
  - `team`: `['lead_surgeon' => $this->whenLoaded('leadSurgeon', fn() => $this->leadSurgeon->name), 'assistant_surgeon' => $this->whenLoaded('assistantSurgeon', fn() => $this->assistantSurgeon?->name), 'anesthesiologist' => $this->whenLoaded('anesthesiologist', fn() => $this->anesthesiologist->name), 'scrub_nurse' => $this->whenLoaded('scrubNurse', fn() => $this->scrubNurse->name)]`
  - `operating_room`: `$this->whenLoaded('operatingRoom', fn() => ['id' => (string) $this->operatingRoom->id, 'code' => $this->operatingRoom->code, 'name' => $this->operatingRoom->name])`
  - `recovery_room`: `$this->whenLoaded('recoveryRoom', fn() => $this->recoveryRoom === null ? null : ['id' => (string) $this->recoveryRoom->id, 'code' => $this->recoveryRoom->code, 'name' => $this->recoveryRoom->name])`
  - `kit`: `$this->whenLoaded('kit', fn() => $this->kit === null ? null : ['id' => (string) $this->kit->id, 'code' => $this->kit->code, 'name' => $this->kit->name, 'status' => $this->kit->status->value])`
  - `patient_birth_date`: `$this->when($detail, fn() => $this->patient_birth_date)`
  - `patient_insurance_number`: `$this->when($detail, fn() => $this->patient_insurance_number)`
  - `clinical_notes`: `$this->when($detail, fn() => $this->clinical_notes)`
  - `anesthesia_record`: `$this->when($detail, fn() => $this->anesthesia_record === null ? null : json_decode($this->anesthesia_record, true))`
  - `checklists`: `$this->whenLoaded('checklists', fn() => ChecklistResource::collection($this->checklists))`
  - `implants`: `$this->whenLoaded('implants', fn() => ImplantLogResource::collection($this->implants))`
  - `drugs`: `$this->whenLoaded('drugs', fn() => DrugAdministrationResource::collection($this->drugs))`
  - `claims`: `$this->whenLoaded('claims', fn() => ClaimResource::collection($this->claims))`
  - `fee_splits`: `$this->whenLoaded('feeSplits', fn() => FeeSplitResource::collection($this->feeSplits))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\OutpatientSurgeryClinic\Http\Resources\ChecklistResource`**:
    - `id`: `$this->id`
    - `surgical_procedure_id`: `$this->surgical_procedure_id`
    - `phase`: `$this->phase->value`
    - `items`: `$this->items`
    - `status`: `$this->status->value`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
    - `signed_by`: `$this->signed_by`
    - `signature_hash`: `$this->signature_hash`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\OutpatientSurgeryClinic\Http\Resources\ImplantLogResource`**:
    - `id`: `$this->id`
    - `surgical_procedure_id`: `$this->surgical_procedure_id`
    - `udi_barcode`: `$this->udi_barcode`
    - `gtin`: `$this->gtin`
    - `lot_number`: `$this->lot_number`
    - `serial_number`: `$this->serial_number`
    - `expiry_date`: `$this->expiry_date?->toDateString()`
    - `device_name`: `$this->device_name`
    - `manufacturer`: `$this->manufacturer`
    - `quantity`: `(int) $this->quantity`
    - `implanted_at`: `$this->implanted_at->toIso8601String()`
    - `is_consignment`: `(bool) $this->is_consignment`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\OutpatientSurgeryClinic\Http\Resources\DrugAdministrationResource`**:
    - `id`: `$this->id`
    - `surgical_procedure_id`: `$this->surgical_procedure_id`
    - `drug_name`: `$this->drug_name`
    - `atc_code`: `$this->atc_code`
    - `lot_number`: `$this->lot_number`
    - `quantity`: `(float) $this->quantity`
    - `wasted_quantity`: `(float) $this->wasted_quantity`
    - `unit`: `$this->unit`
    - `route`: `$this->route->value`
    - `is_narcotic`: `(bool) $this->is_narcotic`
    - `register_number`: `$this->register_number === null ? null : (int) $this->register_number`
    - `administered_by_id`: `$this->administered_by_id`
    - `witness_id`: `$this->witness_id`
    - `administered_at`: `$this->administered_at->toIso8601String()`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `administered_by`: `$this->whenLoaded('administeredBy', fn() => $this->administeredBy->name)`
    - `witness`: `$this->whenLoaded('witness', fn() => $this->witness?->name)`
  - **Nested Resource `Modules\OutpatientSurgeryClinic\Http\Resources\ClaimResource`**:
    - `id`: `$this->id`
    - `surgical_procedure_id`: `$this->surgical_procedure_id`
    - `clinic_payer_convention_id`: `$this->clinic_payer_convention_id`
    - `sequence`: `(int) $this->sequence`
    - `payer_type`: `$this->payer_type->value`
    - `payer_name`: `$this->payer_name`
    - `gross_amount`: `(float) $this->gross_amount`
    - `covered_amount`: `(float) $this->covered_amount`
    - `deductible_amount`: `(float) $this->deductible_amount`
    - `copay_amount`: `(float) $this->copay_amount`
    - `excess_amount`: `(float) $this->excess_amount`
    - `patient_amount`: `(float) $this->patient_amount`
    - `coverage_rules`: `$this->coverage_rules`
    - `currency`: `$this->currency`
    - `status`: `$this->status->value`
    - `flow_type`: `$this->flow_type?->value`
    - `xml_checksum`: `$this->xml_checksum`
    - `protocol`: `$this->protocol`
    - `invoice_id`: `$this->invoice_id`
    - `has_payload`: `$this->xml_payload !== null`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\OutpatientSurgeryClinic\Http\Resources\FeeSplitResource`**:
    - `id`: `$this->id`
    - `surgical_procedure_id`: `$this->surgical_procedure_id`
    - `clinic_staff_member_id`: `$this->clinic_staff_member_id`
    - `role`: `$this->role->value`
    - `rule_type`: `$this->rule_type->value`
    - `rule_value`: `(float) $this->rule_value`
    - `gross_amount`: `(float) $this->gross_amount`
    - `room_rental_deduction`: `(float) $this->room_rental_deduction`
    - `materials_deduction`: `(float) $this->materials_deduction`
    - `accrued_amount`: `(float) $this->accrued_amount`
    - `collected_amount`: `(float) $this->collected_amount`
    - `settled_amount`: `(float) $this->settled_amount`
    - `status`: `$this->status->value`
    - `currency`: `$this->currency`
    - `liquidatable_amount`: `max(0.0, round((float) $this->collected_amount - (float) $this->settled_amount, 2))`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `staff_member`: `$this->whenLoaded('staffMember', fn() => $this->staffMember === null ? null : ['id' => (string) $this->staffMember->id, 'name' => $this->staffMember->name])`
    - `procedure`: `$this->whenLoaded('procedure', fn() => ['id' => (string) $this->procedure->id, 'procedure_code' => $this->procedure->procedure_code, 'procedure_name' => $this->procedure->procedure_name, 'surgery_start_at' => $this->procedure->surgery_start_at->toIso8601String(), 'invoice_id' => $this->procedure->invoice_id])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/surgery-clinic/procedures/{id}/anesthesia`

- **Route Name**: `surgery-clinic.procedures.anesthesia`
- **Action**: `Modules\OutpatientSurgeryClinic\Http\Controllers\ProcedureController@anesthesia`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OutpatientSurgeryClinic\Http\Requests\AnesthesiaRecordRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `asa_class`: `['nullable', 'integer', 'min:1', 'max:6']`
    - `technique`: `['nullable', 'string', 'max:60']`
    - `airway`: `['nullable', 'string', 'max:60']`
    - `vitals`: `['nullable', 'array', 'max:500']`
    - `vitals.*.at`: `['required_with:vitals', 'date']`
    - `vitals.*.heart_rate`: `['nullable', 'integer', 'min:0', 'max:300']`
    - `vitals.*.systolic`: `['nullable', 'integer', 'min:0', 'max:350']`
    - `vitals.*.diastolic`: `['nullable', 'integer', 'min:0', 'max:250']`
    - `vitals.*.spo2`: `['nullable', 'integer', 'min:0', 'max:100']`
    - `vitals.*.temperature`: `['nullable', 'numeric', 'min:20', 'max:45']`
    - `notes`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\OutpatientSurgeryClinic\Http\Resources\ProcedureResource`
  - `id`: `$this->id`
  - `procedure_code`: `$this->procedure_code`
  - `patient_reference`: `$this->patient_reference`
  - `patient_name`: `$this->patient_name`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `care_setting`: `$this->care_setting->value`
  - `tariff_system`: `$this->tariff_system`
  - `tariff_code`: `$this->tariff_code`
  - `procedure_name`: `$this->procedure_name`
  - `status`: `$this->status->value`
  - `operating_room_id`: `$this->operating_room_id`
  - `recovery_room_id`: `$this->recovery_room_id`
  - `lead_surgeon_id`: `$this->lead_surgeon_id`
  - `assistant_surgeon_id`: `$this->assistant_surgeon_id`
  - `anesthesiologist_id`: `$this->anesthesiologist_id`
  - `scrub_nurse_id`: `$this->scrub_nurse_id`
  - `sterile_instrument_kit_id`: `$this->sterile_instrument_kit_id`
  - `prep_start_at`: `$this->prep_start_at->toIso8601String()`
  - `surgery_start_at`: `$this->surgery_start_at->toIso8601String()`
  - `surgery_end_at`: `$this->surgery_end_at->toIso8601String()`
  - `blocked_until_at`: `$this->blocked_until_at->toIso8601String()`
  - `recovery_start_at`: `$this->recovery_start_at?->toIso8601String()`
  - `recovery_end_at`: `$this->recovery_end_at?->toIso8601String()`
  - `prep_minutes`: `$this->prep_minutes`
  - `duration_minutes`: `$this->duration_minutes`
  - `turnover_minutes`: `$this->turnover_minutes`
  - `sanitization_minutes`: `$this->sanitization_minutes`
  - `recovery_minutes`: `$this->recovery_minutes`
  - `counts`: `['gauze_initial' => $this->gauze_count_initial, 'gauze_final' => $this->gauze_count_final, 'instruments_initial' => $this->instrument_count_initial, 'instruments_final' => $this->instrument_count_final, 'reconciled' => $this->counts_reconciled, 'mismatch' => $this->gauze_count_final !== null && !$this->counts_reconciled]`
  - `incision_at`: `$this->incision_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `billable_amount`: `(float) $this->billable_amount`
  - `room_rental_amount`: `(float) $this->room_rental_amount`
  - `materials_amount`: `(float) $this->materials_amount`
  - `currency`: `$this->currency`
  - `invoice_id`: `$this->invoice_id`
  - `customer_id`: `$this->customer_id`
  - `team`: `['lead_surgeon' => $this->whenLoaded('leadSurgeon', fn() => $this->leadSurgeon->name), 'assistant_surgeon' => $this->whenLoaded('assistantSurgeon', fn() => $this->assistantSurgeon?->name), 'anesthesiologist' => $this->whenLoaded('anesthesiologist', fn() => $this->anesthesiologist->name), 'scrub_nurse' => $this->whenLoaded('scrubNurse', fn() => $this->scrubNurse->name)]`
  - `operating_room`: `$this->whenLoaded('operatingRoom', fn() => ['id' => (string) $this->operatingRoom->id, 'code' => $this->operatingRoom->code, 'name' => $this->operatingRoom->name])`
  - `recovery_room`: `$this->whenLoaded('recoveryRoom', fn() => $this->recoveryRoom === null ? null : ['id' => (string) $this->recoveryRoom->id, 'code' => $this->recoveryRoom->code, 'name' => $this->recoveryRoom->name])`
  - `kit`: `$this->whenLoaded('kit', fn() => $this->kit === null ? null : ['id' => (string) $this->kit->id, 'code' => $this->kit->code, 'name' => $this->kit->name, 'status' => $this->kit->status->value])`
  - `patient_birth_date`: `$this->when($detail, fn() => $this->patient_birth_date)`
  - `patient_insurance_number`: `$this->when($detail, fn() => $this->patient_insurance_number)`
  - `clinical_notes`: `$this->when($detail, fn() => $this->clinical_notes)`
  - `anesthesia_record`: `$this->when($detail, fn() => $this->anesthesia_record === null ? null : json_decode($this->anesthesia_record, true))`
  - `checklists`: `$this->whenLoaded('checklists', fn() => ChecklistResource::collection($this->checklists))`
  - `implants`: `$this->whenLoaded('implants', fn() => ImplantLogResource::collection($this->implants))`
  - `drugs`: `$this->whenLoaded('drugs', fn() => DrugAdministrationResource::collection($this->drugs))`
  - `claims`: `$this->whenLoaded('claims', fn() => ClaimResource::collection($this->claims))`
  - `fee_splits`: `$this->whenLoaded('feeSplits', fn() => FeeSplitResource::collection($this->feeSplits))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\OutpatientSurgeryClinic\Http\Resources\ChecklistResource`**:
    - `id`: `$this->id`
    - `surgical_procedure_id`: `$this->surgical_procedure_id`
    - `phase`: `$this->phase->value`
    - `items`: `$this->items`
    - `status`: `$this->status->value`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
    - `signed_by`: `$this->signed_by`
    - `signature_hash`: `$this->signature_hash`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\OutpatientSurgeryClinic\Http\Resources\ImplantLogResource`**:
    - `id`: `$this->id`
    - `surgical_procedure_id`: `$this->surgical_procedure_id`
    - `udi_barcode`: `$this->udi_barcode`
    - `gtin`: `$this->gtin`
    - `lot_number`: `$this->lot_number`
    - `serial_number`: `$this->serial_number`
    - `expiry_date`: `$this->expiry_date?->toDateString()`
    - `device_name`: `$this->device_name`
    - `manufacturer`: `$this->manufacturer`
    - `quantity`: `(int) $this->quantity`
    - `implanted_at`: `$this->implanted_at->toIso8601String()`
    - `is_consignment`: `(bool) $this->is_consignment`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\OutpatientSurgeryClinic\Http\Resources\DrugAdministrationResource`**:
    - `id`: `$this->id`
    - `surgical_procedure_id`: `$this->surgical_procedure_id`
    - `drug_name`: `$this->drug_name`
    - `atc_code`: `$this->atc_code`
    - `lot_number`: `$this->lot_number`
    - `quantity`: `(float) $this->quantity`
    - `wasted_quantity`: `(float) $this->wasted_quantity`
    - `unit`: `$this->unit`
    - `route`: `$this->route->value`
    - `is_narcotic`: `(bool) $this->is_narcotic`
    - `register_number`: `$this->register_number === null ? null : (int) $this->register_number`
    - `administered_by_id`: `$this->administered_by_id`
    - `witness_id`: `$this->witness_id`
    - `administered_at`: `$this->administered_at->toIso8601String()`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `administered_by`: `$this->whenLoaded('administeredBy', fn() => $this->administeredBy->name)`
    - `witness`: `$this->whenLoaded('witness', fn() => $this->witness?->name)`
  - **Nested Resource `Modules\OutpatientSurgeryClinic\Http\Resources\ClaimResource`**:
    - `id`: `$this->id`
    - `surgical_procedure_id`: `$this->surgical_procedure_id`
    - `clinic_payer_convention_id`: `$this->clinic_payer_convention_id`
    - `sequence`: `(int) $this->sequence`
    - `payer_type`: `$this->payer_type->value`
    - `payer_name`: `$this->payer_name`
    - `gross_amount`: `(float) $this->gross_amount`
    - `covered_amount`: `(float) $this->covered_amount`
    - `deductible_amount`: `(float) $this->deductible_amount`
    - `copay_amount`: `(float) $this->copay_amount`
    - `excess_amount`: `(float) $this->excess_amount`
    - `patient_amount`: `(float) $this->patient_amount`
    - `coverage_rules`: `$this->coverage_rules`
    - `currency`: `$this->currency`
    - `status`: `$this->status->value`
    - `flow_type`: `$this->flow_type?->value`
    - `xml_checksum`: `$this->xml_checksum`
    - `protocol`: `$this->protocol`
    - `invoice_id`: `$this->invoice_id`
    - `has_payload`: `$this->xml_payload !== null`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\OutpatientSurgeryClinic\Http\Resources\FeeSplitResource`**:
    - `id`: `$this->id`
    - `surgical_procedure_id`: `$this->surgical_procedure_id`
    - `clinic_staff_member_id`: `$this->clinic_staff_member_id`
    - `role`: `$this->role->value`
    - `rule_type`: `$this->rule_type->value`
    - `rule_value`: `(float) $this->rule_value`
    - `gross_amount`: `(float) $this->gross_amount`
    - `room_rental_deduction`: `(float) $this->room_rental_deduction`
    - `materials_deduction`: `(float) $this->materials_deduction`
    - `accrued_amount`: `(float) $this->accrued_amount`
    - `collected_amount`: `(float) $this->collected_amount`
    - `settled_amount`: `(float) $this->settled_amount`
    - `status`: `$this->status->value`
    - `currency`: `$this->currency`
    - `liquidatable_amount`: `max(0.0, round((float) $this->collected_amount - (float) $this->settled_amount, 2))`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `staff_member`: `$this->whenLoaded('staffMember', fn() => $this->staffMember === null ? null : ['id' => (string) $this->staffMember->id, 'name' => $this->staffMember->name])`
    - `procedure`: `$this->whenLoaded('procedure', fn() => ['id' => (string) $this->procedure->id, 'procedure_code' => $this->procedure->procedure_code, 'procedure_name' => $this->procedure->procedure_name, 'surgery_start_at' => $this->procedure->surgery_start_at->toIso8601String(), 'invoice_id' => $this->procedure->invoice_id])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/surgery-clinic/procedures/{id}/billing/export`

- **Route Name**: `surgery-clinic.billing.export`
- **Action**: `Modules\OutpatientSurgeryClinic\Http\Controllers\BillingController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OutpatientSurgeryClinic\Http\Requests\ExportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `flow`: `['required', Rule::enum(FlowType::class)]`
    - `period`: `['nullable', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `payment_traceable`: `['nullable', 'boolean']`
    - `patient_opposition`: `['nullable', 'boolean']`
    - `payment_date`: `['nullable', 'date']`
    - `private_practice`: `['nullable', 'boolean']`
    - `diagnosis_code`: `['nullable', 'string', 'max:12']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($handler->handle(new GenerateExportCommand($id, $flow, $data)), $this->message('export_generated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/surgery-clinic/procedures/{id}/billing/invoice`

- **Route Name**: `surgery-clinic.billing.invoice`
- **Action**: `Modules\OutpatientSurgeryClinic\Http\Controllers\BillingController@invoice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OutpatientSurgeryClinic\Http\Requests\InvoiceClaimsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `payer_contacts`: `['nullable', 'array']`
    - `payer_contacts.*`: `['uuid']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\OutpatientSurgeryClinic\Http\Resources\ClaimResource`
  - `id`: `$this->id`
  - `surgical_procedure_id`: `$this->surgical_procedure_id`
  - `clinic_payer_convention_id`: `$this->clinic_payer_convention_id`
  - `sequence`: `(int) $this->sequence`
  - `payer_type`: `$this->payer_type->value`
  - `payer_name`: `$this->payer_name`
  - `gross_amount`: `(float) $this->gross_amount`
  - `covered_amount`: `(float) $this->covered_amount`
  - `deductible_amount`: `(float) $this->deductible_amount`
  - `copay_amount`: `(float) $this->copay_amount`
  - `excess_amount`: `(float) $this->excess_amount`
  - `patient_amount`: `(float) $this->patient_amount`
  - `coverage_rules`: `$this->coverage_rules`
  - `currency`: `$this->currency`
  - `status`: `$this->status->value`
  - `flow_type`: `$this->flow_type?->value`
  - `xml_checksum`: `$this->xml_checksum`
  - `protocol`: `$this->protocol`
  - `invoice_id`: `$this->invoice_id`
  - `has_payload`: `$this->xml_payload !== null`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/surgery-clinic/procedures/{id}/billing/preview`

- **Route Name**: `surgery-clinic.billing.preview`
- **Action**: `Modules\OutpatientSurgeryClinic\Http\Controllers\BillingController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OutpatientSurgeryClinic\Http\Requests\SplitBillingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `payers`: `['present', 'array', 'max:6']`
    - `payers.*.convention_code`: `['required_without:payers.*.clinic_payer_convention_id', 'nullable', 'string', 'max:30']`
    - `payers.*.clinic_payer_convention_id`: `['nullable', 'uuid']`
    - `payers.*.coverage_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `payers.*.deductible_remaining`: `['nullable', 'numeric', 'min:0', 'max:10000000']`
    - `payers.*.copay_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `payers.*.ceiling_remaining`: `['nullable', 'numeric', 'min:0', 'max:100000000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($handler->handle(new SplitBillingCommand($id, $request->validated('payers'), false)), $this->message('billing_previewed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/surgery-clinic/procedures/{id}/billing/split`

- **Route Name**: `surgery-clinic.billing.split`
- **Action**: `Modules\OutpatientSurgeryClinic\Http\Controllers\BillingController@split`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OutpatientSurgeryClinic\Http\Requests\SplitBillingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `payers`: `['present', 'array', 'max:6']`
    - `payers.*.convention_code`: `['required_without:payers.*.clinic_payer_convention_id', 'nullable', 'string', 'max:30']`
    - `payers.*.clinic_payer_convention_id`: `['nullable', 'uuid']`
    - `payers.*.coverage_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `payers.*.deductible_remaining`: `['nullable', 'numeric', 'min:0', 'max:10000000']`
    - `payers.*.copay_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `payers.*.ceiling_remaining`: `['nullable', 'numeric', 'min:0', 'max:100000000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **Inline Response**: `createdResponse($handler->handle(new SplitBillingCommand($id, $request->validated('payers'), true)), $this->message('claims_split'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/surgery-clinic/procedures/{id}/cancel`

- **Route Name**: `surgery-clinic.procedures.cancel`
- **Action**: `Modules\OutpatientSurgeryClinic\Http\Controllers\ProcedureController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OutpatientSurgeryClinic\Http\Requests\CancelProcedureRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\OutpatientSurgeryClinic\Http\Resources\ProcedureResource`
  - `id`: `$this->id`
  - `procedure_code`: `$this->procedure_code`
  - `patient_reference`: `$this->patient_reference`
  - `patient_name`: `$this->patient_name`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `care_setting`: `$this->care_setting->value`
  - `tariff_system`: `$this->tariff_system`
  - `tariff_code`: `$this->tariff_code`
  - `procedure_name`: `$this->procedure_name`
  - `status`: `$this->status->value`
  - `operating_room_id`: `$this->operating_room_id`
  - `recovery_room_id`: `$this->recovery_room_id`
  - `lead_surgeon_id`: `$this->lead_surgeon_id`
  - `assistant_surgeon_id`: `$this->assistant_surgeon_id`
  - `anesthesiologist_id`: `$this->anesthesiologist_id`
  - `scrub_nurse_id`: `$this->scrub_nurse_id`
  - `sterile_instrument_kit_id`: `$this->sterile_instrument_kit_id`
  - `prep_start_at`: `$this->prep_start_at->toIso8601String()`
  - `surgery_start_at`: `$this->surgery_start_at->toIso8601String()`
  - `surgery_end_at`: `$this->surgery_end_at->toIso8601String()`
  - `blocked_until_at`: `$this->blocked_until_at->toIso8601String()`
  - `recovery_start_at`: `$this->recovery_start_at?->toIso8601String()`
  - `recovery_end_at`: `$this->recovery_end_at?->toIso8601String()`
  - `prep_minutes`: `$this->prep_minutes`
  - `duration_minutes`: `$this->duration_minutes`
  - `turnover_minutes`: `$this->turnover_minutes`
  - `sanitization_minutes`: `$this->sanitization_minutes`
  - `recovery_minutes`: `$this->recovery_minutes`
  - `counts`: `['gauze_initial' => $this->gauze_count_initial, 'gauze_final' => $this->gauze_count_final, 'instruments_initial' => $this->instrument_count_initial, 'instruments_final' => $this->instrument_count_final, 'reconciled' => $this->counts_reconciled, 'mismatch' => $this->gauze_count_final !== null && !$this->counts_reconciled]`
  - `incision_at`: `$this->incision_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `billable_amount`: `(float) $this->billable_amount`
  - `room_rental_amount`: `(float) $this->room_rental_amount`
  - `materials_amount`: `(float) $this->materials_amount`
  - `currency`: `$this->currency`
  - `invoice_id`: `$this->invoice_id`
  - `customer_id`: `$this->customer_id`
  - `team`: `['lead_surgeon' => $this->whenLoaded('leadSurgeon', fn() => $this->leadSurgeon->name), 'assistant_surgeon' => $this->whenLoaded('assistantSurgeon', fn() => $this->assistantSurgeon?->name), 'anesthesiologist' => $this->whenLoaded('anesthesiologist', fn() => $this->anesthesiologist->name), 'scrub_nurse' => $this->whenLoaded('scrubNurse', fn() => $this->scrubNurse->name)]`
  - `operating_room`: `$this->whenLoaded('operatingRoom', fn() => ['id' => (string) $this->operatingRoom->id, 'code' => $this->operatingRoom->code, 'name' => $this->operatingRoom->name])`
  - `recovery_room`: `$this->whenLoaded('recoveryRoom', fn() => $this->recoveryRoom === null ? null : ['id' => (string) $this->recoveryRoom->id, 'code' => $this->recoveryRoom->code, 'name' => $this->recoveryRoom->name])`
  - `kit`: `$this->whenLoaded('kit', fn() => $this->kit === null ? null : ['id' => (string) $this->kit->id, 'code' => $this->kit->code, 'name' => $this->kit->name, 'status' => $this->kit->status->value])`
  - `patient_birth_date`: `$this->when($detail, fn() => $this->patient_birth_date)`
  - `patient_insurance_number`: `$this->when($detail, fn() => $this->patient_insurance_number)`
  - `clinical_notes`: `$this->when($detail, fn() => $this->clinical_notes)`
  - `anesthesia_record`: `$this->when($detail, fn() => $this->anesthesia_record === null ? null : json_decode($this->anesthesia_record, true))`
  - `checklists`: `$this->whenLoaded('checklists', fn() => ChecklistResource::collection($this->checklists))`
  - `implants`: `$this->whenLoaded('implants', fn() => ImplantLogResource::collection($this->implants))`
  - `drugs`: `$this->whenLoaded('drugs', fn() => DrugAdministrationResource::collection($this->drugs))`
  - `claims`: `$this->whenLoaded('claims', fn() => ClaimResource::collection($this->claims))`
  - `fee_splits`: `$this->whenLoaded('feeSplits', fn() => FeeSplitResource::collection($this->feeSplits))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\OutpatientSurgeryClinic\Http\Resources\ChecklistResource`**:
    - `id`: `$this->id`
    - `surgical_procedure_id`: `$this->surgical_procedure_id`
    - `phase`: `$this->phase->value`
    - `items`: `$this->items`
    - `status`: `$this->status->value`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
    - `signed_by`: `$this->signed_by`
    - `signature_hash`: `$this->signature_hash`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\OutpatientSurgeryClinic\Http\Resources\ImplantLogResource`**:
    - `id`: `$this->id`
    - `surgical_procedure_id`: `$this->surgical_procedure_id`
    - `udi_barcode`: `$this->udi_barcode`
    - `gtin`: `$this->gtin`
    - `lot_number`: `$this->lot_number`
    - `serial_number`: `$this->serial_number`
    - `expiry_date`: `$this->expiry_date?->toDateString()`
    - `device_name`: `$this->device_name`
    - `manufacturer`: `$this->manufacturer`
    - `quantity`: `(int) $this->quantity`
    - `implanted_at`: `$this->implanted_at->toIso8601String()`
    - `is_consignment`: `(bool) $this->is_consignment`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\OutpatientSurgeryClinic\Http\Resources\DrugAdministrationResource`**:
    - `id`: `$this->id`
    - `surgical_procedure_id`: `$this->surgical_procedure_id`
    - `drug_name`: `$this->drug_name`
    - `atc_code`: `$this->atc_code`
    - `lot_number`: `$this->lot_number`
    - `quantity`: `(float) $this->quantity`
    - `wasted_quantity`: `(float) $this->wasted_quantity`
    - `unit`: `$this->unit`
    - `route`: `$this->route->value`
    - `is_narcotic`: `(bool) $this->is_narcotic`
    - `register_number`: `$this->register_number === null ? null : (int) $this->register_number`
    - `administered_by_id`: `$this->administered_by_id`
    - `witness_id`: `$this->witness_id`
    - `administered_at`: `$this->administered_at->toIso8601String()`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `administered_by`: `$this->whenLoaded('administeredBy', fn() => $this->administeredBy->name)`
    - `witness`: `$this->whenLoaded('witness', fn() => $this->witness?->name)`
  - **Nested Resource `Modules\OutpatientSurgeryClinic\Http\Resources\ClaimResource`**:
    - `id`: `$this->id`
    - `surgical_procedure_id`: `$this->surgical_procedure_id`
    - `clinic_payer_convention_id`: `$this->clinic_payer_convention_id`
    - `sequence`: `(int) $this->sequence`
    - `payer_type`: `$this->payer_type->value`
    - `payer_name`: `$this->payer_name`
    - `gross_amount`: `(float) $this->gross_amount`
    - `covered_amount`: `(float) $this->covered_amount`
    - `deductible_amount`: `(float) $this->deductible_amount`
    - `copay_amount`: `(float) $this->copay_amount`
    - `excess_amount`: `(float) $this->excess_amount`
    - `patient_amount`: `(float) $this->patient_amount`
    - `coverage_rules`: `$this->coverage_rules`
    - `currency`: `$this->currency`
    - `status`: `$this->status->value`
    - `flow_type`: `$this->flow_type?->value`
    - `xml_checksum`: `$this->xml_checksum`
    - `protocol`: `$this->protocol`
    - `invoice_id`: `$this->invoice_id`
    - `has_payload`: `$this->xml_payload !== null`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\OutpatientSurgeryClinic\Http\Resources\FeeSplitResource`**:
    - `id`: `$this->id`
    - `surgical_procedure_id`: `$this->surgical_procedure_id`
    - `clinic_staff_member_id`: `$this->clinic_staff_member_id`
    - `role`: `$this->role->value`
    - `rule_type`: `$this->rule_type->value`
    - `rule_value`: `(float) $this->rule_value`
    - `gross_amount`: `(float) $this->gross_amount`
    - `room_rental_deduction`: `(float) $this->room_rental_deduction`
    - `materials_deduction`: `(float) $this->materials_deduction`
    - `accrued_amount`: `(float) $this->accrued_amount`
    - `collected_amount`: `(float) $this->collected_amount`
    - `settled_amount`: `(float) $this->settled_amount`
    - `status`: `$this->status->value`
    - `currency`: `$this->currency`
    - `liquidatable_amount`: `max(0.0, round((float) $this->collected_amount - (float) $this->settled_amount, 2))`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `staff_member`: `$this->whenLoaded('staffMember', fn() => $this->staffMember === null ? null : ['id' => (string) $this->staffMember->id, 'name' => $this->staffMember->name])`
    - `procedure`: `$this->whenLoaded('procedure', fn() => ['id' => (string) $this->procedure->id, 'procedure_code' => $this->procedure->procedure_code, 'procedure_name' => $this->procedure->procedure_name, 'surgery_start_at' => $this->procedure->surgery_start_at->toIso8601String(), 'invoice_id' => $this->procedure->invoice_id])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/surgery-clinic/procedures/{id}/checklists`

- **Route Name**: `surgery-clinic.checklists.index`
- **Action**: `Modules\OutpatientSurgeryClinic\Http\Controllers\SafetyController@checklists`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\OutpatientSurgeryClinic\Http\Resources\ChecklistResource`
  - `id`: `$this->id`
  - `surgical_procedure_id`: `$this->surgical_procedure_id`
  - `phase`: `$this->phase->value`
  - `items`: `$this->items`
  - `status`: `$this->status->value`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `signed_by`: `$this->signed_by`
  - `signature_hash`: `$this->signature_hash`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/surgery-clinic/procedures/{id}/checklists/{phase}/complete`

- **Route Name**: `surgery-clinic.checklists.complete`
- **Action**: `Modules\OutpatientSurgeryClinic\Http\Controllers\SafetyController@complete`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic`

#### Parametri di Route e Query String
- **Route Params**: `id`, `phase`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OutpatientSurgeryClinic\Http\Requests\CompleteChecklistRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `items`: `['required', 'array', 'min:1']`
    - `items.*.key`: `['required', 'string', 'max:60']`
    - `items.*.checked`: `['required', 'boolean']`
    - `items.*.note`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\OutpatientSurgeryClinic\Http\Resources\ProcedureResource`
  - `id`: `$this->id`
  - `procedure_code`: `$this->procedure_code`
  - `patient_reference`: `$this->patient_reference`
  - `patient_name`: `$this->patient_name`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `care_setting`: `$this->care_setting->value`
  - `tariff_system`: `$this->tariff_system`
  - `tariff_code`: `$this->tariff_code`
  - `procedure_name`: `$this->procedure_name`
  - `status`: `$this->status->value`
  - `operating_room_id`: `$this->operating_room_id`
  - `recovery_room_id`: `$this->recovery_room_id`
  - `lead_surgeon_id`: `$this->lead_surgeon_id`
  - `assistant_surgeon_id`: `$this->assistant_surgeon_id`
  - `anesthesiologist_id`: `$this->anesthesiologist_id`
  - `scrub_nurse_id`: `$this->scrub_nurse_id`
  - `sterile_instrument_kit_id`: `$this->sterile_instrument_kit_id`
  - `prep_start_at`: `$this->prep_start_at->toIso8601String()`
  - `surgery_start_at`: `$this->surgery_start_at->toIso8601String()`
  - `surgery_end_at`: `$this->surgery_end_at->toIso8601String()`
  - `blocked_until_at`: `$this->blocked_until_at->toIso8601String()`
  - `recovery_start_at`: `$this->recovery_start_at?->toIso8601String()`
  - `recovery_end_at`: `$this->recovery_end_at?->toIso8601String()`
  - `prep_minutes`: `$this->prep_minutes`
  - `duration_minutes`: `$this->duration_minutes`
  - `turnover_minutes`: `$this->turnover_minutes`
  - `sanitization_minutes`: `$this->sanitization_minutes`
  - `recovery_minutes`: `$this->recovery_minutes`
  - `counts`: `['gauze_initial' => $this->gauze_count_initial, 'gauze_final' => $this->gauze_count_final, 'instruments_initial' => $this->instrument_count_initial, 'instruments_final' => $this->instrument_count_final, 'reconciled' => $this->counts_reconciled, 'mismatch' => $this->gauze_count_final !== null && !$this->counts_reconciled]`
  - `incision_at`: `$this->incision_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `billable_amount`: `(float) $this->billable_amount`
  - `room_rental_amount`: `(float) $this->room_rental_amount`
  - `materials_amount`: `(float) $this->materials_amount`
  - `currency`: `$this->currency`
  - `invoice_id`: `$this->invoice_id`
  - `customer_id`: `$this->customer_id`
  - `team`: `['lead_surgeon' => $this->whenLoaded('leadSurgeon', fn() => $this->leadSurgeon->name), 'assistant_surgeon' => $this->whenLoaded('assistantSurgeon', fn() => $this->assistantSurgeon?->name), 'anesthesiologist' => $this->whenLoaded('anesthesiologist', fn() => $this->anesthesiologist->name), 'scrub_nurse' => $this->whenLoaded('scrubNurse', fn() => $this->scrubNurse->name)]`
  - `operating_room`: `$this->whenLoaded('operatingRoom', fn() => ['id' => (string) $this->operatingRoom->id, 'code' => $this->operatingRoom->code, 'name' => $this->operatingRoom->name])`
  - `recovery_room`: `$this->whenLoaded('recoveryRoom', fn() => $this->recoveryRoom === null ? null : ['id' => (string) $this->recoveryRoom->id, 'code' => $this->recoveryRoom->code, 'name' => $this->recoveryRoom->name])`
  - `kit`: `$this->whenLoaded('kit', fn() => $this->kit === null ? null : ['id' => (string) $this->kit->id, 'code' => $this->kit->code, 'name' => $this->kit->name, 'status' => $this->kit->status->value])`
  - `patient_birth_date`: `$this->when($detail, fn() => $this->patient_birth_date)`
  - `patient_insurance_number`: `$this->when($detail, fn() => $this->patient_insurance_number)`
  - `clinical_notes`: `$this->when($detail, fn() => $this->clinical_notes)`
  - `anesthesia_record`: `$this->when($detail, fn() => $this->anesthesia_record === null ? null : json_decode($this->anesthesia_record, true))`
  - `checklists`: `$this->whenLoaded('checklists', fn() => ChecklistResource::collection($this->checklists))`
  - `implants`: `$this->whenLoaded('implants', fn() => ImplantLogResource::collection($this->implants))`
  - `drugs`: `$this->whenLoaded('drugs', fn() => DrugAdministrationResource::collection($this->drugs))`
  - `claims`: `$this->whenLoaded('claims', fn() => ClaimResource::collection($this->claims))`
  - `fee_splits`: `$this->whenLoaded('feeSplits', fn() => FeeSplitResource::collection($this->feeSplits))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\OutpatientSurgeryClinic\Http\Resources\ChecklistResource`**:
    - `id`: `$this->id`
    - `surgical_procedure_id`: `$this->surgical_procedure_id`
    - `phase`: `$this->phase->value`
    - `items`: `$this->items`
    - `status`: `$this->status->value`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
    - `signed_by`: `$this->signed_by`
    - `signature_hash`: `$this->signature_hash`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\OutpatientSurgeryClinic\Http\Resources\ImplantLogResource`**:
    - `id`: `$this->id`
    - `surgical_procedure_id`: `$this->surgical_procedure_id`
    - `udi_barcode`: `$this->udi_barcode`
    - `gtin`: `$this->gtin`
    - `lot_number`: `$this->lot_number`
    - `serial_number`: `$this->serial_number`
    - `expiry_date`: `$this->expiry_date?->toDateString()`
    - `device_name`: `$this->device_name`
    - `manufacturer`: `$this->manufacturer`
    - `quantity`: `(int) $this->quantity`
    - `implanted_at`: `$this->implanted_at->toIso8601String()`
    - `is_consignment`: `(bool) $this->is_consignment`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\OutpatientSurgeryClinic\Http\Resources\DrugAdministrationResource`**:
    - `id`: `$this->id`
    - `surgical_procedure_id`: `$this->surgical_procedure_id`
    - `drug_name`: `$this->drug_name`
    - `atc_code`: `$this->atc_code`
    - `lot_number`: `$this->lot_number`
    - `quantity`: `(float) $this->quantity`
    - `wasted_quantity`: `(float) $this->wasted_quantity`
    - `unit`: `$this->unit`
    - `route`: `$this->route->value`
    - `is_narcotic`: `(bool) $this->is_narcotic`
    - `register_number`: `$this->register_number === null ? null : (int) $this->register_number`
    - `administered_by_id`: `$this->administered_by_id`
    - `witness_id`: `$this->witness_id`
    - `administered_at`: `$this->administered_at->toIso8601String()`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `administered_by`: `$this->whenLoaded('administeredBy', fn() => $this->administeredBy->name)`
    - `witness`: `$this->whenLoaded('witness', fn() => $this->witness?->name)`
  - **Nested Resource `Modules\OutpatientSurgeryClinic\Http\Resources\ClaimResource`**:
    - `id`: `$this->id`
    - `surgical_procedure_id`: `$this->surgical_procedure_id`
    - `clinic_payer_convention_id`: `$this->clinic_payer_convention_id`
    - `sequence`: `(int) $this->sequence`
    - `payer_type`: `$this->payer_type->value`
    - `payer_name`: `$this->payer_name`
    - `gross_amount`: `(float) $this->gross_amount`
    - `covered_amount`: `(float) $this->covered_amount`
    - `deductible_amount`: `(float) $this->deductible_amount`
    - `copay_amount`: `(float) $this->copay_amount`
    - `excess_amount`: `(float) $this->excess_amount`
    - `patient_amount`: `(float) $this->patient_amount`
    - `coverage_rules`: `$this->coverage_rules`
    - `currency`: `$this->currency`
    - `status`: `$this->status->value`
    - `flow_type`: `$this->flow_type?->value`
    - `xml_checksum`: `$this->xml_checksum`
    - `protocol`: `$this->protocol`
    - `invoice_id`: `$this->invoice_id`
    - `has_payload`: `$this->xml_payload !== null`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\OutpatientSurgeryClinic\Http\Resources\FeeSplitResource`**:
    - `id`: `$this->id`
    - `surgical_procedure_id`: `$this->surgical_procedure_id`
    - `clinic_staff_member_id`: `$this->clinic_staff_member_id`
    - `role`: `$this->role->value`
    - `rule_type`: `$this->rule_type->value`
    - `rule_value`: `(float) $this->rule_value`
    - `gross_amount`: `(float) $this->gross_amount`
    - `room_rental_deduction`: `(float) $this->room_rental_deduction`
    - `materials_deduction`: `(float) $this->materials_deduction`
    - `accrued_amount`: `(float) $this->accrued_amount`
    - `collected_amount`: `(float) $this->collected_amount`
    - `settled_amount`: `(float) $this->settled_amount`
    - `status`: `$this->status->value`
    - `currency`: `$this->currency`
    - `liquidatable_amount`: `max(0.0, round((float) $this->collected_amount - (float) $this->settled_amount, 2))`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `staff_member`: `$this->whenLoaded('staffMember', fn() => $this->staffMember === null ? null : ['id' => (string) $this->staffMember->id, 'name' => $this->staffMember->name])`
    - `procedure`: `$this->whenLoaded('procedure', fn() => ['id' => (string) $this->procedure->id, 'procedure_code' => $this->procedure->procedure_code, 'procedure_name' => $this->procedure->procedure_name, 'surgery_start_at' => $this->procedure->surgery_start_at->toIso8601String(), 'invoice_id' => $this->procedure->invoice_id])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/surgery-clinic/procedures/{id}/claims`

- **Route Name**: `surgery-clinic.claims.index`
- **Action**: `Modules\OutpatientSurgeryClinic\Http\Controllers\BillingController@claims`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\OutpatientSurgeryClinic\Http\Resources\ClaimResource`
  - `id`: `$this->id`
  - `surgical_procedure_id`: `$this->surgical_procedure_id`
  - `clinic_payer_convention_id`: `$this->clinic_payer_convention_id`
  - `sequence`: `(int) $this->sequence`
  - `payer_type`: `$this->payer_type->value`
  - `payer_name`: `$this->payer_name`
  - `gross_amount`: `(float) $this->gross_amount`
  - `covered_amount`: `(float) $this->covered_amount`
  - `deductible_amount`: `(float) $this->deductible_amount`
  - `copay_amount`: `(float) $this->copay_amount`
  - `excess_amount`: `(float) $this->excess_amount`
  - `patient_amount`: `(float) $this->patient_amount`
  - `coverage_rules`: `$this->coverage_rules`
  - `currency`: `$this->currency`
  - `status`: `$this->status->value`
  - `flow_type`: `$this->flow_type?->value`
  - `xml_checksum`: `$this->xml_checksum`
  - `protocol`: `$this->protocol`
  - `invoice_id`: `$this->invoice_id`
  - `has_payload`: `$this->xml_payload !== null`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/surgery-clinic/procedures/{id}/counts`

- **Route Name**: `surgery-clinic.procedures.counts`
- **Action**: `Modules\OutpatientSurgeryClinic\Http\Controllers\ProcedureController@counts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OutpatientSurgeryClinic\Http\Requests\RecordCountsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `stage`: `['required', 'string', 'in:initial,final']`
    - `gauze_count`: `['required', 'integer', 'min:0', 'max:1000']`
    - `instrument_count`: `['required', 'integer', 'min:0', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\OutpatientSurgeryClinic\Http\Resources\ProcedureResource`
  - `id`: `$this->id`
  - `procedure_code`: `$this->procedure_code`
  - `patient_reference`: `$this->patient_reference`
  - `patient_name`: `$this->patient_name`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `care_setting`: `$this->care_setting->value`
  - `tariff_system`: `$this->tariff_system`
  - `tariff_code`: `$this->tariff_code`
  - `procedure_name`: `$this->procedure_name`
  - `status`: `$this->status->value`
  - `operating_room_id`: `$this->operating_room_id`
  - `recovery_room_id`: `$this->recovery_room_id`
  - `lead_surgeon_id`: `$this->lead_surgeon_id`
  - `assistant_surgeon_id`: `$this->assistant_surgeon_id`
  - `anesthesiologist_id`: `$this->anesthesiologist_id`
  - `scrub_nurse_id`: `$this->scrub_nurse_id`
  - `sterile_instrument_kit_id`: `$this->sterile_instrument_kit_id`
  - `prep_start_at`: `$this->prep_start_at->toIso8601String()`
  - `surgery_start_at`: `$this->surgery_start_at->toIso8601String()`
  - `surgery_end_at`: `$this->surgery_end_at->toIso8601String()`
  - `blocked_until_at`: `$this->blocked_until_at->toIso8601String()`
  - `recovery_start_at`: `$this->recovery_start_at?->toIso8601String()`
  - `recovery_end_at`: `$this->recovery_end_at?->toIso8601String()`
  - `prep_minutes`: `$this->prep_minutes`
  - `duration_minutes`: `$this->duration_minutes`
  - `turnover_minutes`: `$this->turnover_minutes`
  - `sanitization_minutes`: `$this->sanitization_minutes`
  - `recovery_minutes`: `$this->recovery_minutes`
  - `counts`: `['gauze_initial' => $this->gauze_count_initial, 'gauze_final' => $this->gauze_count_final, 'instruments_initial' => $this->instrument_count_initial, 'instruments_final' => $this->instrument_count_final, 'reconciled' => $this->counts_reconciled, 'mismatch' => $this->gauze_count_final !== null && !$this->counts_reconciled]`
  - `incision_at`: `$this->incision_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `billable_amount`: `(float) $this->billable_amount`
  - `room_rental_amount`: `(float) $this->room_rental_amount`
  - `materials_amount`: `(float) $this->materials_amount`
  - `currency`: `$this->currency`
  - `invoice_id`: `$this->invoice_id`
  - `customer_id`: `$this->customer_id`
  - `team`: `['lead_surgeon' => $this->whenLoaded('leadSurgeon', fn() => $this->leadSurgeon->name), 'assistant_surgeon' => $this->whenLoaded('assistantSurgeon', fn() => $this->assistantSurgeon?->name), 'anesthesiologist' => $this->whenLoaded('anesthesiologist', fn() => $this->anesthesiologist->name), 'scrub_nurse' => $this->whenLoaded('scrubNurse', fn() => $this->scrubNurse->name)]`
  - `operating_room`: `$this->whenLoaded('operatingRoom', fn() => ['id' => (string) $this->operatingRoom->id, 'code' => $this->operatingRoom->code, 'name' => $this->operatingRoom->name])`
  - `recovery_room`: `$this->whenLoaded('recoveryRoom', fn() => $this->recoveryRoom === null ? null : ['id' => (string) $this->recoveryRoom->id, 'code' => $this->recoveryRoom->code, 'name' => $this->recoveryRoom->name])`
  - `kit`: `$this->whenLoaded('kit', fn() => $this->kit === null ? null : ['id' => (string) $this->kit->id, 'code' => $this->kit->code, 'name' => $this->kit->name, 'status' => $this->kit->status->value])`
  - `patient_birth_date`: `$this->when($detail, fn() => $this->patient_birth_date)`
  - `patient_insurance_number`: `$this->when($detail, fn() => $this->patient_insurance_number)`
  - `clinical_notes`: `$this->when($detail, fn() => $this->clinical_notes)`
  - `anesthesia_record`: `$this->when($detail, fn() => $this->anesthesia_record === null ? null : json_decode($this->anesthesia_record, true))`
  - `checklists`: `$this->whenLoaded('checklists', fn() => ChecklistResource::collection($this->checklists))`
  - `implants`: `$this->whenLoaded('implants', fn() => ImplantLogResource::collection($this->implants))`
  - `drugs`: `$this->whenLoaded('drugs', fn() => DrugAdministrationResource::collection($this->drugs))`
  - `claims`: `$this->whenLoaded('claims', fn() => ClaimResource::collection($this->claims))`
  - `fee_splits`: `$this->whenLoaded('feeSplits', fn() => FeeSplitResource::collection($this->feeSplits))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\OutpatientSurgeryClinic\Http\Resources\ChecklistResource`**:
    - `id`: `$this->id`
    - `surgical_procedure_id`: `$this->surgical_procedure_id`
    - `phase`: `$this->phase->value`
    - `items`: `$this->items`
    - `status`: `$this->status->value`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
    - `signed_by`: `$this->signed_by`
    - `signature_hash`: `$this->signature_hash`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\OutpatientSurgeryClinic\Http\Resources\ImplantLogResource`**:
    - `id`: `$this->id`
    - `surgical_procedure_id`: `$this->surgical_procedure_id`
    - `udi_barcode`: `$this->udi_barcode`
    - `gtin`: `$this->gtin`
    - `lot_number`: `$this->lot_number`
    - `serial_number`: `$this->serial_number`
    - `expiry_date`: `$this->expiry_date?->toDateString()`
    - `device_name`: `$this->device_name`
    - `manufacturer`: `$this->manufacturer`
    - `quantity`: `(int) $this->quantity`
    - `implanted_at`: `$this->implanted_at->toIso8601String()`
    - `is_consignment`: `(bool) $this->is_consignment`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\OutpatientSurgeryClinic\Http\Resources\DrugAdministrationResource`**:
    - `id`: `$this->id`
    - `surgical_procedure_id`: `$this->surgical_procedure_id`
    - `drug_name`: `$this->drug_name`
    - `atc_code`: `$this->atc_code`
    - `lot_number`: `$this->lot_number`
    - `quantity`: `(float) $this->quantity`
    - `wasted_quantity`: `(float) $this->wasted_quantity`
    - `unit`: `$this->unit`
    - `route`: `$this->route->value`
    - `is_narcotic`: `(bool) $this->is_narcotic`
    - `register_number`: `$this->register_number === null ? null : (int) $this->register_number`
    - `administered_by_id`: `$this->administered_by_id`
    - `witness_id`: `$this->witness_id`
    - `administered_at`: `$this->administered_at->toIso8601String()`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `administered_by`: `$this->whenLoaded('administeredBy', fn() => $this->administeredBy->name)`
    - `witness`: `$this->whenLoaded('witness', fn() => $this->witness?->name)`
  - **Nested Resource `Modules\OutpatientSurgeryClinic\Http\Resources\ClaimResource`**:
    - `id`: `$this->id`
    - `surgical_procedure_id`: `$this->surgical_procedure_id`
    - `clinic_payer_convention_id`: `$this->clinic_payer_convention_id`
    - `sequence`: `(int) $this->sequence`
    - `payer_type`: `$this->payer_type->value`
    - `payer_name`: `$this->payer_name`
    - `gross_amount`: `(float) $this->gross_amount`
    - `covered_amount`: `(float) $this->covered_amount`
    - `deductible_amount`: `(float) $this->deductible_amount`
    - `copay_amount`: `(float) $this->copay_amount`
    - `excess_amount`: `(float) $this->excess_amount`
    - `patient_amount`: `(float) $this->patient_amount`
    - `coverage_rules`: `$this->coverage_rules`
    - `currency`: `$this->currency`
    - `status`: `$this->status->value`
    - `flow_type`: `$this->flow_type?->value`
    - `xml_checksum`: `$this->xml_checksum`
    - `protocol`: `$this->protocol`
    - `invoice_id`: `$this->invoice_id`
    - `has_payload`: `$this->xml_payload !== null`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\OutpatientSurgeryClinic\Http\Resources\FeeSplitResource`**:
    - `id`: `$this->id`
    - `surgical_procedure_id`: `$this->surgical_procedure_id`
    - `clinic_staff_member_id`: `$this->clinic_staff_member_id`
    - `role`: `$this->role->value`
    - `rule_type`: `$this->rule_type->value`
    - `rule_value`: `(float) $this->rule_value`
    - `gross_amount`: `(float) $this->gross_amount`
    - `room_rental_deduction`: `(float) $this->room_rental_deduction`
    - `materials_deduction`: `(float) $this->materials_deduction`
    - `accrued_amount`: `(float) $this->accrued_amount`
    - `collected_amount`: `(float) $this->collected_amount`
    - `settled_amount`: `(float) $this->settled_amount`
    - `status`: `$this->status->value`
    - `currency`: `$this->currency`
    - `liquidatable_amount`: `max(0.0, round((float) $this->collected_amount - (float) $this->settled_amount, 2))`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `staff_member`: `$this->whenLoaded('staffMember', fn() => $this->staffMember === null ? null : ['id' => (string) $this->staffMember->id, 'name' => $this->staffMember->name])`
    - `procedure`: `$this->whenLoaded('procedure', fn() => ['id' => (string) $this->procedure->id, 'procedure_code' => $this->procedure->procedure_code, 'procedure_name' => $this->procedure->procedure_name, 'surgery_start_at' => $this->procedure->surgery_start_at->toIso8601String(), 'invoice_id' => $this->procedure->invoice_id])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/surgery-clinic/procedures/{id}/drugs`

- **Route Name**: `surgery-clinic.drugs.index`
- **Action**: `Modules\OutpatientSurgeryClinic\Http\Controllers\SafetyController@drugs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\OutpatientSurgeryClinic\Http\Resources\DrugAdministrationResource`
  - `id`: `$this->id`
  - `surgical_procedure_id`: `$this->surgical_procedure_id`
  - `drug_name`: `$this->drug_name`
  - `atc_code`: `$this->atc_code`
  - `lot_number`: `$this->lot_number`
  - `quantity`: `(float) $this->quantity`
  - `wasted_quantity`: `(float) $this->wasted_quantity`
  - `unit`: `$this->unit`
  - `route`: `$this->route->value`
  - `is_narcotic`: `(bool) $this->is_narcotic`
  - `register_number`: `$this->register_number === null ? null : (int) $this->register_number`
  - `administered_by_id`: `$this->administered_by_id`
  - `witness_id`: `$this->witness_id`
  - `administered_at`: `$this->administered_at->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `administered_by`: `$this->whenLoaded('administeredBy', fn() => $this->administeredBy->name)`
  - `witness`: `$this->whenLoaded('witness', fn() => $this->witness?->name)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['administeredBy', 'witness']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/surgery-clinic/procedures/{id}/drugs`

- **Route Name**: `surgery-clinic.drugs.store`
- **Action**: `Modules\OutpatientSurgeryClinic\Http\Controllers\SafetyController@administer`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OutpatientSurgeryClinic\Http\Requests\AdministerDrugRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `drug_name`: `['required', 'string', 'max:160']`
    - `atc_code`: `['nullable', 'string', 'max:12']`
    - `lot_number`: `['nullable', 'string', 'max:40']`
    - `quantity`: `['required', 'numeric', 'gt:0', 'max:100000']`
    - `wasted_quantity`: `['nullable', 'numeric', 'min:0', 'max:100000']`
    - `unit`: `['nullable', 'string', 'max:12']`
    - `route`: `['required', Rule::enum(DrugRoute::class)]`
    - `is_narcotic`: `['nullable', 'boolean']`
    - `administered_by_id`: `['required', 'uuid']`
    - `witness_id`: `['nullable', 'uuid']`
    - `administered_at`: `['nullable', 'date']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\OutpatientSurgeryClinic\Http\Resources\DrugAdministrationResource`
  - `id`: `$this->id`
  - `surgical_procedure_id`: `$this->surgical_procedure_id`
  - `drug_name`: `$this->drug_name`
  - `atc_code`: `$this->atc_code`
  - `lot_number`: `$this->lot_number`
  - `quantity`: `(float) $this->quantity`
  - `wasted_quantity`: `(float) $this->wasted_quantity`
  - `unit`: `$this->unit`
  - `route`: `$this->route->value`
  - `is_narcotic`: `(bool) $this->is_narcotic`
  - `register_number`: `$this->register_number === null ? null : (int) $this->register_number`
  - `administered_by_id`: `$this->administered_by_id`
  - `witness_id`: `$this->witness_id`
  - `administered_at`: `$this->administered_at->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `administered_by`: `$this->whenLoaded('administeredBy', fn() => $this->administeredBy->name)`
  - `witness`: `$this->whenLoaded('witness', fn() => $this->witness?->name)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['administeredBy', 'witness']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/surgery-clinic/procedures/{id}/fees/calculate`

- **Route Name**: `surgery-clinic.fees.calculate`
- **Action**: `Modules\OutpatientSurgeryClinic\Http\Controllers\FeeController@calculate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OutpatientSurgeryClinic\Http\Requests\ActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\OutpatientSurgeryClinic\Http\Resources\FeeSplitResource`
  - `id`: `$this->id`
  - `surgical_procedure_id`: `$this->surgical_procedure_id`
  - `clinic_staff_member_id`: `$this->clinic_staff_member_id`
  - `role`: `$this->role->value`
  - `rule_type`: `$this->rule_type->value`
  - `rule_value`: `(float) $this->rule_value`
  - `gross_amount`: `(float) $this->gross_amount`
  - `room_rental_deduction`: `(float) $this->room_rental_deduction`
  - `materials_deduction`: `(float) $this->materials_deduction`
  - `accrued_amount`: `(float) $this->accrued_amount`
  - `collected_amount`: `(float) $this->collected_amount`
  - `settled_amount`: `(float) $this->settled_amount`
  - `status`: `$this->status->value`
  - `currency`: `$this->currency`
  - `liquidatable_amount`: `max(0.0, round((float) $this->collected_amount - (float) $this->settled_amount, 2))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `staff_member`: `$this->whenLoaded('staffMember', fn() => $this->staffMember === null ? null : ['id' => (string) $this->staffMember->id, 'name' => $this->staffMember->name])`
  - `procedure`: `$this->whenLoaded('procedure', fn() => ['id' => (string) $this->procedure->id, 'procedure_code' => $this->procedure->procedure_code, 'procedure_name' => $this->procedure->procedure_name, 'surgery_start_at' => $this->procedure->surgery_start_at->toIso8601String(), 'invoice_id' => $this->procedure->invoice_id])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/surgery-clinic/procedures/{id}/implants`

- **Route Name**: `surgery-clinic.implants.index`
- **Action**: `Modules\OutpatientSurgeryClinic\Http\Controllers\SafetyController@implants`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\OutpatientSurgeryClinic\Http\Resources\ImplantLogResource`
  - `id`: `$this->id`
  - `surgical_procedure_id`: `$this->surgical_procedure_id`
  - `udi_barcode`: `$this->udi_barcode`
  - `gtin`: `$this->gtin`
  - `lot_number`: `$this->lot_number`
  - `serial_number`: `$this->serial_number`
  - `expiry_date`: `$this->expiry_date?->toDateString()`
  - `device_name`: `$this->device_name`
  - `manufacturer`: `$this->manufacturer`
  - `quantity`: `(int) $this->quantity`
  - `implanted_at`: `$this->implanted_at->toIso8601String()`
  - `is_consignment`: `(bool) $this->is_consignment`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/surgery-clinic/procedures/{id}/implants`

- **Route Name**: `surgery-clinic.implants.store`
- **Action**: `Modules\OutpatientSurgeryClinic\Http\Controllers\SafetyController@logImplant`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OutpatientSurgeryClinic\Http\Requests\LogImplantRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `udi_barcode`: `['required', 'string', 'max:200']`
    - `quantity`: `['nullable', 'integer', 'min:1', 'max:50']`
    - `device_name`: `['nullable', 'string', 'max:200']`
    - `manufacturer`: `['nullable', 'string', 'max:160']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\OutpatientSurgeryClinic\Http\Resources\ImplantLogResource`
  - `id`: `$this->id`
  - `surgical_procedure_id`: `$this->surgical_procedure_id`
  - `udi_barcode`: `$this->udi_barcode`
  - `gtin`: `$this->gtin`
  - `lot_number`: `$this->lot_number`
  - `serial_number`: `$this->serial_number`
  - `expiry_date`: `$this->expiry_date?->toDateString()`
  - `device_name`: `$this->device_name`
  - `manufacturer`: `$this->manufacturer`
  - `quantity`: `(int) $this->quantity`
  - `implanted_at`: `$this->implanted_at->toIso8601String()`
  - `is_consignment`: `(bool) $this->is_consignment`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/verticals/surgery-clinic/dictionary`

- **Route Name**: `surgery-clinic.dictionary`
- **Action**: `Modules\OutpatientSurgeryClinic\Http\Controllers\DictionaryController@dictionary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:surgery_clinic`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['locale' => $locale, 'texts' => $dictionary->texts($locale), 'catalogs' => $queries->catalogs()], $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

