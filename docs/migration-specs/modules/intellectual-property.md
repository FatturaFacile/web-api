# Modulo: INTELLECTUAL PROPERTY

Totale endpoint: **50**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/ip/agreements` | `ip.agreements.index` | `Modules\IntellectualProperty\Http\Controllers\AgreementController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `POST` | `/api/v1/ip/agreements` | `ip.agreements.store` | `Modules\IntellectualProperty\Http\Controllers\AgreementController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `GET|HEAD` | `/api/v1/ip/agreements/{id}` | `ip.agreements.show` | `Modules\IntellectualProperty\Http\Controllers\AgreementController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `PUT` | `/api/v1/ip/agreements/{id}` | `ip.agreements.update` | `Modules\IntellectualProperty\Http\Controllers\AgreementController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `DELETE` | `/api/v1/ip/agreements/{id}` | `ip.agreements.destroy` | `Modules\IntellectualProperty\Http\Controllers\AgreementController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `POST` | `/api/v1/ip/agreements/{id}/status` | `ip.agreements.status` | `Modules\IntellectualProperty\Http\Controllers\AgreementController@status` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `GET|HEAD` | `/api/v1/ip/annuities` | `ip.annuities.index` | `Modules\IntellectualProperty\Http\Controllers\AnnuityController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `POST` | `/api/v1/ip/annuities/{id}/pay` | `ip.annuities.pay` | `Modules\IntellectualProperty\Http\Controllers\AnnuityController@pay` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `POST` | `/api/v1/ip/annuities/{id}/waive` | `ip.annuities.waive` | `Modules\IntellectualProperty\Http\Controllers\AnnuityController@waive` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `POST` | `/api/v1/ip/awards/preview` | `ip.awards.preview` | `Modules\IntellectualProperty\Http\Controllers\AwardController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `PUT` | `/api/v1/ip/awards/{id}` | `ip.awards.update` | `Modules\IntellectualProperty\Http\Controllers\AwardController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `DELETE` | `/api/v1/ip/awards/{id}` | `ip.awards.destroy` | `Modules\IntellectualProperty\Http\Controllers\AwardController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `POST` | `/api/v1/ip/awards/{id}/approve` | `ip.awards.approve` | `Modules\IntellectualProperty\Http\Controllers\AwardController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `POST` | `/api/v1/ip/awards/{id}/pay` | `ip.awards.pay` | `Modules\IntellectualProperty\Http\Controllers\AwardController@pay` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `GET|HEAD` | `/api/v1/ip/coverage-map` | `ip.coverage-map` | `Modules\IntellectualProperty\Http\Controllers\DictionaryController@coverageMap` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `GET|HEAD` | `/api/v1/ip/dashboard` | `ip.dashboard` | `Modules\IntellectualProperty\Http\Controllers\DictionaryController@dashboard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `GET|HEAD` | `/api/v1/ip/dictionary` | `ip.dictionary` | `Modules\IntellectualProperty\Http\Controllers\DictionaryController@dictionary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `GET|HEAD` | `/api/v1/ip/families` | `ip.families.index` | `Modules\IntellectualProperty\Http\Controllers\FamilyController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `POST` | `/api/v1/ip/families` | `ip.families.store` | `Modules\IntellectualProperty\Http\Controllers\FamilyController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `GET|HEAD` | `/api/v1/ip/families/{id}` | `ip.families.show` | `Modules\IntellectualProperty\Http\Controllers\FamilyController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `PUT` | `/api/v1/ip/families/{id}` | `ip.families.update` | `Modules\IntellectualProperty\Http\Controllers\FamilyController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `DELETE` | `/api/v1/ip/families/{id}` | `ip.families.destroy` | `Modules\IntellectualProperty\Http\Controllers\FamilyController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `GET|HEAD` | `/api/v1/ip/families/{id}/awards` | `ip.awards.index` | `Modules\IntellectualProperty\Http\Controllers\AwardController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `POST` | `/api/v1/ip/families/{id}/awards` | `ip.awards.store` | `Modules\IntellectualProperty\Http\Controllers\AwardController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `POST` | `/api/v1/ip/families/{id}/filings` | `ip.filings.store` | `Modules\IntellectualProperty\Http\Controllers\FilingController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `PUT` | `/api/v1/ip/families/{id}/products` | `ip.families.products` | `Modules\IntellectualProperty\Http\Controllers\FamilyController@linkProducts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `POST` | `/api/v1/ip/families/{id}/refresh-deadlines` | `ip.families.refresh-deadlines` | `Modules\IntellectualProperty\Http\Controllers\FamilyController@refreshDeadlines` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `GET|HEAD` | `/api/v1/ip/families/{id}/timeline` | `ip.families.timeline` | `Modules\IntellectualProperty\Http\Controllers\FamilyController@timeline` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `GET|HEAD` | `/api/v1/ip/filings` | `ip.filings.index` | `Modules\IntellectualProperty\Http\Controllers\FilingController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `GET|HEAD` | `/api/v1/ip/filings/{id}` | `ip.filings.show` | `Modules\IntellectualProperty\Http\Controllers\FilingController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `PUT` | `/api/v1/ip/filings/{id}` | `ip.filings.update` | `Modules\IntellectualProperty\Http\Controllers\FilingController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `DELETE` | `/api/v1/ip/filings/{id}` | `ip.filings.destroy` | `Modules\IntellectualProperty\Http\Controllers\FilingController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `PUT` | `/api/v1/ip/filings/{id}/asset` | `ip.filings.asset` | `Modules\IntellectualProperty\Http\Controllers\FilingController@linkAsset` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `POST` | `/api/v1/ip/filings/{id}/regenerate-schedule` | `ip.filings.regenerate-schedule` | `Modules\IntellectualProperty\Http\Controllers\FilingController@regenerateSchedule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `POST` | `/api/v1/ip/patent-box/compute` | `ip.patent-box.compute` | `Modules\IntellectualProperty\Http\Controllers\PatentBoxController@compute` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `GET|HEAD` | `/api/v1/ip/patent-box/ledgers` | `ip.patent-box.ledgers.index` | `Modules\IntellectualProperty\Http\Controllers\PatentBoxController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `POST` | `/api/v1/ip/patent-box/ledgers` | `ip.patent-box.ledgers.store` | `Modules\IntellectualProperty\Http\Controllers\PatentBoxController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `GET|HEAD` | `/api/v1/ip/patent-box/ledgers/{id}` | `ip.patent-box.ledgers.show` | `Modules\IntellectualProperty\Http\Controllers\PatentBoxController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `POST` | `/api/v1/ip/patent-box/ledgers/{id}/dossier` | `ip.patent-box.ledgers.dossier` | `Modules\IntellectualProperty\Http\Controllers\PatentBoxController@dossier` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `POST` | `/api/v1/ip/patent-box/ledgers/{id}/seal` | `ip.patent-box.ledgers.seal` | `Modules\IntellectualProperty\Http\Controllers\PatentBoxController@seal` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `GET|HEAD` | `/api/v1/ip/patent-box/ledgers/{id}/verify` | `ip.patent-box.ledgers.verify` | `Modules\IntellectualProperty\Http\Controllers\PatentBoxController@verify` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `GET|HEAD` | `/api/v1/ip/statements` | `ip.statements.index` | `Modules\IntellectualProperty\Http\Controllers\StatementController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `POST` | `/api/v1/ip/statements` | `ip.statements.store` | `Modules\IntellectualProperty\Http\Controllers\StatementController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `POST` | `/api/v1/ip/statements/preview` | `ip.statements.preview` | `Modules\IntellectualProperty\Http\Controllers\StatementController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `GET|HEAD` | `/api/v1/ip/statements/{id}` | `ip.statements.show` | `Modules\IntellectualProperty\Http\Controllers\StatementController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `DELETE` | `/api/v1/ip/statements/{id}` | `ip.statements.destroy` | `Modules\IntellectualProperty\Http\Controllers\StatementController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `POST` | `/api/v1/ip/statements/{id}/confirm` | `ip.statements.confirm` | `Modules\IntellectualProperty\Http\Controllers\StatementController@confirm` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `POST` | `/api/v1/ip/statements/{id}/dispute` | `ip.statements.dispute` | `Modules\IntellectualProperty\Http\Controllers\StatementController@dispute` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `POST` | `/api/v1/ip/statements/{id}/settle` | `ip.statements.settle` | `Modules\IntellectualProperty\Http\Controllers\StatementController@settle` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |
| `GET|HEAD` | `/api/v1/ip/traceability` | `ip.traceability` | `Modules\IntellectualProperty\Http\Controllers\DictionaryController@traceability` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/ip/agreements`

- **Route Name**: `ip.agreements.index`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\AgreementController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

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

### `POST /api/v1/ip/agreements`

- **Route Name**: `ip.agreements.store`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\AgreementController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IntellectualProperty\Http\Requests\SaveAgreementRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `if ($this->input('minimum_guarantee_amount') === null || (float) $this->input('minimum_guarantee_amount') <= 0.0) {
    $this->merge(['minimum_guarantee_amount' => 0, 'minimum_guarantee_period' => null]);
}`
  - **Regole**:
    - `contract_code`: `['nullable', 'string', 'max:40', $this->uniqueInTenant('ip_licensing_agreements', 'contract_code')->ignore($this->route('id'))]`
    - `title`: `['required', 'string', 'max:255']`
    - `direction`: `['required', Rule::enum(AgreementDirection::class)]`
    - `counterparty_id`: `['required', 'uuid', $this->existsInTenant('contacts')]`
    - `ip_family_ids`: `['nullable', 'array', 'max:200']`
    - `ip_family_ids.*`: `['uuid']`
    - `covered_product_skus`: `['nullable', 'array', 'max:500']`
    - `covered_product_skus.*`: `['string', 'max:100']`
    - `territory_codes`: `['nullable', 'array', 'max:250']`
    - `territory_codes.*`: `['string', 'min:2', 'max:3']`
    - `exclusivity`: `['required', Rule::enum(Exclusivity::class)]`
    - `effective_date`: `['required', 'date']`
    - `expiration_date`: `['nullable', 'date', 'after:effective_date']`
    - `royalty_basis`: `['required', Rule::enum(RoyaltyBasis::class)]`
    - `tier_mode`: `['nullable', Rule::enum(TierMode::class)]`
    - `royalty_rate_tiers`: `['required', 'array', 'min:1', 'max:20']`
    - `royalty_rate_tiers.*.min`: `['required', 'numeric', 'min:0']`
    - `royalty_rate_tiers.*.max`: `['nullable', 'numeric', 'min:0']`
    - `royalty_rate_tiers.*.rate_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `royalty_rate_tiers.*.fixed_unit_amount`: `['nullable', 'numeric', 'min:0']`
    - `deductible_items_config`: `['nullable', 'array']`
    - `deductible_items_config.returns`: `['boolean']`
    - `deductible_items_config.unconditional_discounts`: `['boolean']`
    - `deductible_items_config.freight`: `['boolean']`
    - `billing_frequency`: `['required', Rule::enum(BillingFrequency::class)]`
    - `minimum_guarantee_amount`: `['nullable', 'numeric', 'min:0']`
    - `minimum_guarantee_period`: `[Rule::requiredIf(fn(): bool => (float) $this->input('minimum_guarantee_amount') > 0), 'nullable', Rule::enum(GuaranteePeriod::class)]`
    - `upfront_advance_amount`: `['nullable', 'numeric', 'min:0']`
    - `withholding_tax_regime`: `['required', Rule::enum(WithholdingRegime::class)]`
    - `withholding_tax_rate`: `['nullable', 'required_if:withholding_tax_regime,CUSTOM', 'numeric', 'min:0', 'max:100']`
    - `currency`: `['required', Rule::enum(IpCurrency::class)]`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\IntellectualProperty\Http\Resources\AgreementResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ip/agreements/{id}`

- **Route Name**: `ip.agreements.show`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\AgreementController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\IntellectualProperty\Http\Resources\AgreementResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/ip/agreements/{id}`

- **Route Name**: `ip.agreements.update`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\AgreementController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IntellectualProperty\Http\Requests\SaveAgreementRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `if ($this->input('minimum_guarantee_amount') === null || (float) $this->input('minimum_guarantee_amount') <= 0.0) {
    $this->merge(['minimum_guarantee_amount' => 0, 'minimum_guarantee_period' => null]);
}`
  - **Regole**:
    - `contract_code`: `['nullable', 'string', 'max:40', $this->uniqueInTenant('ip_licensing_agreements', 'contract_code')->ignore($this->route('id'))]`
    - `title`: `['required', 'string', 'max:255']`
    - `direction`: `['required', Rule::enum(AgreementDirection::class)]`
    - `counterparty_id`: `['required', 'uuid', $this->existsInTenant('contacts')]`
    - `ip_family_ids`: `['nullable', 'array', 'max:200']`
    - `ip_family_ids.*`: `['uuid']`
    - `covered_product_skus`: `['nullable', 'array', 'max:500']`
    - `covered_product_skus.*`: `['string', 'max:100']`
    - `territory_codes`: `['nullable', 'array', 'max:250']`
    - `territory_codes.*`: `['string', 'min:2', 'max:3']`
    - `exclusivity`: `['required', Rule::enum(Exclusivity::class)]`
    - `effective_date`: `['required', 'date']`
    - `expiration_date`: `['nullable', 'date', 'after:effective_date']`
    - `royalty_basis`: `['required', Rule::enum(RoyaltyBasis::class)]`
    - `tier_mode`: `['nullable', Rule::enum(TierMode::class)]`
    - `royalty_rate_tiers`: `['required', 'array', 'min:1', 'max:20']`
    - `royalty_rate_tiers.*.min`: `['required', 'numeric', 'min:0']`
    - `royalty_rate_tiers.*.max`: `['nullable', 'numeric', 'min:0']`
    - `royalty_rate_tiers.*.rate_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `royalty_rate_tiers.*.fixed_unit_amount`: `['nullable', 'numeric', 'min:0']`
    - `deductible_items_config`: `['nullable', 'array']`
    - `deductible_items_config.returns`: `['boolean']`
    - `deductible_items_config.unconditional_discounts`: `['boolean']`
    - `deductible_items_config.freight`: `['boolean']`
    - `billing_frequency`: `['required', Rule::enum(BillingFrequency::class)]`
    - `minimum_guarantee_amount`: `['nullable', 'numeric', 'min:0']`
    - `minimum_guarantee_period`: `[Rule::requiredIf(fn(): bool => (float) $this->input('minimum_guarantee_amount') > 0), 'nullable', Rule::enum(GuaranteePeriod::class)]`
    - `upfront_advance_amount`: `['nullable', 'numeric', 'min:0']`
    - `withholding_tax_regime`: `['required', Rule::enum(WithholdingRegime::class)]`
    - `withholding_tax_rate`: `['nullable', 'required_if:withholding_tax_regime,CUSTOM', 'numeric', 'min:0', 'max:100']`
    - `currency`: `['required', Rule::enum(IpCurrency::class)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\IntellectualProperty\Http\Resources\AgreementResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/ip/agreements/{id}`

- **Route Name**: `ip.agreements.destroy`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\AgreementController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('agreement_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ip/agreements/{id}/status`

- **Route Name**: `ip.agreements.status`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\AgreementController@status`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IntellectualProperty\Http\Requests\AgreementStatusRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['required', Rule::enum(AgreementStatus::class)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\IntellectualProperty\Http\Resources\AgreementResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ip/annuities`

- **Route Name**: `ip.annuities.index`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\AnnuityController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\IntellectualProperty\Http\Resources\AnnuityResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ip/annuities/{id}/pay`

- **Route Name**: `ip.annuities.pay`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\AnnuityController@pay`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IntellectualProperty\Http\Requests\PayRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `paid_date`: `['required', 'date', 'before_or_equal:today']`
    - `expense_invoice_id`: `['nullable', 'uuid', $this->existsInTenant('passive_invoices')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\IntellectualProperty\Http\Resources\AnnuityResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ip/annuities/{id}/waive`

- **Route Name**: `ip.annuities.waive`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\AnnuityController@waive`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IntellectualProperty\Http\Requests\ActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\IntellectualProperty\Http\Resources\AnnuityResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ip/awards/preview`

- **Route Name**: `ip.awards.preview`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\AwardController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IntellectualProperty\Http\Requests\AwardRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `legal_regime`: `['required', Rule::enum(AwardRegime::class)]`
    - `invention_category`: `['required', Rule::enum(InventionCategory::class)]`
    - `patent_value`: `['required', 'numeric', 'min:0', 'max:1000000000']`
    - `annual_salary`: `['nullable', 'numeric', 'min:0', 'max:100000000']`
    - `company_contribution_pct`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `contribution_percentage`: `['required', 'numeric', 'min:0.01', 'max:100']`
    - `salary_inclusion_pct`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `employee_id`: `['nullable', 'uuid', $this->existsInTenant('hr_employees')]`
    - `external_inventor_name`: `['nullable', 'string', 'max:160']`
    - `currency`: `['nullable', Rule::enum(IpCurrency::class)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new CalculateInventorAwardCommand(null, $request->validated(), false, $this->userId())), $this->message('award_calculated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/ip/awards/{id}`

- **Route Name**: `ip.awards.update`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\AwardController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IntellectualProperty\Http\Requests\AwardRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `legal_regime`: `['required', Rule::enum(AwardRegime::class)]`
    - `invention_category`: `['required', Rule::enum(InventionCategory::class)]`
    - `patent_value`: `['required', 'numeric', 'min:0', 'max:1000000000']`
    - `annual_salary`: `['nullable', 'numeric', 'min:0', 'max:100000000']`
    - `company_contribution_pct`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `contribution_percentage`: `['required', 'numeric', 'min:0.01', 'max:100']`
    - `salary_inclusion_pct`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `employee_id`: `['nullable', 'uuid', $this->existsInTenant('hr_employees')]`
    - `external_inventor_name`: `['nullable', 'string', 'max:160']`
    - `currency`: `['nullable', Rule::enum(IpCurrency::class)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\IntellectualProperty\Http\Resources\AwardResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/ip/awards/{id}`

- **Route Name**: `ip.awards.destroy`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\AwardController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('award_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ip/awards/{id}/approve`

- **Route Name**: `ip.awards.approve`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\AwardController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IntellectualProperty\Http\Requests\ActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\IntellectualProperty\Http\Resources\AwardResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ip/awards/{id}/pay`

- **Route Name**: `ip.awards.pay`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\AwardController@pay`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IntellectualProperty\Http\Requests\PayRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `paid_date`: `['required', 'date', 'before_or_equal:today']`
    - `expense_invoice_id`: `['nullable', 'uuid', $this->existsInTenant('passive_invoices')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\IntellectualProperty\Http\Resources\AwardResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ip/coverage-map`

- **Route Name**: `ip.coverage-map`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\DictionaryController@coverageMap`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($queries->coverageMap(), $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ip/dashboard`

- **Route Name**: `ip.dashboard`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\DictionaryController@dashboard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($queries->dashboard(), $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ip/dictionary`

- **Route Name**: `ip.dictionary`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\DictionaryController@dictionary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['lists' => $lists, 'nice_classes' => range(1, 45), 'parameters' => ['alert_days' => config('intellectual_property.alert_days'), 'grace_period_months' => config('intellectual_property.grace_period_months'), 'withholding' => config('intellectual_property.withholding'), 'nexus_uplift' => config('intellectual_property.patent_box.nexus_uplift'), 'ch_max_relief_pct' => config('intellectual_property.patent_box.ch.max_relief_pct'), 'it_super_deduction_rate' => config('intellectual_property.patent_box.it.super_deduction_rate')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ip/families`

- **Route Name**: `ip.families.index`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\FamilyController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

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

### `POST /api/v1/ip/families`

- **Route Name**: `ip.families.store`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\FamilyController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IntellectualProperty\Http\Requests\SaveFamilyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['nullable', 'string', 'max:40', $this->uniqueInTenant('ip_families', 'code')->ignore($this->route('id'))]`
    - `title`: `['required', 'string', 'max:255']`
    - `abstract`: `['nullable', 'string', 'max:10000']`
    - `ip_type`: `['required', Rule::enum(IpType::class)]`
    - `status`: `['nullable', Rule::enum(IpStatus::class)]`
    - `earliest_priority_date`: `['nullable', 'date']`
    - `priority_country_code`: `['nullable', 'string', 'min:2', 'max:3']`
    - `priority_application_number`: `['nullable', 'string', 'max:60']`
    - `rd_project_id`: `['nullable', 'uuid', $this->existsInTenant('projects')]`
    - `metadata`: `['nullable', 'array']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\IntellectualProperty\Http\Resources\FamilyResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ip/families/{id}`

- **Route Name**: `ip.families.show`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\FamilyController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\IntellectualProperty\Http\Resources\FamilyResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/ip/families/{id}`

- **Route Name**: `ip.families.update`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\FamilyController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IntellectualProperty\Http\Requests\SaveFamilyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['nullable', 'string', 'max:40', $this->uniqueInTenant('ip_families', 'code')->ignore($this->route('id'))]`
    - `title`: `['required', 'string', 'max:255']`
    - `abstract`: `['nullable', 'string', 'max:10000']`
    - `ip_type`: `['required', Rule::enum(IpType::class)]`
    - `status`: `['nullable', Rule::enum(IpStatus::class)]`
    - `earliest_priority_date`: `['nullable', 'date']`
    - `priority_country_code`: `['nullable', 'string', 'min:2', 'max:3']`
    - `priority_application_number`: `['nullable', 'string', 'max:60']`
    - `rd_project_id`: `['nullable', 'uuid', $this->existsInTenant('projects')]`
    - `metadata`: `['nullable', 'array']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\IntellectualProperty\Http\Resources\FamilyResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/ip/families/{id}`

- **Route Name**: `ip.families.destroy`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\FamilyController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('family_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ip/families/{id}/awards`

- **Route Name**: `ip.awards.index`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\AwardController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\IntellectualProperty\Http\Resources\AwardResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ip/families/{id}/awards`

- **Route Name**: `ip.awards.store`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\AwardController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IntellectualProperty\Http\Requests\AwardRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `legal_regime`: `['required', Rule::enum(AwardRegime::class)]`
    - `invention_category`: `['required', Rule::enum(InventionCategory::class)]`
    - `patent_value`: `['required', 'numeric', 'min:0', 'max:1000000000']`
    - `annual_salary`: `['nullable', 'numeric', 'min:0', 'max:100000000']`
    - `company_contribution_pct`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `contribution_percentage`: `['required', 'numeric', 'min:0.01', 'max:100']`
    - `salary_inclusion_pct`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `employee_id`: `['nullable', 'uuid', $this->existsInTenant('hr_employees')]`
    - `external_inventor_name`: `['nullable', 'string', 'max:160']`
    - `currency`: `['nullable', Rule::enum(IpCurrency::class)]`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\IntellectualProperty\Http\Resources\AwardResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/ip/families/{id}/filings`

- **Route Name**: `ip.filings.store`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\FilingController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IntellectualProperty\Http\Requests\SaveFilingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `jurisdiction_office`: `['required', Rule::enum(JurisdictionOffice::class)]`
    - `country_code`: `['required', 'string', 'min:2', 'max:3']`
    - `application_number`: `['required', 'string', 'max:80', $unique]`
    - `filing_date`: `['required', 'date']`
    - `publication_number`: `['nullable', 'string', 'max:80']`
    - `publication_date`: `['nullable', 'date', 'after_or_equal:filing_date']`
    - `registration_grant_number`: `['nullable', 'string', 'max:80']`
    - `registration_grant_date`: `['nullable', 'date', 'after_or_equal:filing_date']`
    - `expiration_date`: `['nullable', 'date', 'after:filing_date']`
    - `nice_class_numbers`: `['nullable', 'array', 'max:45']`
    - `nice_class_numbers.*`: `['integer', 'min:1', 'max:45', 'distinct']`
    - `trademark_mark_type`: `['nullable', Rule::enum(TrademarkMarkType::class)]`
    - `watch_service_active`: `['nullable', 'boolean']`
    - `opposition_deadline`: `['nullable', 'date']`
    - `opposition_status`: `['nullable', Rule::enum(OppositionStatus::class)]`
    - `patent_attorney_contact_id`: `['nullable', 'uuid', $this->existsInTenant('contacts')]`
    - `intangible_asset_id`: `['nullable', 'uuid', $this->existsInTenant('eam_fixed_assets')]`
    - `status`: `['nullable', Rule::enum(IpStatus::class)]`
    - `notes`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\IntellectualProperty\Http\Resources\FilingResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/ip/families/{id}/products`

- **Route Name**: `ip.families.products`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\FamilyController@linkProducts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IntellectualProperty\Http\Requests\LinkProductsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `product_skus`: `['present', 'array', 'max:500']`
    - `product_skus.*`: `['string', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\IntellectualProperty\Http\Resources\FamilyResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ip/families/{id}/refresh-deadlines`

- **Route Name**: `ip.families.refresh-deadlines`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\FamilyController@refreshDeadlines`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IntellectualProperty\Http\Requests\ActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\IntellectualProperty\Http\Resources\FamilyResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ip/families/{id}/timeline`

- **Route Name**: `ip.families.timeline`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\FamilyController@timeline`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($service->timeline($id), $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ip/filings`

- **Route Name**: `ip.filings.index`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\FilingController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\IntellectualProperty\Http\Resources\FilingResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ip/filings/{id}`

- **Route Name**: `ip.filings.show`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\FilingController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\IntellectualProperty\Http\Resources\AnnuityResource`
  - `__raw__`: `$data`
- **JsonResource**: `Modules\IntellectualProperty\Http\Resources\FilingResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/ip/filings/{id}`

- **Route Name**: `ip.filings.update`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\FilingController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IntellectualProperty\Http\Requests\SaveFilingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `jurisdiction_office`: `['required', Rule::enum(JurisdictionOffice::class)]`
    - `country_code`: `['required', 'string', 'min:2', 'max:3']`
    - `application_number`: `['required', 'string', 'max:80', $unique]`
    - `filing_date`: `['required', 'date']`
    - `publication_number`: `['nullable', 'string', 'max:80']`
    - `publication_date`: `['nullable', 'date', 'after_or_equal:filing_date']`
    - `registration_grant_number`: `['nullable', 'string', 'max:80']`
    - `registration_grant_date`: `['nullable', 'date', 'after_or_equal:filing_date']`
    - `expiration_date`: `['nullable', 'date', 'after:filing_date']`
    - `nice_class_numbers`: `['nullable', 'array', 'max:45']`
    - `nice_class_numbers.*`: `['integer', 'min:1', 'max:45', 'distinct']`
    - `trademark_mark_type`: `['nullable', Rule::enum(TrademarkMarkType::class)]`
    - `watch_service_active`: `['nullable', 'boolean']`
    - `opposition_deadline`: `['nullable', 'date']`
    - `opposition_status`: `['nullable', Rule::enum(OppositionStatus::class)]`
    - `patent_attorney_contact_id`: `['nullable', 'uuid', $this->existsInTenant('contacts')]`
    - `intangible_asset_id`: `['nullable', 'uuid', $this->existsInTenant('eam_fixed_assets')]`
    - `status`: `['nullable', Rule::enum(IpStatus::class)]`
    - `notes`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\IntellectualProperty\Http\Resources\FilingResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/ip/filings/{id}`

- **Route Name**: `ip.filings.destroy`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\FilingController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('filing_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/ip/filings/{id}/asset`

- **Route Name**: `ip.filings.asset`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\FilingController@linkAsset`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IntellectualProperty\Http\Requests\LinkAssetRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `intangible_asset_id`: `['present', 'nullable', 'uuid', $this->existsInTenant('eam_fixed_assets')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\IntellectualProperty\Http\Resources\FilingResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ip/filings/{id}/regenerate-schedule`

- **Route Name**: `ip.filings.regenerate-schedule`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\FilingController@regenerateSchedule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IntellectualProperty\Http\Requests\ActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\IntellectualProperty\Http\Resources\AnnuityResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ip/patent-box/compute`

- **Route Name**: `ip.patent-box.compute`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\PatentBoxController@compute`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IntellectualProperty\Http\Requests\PatentBoxRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `ip_family_id`: `['required', 'uuid', $this->existsInTenant('ip_families')]`
    - `fiscal_year`: `['required', 'integer', 'min:2000', 'max:2100']`
    - `tax_regime`: `['required', Rule::enum(TaxRegime::class)]`
    - `currency`: `['nullable', Rule::enum(IpCurrency::class)]`
    - `qualifying_rd_internal_costs`: `['nullable', 'numeric', 'min:0']`
    - `qualifying_rd_unrelated_outsourced_costs`: `['nullable', 'numeric', 'min:0']`
    - `non_qualifying_related_party_rd_costs`: `['nullable', 'numeric', 'min:0']`
    - `ip_acquisition_costs`: `['nullable', 'numeric', 'min:0']`
    - `eligible_ip_gross_income`: `['nullable', 'numeric', 'min:0']`
    - `eligible_ip_net_profit`: `['nullable', 'numeric', 'min:0']`
    - `ch_cantonal_relief_percentage`: `['nullable', 'numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new ComputePatentBoxNexusAndSuperDeductionQuery((string) $request->validated('ip_family_id'), (int) $request->validated('fiscal_year'), (string) $request->validated('tax_regime'), $request->safe()->only(self::OVERRIDES))), $this->message('patent_box_computed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ip/patent-box/ledgers`

- **Route Name**: `ip.patent-box.ledgers.index`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\PatentBoxController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\IntellectualProperty\Http\Resources\LedgerResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ip/patent-box/ledgers`

- **Route Name**: `ip.patent-box.ledgers.store`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\PatentBoxController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IntellectualProperty\Http\Requests\PatentBoxRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `ip_family_id`: `['required', 'uuid', $this->existsInTenant('ip_families')]`
    - `fiscal_year`: `['required', 'integer', 'min:2000', 'max:2100']`
    - `tax_regime`: `['required', Rule::enum(TaxRegime::class)]`
    - `currency`: `['nullable', Rule::enum(IpCurrency::class)]`
    - `qualifying_rd_internal_costs`: `['nullable', 'numeric', 'min:0']`
    - `qualifying_rd_unrelated_outsourced_costs`: `['nullable', 'numeric', 'min:0']`
    - `non_qualifying_related_party_rd_costs`: `['nullable', 'numeric', 'min:0']`
    - `ip_acquisition_costs`: `['nullable', 'numeric', 'min:0']`
    - `eligible_ip_gross_income`: `['nullable', 'numeric', 'min:0']`
    - `eligible_ip_net_profit`: `['nullable', 'numeric', 'min:0']`
    - `ch_cantonal_relief_percentage`: `['nullable', 'numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\IntellectualProperty\Http\Resources\LedgerResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ip/patent-box/ledgers/{id}`

- **Route Name**: `ip.patent-box.ledgers.show`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\PatentBoxController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\IntellectualProperty\Http\Resources\LedgerResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'family:id,code,title'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ip/patent-box/ledgers/{id}/dossier`

- **Route Name**: `ip.patent-box.ledgers.dossier`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\PatentBoxController@dossier`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `seal`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IntellectualProperty\Http\Requests\DossierRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `seal`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\IntellectualProperty\Http\Resources\LedgerResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ip/patent-box/ledgers/{id}/seal`

- **Route Name**: `ip.patent-box.ledgers.seal`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\PatentBoxController@seal`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IntellectualProperty\Http\Requests\DossierRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `seal`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\IntellectualProperty\Http\Resources\LedgerResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ip/patent-box/ledgers/{id}/verify`

- **Route Name**: `ip.patent-box.ledgers.verify`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\PatentBoxController@verify`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($service->verify($id), $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ip/statements`

- **Route Name**: `ip.statements.index`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\StatementController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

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

### `POST /api/v1/ip/statements`

- **Route Name**: `ip.statements.store`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\StatementController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IntellectualProperty\Http\Requests\StatementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `agreement_id`: `['required', 'uuid', $this->existsInTenant('ip_licensing_agreements')]`
    - `period_start`: `['required', 'date']`
    - `period_end`: `['required', 'date', 'after_or_equal:period_start']`
    - `gross_sales_amount`: `['nullable', 'numeric', 'min:0']`
    - `returns`: `['nullable', 'numeric', 'min:0']`
    - `unconditional_discounts`: `['nullable', 'numeric', 'min:0']`
    - `freight`: `['nullable', 'numeric', 'min:0']`
    - `units_sold`: `['nullable', 'numeric']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\IntellectualProperty\Http\Resources\StatementResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/ip/statements/preview`

- **Route Name**: `ip.statements.preview`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\StatementController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IntellectualProperty\Http\Requests\StatementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `agreement_id`: `['required', 'uuid', $this->existsInTenant('ip_licensing_agreements')]`
    - `period_start`: `['required', 'date']`
    - `period_end`: `['required', 'date', 'after_or_equal:period_start']`
    - `gross_sales_amount`: `['nullable', 'numeric', 'min:0']`
    - `returns`: `['nullable', 'numeric', 'min:0']`
    - `unconditional_discounts`: `['nullable', 'numeric', 'min:0']`
    - `freight`: `['nullable', 'numeric', 'min:0']`
    - `units_sold`: `['nullable', 'numeric']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['period' => $calculation['period'] ?? null, 'statement' => isset($calculation['result']) ? $calculation['result']->toArray() : null, 'source_data' => $calculation['source_data'] ?? null], $this->message('statement_simulated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ip/statements/{id}`

- **Route Name**: `ip.statements.show`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\StatementController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\IntellectualProperty\Http\Resources\StatementResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/ip/statements/{id}`

- **Route Name**: `ip.statements.destroy`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\StatementController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('statement_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ip/statements/{id}/confirm`

- **Route Name**: `ip.statements.confirm`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\StatementController@confirm`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IntellectualProperty\Http\Requests\ActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\IntellectualProperty\Http\Resources\StatementResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ip/statements/{id}/dispute`

- **Route Name**: `ip.statements.dispute`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\StatementController@dispute`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IntellectualProperty\Http\Requests\ActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\IntellectualProperty\Http\Resources\StatementResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ip/statements/{id}/settle`

- **Route Name**: `ip.statements.settle`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\StatementController@settle`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IntellectualProperty\Http\Requests\ActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\IntellectualProperty\Http\Resources\StatementResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ip/traceability`

- **Route Name**: `ip.traceability`
- **Action**: `Modules\IntellectualProperty\Http\Controllers\DictionaryController@traceability`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intellectual_property`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($queries->traceability(), $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

