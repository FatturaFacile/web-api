# Modulo: BILLS PORTFOLIO

Totale endpoint: **40**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/bills-portfolio/account-defaults` | `portfolio.accounts.index` | `Modules\BillsPortfolio\Http\Controllers\SettingsController@accountDefaults` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio` |
| `PUT` | `/api/v1/bills-portfolio/account-defaults/{role}` | `portfolio.accounts.save` | `Modules\BillsPortfolio\Http\Controllers\SettingsController@saveAccountDefault` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio` |
| `GET|HEAD` | `/api/v1/bills-portfolio/castelletto` | `portfolio.castelletto` | `Modules\BillsPortfolio\Http\Controllers\SettingsController@castelletto` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio` |
| `PUT` | `/api/v1/bills-portfolio/castelletto/{bankAccountId}` | `portfolio.castelletto.ceiling` | `Modules\BillsPortfolio\Http\Controllers\SettingsController@setCeiling` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio` |
| `POST` | `/api/v1/bills-portfolio/check-deposits` | `portfolio.check-deposits` | `Modules\BillsPortfolio\Http\Controllers\DiscountListController@deposit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio` |
| `GET|HEAD` | `/api/v1/bills-portfolio/dashboard` | `portfolio.dashboard` | `Modules\BillsPortfolio\Http\Controllers\LookupController@dashboard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio` |
| `GET|HEAD` | `/api/v1/bills-portfolio/dictionary` | `portfolio.dictionary` | `Modules\BillsPortfolio\Http\Controllers\LookupController@dictionary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio` |
| `GET|HEAD` | `/api/v1/bills-portfolio/dossiers` | `portfolio.dossiers.index` | `Modules\BillsPortfolio\Http\Controllers\ProtestController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio` |
| `GET|HEAD` | `/api/v1/bills-portfolio/dossiers/{id}` | `portfolio.dossiers.show` | `Modules\BillsPortfolio\Http\Controllers\ProtestController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio` |
| `PUT` | `/api/v1/bills-portfolio/dossiers/{id}` | `portfolio.dossiers.update` | `Modules\BillsPortfolio\Http\Controllers\ProtestController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio` |
| `POST` | `/api/v1/bills-portfolio/dossiers/{id}/recharge` | `portfolio.dossiers.recharge` | `Modules\BillsPortfolio\Http\Controllers\ProtestController@recharge` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio` |
| `GET|HEAD` | `/api/v1/bills-portfolio/effects` | `portfolio.effects.index` | `Modules\BillsPortfolio\Http\Controllers\EffectController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio` |
| `POST` | `/api/v1/bills-portfolio/effects` | `portfolio.effects.store` | `Modules\BillsPortfolio\Http\Controllers\EffectController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio` |
| `GET|HEAD` | `/api/v1/bills-portfolio/effects/{id}` | `portfolio.effects.show` | `Modules\BillsPortfolio\Http\Controllers\EffectController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio` |
| `PUT` | `/api/v1/bills-portfolio/effects/{id}` | `portfolio.effects.update` | `Modules\BillsPortfolio\Http\Controllers\EffectController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio` |
| `POST` | `/api/v1/bills-portfolio/effects/{id}/endorse` | `portfolio.effects.endorse` | `Modules\BillsPortfolio\Http\Controllers\EffectController@endorse` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio` |
| `GET|HEAD` | `/api/v1/bills-portfolio/effects/{id}/form` | `portfolio.effects.form` | `Modules\BillsPortfolio\Http\Controllers\EffectController@form` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio` |
| `POST` | `/api/v1/bills-portfolio/effects/{id}/renew` | `portfolio.effects.renew` | `Modules\BillsPortfolio\Http\Controllers\EffectController@renew` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio` |
| `POST` | `/api/v1/bills-portfolio/effects/{id}/renewal-preview` | `portfolio.effects.renewal-preview` | `Modules\BillsPortfolio\Http\Controllers\EffectController@renewalPreview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio` |
| `POST` | `/api/v1/bills-portfolio/effects/{id}/return` | `portfolio.effects.return` | `Modules\BillsPortfolio\Http\Controllers\ProtestController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio` |
| `POST` | `/api/v1/bills-portfolio/effects/{id}/return-preview` | `portfolio.effects.return-preview` | `Modules\BillsPortfolio\Http\Controllers\ProtestController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio` |
| `POST` | `/api/v1/bills-portfolio/effects/{id}/scans` | `portfolio.effects.scan` | `Modules\BillsPortfolio\Http\Controllers\EffectController@scan` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio` |
| `GET|HEAD` | `/api/v1/bills-portfolio/effects/{id}/scans/{scanId}` | `portfolio.effects.scan.download` | `Modules\BillsPortfolio\Http\Controllers\EffectController@scanDownload` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio` |
| `POST` | `/api/v1/bills-portfolio/effects/{id}/settle` | `portfolio.effects.settle` | `Modules\BillsPortfolio\Http\Controllers\EffectController@settle` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio` |
| `GET|HEAD` | `/api/v1/bills-portfolio/eligible-installments` | `portfolio.eligible` | `Modules\BillsPortfolio\Http\Controllers\LookupController@installments` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio` |
| `GET|HEAD` | `/api/v1/bills-portfolio/lists` | `portfolio.lists.index` | `Modules\BillsPortfolio\Http\Controllers\DiscountListController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio` |
| `POST` | `/api/v1/bills-portfolio/lists` | `portfolio.lists.store` | `Modules\BillsPortfolio\Http\Controllers\DiscountListController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio` |
| `POST` | `/api/v1/bills-portfolio/lists/quote` | `portfolio.lists.quote` | `Modules\BillsPortfolio\Http\Controllers\DiscountListController@quote` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio` |
| `GET|HEAD` | `/api/v1/bills-portfolio/lists/{id}` | `portfolio.lists.show` | `Modules\BillsPortfolio\Http\Controllers\DiscountListController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio` |
| `DELETE` | `/api/v1/bills-portfolio/lists/{id}` | `portfolio.lists.destroy` | `Modules\BillsPortfolio\Http\Controllers\DiscountListController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio` |
| `POST` | `/api/v1/bills-portfolio/lists/{id}/credit` | `portfolio.lists.credit` | `Modules\BillsPortfolio\Http\Controllers\DiscountListController@credit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio` |
| `GET|HEAD` | `/api/v1/bills-portfolio/lists/{id}/export` | `portfolio.lists.export` | `Modules\BillsPortfolio\Http\Controllers\DiscountListController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio` |
| `GET|HEAD` | `/api/v1/bills-portfolio/lists/{id}/pdf` | `portfolio.lists.pdf` | `Modules\BillsPortfolio\Http\Controllers\DiscountListController@pdf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio` |
| `POST` | `/api/v1/bills-portfolio/lists/{id}/present` | `portfolio.lists.present` | `Modules\BillsPortfolio\Http\Controllers\DiscountListController@present` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio` |
| `POST` | `/api/v1/bills-portfolio/lists/{id}/settle` | `portfolio.lists.settle` | `Modules\BillsPortfolio\Http\Controllers\DiscountListController@settle` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio` |
| `POST` | `/api/v1/bills-portfolio/stamp-duty/calculate` | `portfolio.stamp.calculate` | `Modules\BillsPortfolio\Http\Controllers\EffectController@stampDuty` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio` |
| `GET|HEAD` | `/api/v1/bills-portfolio/stamp-rules` | `portfolio.stamp-rules.index` | `Modules\BillsPortfolio\Http\Controllers\SettingsController@stampRules` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio` |
| `POST` | `/api/v1/bills-portfolio/stamp-rules` | `portfolio.stamp-rules.store` | `Modules\BillsPortfolio\Http\Controllers\SettingsController@storeStampRule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio` |
| `PUT` | `/api/v1/bills-portfolio/stamp-rules/{id}` | `portfolio.stamp-rules.update` | `Modules\BillsPortfolio\Http\Controllers\SettingsController@updateStampRule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio` |
| `GET|HEAD` | `/api/v1/bills-portfolio/supplier-open-items` | `portfolio.supplier-items` | `Modules\BillsPortfolio\Http\Controllers\LookupController@supplierItems` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/bills-portfolio/account-defaults`

- **Route Name**: `portfolio.accounts.index`
- **Action**: `Modules\BillsPortfolio\Http\Controllers\SettingsController@accountDefaults`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($service->all(), $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/bills-portfolio/account-defaults/{role}`

- **Route Name**: `portfolio.accounts.save`
- **Action**: `Modules\BillsPortfolio\Http\Controllers\SettingsController@saveAccountDefault`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio`

#### Parametri di Route e Query String
- **Route Params**: `role`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BillsPortfolio\Http\Requests\AccountDefaultRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `account_code`: `['required', 'string', 'max:20']`
    - `account_name`: `['required', 'string', 'max:120']`
    - `account_type`: `['required', Rule::in(['asset', 'liability', 'expense', 'revenue'])]`
    - `normal_balance`: `['required', Rule::in(['debit', 'credit'])]`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($service->save($role, $request->validated(), $this->userId()), $this->message('account_default_saved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/bills-portfolio/castelletto`

- **Route Name**: `portfolio.castelletto`
- **Action**: `Modules\BillsPortfolio\Http\Controllers\SettingsController@castelletto`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($service->dashboard(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/bills-portfolio/castelletto/{bankAccountId}`

- **Route Name**: `portfolio.castelletto.ceiling`
- **Action**: `Modules\BillsPortfolio\Http\Controllers\SettingsController@setCeiling`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio`

#### Parametri di Route e Query String
- **Route Params**: `bankAccountId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BillsPortfolio\Http\Requests\CeilingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `fido_castelletto_sbf_sconto`: `['required', 'numeric', 'min:0', 'max:9999999999']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($service->setCeiling($bankAccountId, (string) $request->validated('fido_castelletto_sbf_sconto')), $this->message('ceiling_saved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/bills-portfolio/check-deposits`

- **Route Name**: `portfolio.check-deposits`
- **Action**: `Modules\BillsPortfolio\Http\Controllers\DiscountListController@deposit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BillsPortfolio\Http\Requests\DepositChecksRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return $this->listRules();`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\BillsPortfolio\Http\Resources\DiscountListResource`
  - `id`: `$this->id`
  - `batch_number`: `$this->batch_number`
  - `list_number`: `$this->list_number`
  - `list_type`: `$this->list_type->value`
  - `status`: `$this->status->value`
  - `company_bank_account_id`: `$this->company_bank_account_id`
  - `bank`: `$this->whenLoaded('bankAccount', fn(): ?array => $this->bankAccount === null ? null : ['id' => $this->bankAccount->id, 'bank_name' => $this->bankAccount->getAttribute('bank_name'), 'iban' => $this->bankAccount->getAttribute('iban')])`
  - `presentation_date`: `$this->presentation_date->toDateString()`
  - `value_date`: `$this->value_date?->toDateString()`
  - `currency`: `$this->currency`
  - `effects_count`: `$this->effects_count`
  - `total_nominal_amount`: `(string) $this->total_nominal_amount`
  - `advance_percentage`: `(string) $this->advance_percentage`
  - `discount_rate_percentage`: `(string) $this->discount_rate_percentage`
  - `value_days`: `$this->value_days`
  - `average_bank_days`: `(string) $this->average_bank_days`
  - `commission_percentage`: `(string) $this->commission_percentage`
  - `commission_fixed_per_effect`: `(string) $this->commission_fixed_per_effect`
  - `discount_interest_amount`: `(string) $this->discount_interest_amount`
  - `collection_commission_amount`: `(string) $this->collection_commission_amount`
  - `bank_exposure_amount`: `(string) $this->bank_exposure_amount`
  - `net_proceeds_amount`: `(string) $this->net_proceeds_amount`
  - `credited_at`: `$this->credited_at?->toDateString()`
  - `closed_at`: `$this->closed_at?->toDateString()`
  - `presentation_journal_entry_id`: `$this->presentation_journal_entry_id`
  - `settlement_journal_entry_id`: `$this->settlement_journal_entry_id`
  - `notes`: `$this->notes`
  - `items`: `$this->whenLoaded('items', fn(): array => $this->items->map(static fn(BillDiscountListItem $item): array => ['id' => $item->id, 'effect_id' => $item->portfolio_effect_id, 'protocol_number' => $item->effect?->protocol_number, 'effect_number' => $item->effect?->effect_number, 'effect_type' => $item->effect?->effect_type->value, 'drawee_name' => $item->effect?->drawee_name, 'due_date' => $item->due_date->toDateString(), 'nominal_amount' => (string) $item->nominal_amount, 'exposure_amount' => (string) $item->exposure_amount, 'bank_days' => $item->bank_days, 'interest_amount' => (string) $item->interest_amount, 'commission_amount' => (string) $item->commission_amount, 'net_amount' => (string) $item->net_amount, 'status' => $item->status])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/bills-portfolio/dashboard`

- **Route Name**: `portfolio.dashboard`
- **Action**: `Modules\BillsPortfolio\Http\Controllers\LookupController@dashboard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio`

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

### `GET|HEAD /api/v1/bills-portfolio/dictionary`

- **Route Name**: `portfolio.dictionary`
- **Action**: `Modules\BillsPortfolio\Http\Controllers\LookupController@dictionary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($queries->dictionary(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/bills-portfolio/dossiers`

- **Route Name**: `portfolio.dossiers.index`
- **Action**: `Modules\BillsPortfolio\Http\Controllers\ProtestController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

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

### `GET|HEAD /api/v1/bills-portfolio/dossiers/{id}`

- **Route Name**: `portfolio.dossiers.show`
- **Action**: `Modules\BillsPortfolio\Http\Controllers\ProtestController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\BillsPortfolio\Http\Resources\DossierResource`
  - `id`: `$this->id`
  - `case_number`: `$this->case_number`
  - `portfolio_effect_id`: `$this->portfolio_effect_id`
  - `effect`: `$this->whenLoaded('effect', fn(): array => ['id' => $this->effect->id, 'protocol_number' => $this->effect->protocol_number, 'effect_number' => $this->effect->effect_number, 'effect_type' => $this->effect->effect_type->value, 'status' => $this->effect->status->value, 'due_date' => $this->effect->due_date->toDateString(), 'drawee_name' => $this->effect->drawee_name])`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer === null ? null : (string) ($this->customer->company_name ?: trim($this->customer->first_name . ' ' . $this->customer->last_name)))`
  - `kind`: `$this->kind->value`
  - `reason_code`: `$this->reason_code`
  - `reason`: `$this->reason`
  - `event_date`: `$this->event_date->toDateString()`
  - `notary_name`: `$this->notary_name`
  - `nominal_amount`: `(string) $this->nominal_amount`
  - `bank_fees_amount`: `(string) $this->bank_fees_amount`
  - `protest_fees_amount`: `(string) $this->protest_fees_amount`
  - `default_interest_amount`: `(string) $this->default_interest_amount`
  - `total_recharged_amount`: `(string) $this->total_recharged_amount`
  - `fees_vat_exempt`: `$this->fees_vat_exempt`
  - `credit_block_applied`: `$this->credit_block_applied`
  - `recovery_status`: `$this->recovery_status->value`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `reopened_installment_ids`: `$this->reopened_installment_ids ?? []`
  - `penalty_debit_note_id`: `$this->penalty_debit_note_id`
  - `previous_status`: `$this->previous_status`
  - `closed_at`: `$this->closed_at?->toDateString()`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/bills-portfolio/dossiers/{id}`

- **Route Name**: `portfolio.dossiers.update`
- **Action**: `Modules\BillsPortfolio\Http\Controllers\ProtestController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BillsPortfolio\Http\Requests\UpdateDossierRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `recovery_status`: `['sometimes', Rule::enum(RecoveryStatus::class)]`
    - `notary_name`: `['sometimes', 'nullable', 'string', 'max:140']`
    - `notes`: `['sometimes', 'nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\BillsPortfolio\Http\Resources\DossierResource`
  - `id`: `$this->id`
  - `case_number`: `$this->case_number`
  - `portfolio_effect_id`: `$this->portfolio_effect_id`
  - `effect`: `$this->whenLoaded('effect', fn(): array => ['id' => $this->effect->id, 'protocol_number' => $this->effect->protocol_number, 'effect_number' => $this->effect->effect_number, 'effect_type' => $this->effect->effect_type->value, 'status' => $this->effect->status->value, 'due_date' => $this->effect->due_date->toDateString(), 'drawee_name' => $this->effect->drawee_name])`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer === null ? null : (string) ($this->customer->company_name ?: trim($this->customer->first_name . ' ' . $this->customer->last_name)))`
  - `kind`: `$this->kind->value`
  - `reason_code`: `$this->reason_code`
  - `reason`: `$this->reason`
  - `event_date`: `$this->event_date->toDateString()`
  - `notary_name`: `$this->notary_name`
  - `nominal_amount`: `(string) $this->nominal_amount`
  - `bank_fees_amount`: `(string) $this->bank_fees_amount`
  - `protest_fees_amount`: `(string) $this->protest_fees_amount`
  - `default_interest_amount`: `(string) $this->default_interest_amount`
  - `total_recharged_amount`: `(string) $this->total_recharged_amount`
  - `fees_vat_exempt`: `$this->fees_vat_exempt`
  - `credit_block_applied`: `$this->credit_block_applied`
  - `recovery_status`: `$this->recovery_status->value`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `reopened_installment_ids`: `$this->reopened_installment_ids ?? []`
  - `penalty_debit_note_id`: `$this->penalty_debit_note_id`
  - `previous_status`: `$this->previous_status`
  - `closed_at`: `$this->closed_at?->toDateString()`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/bills-portfolio/dossiers/{id}/recharge`

- **Route Name**: `portfolio.dossiers.recharge`
- **Action**: `Modules\BillsPortfolio\Http\Controllers\ProtestController@recharge`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\BillsPortfolio\Http\Resources\DossierResource`
  - `id`: `$this->id`
  - `case_number`: `$this->case_number`
  - `portfolio_effect_id`: `$this->portfolio_effect_id`
  - `effect`: `$this->whenLoaded('effect', fn(): array => ['id' => $this->effect->id, 'protocol_number' => $this->effect->protocol_number, 'effect_number' => $this->effect->effect_number, 'effect_type' => $this->effect->effect_type->value, 'status' => $this->effect->status->value, 'due_date' => $this->effect->due_date->toDateString(), 'drawee_name' => $this->effect->drawee_name])`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer === null ? null : (string) ($this->customer->company_name ?: trim($this->customer->first_name . ' ' . $this->customer->last_name)))`
  - `kind`: `$this->kind->value`
  - `reason_code`: `$this->reason_code`
  - `reason`: `$this->reason`
  - `event_date`: `$this->event_date->toDateString()`
  - `notary_name`: `$this->notary_name`
  - `nominal_amount`: `(string) $this->nominal_amount`
  - `bank_fees_amount`: `(string) $this->bank_fees_amount`
  - `protest_fees_amount`: `(string) $this->protest_fees_amount`
  - `default_interest_amount`: `(string) $this->default_interest_amount`
  - `total_recharged_amount`: `(string) $this->total_recharged_amount`
  - `fees_vat_exempt`: `$this->fees_vat_exempt`
  - `credit_block_applied`: `$this->credit_block_applied`
  - `recovery_status`: `$this->recovery_status->value`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `reopened_installment_ids`: `$this->reopened_installment_ids ?? []`
  - `penalty_debit_note_id`: `$this->penalty_debit_note_id`
  - `previous_status`: `$this->previous_status`
  - `closed_at`: `$this->closed_at?->toDateString()`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/bills-portfolio/effects`

- **Route Name**: `portfolio.effects.index`
- **Action**: `Modules\BillsPortfolio\Http\Controllers\EffectController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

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

### `POST /api/v1/bills-portfolio/effects`

- **Route Name**: `portfolio.effects.store`
- **Action**: `Modules\BillsPortfolio\Http\Controllers\EffectController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BillsPortfolio\Http\Requests\RegisterEffectRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `effect_type`: `['required', Rule::enum(EffectType::class)]`
    - `effect_number`: `['required', 'string', 'max:40']`
    - `issue_date`: `['required', 'date_format:Y-m-d']`
    - `due_date`: `['required', 'date_format:Y-m-d', 'after_or_equal:issue_date']`
    - `received_on`: `['nullable', 'date_format:Y-m-d', 'before_or_equal:today']`
    - `amount`: `['required', 'numeric', 'gt:0', 'max:9999999999']`
    - `currency`: `['nullable', Rule::in(['EUR', 'CHF'])]`
    - `payment_place`: `['nullable', 'string', 'max:120']`
    - `domicile_bank_name`: `['nullable', 'string', 'max:120']`
    - `abi`: `['nullable', 'digits:5']`
    - `cab`: `['nullable', 'digits:5']`
    - `iban`: `['nullable', 'string', 'max:34']`
    - `swiss_iid`: `['nullable', 'regex:/^\d{3,5}$/']`
    - `bic`: `['nullable', 'regex:/^[A-Za-z]{4}[A-Za-z]{2}[A-Za-z0-9]{2}([A-Za-z0-9]{3})?$/']`
    - `customer_id`: `[$payable ? 'prohibited' : 'required', 'uuid', $this->inTenant('contacts')]`
    - `supplier_id`: `[$payable ? 'required' : 'prohibited', 'uuid', $this->inTenant('contacts')]`
    - `drawer_name`: `['nullable', 'string', 'max:140']`
    - `drawee_name`: `['nullable', 'string', 'max:140']`
    - `payee_name`: `['nullable', 'string', 'max:140']`
    - `stamp_duty_declared`: `['nullable', 'numeric', 'min:0', 'max:9999999']`
    - `value_days`: `['nullable', 'integer', 'min:0', 'max:30']`
    - `bank_account_id`: `['nullable', 'uuid', $this->inTenant('bank_accounts')]`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `allocations`: `['nullable', 'array', 'max:100']`
    - `allocations.*.invoice_installment_id`: `[$payable ? 'prohibited' : 'required', 'uuid', $this->inTenant('invoice_installments')]`
    - `allocations.*.ap_open_item_id`: `[$payable ? 'required' : 'prohibited', 'uuid', $this->inTenant('ap_open_items')]`
    - `allocations.*.amount`: `['required', 'numeric', 'gt:0']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\BillsPortfolio\Http\Resources\EffectResource`
  - `id`: `$this->id`
  - `protocol_number`: `$this->protocol_number`
  - `effect_type`: `$this->effect_type->value`
  - `direction`: `$this->direction->value`
  - `status`: `$this->status->value`
  - `allowed_transitions`: `$next`
  - `effect_number`: `$this->effect_number`
  - `issue_date`: `$this->issue_date->toDateString()`
  - `due_date`: `$this->due_date->toDateString()`
  - `amount`: `(string) $this->amount`
  - `currency`: `$this->currency`
  - `payment_place`: `$this->payment_place`
  - `domicile_bank_name`: `$this->domicile_bank_name`
  - `abi`: `$this->abi`
  - `cab`: `$this->cab`
  - `iban`: `$this->iban`
  - `swiss_iid`: `$this->swiss_iid`
  - `bic`: `$this->bic`
  - `customer_id`: `$this->customer_id`
  - `supplier_id`: `$this->supplier_id`
  - `customer`: `$this->whenLoaded('customer', fn(): ?array => $this->contact($this->customer))`
  - `supplier`: `$this->whenLoaded('supplier', fn(): ?array => $this->contact($this->supplier))`
  - `endorsed_to`: `$this->whenLoaded('endorsedTo', fn(): ?array => $this->contact($this->endorsedTo))`
  - `drawer_name`: `$this->drawer_name`
  - `drawee_name`: `$this->drawee_name`
  - `payee_name`: `$this->payee_name`
  - `stamp_rate_per_mille`: `(string) $this->stamp_rate_per_mille`
  - `stamp_duty_expected`: `(string) $this->stamp_duty_expected`
  - `stamp_duty_declared`: `$this->stamp_duty_declared === null ? null : (string) $this->stamp_duty_declared`
  - `stamp_duty_status`: `$this->stamp_duty_status->value`
  - `value_days`: `$this->value_days`
  - `renewed_from_effect_id`: `$this->renewed_from_effect_id`
  - `renewal_interest_amount`: `(string) $this->renewal_interest_amount`
  - `current_list_id`: `$this->current_list_id`
  - `endorsed_to_supplier_id`: `$this->endorsed_to_supplier_id`
  - `endorsed_at`: `$this->endorsed_at?->toDateString()`
  - `bank_account_id`: `$this->bank_account_id`
  - `settled_at`: `$this->settled_at?->toDateString()`
  - `registration_journal_entry_id`: `$this->registration_journal_entry_id`
  - `notes`: `$this->notes`
  - `attachments_count`: `$this->whenCounted('attachments')`
  - `attachments`: `AttachmentResource::collection($this->whenLoaded('attachments'))`
  - `allocations`: `AllocationResource::collection($this->whenLoaded('allocations'))`
  - `events`: `EventResource::collection($this->whenLoaded('events'))`
  - `dossiers`: `DossierResource::collection($this->whenLoaded('dossiers'))`
  - `renewals`: `$this->whenLoaded('renewals', fn(): array => $this->renewals->map(static fn(PortfolioEffect $renewal): array => ['id' => $renewal->id, 'protocol_number' => $renewal->protocol_number, 'effect_number' => $renewal->effect_number, 'amount' => (string) $renewal->amount, 'due_date' => $renewal->due_date->toDateString(), 'status' => $renewal->status->value])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\BillsPortfolio\Http\Resources\AttachmentResource`**:
    - `id`: `$this->id`
    - `effect_id`: `$this->portfolio_effect_id`
    - `side`: `$this->side`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size_bytes`: `$this->size_bytes`
    - `sha256`: `$this->sha256`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\BillsPortfolio\Http\Resources\AllocationResource`**:
    - `id`: `$this->id`
    - `kind`: `$this->kind`
    - `invoice_installment_id`: `$this->invoice_installment_id`
    - `invoice_id`: `$this->invoice_id`
    - `ap_open_item_id`: `$this->ap_open_item_id`
    - `amount`: `(string) $this->amount`
    - `covered`: `$this->reversed_at === null`
    - `reversed_at`: `$this->reversed_at?->toIso8601String()`
  - **Nested Resource `Modules\BillsPortfolio\Http\Resources\EventResource`**:
    - `id`: `$this->id`
    - `event_type`: `$this->event_type`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `amount`: `$this->amount === null ? null : (string) $this->amount`
    - `financials`: `$this->financials`
    - `prima_nota_id`: `$this->prima_nota_id`
    - `bill_discount_list_id`: `$this->bill_discount_list_id`
    - `protest_dossier_id`: `$this->protest_dossier_id`
    - `user_id`: `$this->user_id`
    - `occurred_at`: `$this->occurred_at->toIso8601String()`
    - `notes`: `$this->notes`
  - **Nested Resource `Modules\BillsPortfolio\Http\Resources\DossierResource`**:
    - `id`: `$this->id`
    - `case_number`: `$this->case_number`
    - `portfolio_effect_id`: `$this->portfolio_effect_id`
    - `effect`: `$this->whenLoaded('effect', fn(): array => ['id' => $this->effect->id, 'protocol_number' => $this->effect->protocol_number, 'effect_number' => $this->effect->effect_number, 'effect_type' => $this->effect->effect_type->value, 'status' => $this->effect->status->value, 'due_date' => $this->effect->due_date->toDateString(), 'drawee_name' => $this->effect->drawee_name])`
    - `customer_id`: `$this->customer_id`
    - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer === null ? null : (string) ($this->customer->company_name ?: trim($this->customer->first_name . ' ' . $this->customer->last_name)))`
    - `kind`: `$this->kind->value`
    - `reason_code`: `$this->reason_code`
    - `reason`: `$this->reason`
    - `event_date`: `$this->event_date->toDateString()`
    - `notary_name`: `$this->notary_name`
    - `nominal_amount`: `(string) $this->nominal_amount`
    - `bank_fees_amount`: `(string) $this->bank_fees_amount`
    - `protest_fees_amount`: `(string) $this->protest_fees_amount`
    - `default_interest_amount`: `(string) $this->default_interest_amount`
    - `total_recharged_amount`: `(string) $this->total_recharged_amount`
    - `fees_vat_exempt`: `$this->fees_vat_exempt`
    - `credit_block_applied`: `$this->credit_block_applied`
    - `recovery_status`: `$this->recovery_status->value`
    - `journal_entry_id`: `$this->journal_entry_id`
    - `reopened_installment_ids`: `$this->reopened_installment_ids ?? []`
    - `penalty_debit_note_id`: `$this->penalty_debit_note_id`
    - `previous_status`: `$this->previous_status`
    - `closed_at`: `$this->closed_at?->toDateString()`
    - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/bills-portfolio/effects/{id}`

- **Route Name**: `portfolio.effects.show`
- **Action**: `Modules\BillsPortfolio\Http\Controllers\EffectController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\BillsPortfolio\Http\Resources\EffectResource`
  - `id`: `$this->id`
  - `protocol_number`: `$this->protocol_number`
  - `effect_type`: `$this->effect_type->value`
  - `direction`: `$this->direction->value`
  - `status`: `$this->status->value`
  - `allowed_transitions`: `$next`
  - `effect_number`: `$this->effect_number`
  - `issue_date`: `$this->issue_date->toDateString()`
  - `due_date`: `$this->due_date->toDateString()`
  - `amount`: `(string) $this->amount`
  - `currency`: `$this->currency`
  - `payment_place`: `$this->payment_place`
  - `domicile_bank_name`: `$this->domicile_bank_name`
  - `abi`: `$this->abi`
  - `cab`: `$this->cab`
  - `iban`: `$this->iban`
  - `swiss_iid`: `$this->swiss_iid`
  - `bic`: `$this->bic`
  - `customer_id`: `$this->customer_id`
  - `supplier_id`: `$this->supplier_id`
  - `customer`: `$this->whenLoaded('customer', fn(): ?array => $this->contact($this->customer))`
  - `supplier`: `$this->whenLoaded('supplier', fn(): ?array => $this->contact($this->supplier))`
  - `endorsed_to`: `$this->whenLoaded('endorsedTo', fn(): ?array => $this->contact($this->endorsedTo))`
  - `drawer_name`: `$this->drawer_name`
  - `drawee_name`: `$this->drawee_name`
  - `payee_name`: `$this->payee_name`
  - `stamp_rate_per_mille`: `(string) $this->stamp_rate_per_mille`
  - `stamp_duty_expected`: `(string) $this->stamp_duty_expected`
  - `stamp_duty_declared`: `$this->stamp_duty_declared === null ? null : (string) $this->stamp_duty_declared`
  - `stamp_duty_status`: `$this->stamp_duty_status->value`
  - `value_days`: `$this->value_days`
  - `renewed_from_effect_id`: `$this->renewed_from_effect_id`
  - `renewal_interest_amount`: `(string) $this->renewal_interest_amount`
  - `current_list_id`: `$this->current_list_id`
  - `endorsed_to_supplier_id`: `$this->endorsed_to_supplier_id`
  - `endorsed_at`: `$this->endorsed_at?->toDateString()`
  - `bank_account_id`: `$this->bank_account_id`
  - `settled_at`: `$this->settled_at?->toDateString()`
  - `registration_journal_entry_id`: `$this->registration_journal_entry_id`
  - `notes`: `$this->notes`
  - `attachments_count`: `$this->whenCounted('attachments')`
  - `attachments`: `AttachmentResource::collection($this->whenLoaded('attachments'))`
  - `allocations`: `AllocationResource::collection($this->whenLoaded('allocations'))`
  - `events`: `EventResource::collection($this->whenLoaded('events'))`
  - `dossiers`: `DossierResource::collection($this->whenLoaded('dossiers'))`
  - `renewals`: `$this->whenLoaded('renewals', fn(): array => $this->renewals->map(static fn(PortfolioEffect $renewal): array => ['id' => $renewal->id, 'protocol_number' => $renewal->protocol_number, 'effect_number' => $renewal->effect_number, 'amount' => (string) $renewal->amount, 'due_date' => $renewal->due_date->toDateString(), 'status' => $renewal->status->value])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\BillsPortfolio\Http\Resources\AttachmentResource`**:
    - `id`: `$this->id`
    - `effect_id`: `$this->portfolio_effect_id`
    - `side`: `$this->side`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size_bytes`: `$this->size_bytes`
    - `sha256`: `$this->sha256`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\BillsPortfolio\Http\Resources\AllocationResource`**:
    - `id`: `$this->id`
    - `kind`: `$this->kind`
    - `invoice_installment_id`: `$this->invoice_installment_id`
    - `invoice_id`: `$this->invoice_id`
    - `ap_open_item_id`: `$this->ap_open_item_id`
    - `amount`: `(string) $this->amount`
    - `covered`: `$this->reversed_at === null`
    - `reversed_at`: `$this->reversed_at?->toIso8601String()`
  - **Nested Resource `Modules\BillsPortfolio\Http\Resources\EventResource`**:
    - `id`: `$this->id`
    - `event_type`: `$this->event_type`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `amount`: `$this->amount === null ? null : (string) $this->amount`
    - `financials`: `$this->financials`
    - `prima_nota_id`: `$this->prima_nota_id`
    - `bill_discount_list_id`: `$this->bill_discount_list_id`
    - `protest_dossier_id`: `$this->protest_dossier_id`
    - `user_id`: `$this->user_id`
    - `occurred_at`: `$this->occurred_at->toIso8601String()`
    - `notes`: `$this->notes`
  - **Nested Resource `Modules\BillsPortfolio\Http\Resources\DossierResource`**:
    - `id`: `$this->id`
    - `case_number`: `$this->case_number`
    - `portfolio_effect_id`: `$this->portfolio_effect_id`
    - `effect`: `$this->whenLoaded('effect', fn(): array => ['id' => $this->effect->id, 'protocol_number' => $this->effect->protocol_number, 'effect_number' => $this->effect->effect_number, 'effect_type' => $this->effect->effect_type->value, 'status' => $this->effect->status->value, 'due_date' => $this->effect->due_date->toDateString(), 'drawee_name' => $this->effect->drawee_name])`
    - `customer_id`: `$this->customer_id`
    - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer === null ? null : (string) ($this->customer->company_name ?: trim($this->customer->first_name . ' ' . $this->customer->last_name)))`
    - `kind`: `$this->kind->value`
    - `reason_code`: `$this->reason_code`
    - `reason`: `$this->reason`
    - `event_date`: `$this->event_date->toDateString()`
    - `notary_name`: `$this->notary_name`
    - `nominal_amount`: `(string) $this->nominal_amount`
    - `bank_fees_amount`: `(string) $this->bank_fees_amount`
    - `protest_fees_amount`: `(string) $this->protest_fees_amount`
    - `default_interest_amount`: `(string) $this->default_interest_amount`
    - `total_recharged_amount`: `(string) $this->total_recharged_amount`
    - `fees_vat_exempt`: `$this->fees_vat_exempt`
    - `credit_block_applied`: `$this->credit_block_applied`
    - `recovery_status`: `$this->recovery_status->value`
    - `journal_entry_id`: `$this->journal_entry_id`
    - `reopened_installment_ids`: `$this->reopened_installment_ids ?? []`
    - `penalty_debit_note_id`: `$this->penalty_debit_note_id`
    - `previous_status`: `$this->previous_status`
    - `closed_at`: `$this->closed_at?->toDateString()`
    - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/bills-portfolio/effects/{id}`

- **Route Name**: `portfolio.effects.update`
- **Action**: `Modules\BillsPortfolio\Http\Controllers\EffectController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BillsPortfolio\Http\Requests\UpdateEffectRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `payment_place`: `['sometimes', 'nullable', 'string', 'max:120']`
    - `domicile_bank_name`: `['sometimes', 'nullable', 'string', 'max:120']`
    - `abi`: `['sometimes', 'nullable', 'digits:5']`
    - `cab`: `['sometimes', 'nullable', 'digits:5']`
    - `iban`: `['sometimes', 'nullable', 'string', 'max:34']`
    - `swiss_iid`: `['sometimes', 'nullable', 'regex:/^\d{3,5}$/']`
    - `bic`: `['sometimes', 'nullable', 'regex:/^[A-Za-z]{4}[A-Za-z]{2}[A-Za-z0-9]{2}([A-Za-z0-9]{3})?$/']`
    - `drawer_name`: `['sometimes', 'nullable', 'string', 'max:140']`
    - `drawee_name`: `['sometimes', 'nullable', 'string', 'max:140']`
    - `payee_name`: `['sometimes', 'nullable', 'string', 'max:140']`
    - `stamp_duty_declared`: `['sometimes', 'nullable', 'numeric', 'min:0', 'max:9999999']`
    - `value_days`: `['sometimes', 'integer', 'min:0', 'max:30']`
    - `bank_account_id`: `['sometimes', 'nullable', 'uuid', $this->inTenant('bank_accounts')]`
    - `notes`: `['sometimes', 'nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\BillsPortfolio\Http\Resources\EffectResource`
  - `id`: `$this->id`
  - `protocol_number`: `$this->protocol_number`
  - `effect_type`: `$this->effect_type->value`
  - `direction`: `$this->direction->value`
  - `status`: `$this->status->value`
  - `allowed_transitions`: `$next`
  - `effect_number`: `$this->effect_number`
  - `issue_date`: `$this->issue_date->toDateString()`
  - `due_date`: `$this->due_date->toDateString()`
  - `amount`: `(string) $this->amount`
  - `currency`: `$this->currency`
  - `payment_place`: `$this->payment_place`
  - `domicile_bank_name`: `$this->domicile_bank_name`
  - `abi`: `$this->abi`
  - `cab`: `$this->cab`
  - `iban`: `$this->iban`
  - `swiss_iid`: `$this->swiss_iid`
  - `bic`: `$this->bic`
  - `customer_id`: `$this->customer_id`
  - `supplier_id`: `$this->supplier_id`
  - `customer`: `$this->whenLoaded('customer', fn(): ?array => $this->contact($this->customer))`
  - `supplier`: `$this->whenLoaded('supplier', fn(): ?array => $this->contact($this->supplier))`
  - `endorsed_to`: `$this->whenLoaded('endorsedTo', fn(): ?array => $this->contact($this->endorsedTo))`
  - `drawer_name`: `$this->drawer_name`
  - `drawee_name`: `$this->drawee_name`
  - `payee_name`: `$this->payee_name`
  - `stamp_rate_per_mille`: `(string) $this->stamp_rate_per_mille`
  - `stamp_duty_expected`: `(string) $this->stamp_duty_expected`
  - `stamp_duty_declared`: `$this->stamp_duty_declared === null ? null : (string) $this->stamp_duty_declared`
  - `stamp_duty_status`: `$this->stamp_duty_status->value`
  - `value_days`: `$this->value_days`
  - `renewed_from_effect_id`: `$this->renewed_from_effect_id`
  - `renewal_interest_amount`: `(string) $this->renewal_interest_amount`
  - `current_list_id`: `$this->current_list_id`
  - `endorsed_to_supplier_id`: `$this->endorsed_to_supplier_id`
  - `endorsed_at`: `$this->endorsed_at?->toDateString()`
  - `bank_account_id`: `$this->bank_account_id`
  - `settled_at`: `$this->settled_at?->toDateString()`
  - `registration_journal_entry_id`: `$this->registration_journal_entry_id`
  - `notes`: `$this->notes`
  - `attachments_count`: `$this->whenCounted('attachments')`
  - `attachments`: `AttachmentResource::collection($this->whenLoaded('attachments'))`
  - `allocations`: `AllocationResource::collection($this->whenLoaded('allocations'))`
  - `events`: `EventResource::collection($this->whenLoaded('events'))`
  - `dossiers`: `DossierResource::collection($this->whenLoaded('dossiers'))`
  - `renewals`: `$this->whenLoaded('renewals', fn(): array => $this->renewals->map(static fn(PortfolioEffect $renewal): array => ['id' => $renewal->id, 'protocol_number' => $renewal->protocol_number, 'effect_number' => $renewal->effect_number, 'amount' => (string) $renewal->amount, 'due_date' => $renewal->due_date->toDateString(), 'status' => $renewal->status->value])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\BillsPortfolio\Http\Resources\AttachmentResource`**:
    - `id`: `$this->id`
    - `effect_id`: `$this->portfolio_effect_id`
    - `side`: `$this->side`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size_bytes`: `$this->size_bytes`
    - `sha256`: `$this->sha256`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\BillsPortfolio\Http\Resources\AllocationResource`**:
    - `id`: `$this->id`
    - `kind`: `$this->kind`
    - `invoice_installment_id`: `$this->invoice_installment_id`
    - `invoice_id`: `$this->invoice_id`
    - `ap_open_item_id`: `$this->ap_open_item_id`
    - `amount`: `(string) $this->amount`
    - `covered`: `$this->reversed_at === null`
    - `reversed_at`: `$this->reversed_at?->toIso8601String()`
  - **Nested Resource `Modules\BillsPortfolio\Http\Resources\EventResource`**:
    - `id`: `$this->id`
    - `event_type`: `$this->event_type`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `amount`: `$this->amount === null ? null : (string) $this->amount`
    - `financials`: `$this->financials`
    - `prima_nota_id`: `$this->prima_nota_id`
    - `bill_discount_list_id`: `$this->bill_discount_list_id`
    - `protest_dossier_id`: `$this->protest_dossier_id`
    - `user_id`: `$this->user_id`
    - `occurred_at`: `$this->occurred_at->toIso8601String()`
    - `notes`: `$this->notes`
  - **Nested Resource `Modules\BillsPortfolio\Http\Resources\DossierResource`**:
    - `id`: `$this->id`
    - `case_number`: `$this->case_number`
    - `portfolio_effect_id`: `$this->portfolio_effect_id`
    - `effect`: `$this->whenLoaded('effect', fn(): array => ['id' => $this->effect->id, 'protocol_number' => $this->effect->protocol_number, 'effect_number' => $this->effect->effect_number, 'effect_type' => $this->effect->effect_type->value, 'status' => $this->effect->status->value, 'due_date' => $this->effect->due_date->toDateString(), 'drawee_name' => $this->effect->drawee_name])`
    - `customer_id`: `$this->customer_id`
    - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer === null ? null : (string) ($this->customer->company_name ?: trim($this->customer->first_name . ' ' . $this->customer->last_name)))`
    - `kind`: `$this->kind->value`
    - `reason_code`: `$this->reason_code`
    - `reason`: `$this->reason`
    - `event_date`: `$this->event_date->toDateString()`
    - `notary_name`: `$this->notary_name`
    - `nominal_amount`: `(string) $this->nominal_amount`
    - `bank_fees_amount`: `(string) $this->bank_fees_amount`
    - `protest_fees_amount`: `(string) $this->protest_fees_amount`
    - `default_interest_amount`: `(string) $this->default_interest_amount`
    - `total_recharged_amount`: `(string) $this->total_recharged_amount`
    - `fees_vat_exempt`: `$this->fees_vat_exempt`
    - `credit_block_applied`: `$this->credit_block_applied`
    - `recovery_status`: `$this->recovery_status->value`
    - `journal_entry_id`: `$this->journal_entry_id`
    - `reopened_installment_ids`: `$this->reopened_installment_ids ?? []`
    - `penalty_debit_note_id`: `$this->penalty_debit_note_id`
    - `previous_status`: `$this->previous_status`
    - `closed_at`: `$this->closed_at?->toDateString()`
    - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/bills-portfolio/effects/{id}/endorse`

- **Route Name**: `portfolio.effects.endorse`
- **Action**: `Modules\BillsPortfolio\Http\Controllers\EffectController@endorse`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BillsPortfolio\Http\Requests\EndorseEffectRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `supplier_id`: `['required', 'uuid', $this->inTenant('contacts')]`
    - `endorsed_at`: `['nullable', 'date_format:Y-m-d', 'before_or_equal:today']`
    - `allocations`: `['nullable', 'array', 'max:100']`
    - `allocations.*.ap_open_item_id`: `['required', 'uuid', $this->inTenant('ap_open_items')]`
    - `allocations.*.amount`: `['required', 'numeric', 'gt:0']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\BillsPortfolio\Http\Resources\EffectResource`
  - `id`: `$this->id`
  - `protocol_number`: `$this->protocol_number`
  - `effect_type`: `$this->effect_type->value`
  - `direction`: `$this->direction->value`
  - `status`: `$this->status->value`
  - `allowed_transitions`: `$next`
  - `effect_number`: `$this->effect_number`
  - `issue_date`: `$this->issue_date->toDateString()`
  - `due_date`: `$this->due_date->toDateString()`
  - `amount`: `(string) $this->amount`
  - `currency`: `$this->currency`
  - `payment_place`: `$this->payment_place`
  - `domicile_bank_name`: `$this->domicile_bank_name`
  - `abi`: `$this->abi`
  - `cab`: `$this->cab`
  - `iban`: `$this->iban`
  - `swiss_iid`: `$this->swiss_iid`
  - `bic`: `$this->bic`
  - `customer_id`: `$this->customer_id`
  - `supplier_id`: `$this->supplier_id`
  - `customer`: `$this->whenLoaded('customer', fn(): ?array => $this->contact($this->customer))`
  - `supplier`: `$this->whenLoaded('supplier', fn(): ?array => $this->contact($this->supplier))`
  - `endorsed_to`: `$this->whenLoaded('endorsedTo', fn(): ?array => $this->contact($this->endorsedTo))`
  - `drawer_name`: `$this->drawer_name`
  - `drawee_name`: `$this->drawee_name`
  - `payee_name`: `$this->payee_name`
  - `stamp_rate_per_mille`: `(string) $this->stamp_rate_per_mille`
  - `stamp_duty_expected`: `(string) $this->stamp_duty_expected`
  - `stamp_duty_declared`: `$this->stamp_duty_declared === null ? null : (string) $this->stamp_duty_declared`
  - `stamp_duty_status`: `$this->stamp_duty_status->value`
  - `value_days`: `$this->value_days`
  - `renewed_from_effect_id`: `$this->renewed_from_effect_id`
  - `renewal_interest_amount`: `(string) $this->renewal_interest_amount`
  - `current_list_id`: `$this->current_list_id`
  - `endorsed_to_supplier_id`: `$this->endorsed_to_supplier_id`
  - `endorsed_at`: `$this->endorsed_at?->toDateString()`
  - `bank_account_id`: `$this->bank_account_id`
  - `settled_at`: `$this->settled_at?->toDateString()`
  - `registration_journal_entry_id`: `$this->registration_journal_entry_id`
  - `notes`: `$this->notes`
  - `attachments_count`: `$this->whenCounted('attachments')`
  - `attachments`: `AttachmentResource::collection($this->whenLoaded('attachments'))`
  - `allocations`: `AllocationResource::collection($this->whenLoaded('allocations'))`
  - `events`: `EventResource::collection($this->whenLoaded('events'))`
  - `dossiers`: `DossierResource::collection($this->whenLoaded('dossiers'))`
  - `renewals`: `$this->whenLoaded('renewals', fn(): array => $this->renewals->map(static fn(PortfolioEffect $renewal): array => ['id' => $renewal->id, 'protocol_number' => $renewal->protocol_number, 'effect_number' => $renewal->effect_number, 'amount' => (string) $renewal->amount, 'due_date' => $renewal->due_date->toDateString(), 'status' => $renewal->status->value])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\BillsPortfolio\Http\Resources\AttachmentResource`**:
    - `id`: `$this->id`
    - `effect_id`: `$this->portfolio_effect_id`
    - `side`: `$this->side`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size_bytes`: `$this->size_bytes`
    - `sha256`: `$this->sha256`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\BillsPortfolio\Http\Resources\AllocationResource`**:
    - `id`: `$this->id`
    - `kind`: `$this->kind`
    - `invoice_installment_id`: `$this->invoice_installment_id`
    - `invoice_id`: `$this->invoice_id`
    - `ap_open_item_id`: `$this->ap_open_item_id`
    - `amount`: `(string) $this->amount`
    - `covered`: `$this->reversed_at === null`
    - `reversed_at`: `$this->reversed_at?->toIso8601String()`
  - **Nested Resource `Modules\BillsPortfolio\Http\Resources\EventResource`**:
    - `id`: `$this->id`
    - `event_type`: `$this->event_type`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `amount`: `$this->amount === null ? null : (string) $this->amount`
    - `financials`: `$this->financials`
    - `prima_nota_id`: `$this->prima_nota_id`
    - `bill_discount_list_id`: `$this->bill_discount_list_id`
    - `protest_dossier_id`: `$this->protest_dossier_id`
    - `user_id`: `$this->user_id`
    - `occurred_at`: `$this->occurred_at->toIso8601String()`
    - `notes`: `$this->notes`
  - **Nested Resource `Modules\BillsPortfolio\Http\Resources\DossierResource`**:
    - `id`: `$this->id`
    - `case_number`: `$this->case_number`
    - `portfolio_effect_id`: `$this->portfolio_effect_id`
    - `effect`: `$this->whenLoaded('effect', fn(): array => ['id' => $this->effect->id, 'protocol_number' => $this->effect->protocol_number, 'effect_number' => $this->effect->effect_number, 'effect_type' => $this->effect->effect_type->value, 'status' => $this->effect->status->value, 'due_date' => $this->effect->due_date->toDateString(), 'drawee_name' => $this->effect->drawee_name])`
    - `customer_id`: `$this->customer_id`
    - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer === null ? null : (string) ($this->customer->company_name ?: trim($this->customer->first_name . ' ' . $this->customer->last_name)))`
    - `kind`: `$this->kind->value`
    - `reason_code`: `$this->reason_code`
    - `reason`: `$this->reason`
    - `event_date`: `$this->event_date->toDateString()`
    - `notary_name`: `$this->notary_name`
    - `nominal_amount`: `(string) $this->nominal_amount`
    - `bank_fees_amount`: `(string) $this->bank_fees_amount`
    - `protest_fees_amount`: `(string) $this->protest_fees_amount`
    - `default_interest_amount`: `(string) $this->default_interest_amount`
    - `total_recharged_amount`: `(string) $this->total_recharged_amount`
    - `fees_vat_exempt`: `$this->fees_vat_exempt`
    - `credit_block_applied`: `$this->credit_block_applied`
    - `recovery_status`: `$this->recovery_status->value`
    - `journal_entry_id`: `$this->journal_entry_id`
    - `reopened_installment_ids`: `$this->reopened_installment_ids ?? []`
    - `penalty_debit_note_id`: `$this->penalty_debit_note_id`
    - `previous_status`: `$this->previous_status`
    - `closed_at`: `$this->closed_at?->toDateString()`
    - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/bills-portfolio/effects/{id}/form`

- **Route Name**: `portfolio.effects.form`
- **Action**: `Modules\BillsPortfolio\Http\Controllers\EffectController@form`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `language`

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

### `POST /api/v1/bills-portfolio/effects/{id}/renew`

- **Route Name**: `portfolio.effects.renew`
- **Action**: `Modules\BillsPortfolio\Http\Controllers\EffectController@renew`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BillsPortfolio\Http\Requests\RenewEffectRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `new_due_date`: `['required', 'date_format:Y-m-d', 'after:today']`
    - `new_effect_number`: `['nullable', 'string', 'max:40']`
    - `interest_rate_percentage`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `deferral_days`: `['nullable', 'integer', 'min:0', 'max:1825']`
    - `partial_payment_amount`: `['nullable', 'numeric', 'min:0', 'max:9999999999']`
    - `bank_account_id`: `['nullable', 'uuid', $this->inTenant('bank_accounts')]`
    - `stamp_duty_declared`: `['nullable', 'numeric', 'min:0', 'max:9999999']`
    - `renewed_at`: `['nullable', 'date_format:Y-m-d', 'before_or_equal:today']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\BillsPortfolio\Http\Resources\EffectResource`
  - `id`: `$this->id`
  - `protocol_number`: `$this->protocol_number`
  - `effect_type`: `$this->effect_type->value`
  - `direction`: `$this->direction->value`
  - `status`: `$this->status->value`
  - `allowed_transitions`: `$next`
  - `effect_number`: `$this->effect_number`
  - `issue_date`: `$this->issue_date->toDateString()`
  - `due_date`: `$this->due_date->toDateString()`
  - `amount`: `(string) $this->amount`
  - `currency`: `$this->currency`
  - `payment_place`: `$this->payment_place`
  - `domicile_bank_name`: `$this->domicile_bank_name`
  - `abi`: `$this->abi`
  - `cab`: `$this->cab`
  - `iban`: `$this->iban`
  - `swiss_iid`: `$this->swiss_iid`
  - `bic`: `$this->bic`
  - `customer_id`: `$this->customer_id`
  - `supplier_id`: `$this->supplier_id`
  - `customer`: `$this->whenLoaded('customer', fn(): ?array => $this->contact($this->customer))`
  - `supplier`: `$this->whenLoaded('supplier', fn(): ?array => $this->contact($this->supplier))`
  - `endorsed_to`: `$this->whenLoaded('endorsedTo', fn(): ?array => $this->contact($this->endorsedTo))`
  - `drawer_name`: `$this->drawer_name`
  - `drawee_name`: `$this->drawee_name`
  - `payee_name`: `$this->payee_name`
  - `stamp_rate_per_mille`: `(string) $this->stamp_rate_per_mille`
  - `stamp_duty_expected`: `(string) $this->stamp_duty_expected`
  - `stamp_duty_declared`: `$this->stamp_duty_declared === null ? null : (string) $this->stamp_duty_declared`
  - `stamp_duty_status`: `$this->stamp_duty_status->value`
  - `value_days`: `$this->value_days`
  - `renewed_from_effect_id`: `$this->renewed_from_effect_id`
  - `renewal_interest_amount`: `(string) $this->renewal_interest_amount`
  - `current_list_id`: `$this->current_list_id`
  - `endorsed_to_supplier_id`: `$this->endorsed_to_supplier_id`
  - `endorsed_at`: `$this->endorsed_at?->toDateString()`
  - `bank_account_id`: `$this->bank_account_id`
  - `settled_at`: `$this->settled_at?->toDateString()`
  - `registration_journal_entry_id`: `$this->registration_journal_entry_id`
  - `notes`: `$this->notes`
  - `attachments_count`: `$this->whenCounted('attachments')`
  - `attachments`: `AttachmentResource::collection($this->whenLoaded('attachments'))`
  - `allocations`: `AllocationResource::collection($this->whenLoaded('allocations'))`
  - `events`: `EventResource::collection($this->whenLoaded('events'))`
  - `dossiers`: `DossierResource::collection($this->whenLoaded('dossiers'))`
  - `renewals`: `$this->whenLoaded('renewals', fn(): array => $this->renewals->map(static fn(PortfolioEffect $renewal): array => ['id' => $renewal->id, 'protocol_number' => $renewal->protocol_number, 'effect_number' => $renewal->effect_number, 'amount' => (string) $renewal->amount, 'due_date' => $renewal->due_date->toDateString(), 'status' => $renewal->status->value])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\BillsPortfolio\Http\Resources\AttachmentResource`**:
    - `id`: `$this->id`
    - `effect_id`: `$this->portfolio_effect_id`
    - `side`: `$this->side`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size_bytes`: `$this->size_bytes`
    - `sha256`: `$this->sha256`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\BillsPortfolio\Http\Resources\AllocationResource`**:
    - `id`: `$this->id`
    - `kind`: `$this->kind`
    - `invoice_installment_id`: `$this->invoice_installment_id`
    - `invoice_id`: `$this->invoice_id`
    - `ap_open_item_id`: `$this->ap_open_item_id`
    - `amount`: `(string) $this->amount`
    - `covered`: `$this->reversed_at === null`
    - `reversed_at`: `$this->reversed_at?->toIso8601String()`
  - **Nested Resource `Modules\BillsPortfolio\Http\Resources\EventResource`**:
    - `id`: `$this->id`
    - `event_type`: `$this->event_type`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `amount`: `$this->amount === null ? null : (string) $this->amount`
    - `financials`: `$this->financials`
    - `prima_nota_id`: `$this->prima_nota_id`
    - `bill_discount_list_id`: `$this->bill_discount_list_id`
    - `protest_dossier_id`: `$this->protest_dossier_id`
    - `user_id`: `$this->user_id`
    - `occurred_at`: `$this->occurred_at->toIso8601String()`
    - `notes`: `$this->notes`
  - **Nested Resource `Modules\BillsPortfolio\Http\Resources\DossierResource`**:
    - `id`: `$this->id`
    - `case_number`: `$this->case_number`
    - `portfolio_effect_id`: `$this->portfolio_effect_id`
    - `effect`: `$this->whenLoaded('effect', fn(): array => ['id' => $this->effect->id, 'protocol_number' => $this->effect->protocol_number, 'effect_number' => $this->effect->effect_number, 'effect_type' => $this->effect->effect_type->value, 'status' => $this->effect->status->value, 'due_date' => $this->effect->due_date->toDateString(), 'drawee_name' => $this->effect->drawee_name])`
    - `customer_id`: `$this->customer_id`
    - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer === null ? null : (string) ($this->customer->company_name ?: trim($this->customer->first_name . ' ' . $this->customer->last_name)))`
    - `kind`: `$this->kind->value`
    - `reason_code`: `$this->reason_code`
    - `reason`: `$this->reason`
    - `event_date`: `$this->event_date->toDateString()`
    - `notary_name`: `$this->notary_name`
    - `nominal_amount`: `(string) $this->nominal_amount`
    - `bank_fees_amount`: `(string) $this->bank_fees_amount`
    - `protest_fees_amount`: `(string) $this->protest_fees_amount`
    - `default_interest_amount`: `(string) $this->default_interest_amount`
    - `total_recharged_amount`: `(string) $this->total_recharged_amount`
    - `fees_vat_exempt`: `$this->fees_vat_exempt`
    - `credit_block_applied`: `$this->credit_block_applied`
    - `recovery_status`: `$this->recovery_status->value`
    - `journal_entry_id`: `$this->journal_entry_id`
    - `reopened_installment_ids`: `$this->reopened_installment_ids ?? []`
    - `penalty_debit_note_id`: `$this->penalty_debit_note_id`
    - `previous_status`: `$this->previous_status`
    - `closed_at`: `$this->closed_at?->toDateString()`
    - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/bills-portfolio/effects/{id}/renewal-preview`

- **Route Name**: `portfolio.effects.renewal-preview`
- **Action**: `Modules\BillsPortfolio\Http\Controllers\EffectController@renewalPreview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BillsPortfolio\Http\Requests\RenewEffectRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `new_due_date`: `['required', 'date_format:Y-m-d', 'after:today']`
    - `new_effect_number`: `['nullable', 'string', 'max:40']`
    - `interest_rate_percentage`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `deferral_days`: `['nullable', 'integer', 'min:0', 'max:1825']`
    - `partial_payment_amount`: `['nullable', 'numeric', 'min:0', 'max:9999999999']`
    - `bank_account_id`: `['nullable', 'uuid', $this->inTenant('bank_accounts')]`
    - `stamp_duty_declared`: `['nullable', 'numeric', 'min:0', 'max:9999999']`
    - `renewed_at`: `['nullable', 'date_format:Y-m-d', 'before_or_equal:today']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($lifecycle->figures($effect, $request->validated()), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/bills-portfolio/effects/{id}/return`

- **Route Name**: `portfolio.effects.return`
- **Action**: `Modules\BillsPortfolio\Http\Controllers\ProtestController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BillsPortfolio\Http\Requests\RegisterProtestRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `kind`: `['required', Rule::enum(DossierKind::class)]`
    - `event_date`: `['nullable', 'date_format:Y-m-d', 'before_or_equal:today']`
    - `reason_code`: `['nullable', 'string', 'max:30']`
    - `reason`: `['nullable', 'string', 'max:1000']`
    - `notary_name`: `['nullable', 'string', 'max:140']`
    - `bank_fees_amount`: `['nullable', 'numeric', 'min:0', 'max:9999999']`
    - `protest_fees_amount`: `['nullable', 'numeric', 'min:0', 'max:9999999']`
    - `default_interest_amount`: `['nullable', 'numeric', 'min:0', 'max:9999999']`
    - `bank_account_id`: `['nullable', 'uuid', $this->inTenant('bank_accounts')]`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\BillsPortfolio\Http\Resources\DossierResource`
  - `id`: `$this->id`
  - `case_number`: `$this->case_number`
  - `portfolio_effect_id`: `$this->portfolio_effect_id`
  - `effect`: `$this->whenLoaded('effect', fn(): array => ['id' => $this->effect->id, 'protocol_number' => $this->effect->protocol_number, 'effect_number' => $this->effect->effect_number, 'effect_type' => $this->effect->effect_type->value, 'status' => $this->effect->status->value, 'due_date' => $this->effect->due_date->toDateString(), 'drawee_name' => $this->effect->drawee_name])`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer === null ? null : (string) ($this->customer->company_name ?: trim($this->customer->first_name . ' ' . $this->customer->last_name)))`
  - `kind`: `$this->kind->value`
  - `reason_code`: `$this->reason_code`
  - `reason`: `$this->reason`
  - `event_date`: `$this->event_date->toDateString()`
  - `notary_name`: `$this->notary_name`
  - `nominal_amount`: `(string) $this->nominal_amount`
  - `bank_fees_amount`: `(string) $this->bank_fees_amount`
  - `protest_fees_amount`: `(string) $this->protest_fees_amount`
  - `default_interest_amount`: `(string) $this->default_interest_amount`
  - `total_recharged_amount`: `(string) $this->total_recharged_amount`
  - `fees_vat_exempt`: `$this->fees_vat_exempt`
  - `credit_block_applied`: `$this->credit_block_applied`
  - `recovery_status`: `$this->recovery_status->value`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `reopened_installment_ids`: `$this->reopened_installment_ids ?? []`
  - `penalty_debit_note_id`: `$this->penalty_debit_note_id`
  - `previous_status`: `$this->previous_status`
  - `closed_at`: `$this->closed_at?->toDateString()`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/bills-portfolio/effects/{id}/return-preview`

- **Route Name**: `portfolio.effects.return-preview`
- **Action**: `Modules\BillsPortfolio\Http\Controllers\ProtestController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BillsPortfolio\Http\Requests\RegisterProtestRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `kind`: `['required', Rule::enum(DossierKind::class)]`
    - `event_date`: `['nullable', 'date_format:Y-m-d', 'before_or_equal:today']`
    - `reason_code`: `['nullable', 'string', 'max:30']`
    - `reason`: `['nullable', 'string', 'max:1000']`
    - `notary_name`: `['nullable', 'string', 'max:140']`
    - `bank_fees_amount`: `['nullable', 'numeric', 'min:0', 'max:9999999']`
    - `protest_fees_amount`: `['nullable', 'numeric', 'min:0', 'max:9999999']`
    - `default_interest_amount`: `['nullable', 'numeric', 'min:0', 'max:9999999']`
    - `bank_account_id`: `['nullable', 'uuid', $this->inTenant('bank_accounts')]`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($service->preview($id, $request->validated()), $this->message('previewed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/bills-portfolio/effects/{id}/scans`

- **Route Name**: `portfolio.effects.scan`
- **Action**: `Modules\BillsPortfolio\Http\Controllers\EffectController@scan`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BillsPortfolio\Http\Requests\UploadScanRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `side`: `['required', Rule::in(['FRONT', 'BACK'])]`
    - `scan`: `['required', 'file', 'mimes:pdf,png,jpg,jpeg', 'max:10240']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\BillsPortfolio\Http\Resources\AttachmentResource`
  - `id`: `$this->id`
  - `effect_id`: `$this->portfolio_effect_id`
  - `side`: `$this->side`
  - `original_name`: `$this->original_name`
  - `mime_type`: `$this->mime_type`
  - `size_bytes`: `$this->size_bytes`
  - `sha256`: `$this->sha256`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/bills-portfolio/effects/{id}/scans/{scanId}`

- **Route Name**: `portfolio.effects.scan.download`
- **Action**: `Modules\BillsPortfolio\Http\Controllers\EffectController@scanDownload`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio`

#### Parametri di Route e Query String
- **Route Params**: `id`, `scanId`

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

### `POST /api/v1/bills-portfolio/effects/{id}/settle`

- **Route Name**: `portfolio.effects.settle`
- **Action**: `Modules\BillsPortfolio\Http\Controllers\EffectController@settle`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BillsPortfolio\Http\Requests\SettleEffectRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `bank_account_id`: `['required', 'uuid', $this->inTenant('bank_accounts')]`
    - `settled_at`: `['nullable', 'date_format:Y-m-d', 'before_or_equal:today']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\BillsPortfolio\Http\Resources\EffectResource`
  - `id`: `$this->id`
  - `protocol_number`: `$this->protocol_number`
  - `effect_type`: `$this->effect_type->value`
  - `direction`: `$this->direction->value`
  - `status`: `$this->status->value`
  - `allowed_transitions`: `$next`
  - `effect_number`: `$this->effect_number`
  - `issue_date`: `$this->issue_date->toDateString()`
  - `due_date`: `$this->due_date->toDateString()`
  - `amount`: `(string) $this->amount`
  - `currency`: `$this->currency`
  - `payment_place`: `$this->payment_place`
  - `domicile_bank_name`: `$this->domicile_bank_name`
  - `abi`: `$this->abi`
  - `cab`: `$this->cab`
  - `iban`: `$this->iban`
  - `swiss_iid`: `$this->swiss_iid`
  - `bic`: `$this->bic`
  - `customer_id`: `$this->customer_id`
  - `supplier_id`: `$this->supplier_id`
  - `customer`: `$this->whenLoaded('customer', fn(): ?array => $this->contact($this->customer))`
  - `supplier`: `$this->whenLoaded('supplier', fn(): ?array => $this->contact($this->supplier))`
  - `endorsed_to`: `$this->whenLoaded('endorsedTo', fn(): ?array => $this->contact($this->endorsedTo))`
  - `drawer_name`: `$this->drawer_name`
  - `drawee_name`: `$this->drawee_name`
  - `payee_name`: `$this->payee_name`
  - `stamp_rate_per_mille`: `(string) $this->stamp_rate_per_mille`
  - `stamp_duty_expected`: `(string) $this->stamp_duty_expected`
  - `stamp_duty_declared`: `$this->stamp_duty_declared === null ? null : (string) $this->stamp_duty_declared`
  - `stamp_duty_status`: `$this->stamp_duty_status->value`
  - `value_days`: `$this->value_days`
  - `renewed_from_effect_id`: `$this->renewed_from_effect_id`
  - `renewal_interest_amount`: `(string) $this->renewal_interest_amount`
  - `current_list_id`: `$this->current_list_id`
  - `endorsed_to_supplier_id`: `$this->endorsed_to_supplier_id`
  - `endorsed_at`: `$this->endorsed_at?->toDateString()`
  - `bank_account_id`: `$this->bank_account_id`
  - `settled_at`: `$this->settled_at?->toDateString()`
  - `registration_journal_entry_id`: `$this->registration_journal_entry_id`
  - `notes`: `$this->notes`
  - `attachments_count`: `$this->whenCounted('attachments')`
  - `attachments`: `AttachmentResource::collection($this->whenLoaded('attachments'))`
  - `allocations`: `AllocationResource::collection($this->whenLoaded('allocations'))`
  - `events`: `EventResource::collection($this->whenLoaded('events'))`
  - `dossiers`: `DossierResource::collection($this->whenLoaded('dossiers'))`
  - `renewals`: `$this->whenLoaded('renewals', fn(): array => $this->renewals->map(static fn(PortfolioEffect $renewal): array => ['id' => $renewal->id, 'protocol_number' => $renewal->protocol_number, 'effect_number' => $renewal->effect_number, 'amount' => (string) $renewal->amount, 'due_date' => $renewal->due_date->toDateString(), 'status' => $renewal->status->value])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\BillsPortfolio\Http\Resources\AttachmentResource`**:
    - `id`: `$this->id`
    - `effect_id`: `$this->portfolio_effect_id`
    - `side`: `$this->side`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size_bytes`: `$this->size_bytes`
    - `sha256`: `$this->sha256`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\BillsPortfolio\Http\Resources\AllocationResource`**:
    - `id`: `$this->id`
    - `kind`: `$this->kind`
    - `invoice_installment_id`: `$this->invoice_installment_id`
    - `invoice_id`: `$this->invoice_id`
    - `ap_open_item_id`: `$this->ap_open_item_id`
    - `amount`: `(string) $this->amount`
    - `covered`: `$this->reversed_at === null`
    - `reversed_at`: `$this->reversed_at?->toIso8601String()`
  - **Nested Resource `Modules\BillsPortfolio\Http\Resources\EventResource`**:
    - `id`: `$this->id`
    - `event_type`: `$this->event_type`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `amount`: `$this->amount === null ? null : (string) $this->amount`
    - `financials`: `$this->financials`
    - `prima_nota_id`: `$this->prima_nota_id`
    - `bill_discount_list_id`: `$this->bill_discount_list_id`
    - `protest_dossier_id`: `$this->protest_dossier_id`
    - `user_id`: `$this->user_id`
    - `occurred_at`: `$this->occurred_at->toIso8601String()`
    - `notes`: `$this->notes`
  - **Nested Resource `Modules\BillsPortfolio\Http\Resources\DossierResource`**:
    - `id`: `$this->id`
    - `case_number`: `$this->case_number`
    - `portfolio_effect_id`: `$this->portfolio_effect_id`
    - `effect`: `$this->whenLoaded('effect', fn(): array => ['id' => $this->effect->id, 'protocol_number' => $this->effect->protocol_number, 'effect_number' => $this->effect->effect_number, 'effect_type' => $this->effect->effect_type->value, 'status' => $this->effect->status->value, 'due_date' => $this->effect->due_date->toDateString(), 'drawee_name' => $this->effect->drawee_name])`
    - `customer_id`: `$this->customer_id`
    - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer === null ? null : (string) ($this->customer->company_name ?: trim($this->customer->first_name . ' ' . $this->customer->last_name)))`
    - `kind`: `$this->kind->value`
    - `reason_code`: `$this->reason_code`
    - `reason`: `$this->reason`
    - `event_date`: `$this->event_date->toDateString()`
    - `notary_name`: `$this->notary_name`
    - `nominal_amount`: `(string) $this->nominal_amount`
    - `bank_fees_amount`: `(string) $this->bank_fees_amount`
    - `protest_fees_amount`: `(string) $this->protest_fees_amount`
    - `default_interest_amount`: `(string) $this->default_interest_amount`
    - `total_recharged_amount`: `(string) $this->total_recharged_amount`
    - `fees_vat_exempt`: `$this->fees_vat_exempt`
    - `credit_block_applied`: `$this->credit_block_applied`
    - `recovery_status`: `$this->recovery_status->value`
    - `journal_entry_id`: `$this->journal_entry_id`
    - `reopened_installment_ids`: `$this->reopened_installment_ids ?? []`
    - `penalty_debit_note_id`: `$this->penalty_debit_note_id`
    - `previous_status`: `$this->previous_status`
    - `closed_at`: `$this->closed_at?->toDateString()`
    - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/bills-portfolio/eligible-installments`

- **Route Name**: `portfolio.eligible`
- **Action**: `Modules\BillsPortfolio\Http\Controllers\LookupController@installments`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($queries->eligibleReceivables($request->query()), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/bills-portfolio/lists`

- **Route Name**: `portfolio.lists.index`
- **Action**: `Modules\BillsPortfolio\Http\Controllers\DiscountListController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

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

### `POST /api/v1/bills-portfolio/lists`

- **Route Name**: `portfolio.lists.store`
- **Action**: `Modules\BillsPortfolio\Http\Controllers\DiscountListController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BillsPortfolio\Http\Requests\DiscountListRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return ['list_type' => ['required', Rule::enum(PortfolioListType::class)]] + $this->listRules();`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\BillsPortfolio\Http\Resources\DiscountListResource`
  - `id`: `$this->id`
  - `batch_number`: `$this->batch_number`
  - `list_number`: `$this->list_number`
  - `list_type`: `$this->list_type->value`
  - `status`: `$this->status->value`
  - `company_bank_account_id`: `$this->company_bank_account_id`
  - `bank`: `$this->whenLoaded('bankAccount', fn(): ?array => $this->bankAccount === null ? null : ['id' => $this->bankAccount->id, 'bank_name' => $this->bankAccount->getAttribute('bank_name'), 'iban' => $this->bankAccount->getAttribute('iban')])`
  - `presentation_date`: `$this->presentation_date->toDateString()`
  - `value_date`: `$this->value_date?->toDateString()`
  - `currency`: `$this->currency`
  - `effects_count`: `$this->effects_count`
  - `total_nominal_amount`: `(string) $this->total_nominal_amount`
  - `advance_percentage`: `(string) $this->advance_percentage`
  - `discount_rate_percentage`: `(string) $this->discount_rate_percentage`
  - `value_days`: `$this->value_days`
  - `average_bank_days`: `(string) $this->average_bank_days`
  - `commission_percentage`: `(string) $this->commission_percentage`
  - `commission_fixed_per_effect`: `(string) $this->commission_fixed_per_effect`
  - `discount_interest_amount`: `(string) $this->discount_interest_amount`
  - `collection_commission_amount`: `(string) $this->collection_commission_amount`
  - `bank_exposure_amount`: `(string) $this->bank_exposure_amount`
  - `net_proceeds_amount`: `(string) $this->net_proceeds_amount`
  - `credited_at`: `$this->credited_at?->toDateString()`
  - `closed_at`: `$this->closed_at?->toDateString()`
  - `presentation_journal_entry_id`: `$this->presentation_journal_entry_id`
  - `settlement_journal_entry_id`: `$this->settlement_journal_entry_id`
  - `notes`: `$this->notes`
  - `items`: `$this->whenLoaded('items', fn(): array => $this->items->map(static fn(BillDiscountListItem $item): array => ['id' => $item->id, 'effect_id' => $item->portfolio_effect_id, 'protocol_number' => $item->effect?->protocol_number, 'effect_number' => $item->effect?->effect_number, 'effect_type' => $item->effect?->effect_type->value, 'drawee_name' => $item->effect?->drawee_name, 'due_date' => $item->due_date->toDateString(), 'nominal_amount' => (string) $item->nominal_amount, 'exposure_amount' => (string) $item->exposure_amount, 'bank_days' => $item->bank_days, 'interest_amount' => (string) $item->interest_amount, 'commission_amount' => (string) $item->commission_amount, 'net_amount' => (string) $item->net_amount, 'status' => $item->status])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/bills-portfolio/lists/quote`

- **Route Name**: `portfolio.lists.quote`
- **Action**: `Modules\BillsPortfolio\Http\Controllers\DiscountListController@quote`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BillsPortfolio\Http\Requests\DiscountListRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return ['list_type' => ['required', Rule::enum(PortfolioListType::class)]] + $this->listRules();`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($service->quote($request->validated()), $this->message('quoted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/bills-portfolio/lists/{id}`

- **Route Name**: `portfolio.lists.show`
- **Action**: `Modules\BillsPortfolio\Http\Controllers\DiscountListController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\BillsPortfolio\Http\Resources\DiscountListResource`
  - `id`: `$this->id`
  - `batch_number`: `$this->batch_number`
  - `list_number`: `$this->list_number`
  - `list_type`: `$this->list_type->value`
  - `status`: `$this->status->value`
  - `company_bank_account_id`: `$this->company_bank_account_id`
  - `bank`: `$this->whenLoaded('bankAccount', fn(): ?array => $this->bankAccount === null ? null : ['id' => $this->bankAccount->id, 'bank_name' => $this->bankAccount->getAttribute('bank_name'), 'iban' => $this->bankAccount->getAttribute('iban')])`
  - `presentation_date`: `$this->presentation_date->toDateString()`
  - `value_date`: `$this->value_date?->toDateString()`
  - `currency`: `$this->currency`
  - `effects_count`: `$this->effects_count`
  - `total_nominal_amount`: `(string) $this->total_nominal_amount`
  - `advance_percentage`: `(string) $this->advance_percentage`
  - `discount_rate_percentage`: `(string) $this->discount_rate_percentage`
  - `value_days`: `$this->value_days`
  - `average_bank_days`: `(string) $this->average_bank_days`
  - `commission_percentage`: `(string) $this->commission_percentage`
  - `commission_fixed_per_effect`: `(string) $this->commission_fixed_per_effect`
  - `discount_interest_amount`: `(string) $this->discount_interest_amount`
  - `collection_commission_amount`: `(string) $this->collection_commission_amount`
  - `bank_exposure_amount`: `(string) $this->bank_exposure_amount`
  - `net_proceeds_amount`: `(string) $this->net_proceeds_amount`
  - `credited_at`: `$this->credited_at?->toDateString()`
  - `closed_at`: `$this->closed_at?->toDateString()`
  - `presentation_journal_entry_id`: `$this->presentation_journal_entry_id`
  - `settlement_journal_entry_id`: `$this->settlement_journal_entry_id`
  - `notes`: `$this->notes`
  - `items`: `$this->whenLoaded('items', fn(): array => $this->items->map(static fn(BillDiscountListItem $item): array => ['id' => $item->id, 'effect_id' => $item->portfolio_effect_id, 'protocol_number' => $item->effect?->protocol_number, 'effect_number' => $item->effect?->effect_number, 'effect_type' => $item->effect?->effect_type->value, 'drawee_name' => $item->effect?->drawee_name, 'due_date' => $item->due_date->toDateString(), 'nominal_amount' => (string) $item->nominal_amount, 'exposure_amount' => (string) $item->exposure_amount, 'bank_days' => $item->bank_days, 'interest_amount' => (string) $item->interest_amount, 'commission_amount' => (string) $item->commission_amount, 'net_amount' => (string) $item->net_amount, 'status' => $item->status])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/bills-portfolio/lists/{id}`

- **Route Name**: `portfolio.lists.destroy`
- **Action**: `Modules\BillsPortfolio\Http\Controllers\DiscountListController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('list_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/bills-portfolio/lists/{id}/credit`

- **Route Name**: `portfolio.lists.credit`
- **Action**: `Modules\BillsPortfolio\Http\Controllers\DiscountListController@credit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BillsPortfolio\Http\Requests\ListDateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `credited_at`: `['nullable', 'date_format:Y-m-d']`
    - `settled_at`: `['nullable', 'date_format:Y-m-d']`
    - `effect_ids`: `['nullable', 'array', 'max:500']`
    - `effect_ids.*`: `['uuid', 'distinct', $this->inTenant('portfolio_effects')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\BillsPortfolio\Http\Resources\DiscountListResource`
  - `id`: `$this->id`
  - `batch_number`: `$this->batch_number`
  - `list_number`: `$this->list_number`
  - `list_type`: `$this->list_type->value`
  - `status`: `$this->status->value`
  - `company_bank_account_id`: `$this->company_bank_account_id`
  - `bank`: `$this->whenLoaded('bankAccount', fn(): ?array => $this->bankAccount === null ? null : ['id' => $this->bankAccount->id, 'bank_name' => $this->bankAccount->getAttribute('bank_name'), 'iban' => $this->bankAccount->getAttribute('iban')])`
  - `presentation_date`: `$this->presentation_date->toDateString()`
  - `value_date`: `$this->value_date?->toDateString()`
  - `currency`: `$this->currency`
  - `effects_count`: `$this->effects_count`
  - `total_nominal_amount`: `(string) $this->total_nominal_amount`
  - `advance_percentage`: `(string) $this->advance_percentage`
  - `discount_rate_percentage`: `(string) $this->discount_rate_percentage`
  - `value_days`: `$this->value_days`
  - `average_bank_days`: `(string) $this->average_bank_days`
  - `commission_percentage`: `(string) $this->commission_percentage`
  - `commission_fixed_per_effect`: `(string) $this->commission_fixed_per_effect`
  - `discount_interest_amount`: `(string) $this->discount_interest_amount`
  - `collection_commission_amount`: `(string) $this->collection_commission_amount`
  - `bank_exposure_amount`: `(string) $this->bank_exposure_amount`
  - `net_proceeds_amount`: `(string) $this->net_proceeds_amount`
  - `credited_at`: `$this->credited_at?->toDateString()`
  - `closed_at`: `$this->closed_at?->toDateString()`
  - `presentation_journal_entry_id`: `$this->presentation_journal_entry_id`
  - `settlement_journal_entry_id`: `$this->settlement_journal_entry_id`
  - `notes`: `$this->notes`
  - `items`: `$this->whenLoaded('items', fn(): array => $this->items->map(static fn(BillDiscountListItem $item): array => ['id' => $item->id, 'effect_id' => $item->portfolio_effect_id, 'protocol_number' => $item->effect?->protocol_number, 'effect_number' => $item->effect?->effect_number, 'effect_type' => $item->effect?->effect_type->value, 'drawee_name' => $item->effect?->drawee_name, 'due_date' => $item->due_date->toDateString(), 'nominal_amount' => (string) $item->nominal_amount, 'exposure_amount' => (string) $item->exposure_amount, 'bank_days' => $item->bank_days, 'interest_amount' => (string) $item->interest_amount, 'commission_amount' => (string) $item->commission_amount, 'net_amount' => (string) $item->net_amount, 'status' => $item->status])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/bills-portfolio/lists/{id}/export`

- **Route Name**: `portfolio.lists.export`
- **Action**: `Modules\BillsPortfolio\Http\Controllers\DiscountListController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio`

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

### `GET|HEAD /api/v1/bills-portfolio/lists/{id}/pdf`

- **Route Name**: `portfolio.lists.pdf`
- **Action**: `Modules\BillsPortfolio\Http\Controllers\DiscountListController@pdf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `language`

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

### `POST /api/v1/bills-portfolio/lists/{id}/present`

- **Route Name**: `portfolio.lists.present`
- **Action**: `Modules\BillsPortfolio\Http\Controllers\DiscountListController@present`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\BillsPortfolio\Http\Resources\DiscountListResource`
  - `id`: `$this->id`
  - `batch_number`: `$this->batch_number`
  - `list_number`: `$this->list_number`
  - `list_type`: `$this->list_type->value`
  - `status`: `$this->status->value`
  - `company_bank_account_id`: `$this->company_bank_account_id`
  - `bank`: `$this->whenLoaded('bankAccount', fn(): ?array => $this->bankAccount === null ? null : ['id' => $this->bankAccount->id, 'bank_name' => $this->bankAccount->getAttribute('bank_name'), 'iban' => $this->bankAccount->getAttribute('iban')])`
  - `presentation_date`: `$this->presentation_date->toDateString()`
  - `value_date`: `$this->value_date?->toDateString()`
  - `currency`: `$this->currency`
  - `effects_count`: `$this->effects_count`
  - `total_nominal_amount`: `(string) $this->total_nominal_amount`
  - `advance_percentage`: `(string) $this->advance_percentage`
  - `discount_rate_percentage`: `(string) $this->discount_rate_percentage`
  - `value_days`: `$this->value_days`
  - `average_bank_days`: `(string) $this->average_bank_days`
  - `commission_percentage`: `(string) $this->commission_percentage`
  - `commission_fixed_per_effect`: `(string) $this->commission_fixed_per_effect`
  - `discount_interest_amount`: `(string) $this->discount_interest_amount`
  - `collection_commission_amount`: `(string) $this->collection_commission_amount`
  - `bank_exposure_amount`: `(string) $this->bank_exposure_amount`
  - `net_proceeds_amount`: `(string) $this->net_proceeds_amount`
  - `credited_at`: `$this->credited_at?->toDateString()`
  - `closed_at`: `$this->closed_at?->toDateString()`
  - `presentation_journal_entry_id`: `$this->presentation_journal_entry_id`
  - `settlement_journal_entry_id`: `$this->settlement_journal_entry_id`
  - `notes`: `$this->notes`
  - `items`: `$this->whenLoaded('items', fn(): array => $this->items->map(static fn(BillDiscountListItem $item): array => ['id' => $item->id, 'effect_id' => $item->portfolio_effect_id, 'protocol_number' => $item->effect?->protocol_number, 'effect_number' => $item->effect?->effect_number, 'effect_type' => $item->effect?->effect_type->value, 'drawee_name' => $item->effect?->drawee_name, 'due_date' => $item->due_date->toDateString(), 'nominal_amount' => (string) $item->nominal_amount, 'exposure_amount' => (string) $item->exposure_amount, 'bank_days' => $item->bank_days, 'interest_amount' => (string) $item->interest_amount, 'commission_amount' => (string) $item->commission_amount, 'net_amount' => (string) $item->net_amount, 'status' => $item->status])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/bills-portfolio/lists/{id}/settle`

- **Route Name**: `portfolio.lists.settle`
- **Action**: `Modules\BillsPortfolio\Http\Controllers\DiscountListController@settle`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BillsPortfolio\Http\Requests\ListDateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `credited_at`: `['nullable', 'date_format:Y-m-d']`
    - `settled_at`: `['nullable', 'date_format:Y-m-d']`
    - `effect_ids`: `['nullable', 'array', 'max:500']`
    - `effect_ids.*`: `['uuid', 'distinct', $this->inTenant('portfolio_effects')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\BillsPortfolio\Http\Resources\DiscountListResource`
  - `id`: `$this->id`
  - `batch_number`: `$this->batch_number`
  - `list_number`: `$this->list_number`
  - `list_type`: `$this->list_type->value`
  - `status`: `$this->status->value`
  - `company_bank_account_id`: `$this->company_bank_account_id`
  - `bank`: `$this->whenLoaded('bankAccount', fn(): ?array => $this->bankAccount === null ? null : ['id' => $this->bankAccount->id, 'bank_name' => $this->bankAccount->getAttribute('bank_name'), 'iban' => $this->bankAccount->getAttribute('iban')])`
  - `presentation_date`: `$this->presentation_date->toDateString()`
  - `value_date`: `$this->value_date?->toDateString()`
  - `currency`: `$this->currency`
  - `effects_count`: `$this->effects_count`
  - `total_nominal_amount`: `(string) $this->total_nominal_amount`
  - `advance_percentage`: `(string) $this->advance_percentage`
  - `discount_rate_percentage`: `(string) $this->discount_rate_percentage`
  - `value_days`: `$this->value_days`
  - `average_bank_days`: `(string) $this->average_bank_days`
  - `commission_percentage`: `(string) $this->commission_percentage`
  - `commission_fixed_per_effect`: `(string) $this->commission_fixed_per_effect`
  - `discount_interest_amount`: `(string) $this->discount_interest_amount`
  - `collection_commission_amount`: `(string) $this->collection_commission_amount`
  - `bank_exposure_amount`: `(string) $this->bank_exposure_amount`
  - `net_proceeds_amount`: `(string) $this->net_proceeds_amount`
  - `credited_at`: `$this->credited_at?->toDateString()`
  - `closed_at`: `$this->closed_at?->toDateString()`
  - `presentation_journal_entry_id`: `$this->presentation_journal_entry_id`
  - `settlement_journal_entry_id`: `$this->settlement_journal_entry_id`
  - `notes`: `$this->notes`
  - `items`: `$this->whenLoaded('items', fn(): array => $this->items->map(static fn(BillDiscountListItem $item): array => ['id' => $item->id, 'effect_id' => $item->portfolio_effect_id, 'protocol_number' => $item->effect?->protocol_number, 'effect_number' => $item->effect?->effect_number, 'effect_type' => $item->effect?->effect_type->value, 'drawee_name' => $item->effect?->drawee_name, 'due_date' => $item->due_date->toDateString(), 'nominal_amount' => (string) $item->nominal_amount, 'exposure_amount' => (string) $item->exposure_amount, 'bank_days' => $item->bank_days, 'interest_amount' => (string) $item->interest_amount, 'commission_amount' => (string) $item->commission_amount, 'net_amount' => (string) $item->net_amount, 'status' => $item->status])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/bills-portfolio/stamp-duty/calculate`

- **Route Name**: `portfolio.stamp.calculate`
- **Action**: `Modules\BillsPortfolio\Http\Controllers\EffectController@stampDuty`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BillsPortfolio\Http\Requests\StampCalculationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `effect_type`: `['required', Rule::enum(EffectType::class)]`
    - `amount`: `['required', 'numeric', 'min:0', 'max:9999999999']`
    - `stamp_duty_declared`: `['nullable', 'numeric', 'min:0', 'max:9999999']`
    - `issue_date`: `['nullable', 'date_format:Y-m-d']`
    - `country`: `['nullable', 'string', 'size:2', 'alpha']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($stamps->assess(EffectType::from((string) $data['effect_type']), (string) $data['amount'], isset($data['stamp_duty_declared']) ? (string) $data['stamp_duty_declared'] : null, (string) ($data['issue_date'] ?? now()->toDateString()), isset($data['country']) ? strtoupper((string) $data['country']) : null), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/bills-portfolio/stamp-rules`

- **Route Name**: `portfolio.stamp-rules.index`
- **Action**: `Modules\BillsPortfolio\Http\Controllers\SettingsController@stampRules`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\BillsPortfolio\Http\Resources\StampRuleResource`
  - `id`: `$this->id`
  - `country`: `$this->country`
  - `effect_type`: `$this->effect_type`
  - `rate_per_mille`: `(string) $this->rate_per_mille`
  - `rounding_unit`: `(string) $this->rounding_unit`
  - `min_amount`: `(string) $this->min_amount`
  - `valid_from`: `$this->valid_from?->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `is_active`: `$this->is_active`
  - `legal_reference`: `$this->legal_reference`
  - `is_global`: `$this->tenant_id === null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/bills-portfolio/stamp-rules`

- **Route Name**: `portfolio.stamp-rules.store`
- **Action**: `Modules\BillsPortfolio\Http\Controllers\SettingsController@storeStampRule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BillsPortfolio\Http\Requests\StampRuleRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `if (is_string($this->input('country'))) {
    $this->merge(['country' => strtoupper((string) $this->input('country'))]);
}`
  - **Regole**:
    - `country`: `[$required, 'string', 'size:2', 'alpha']`
    - `effect_type`: `[$required, Rule::in([EffectType::PAGHERO->value, EffectType::TRATTA_ACCETTATA->value, EffectType::CAMBIALE_PASSIVA->value])]`
    - `rate_per_mille`: `[$required, 'numeric', 'min:0', 'max:100']`
    - `rounding_unit`: `['nullable', 'numeric', 'min:0', 'max:1000000']`
    - `min_amount`: `['nullable', 'numeric', 'min:0', 'max:100000']`
    - `valid_from`: `['nullable', 'date_format:Y-m-d']`
    - `valid_to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:valid_from']`
    - `is_active`: `['nullable', 'boolean']`
    - `legal_reference`: `['nullable', 'string', 'max:160']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\BillsPortfolio\Http\Resources\StampRuleResource`
  - `id`: `$this->id`
  - `country`: `$this->country`
  - `effect_type`: `$this->effect_type`
  - `rate_per_mille`: `(string) $this->rate_per_mille`
  - `rounding_unit`: `(string) $this->rounding_unit`
  - `min_amount`: `(string) $this->min_amount`
  - `valid_from`: `$this->valid_from?->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `is_active`: `$this->is_active`
  - `legal_reference`: `$this->legal_reference`
  - `is_global`: `$this->tenant_id === null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/bills-portfolio/stamp-rules/{id}`

- **Route Name**: `portfolio.stamp-rules.update`
- **Action**: `Modules\BillsPortfolio\Http\Controllers\SettingsController@updateStampRule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BillsPortfolio\Http\Requests\StampRuleRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `if (is_string($this->input('country'))) {
    $this->merge(['country' => strtoupper((string) $this->input('country'))]);
}`
  - **Regole**:
    - `country`: `[$required, 'string', 'size:2', 'alpha']`
    - `effect_type`: `[$required, Rule::in([EffectType::PAGHERO->value, EffectType::TRATTA_ACCETTATA->value, EffectType::CAMBIALE_PASSIVA->value])]`
    - `rate_per_mille`: `[$required, 'numeric', 'min:0', 'max:100']`
    - `rounding_unit`: `['nullable', 'numeric', 'min:0', 'max:1000000']`
    - `min_amount`: `['nullable', 'numeric', 'min:0', 'max:100000']`
    - `valid_from`: `['nullable', 'date_format:Y-m-d']`
    - `valid_to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:valid_from']`
    - `is_active`: `['nullable', 'boolean']`
    - `legal_reference`: `['nullable', 'string', 'max:160']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\BillsPortfolio\Http\Resources\StampRuleResource`
  - `id`: `$this->id`
  - `country`: `$this->country`
  - `effect_type`: `$this->effect_type`
  - `rate_per_mille`: `(string) $this->rate_per_mille`
  - `rounding_unit`: `(string) $this->rounding_unit`
  - `min_amount`: `(string) $this->min_amount`
  - `valid_from`: `$this->valid_from?->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `is_active`: `$this->is_active`
  - `legal_reference`: `$this->legal_reference`
  - `is_global`: `$this->tenant_id === null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/bills-portfolio/supplier-open-items`

- **Route Name**: `portfolio.supplier-items`
- **Action**: `Modules\BillsPortfolio\Http\Controllers\LookupController@supplierItems`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bills_portfolio`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `supplier_id` (default: `''`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($supplier === '' ? [] : $queries->supplierOpenItems($supplier), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

