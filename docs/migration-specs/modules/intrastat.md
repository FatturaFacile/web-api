# Modulo: INTRASTAT

Totale endpoint: **19**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/intrastat/codes` | `api.v1.intrastat.codes` | `Modules\Intrastat\Http\Controllers\CodeListController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intrastat` |
| `GET|HEAD` | `/api/v1/intrastat/declarations` | `api.v1.intrastat.declarations.index` | `Modules\Intrastat\Http\Controllers\DeclarationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intrastat` |
| `POST` | `/api/v1/intrastat/declarations` | `api.v1.intrastat.declarations.store` | `Modules\Intrastat\Http\Controllers\DeclarationController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intrastat` |
| `POST` | `/api/v1/intrastat/declarations/generate` | `api.v1.intrastat.declarations.generate` | `Modules\Intrastat\Http\Controllers\DeclarationController@generate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intrastat` |
| `GET|HEAD` | `/api/v1/intrastat/declarations/{id}` | `api.v1.intrastat.declarations.show` | `Modules\Intrastat\Http\Controllers\DeclarationController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intrastat` |
| `PUT` | `/api/v1/intrastat/declarations/{id}` | `api.v1.intrastat.declarations.update` | `Modules\Intrastat\Http\Controllers\DeclarationController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intrastat` |
| `DELETE` | `/api/v1/intrastat/declarations/{id}` | `api.v1.intrastat.declarations.destroy` | `Modules\Intrastat\Http\Controllers\DeclarationController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intrastat` |
| `POST` | `/api/v1/intrastat/declarations/{id}/lines` | `api.v1.intrastat.lines.store` | `Modules\Intrastat\Http\Controllers\DeclarationLineController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intrastat` |
| `PUT` | `/api/v1/intrastat/declarations/{id}/lines/{lineId}` | `api.v1.intrastat.lines.update` | `Modules\Intrastat\Http\Controllers\DeclarationLineController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intrastat` |
| `DELETE` | `/api/v1/intrastat/declarations/{id}/lines/{lineId}` | `api.v1.intrastat.lines.destroy` | `Modules\Intrastat\Http\Controllers\DeclarationLineController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intrastat` |
| `POST` | `/api/v1/intrastat/declarations/{id}/submit` | `api.v1.intrastat.declarations.submit` | `Modules\Intrastat\Http\Controllers\DeclarationController@submit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intrastat` |
| `GET|HEAD` | `/api/v1/intrastat/declarations/{id}/transmissions` | `api.v1.intrastat.declarations.transmissions` | `Modules\Intrastat\Http\Controllers\TransmissionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intrastat` |
| `POST` | `/api/v1/intrastat/declarations/{id}/transmit` | `api.v1.intrastat.declarations.transmit` | `Modules\Intrastat\Http\Controllers\TransmissionController@transmit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intrastat` |
| `POST` | `/api/v1/intrastat/declarations/{id}/validate` | `api.v1.intrastat.declarations.validate` | `Modules\Intrastat\Http\Controllers\DeclarationController@check` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intrastat` |
| `POST` | `/api/v1/intrastat/exports` | `api.v1.intrastat.exports.store` | `Modules\Intrastat\Http\Controllers\ExportController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intrastat` |
| `GET|HEAD` | `/api/v1/intrastat/periodicity` | `api.v1.intrastat.periodicity` | `Modules\Intrastat\Http\Controllers\PeriodicityController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intrastat` |
| `GET|HEAD` | `/api/v1/intrastat/product-profiles` | `api.v1.intrastat.product-profiles.index` | `Modules\Intrastat\Http\Controllers\ProductProfileController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intrastat` |
| `PUT` | `/api/v1/intrastat/product-profiles/{productId}` | `api.v1.intrastat.product-profiles.upsert` | `Modules\Intrastat\Http\Controllers\ProductProfileController@upsert` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intrastat` |
| `DELETE` | `/api/v1/intrastat/product-profiles/{productId}` | `api.v1.intrastat.product-profiles.destroy` | `Modules\Intrastat\Http\Controllers\ProductProfileController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intrastat` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/intrastat/codes`

- **Route Name**: `api.v1.intrastat.codes`
- **Action**: `Modules\Intrastat\Http\Controllers\CodeListController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intrastat`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(IntrastatCodes::catalogue(), 'INTRA code lists')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', IntrastatDeclaration::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/intrastat/declarations`

- **Route Name**: `api.v1.intrastat.declarations.index`
- **Action**: `Modules\Intrastat\Http\Controllers\DeclarationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intrastat`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `flow`
  - `year`
  - `status`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Intrastat\Http\Resources\DeclarationResource`
  - `id`: `$this->id`
  - `flow`: `$this->flow->value`
  - `model`: `$this->flow === IntrastatFlow::Sales ? 'INTRA-1' : 'INTRA-2'`
  - `year`: `$this->year`
  - `periodicity`: `$this->periodicity->value`
  - `period`: `$this->period`
  - `reference_number`: `$this->reference_number`
  - `content_code`: `$this->content_code`
  - `special_case_code`: `$this->special_case_code`
  - `obligated_vat_number`: `$this->obligated_vat_number`
  - `delegate_vat_number`: `$this->delegate_vat_number`
  - `includes_statistical_data`: `$this->includes_statistical_data`
  - `has_annual_flows_above_20_million`: `$this->has_annual_flows_above_20_million`
  - `status`: `$this->status->value`
  - `validated_at`: `$this->validated_at?->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `protocol_number`: `$this->protocol_number`
  - `notes`: `$this->notes`
  - `last_export_file_name`: `$this->last_export_file_name`
  - `last_exported_at`: `$this->last_exported_at?->toIso8601String()`
  - `generation_report`: `$this->generation_report`
  - `sections`: `$this->whenLoaded('lines', fn(): array => collect([1, 2, 3, 4])->map(fn(int $section): array => ['section' => $section, 'count' => $this->lines->where('section', $section)->count(), 'total_eur' => $this->lines->where('section', $section)->sum(static fn($line): int => $section === 2 && $line->sign === '-' ? -(int) $line->amount_eur : (int) $line->amount_eur)])->all())`
  - `lines`: `DeclarationLineResource::collection($this->whenLoaded('lines'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Intrastat\Http\Resources\DeclarationLineResource`**:
    - `id`: `$this->id`
    - `section`: `$this->section`
    - `line_number`: `$this->line_number`
    - `partner_country_code`: `$this->partner_country_code`
    - `partner_vat_number`: `$this->partner_vat_number`
    - `amount_eur`: `$this->amount_eur`
    - `amount_currency`: `$this->amount_currency`
    - `transaction_nature_a`: `$this->transaction_nature_a`
    - `transaction_nature_b`: `$this->transaction_nature_b`
    - `cn8_code`: `$this->cn8_code`
    - `net_mass_kg`: `$this->net_mass_kg`
    - `supplementary_units`: `$this->supplementary_units`
    - `statistical_value_eur`: `$this->statistical_value_eur`
    - `delivery_terms`: `$this->delivery_terms`
    - `transport_mode`: `$this->transport_mode`
    - `goods_country_code`: `$this->goods_country_code`
    - `origin_country_code`: `$this->origin_country_code`
    - `province_code`: `$this->province_code`
    - `invoice_number`: `$this->invoice_number`
    - `invoice_date`: `$this->invoice_date?->toDateString()`
    - `service_code`: `$this->service_code`
    - `supply_mode`: `$this->supply_mode`
    - `payment_method`: `$this->payment_method`
    - `payment_country_code`: `$this->payment_country_code`
    - `corrected_month`: `$this->corrected_month`
    - `corrected_quarter`: `$this->corrected_quarter`
    - `corrected_year`: `$this->corrected_year`
    - `sign`: `$this->sign`
    - `corrected_customs_section`: `$this->corrected_customs_section`
    - `corrected_protocol_year`: `$this->corrected_protocol_year`
    - `corrected_protocol_number`: `$this->corrected_protocol_number`
    - `corrected_line_number`: `$this->corrected_line_number`
    - `is_cancellation`: `$this->is_cancellation`
    - `source_documents`: `$this->source_documents ?? []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', IntrastatDeclaration::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/intrastat/declarations`

- **Route Name**: `api.v1.intrastat.declarations.store`
- **Action**: `Modules\Intrastat\Http\Controllers\DeclarationController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intrastat`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Intrastat\Http\Requests\DeclarationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `flow`: `[$isCreation ? 'required' : 'prohibited', Rule::enum(IntrastatFlow::class)]`
    - `year`: `[$isCreation ? 'required' : 'sometimes', 'integer', 'between:' . PeriodicityRules::FirstSupportedYear . ',2099']`
    - `periodicity`: `[$isCreation ? 'required' : 'sometimes', Rule::enum(Periodicity::class)]`
    - `period`: `[$isCreation ? 'required' : 'sometimes', 'integer', 'between:1,12']`
    - `reference_number`: `['nullable', 'integer', 'between:1,999999', Rule::unique('intrastat_declarations', 'reference_number')->where('tenant_id', app(TenantContext::class)->getTenantId())->ignore($this->route('id'))]`
    - `content_code`: `['sometimes', 'integer', Rule::in(array_keys(IntrastatCodes::ContentCodes))]`
    - `special_case_code`: `['sometimes', 'integer', Rule::in(array_keys(IntrastatCodes::SpecialCaseCodes))]`
    - `obligated_vat_number`: `['nullable', 'regex:/^\d{11}$/']`
    - `delegate_vat_number`: `['nullable', 'regex:/^\d{11}$/']`
    - `includes_statistical_data`: `['sometimes', 'boolean']`
    - `has_annual_flows_above_20_million`: `['sometimes', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Intrastat\Http\Resources\DeclarationResource`
  - `id`: `$this->id`
  - `flow`: `$this->flow->value`
  - `model`: `$this->flow === IntrastatFlow::Sales ? 'INTRA-1' : 'INTRA-2'`
  - `year`: `$this->year`
  - `periodicity`: `$this->periodicity->value`
  - `period`: `$this->period`
  - `reference_number`: `$this->reference_number`
  - `content_code`: `$this->content_code`
  - `special_case_code`: `$this->special_case_code`
  - `obligated_vat_number`: `$this->obligated_vat_number`
  - `delegate_vat_number`: `$this->delegate_vat_number`
  - `includes_statistical_data`: `$this->includes_statistical_data`
  - `has_annual_flows_above_20_million`: `$this->has_annual_flows_above_20_million`
  - `status`: `$this->status->value`
  - `validated_at`: `$this->validated_at?->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `protocol_number`: `$this->protocol_number`
  - `notes`: `$this->notes`
  - `last_export_file_name`: `$this->last_export_file_name`
  - `last_exported_at`: `$this->last_exported_at?->toIso8601String()`
  - `generation_report`: `$this->generation_report`
  - `sections`: `$this->whenLoaded('lines', fn(): array => collect([1, 2, 3, 4])->map(fn(int $section): array => ['section' => $section, 'count' => $this->lines->where('section', $section)->count(), 'total_eur' => $this->lines->where('section', $section)->sum(static fn($line): int => $section === 2 && $line->sign === '-' ? -(int) $line->amount_eur : (int) $line->amount_eur)])->all())`
  - `lines`: `DeclarationLineResource::collection($this->whenLoaded('lines'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Intrastat\Http\Resources\DeclarationLineResource`**:
    - `id`: `$this->id`
    - `section`: `$this->section`
    - `line_number`: `$this->line_number`
    - `partner_country_code`: `$this->partner_country_code`
    - `partner_vat_number`: `$this->partner_vat_number`
    - `amount_eur`: `$this->amount_eur`
    - `amount_currency`: `$this->amount_currency`
    - `transaction_nature_a`: `$this->transaction_nature_a`
    - `transaction_nature_b`: `$this->transaction_nature_b`
    - `cn8_code`: `$this->cn8_code`
    - `net_mass_kg`: `$this->net_mass_kg`
    - `supplementary_units`: `$this->supplementary_units`
    - `statistical_value_eur`: `$this->statistical_value_eur`
    - `delivery_terms`: `$this->delivery_terms`
    - `transport_mode`: `$this->transport_mode`
    - `goods_country_code`: `$this->goods_country_code`
    - `origin_country_code`: `$this->origin_country_code`
    - `province_code`: `$this->province_code`
    - `invoice_number`: `$this->invoice_number`
    - `invoice_date`: `$this->invoice_date?->toDateString()`
    - `service_code`: `$this->service_code`
    - `supply_mode`: `$this->supply_mode`
    - `payment_method`: `$this->payment_method`
    - `payment_country_code`: `$this->payment_country_code`
    - `corrected_month`: `$this->corrected_month`
    - `corrected_quarter`: `$this->corrected_quarter`
    - `corrected_year`: `$this->corrected_year`
    - `sign`: `$this->sign`
    - `corrected_customs_section`: `$this->corrected_customs_section`
    - `corrected_protocol_year`: `$this->corrected_protocol_year`
    - `corrected_protocol_number`: `$this->corrected_protocol_number`
    - `corrected_line_number`: `$this->corrected_line_number`
    - `is_cancellation`: `$this->is_cancellation`
    - `source_documents`: `$this->source_documents ?? []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', IntrastatDeclaration::class`
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/intrastat/declarations/generate`

- **Route Name**: `api.v1.intrastat.declarations.generate`
- **Action**: `Modules\Intrastat\Http\Controllers\DeclarationController@generate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intrastat`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Intrastat\Http\Requests\GenerateDeclarationRequest`
  - **Regole**:
    - `unclassified_as`: `['nullable', Rule::enum(SupplyKind::class)]`
    - `defaults`: `['sometimes', 'array']`
    - `defaults.transaction_nature_a`: `['nullable', 'string', Rule::in([...array_keys(IntrastatCodes::TransactionNatures), ...array_keys(IntrastatCodes::TriangularNatureLetters)])]`
    - `defaults.transaction_nature_b`: `['nullable', 'string', 'size:1', 'regex:/^\d$/']`
    - `defaults.delivery_terms`: `['nullable', 'string', Rule::in(array_keys(IntrastatCodes::DeliveryTermGroups))]`
    - `defaults.transport_mode`: `['nullable', 'string', Rule::in(array_map('strval', array_keys(IntrastatCodes::TransportModes)))]`
    - `defaults.province_code`: `['nullable', 'string', 'regex:/^[A-Z]{2}$/']`
    - `defaults.payment_country_code`: `['nullable', 'string', 'regex:/^[A-Z]{2}$/']`
    - `defaults.service_code`: `['nullable', 'string', 'regex:/^\d{6}$/']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Intrastat\Http\Resources\DeclarationResource`
  - `id`: `$this->id`
  - `flow`: `$this->flow->value`
  - `model`: `$this->flow === IntrastatFlow::Sales ? 'INTRA-1' : 'INTRA-2'`
  - `year`: `$this->year`
  - `periodicity`: `$this->periodicity->value`
  - `period`: `$this->period`
  - `reference_number`: `$this->reference_number`
  - `content_code`: `$this->content_code`
  - `special_case_code`: `$this->special_case_code`
  - `obligated_vat_number`: `$this->obligated_vat_number`
  - `delegate_vat_number`: `$this->delegate_vat_number`
  - `includes_statistical_data`: `$this->includes_statistical_data`
  - `has_annual_flows_above_20_million`: `$this->has_annual_flows_above_20_million`
  - `status`: `$this->status->value`
  - `validated_at`: `$this->validated_at?->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `protocol_number`: `$this->protocol_number`
  - `notes`: `$this->notes`
  - `last_export_file_name`: `$this->last_export_file_name`
  - `last_exported_at`: `$this->last_exported_at?->toIso8601String()`
  - `generation_report`: `$this->generation_report`
  - `sections`: `$this->whenLoaded('lines', fn(): array => collect([1, 2, 3, 4])->map(fn(int $section): array => ['section' => $section, 'count' => $this->lines->where('section', $section)->count(), 'total_eur' => $this->lines->where('section', $section)->sum(static fn($line): int => $section === 2 && $line->sign === '-' ? -(int) $line->amount_eur : (int) $line->amount_eur)])->all())`
  - `lines`: `DeclarationLineResource::collection($this->whenLoaded('lines'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Intrastat\Http\Resources\DeclarationLineResource`**:
    - `id`: `$this->id`
    - `section`: `$this->section`
    - `line_number`: `$this->line_number`
    - `partner_country_code`: `$this->partner_country_code`
    - `partner_vat_number`: `$this->partner_vat_number`
    - `amount_eur`: `$this->amount_eur`
    - `amount_currency`: `$this->amount_currency`
    - `transaction_nature_a`: `$this->transaction_nature_a`
    - `transaction_nature_b`: `$this->transaction_nature_b`
    - `cn8_code`: `$this->cn8_code`
    - `net_mass_kg`: `$this->net_mass_kg`
    - `supplementary_units`: `$this->supplementary_units`
    - `statistical_value_eur`: `$this->statistical_value_eur`
    - `delivery_terms`: `$this->delivery_terms`
    - `transport_mode`: `$this->transport_mode`
    - `goods_country_code`: `$this->goods_country_code`
    - `origin_country_code`: `$this->origin_country_code`
    - `province_code`: `$this->province_code`
    - `invoice_number`: `$this->invoice_number`
    - `invoice_date`: `$this->invoice_date?->toDateString()`
    - `service_code`: `$this->service_code`
    - `supply_mode`: `$this->supply_mode`
    - `payment_method`: `$this->payment_method`
    - `payment_country_code`: `$this->payment_country_code`
    - `corrected_month`: `$this->corrected_month`
    - `corrected_quarter`: `$this->corrected_quarter`
    - `corrected_year`: `$this->corrected_year`
    - `sign`: `$this->sign`
    - `corrected_customs_section`: `$this->corrected_customs_section`
    - `corrected_protocol_year`: `$this->corrected_protocol_year`
    - `corrected_protocol_number`: `$this->corrected_protocol_number`
    - `corrected_line_number`: `$this->corrected_line_number`
    - `is_cancellation`: `$this->is_cancellation`
    - `source_documents`: `$this->source_documents ?? []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', IntrastatDeclaration::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/intrastat/declarations/{id}`

- **Route Name**: `api.v1.intrastat.declarations.show`
- **Action**: `Modules\Intrastat\Http\Controllers\DeclarationController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intrastat`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Intrastat\Http\Resources\DeclarationResource`
  - `id`: `$this->id`
  - `flow`: `$this->flow->value`
  - `model`: `$this->flow === IntrastatFlow::Sales ? 'INTRA-1' : 'INTRA-2'`
  - `year`: `$this->year`
  - `periodicity`: `$this->periodicity->value`
  - `period`: `$this->period`
  - `reference_number`: `$this->reference_number`
  - `content_code`: `$this->content_code`
  - `special_case_code`: `$this->special_case_code`
  - `obligated_vat_number`: `$this->obligated_vat_number`
  - `delegate_vat_number`: `$this->delegate_vat_number`
  - `includes_statistical_data`: `$this->includes_statistical_data`
  - `has_annual_flows_above_20_million`: `$this->has_annual_flows_above_20_million`
  - `status`: `$this->status->value`
  - `validated_at`: `$this->validated_at?->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `protocol_number`: `$this->protocol_number`
  - `notes`: `$this->notes`
  - `last_export_file_name`: `$this->last_export_file_name`
  - `last_exported_at`: `$this->last_exported_at?->toIso8601String()`
  - `generation_report`: `$this->generation_report`
  - `sections`: `$this->whenLoaded('lines', fn(): array => collect([1, 2, 3, 4])->map(fn(int $section): array => ['section' => $section, 'count' => $this->lines->where('section', $section)->count(), 'total_eur' => $this->lines->where('section', $section)->sum(static fn($line): int => $section === 2 && $line->sign === '-' ? -(int) $line->amount_eur : (int) $line->amount_eur)])->all())`
  - `lines`: `DeclarationLineResource::collection($this->whenLoaded('lines'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Intrastat\Http\Resources\DeclarationLineResource`**:
    - `id`: `$this->id`
    - `section`: `$this->section`
    - `line_number`: `$this->line_number`
    - `partner_country_code`: `$this->partner_country_code`
    - `partner_vat_number`: `$this->partner_vat_number`
    - `amount_eur`: `$this->amount_eur`
    - `amount_currency`: `$this->amount_currency`
    - `transaction_nature_a`: `$this->transaction_nature_a`
    - `transaction_nature_b`: `$this->transaction_nature_b`
    - `cn8_code`: `$this->cn8_code`
    - `net_mass_kg`: `$this->net_mass_kg`
    - `supplementary_units`: `$this->supplementary_units`
    - `statistical_value_eur`: `$this->statistical_value_eur`
    - `delivery_terms`: `$this->delivery_terms`
    - `transport_mode`: `$this->transport_mode`
    - `goods_country_code`: `$this->goods_country_code`
    - `origin_country_code`: `$this->origin_country_code`
    - `province_code`: `$this->province_code`
    - `invoice_number`: `$this->invoice_number`
    - `invoice_date`: `$this->invoice_date?->toDateString()`
    - `service_code`: `$this->service_code`
    - `supply_mode`: `$this->supply_mode`
    - `payment_method`: `$this->payment_method`
    - `payment_country_code`: `$this->payment_country_code`
    - `corrected_month`: `$this->corrected_month`
    - `corrected_quarter`: `$this->corrected_quarter`
    - `corrected_year`: `$this->corrected_year`
    - `sign`: `$this->sign`
    - `corrected_customs_section`: `$this->corrected_customs_section`
    - `corrected_protocol_year`: `$this->corrected_protocol_year`
    - `corrected_protocol_number`: `$this->corrected_protocol_number`
    - `corrected_line_number`: `$this->corrected_line_number`
    - `is_cancellation`: `$this->is_cancellation`
    - `source_documents`: `$this->source_documents ?? []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $declaration`
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/intrastat/declarations/{id}`

- **Route Name**: `api.v1.intrastat.declarations.update`
- **Action**: `Modules\Intrastat\Http\Controllers\DeclarationController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intrastat`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Intrastat\Http\Requests\DeclarationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `flow`: `[$isCreation ? 'required' : 'prohibited', Rule::enum(IntrastatFlow::class)]`
    - `year`: `[$isCreation ? 'required' : 'sometimes', 'integer', 'between:' . PeriodicityRules::FirstSupportedYear . ',2099']`
    - `periodicity`: `[$isCreation ? 'required' : 'sometimes', Rule::enum(Periodicity::class)]`
    - `period`: `[$isCreation ? 'required' : 'sometimes', 'integer', 'between:1,12']`
    - `reference_number`: `['nullable', 'integer', 'between:1,999999', Rule::unique('intrastat_declarations', 'reference_number')->where('tenant_id', app(TenantContext::class)->getTenantId())->ignore($this->route('id'))]`
    - `content_code`: `['sometimes', 'integer', Rule::in(array_keys(IntrastatCodes::ContentCodes))]`
    - `special_case_code`: `['sometimes', 'integer', Rule::in(array_keys(IntrastatCodes::SpecialCaseCodes))]`
    - `obligated_vat_number`: `['nullable', 'regex:/^\d{11}$/']`
    - `delegate_vat_number`: `['nullable', 'regex:/^\d{11}$/']`
    - `includes_statistical_data`: `['sometimes', 'boolean']`
    - `has_annual_flows_above_20_million`: `['sometimes', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Intrastat\Http\Resources\DeclarationResource`
  - `id`: `$this->id`
  - `flow`: `$this->flow->value`
  - `model`: `$this->flow === IntrastatFlow::Sales ? 'INTRA-1' : 'INTRA-2'`
  - `year`: `$this->year`
  - `periodicity`: `$this->periodicity->value`
  - `period`: `$this->period`
  - `reference_number`: `$this->reference_number`
  - `content_code`: `$this->content_code`
  - `special_case_code`: `$this->special_case_code`
  - `obligated_vat_number`: `$this->obligated_vat_number`
  - `delegate_vat_number`: `$this->delegate_vat_number`
  - `includes_statistical_data`: `$this->includes_statistical_data`
  - `has_annual_flows_above_20_million`: `$this->has_annual_flows_above_20_million`
  - `status`: `$this->status->value`
  - `validated_at`: `$this->validated_at?->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `protocol_number`: `$this->protocol_number`
  - `notes`: `$this->notes`
  - `last_export_file_name`: `$this->last_export_file_name`
  - `last_exported_at`: `$this->last_exported_at?->toIso8601String()`
  - `generation_report`: `$this->generation_report`
  - `sections`: `$this->whenLoaded('lines', fn(): array => collect([1, 2, 3, 4])->map(fn(int $section): array => ['section' => $section, 'count' => $this->lines->where('section', $section)->count(), 'total_eur' => $this->lines->where('section', $section)->sum(static fn($line): int => $section === 2 && $line->sign === '-' ? -(int) $line->amount_eur : (int) $line->amount_eur)])->all())`
  - `lines`: `DeclarationLineResource::collection($this->whenLoaded('lines'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Intrastat\Http\Resources\DeclarationLineResource`**:
    - `id`: `$this->id`
    - `section`: `$this->section`
    - `line_number`: `$this->line_number`
    - `partner_country_code`: `$this->partner_country_code`
    - `partner_vat_number`: `$this->partner_vat_number`
    - `amount_eur`: `$this->amount_eur`
    - `amount_currency`: `$this->amount_currency`
    - `transaction_nature_a`: `$this->transaction_nature_a`
    - `transaction_nature_b`: `$this->transaction_nature_b`
    - `cn8_code`: `$this->cn8_code`
    - `net_mass_kg`: `$this->net_mass_kg`
    - `supplementary_units`: `$this->supplementary_units`
    - `statistical_value_eur`: `$this->statistical_value_eur`
    - `delivery_terms`: `$this->delivery_terms`
    - `transport_mode`: `$this->transport_mode`
    - `goods_country_code`: `$this->goods_country_code`
    - `origin_country_code`: `$this->origin_country_code`
    - `province_code`: `$this->province_code`
    - `invoice_number`: `$this->invoice_number`
    - `invoice_date`: `$this->invoice_date?->toDateString()`
    - `service_code`: `$this->service_code`
    - `supply_mode`: `$this->supply_mode`
    - `payment_method`: `$this->payment_method`
    - `payment_country_code`: `$this->payment_country_code`
    - `corrected_month`: `$this->corrected_month`
    - `corrected_quarter`: `$this->corrected_quarter`
    - `corrected_year`: `$this->corrected_year`
    - `sign`: `$this->sign`
    - `corrected_customs_section`: `$this->corrected_customs_section`
    - `corrected_protocol_year`: `$this->corrected_protocol_year`
    - `corrected_protocol_number`: `$this->corrected_protocol_number`
    - `corrected_line_number`: `$this->corrected_line_number`
    - `is_cancellation`: `$this->is_cancellation`
    - `source_documents`: `$this->source_documents ?? []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $declaration`
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$declaration->status->isEditable())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/intrastat/declarations/{id}`

- **Route Name**: `api.v1.intrastat.declarations.destroy`
- **Action**: `Modules\Intrastat\Http\Controllers\DeclarationController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intrastat`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $declaration`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$declaration->status->isEditable())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/intrastat/declarations/{id}/lines`

- **Route Name**: `api.v1.intrastat.lines.store`
- **Action**: `Modules\Intrastat\Http\Controllers\DeclarationLineController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intrastat`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Intrastat\Http\Requests\DeclarationLineRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `section`: `[$this->isMethod('post') ? 'required' : 'prohibited', 'integer', 'between:1,4']`
    - `partner_country_code`: `$country`
    - `partner_vat_number`: `['nullable', 'string', 'regex:/^[A-Z0-9]{1,12}$/']`
    - `amount_eur`: `['nullable', 'integer', 'min:0', 'max:9999999999999']`
    - `amount_currency`: `['nullable', 'integer', 'min:0', 'max:9999999999999']`
    - `transaction_nature_a`: `['nullable', 'string', Rule::in([...array_keys(IntrastatCodes::TransactionNatures), ...array_keys(IntrastatCodes::TriangularNatureLetters)])]`
    - `transaction_nature_b`: `['nullable', 'string', 'regex:/^\d$/']`
    - `cn8_code`: `['nullable', 'string', 'regex:/^\d{8}$/']`
    - `net_mass_kg`: `['nullable', 'integer', 'min:0', 'max:9999999999']`
    - `supplementary_units`: `['nullable', 'integer', 'min:0', 'max:9999999999']`
    - `statistical_value_eur`: `['nullable', 'integer', 'min:0', 'max:9999999999999']`
    - `delivery_terms`: `['nullable', 'string', Rule::in(array_keys(IntrastatCodes::DeliveryTermGroups))]`
    - `transport_mode`: `['nullable', 'string', Rule::in(array_map('strval', array_keys(IntrastatCodes::TransportModes)))]`
    - `goods_country_code`: `$country`
    - `origin_country_code`: `$country`
    - `province_code`: `$country`
    - `invoice_number`: `['nullable', 'string', 'max:15', 'regex:/^[\x20-\x7E]+$/']`
    - `invoice_date`: `['nullable', 'date']`
    - `service_code`: `['nullable', 'string', 'regex:/^\d{6}$/']`
    - `supply_mode`: `['nullable', 'string', Rule::in(array_keys(IntrastatCodes::SupplyModes))]`
    - `payment_method`: `['nullable', 'string', Rule::in(array_keys(IntrastatCodes::PaymentMethods))]`
    - `payment_country_code`: `$country`
    - `corrected_month`: `['nullable', 'integer', 'between:0,12']`
    - `corrected_quarter`: `['nullable', 'integer', 'between:0,4']`
    - `corrected_year`: `['nullable', 'integer', 'between:2000,2099']`
    - `sign`: `['nullable', 'string', Rule::in(['+', '-'])]`
    - `corrected_customs_section`: `['nullable', 'string', 'regex:/^\d{1,6}$/']`
    - `corrected_protocol_year`: `['nullable', 'integer', 'between:2000,2099']`
    - `corrected_protocol_number`: `['nullable', 'string', 'regex:/^\d{1,6}$/']`
    - `corrected_line_number`: `['nullable', 'integer', 'between:1,99999']`
    - `is_cancellation`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Intrastat\Http\Resources\DeclarationLineResource`
  - `id`: `$this->id`
  - `section`: `$this->section`
  - `line_number`: `$this->line_number`
  - `partner_country_code`: `$this->partner_country_code`
  - `partner_vat_number`: `$this->partner_vat_number`
  - `amount_eur`: `$this->amount_eur`
  - `amount_currency`: `$this->amount_currency`
  - `transaction_nature_a`: `$this->transaction_nature_a`
  - `transaction_nature_b`: `$this->transaction_nature_b`
  - `cn8_code`: `$this->cn8_code`
  - `net_mass_kg`: `$this->net_mass_kg`
  - `supplementary_units`: `$this->supplementary_units`
  - `statistical_value_eur`: `$this->statistical_value_eur`
  - `delivery_terms`: `$this->delivery_terms`
  - `transport_mode`: `$this->transport_mode`
  - `goods_country_code`: `$this->goods_country_code`
  - `origin_country_code`: `$this->origin_country_code`
  - `province_code`: `$this->province_code`
  - `invoice_number`: `$this->invoice_number`
  - `invoice_date`: `$this->invoice_date?->toDateString()`
  - `service_code`: `$this->service_code`
  - `supply_mode`: `$this->supply_mode`
  - `payment_method`: `$this->payment_method`
  - `payment_country_code`: `$this->payment_country_code`
  - `corrected_month`: `$this->corrected_month`
  - `corrected_quarter`: `$this->corrected_quarter`
  - `corrected_year`: `$this->corrected_year`
  - `sign`: `$this->sign`
  - `corrected_customs_section`: `$this->corrected_customs_section`
  - `corrected_protocol_year`: `$this->corrected_protocol_year`
  - `corrected_protocol_number`: `$this->corrected_protocol_number`
  - `corrected_line_number`: `$this->corrected_line_number`
  - `is_cancellation`: `$this->is_cancellation`
  - `source_documents`: `$this->source_documents ?? []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: Sì (`DB::transaction`)
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($declaration instanceof JsonResponse)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/intrastat/declarations/{id}/lines/{lineId}`

- **Route Name**: `api.v1.intrastat.lines.update`
- **Action**: `Modules\Intrastat\Http\Controllers\DeclarationLineController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intrastat`

#### Parametri di Route e Query String
- **Route Params**: `id`, `lineId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Intrastat\Http\Requests\DeclarationLineRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `section`: `[$this->isMethod('post') ? 'required' : 'prohibited', 'integer', 'between:1,4']`
    - `partner_country_code`: `$country`
    - `partner_vat_number`: `['nullable', 'string', 'regex:/^[A-Z0-9]{1,12}$/']`
    - `amount_eur`: `['nullable', 'integer', 'min:0', 'max:9999999999999']`
    - `amount_currency`: `['nullable', 'integer', 'min:0', 'max:9999999999999']`
    - `transaction_nature_a`: `['nullable', 'string', Rule::in([...array_keys(IntrastatCodes::TransactionNatures), ...array_keys(IntrastatCodes::TriangularNatureLetters)])]`
    - `transaction_nature_b`: `['nullable', 'string', 'regex:/^\d$/']`
    - `cn8_code`: `['nullable', 'string', 'regex:/^\d{8}$/']`
    - `net_mass_kg`: `['nullable', 'integer', 'min:0', 'max:9999999999']`
    - `supplementary_units`: `['nullable', 'integer', 'min:0', 'max:9999999999']`
    - `statistical_value_eur`: `['nullable', 'integer', 'min:0', 'max:9999999999999']`
    - `delivery_terms`: `['nullable', 'string', Rule::in(array_keys(IntrastatCodes::DeliveryTermGroups))]`
    - `transport_mode`: `['nullable', 'string', Rule::in(array_map('strval', array_keys(IntrastatCodes::TransportModes)))]`
    - `goods_country_code`: `$country`
    - `origin_country_code`: `$country`
    - `province_code`: `$country`
    - `invoice_number`: `['nullable', 'string', 'max:15', 'regex:/^[\x20-\x7E]+$/']`
    - `invoice_date`: `['nullable', 'date']`
    - `service_code`: `['nullable', 'string', 'regex:/^\d{6}$/']`
    - `supply_mode`: `['nullable', 'string', Rule::in(array_keys(IntrastatCodes::SupplyModes))]`
    - `payment_method`: `['nullable', 'string', Rule::in(array_keys(IntrastatCodes::PaymentMethods))]`
    - `payment_country_code`: `$country`
    - `corrected_month`: `['nullable', 'integer', 'between:0,12']`
    - `corrected_quarter`: `['nullable', 'integer', 'between:0,4']`
    - `corrected_year`: `['nullable', 'integer', 'between:2000,2099']`
    - `sign`: `['nullable', 'string', Rule::in(['+', '-'])]`
    - `corrected_customs_section`: `['nullable', 'string', 'regex:/^\d{1,6}$/']`
    - `corrected_protocol_year`: `['nullable', 'integer', 'between:2000,2099']`
    - `corrected_protocol_number`: `['nullable', 'string', 'regex:/^\d{1,6}$/']`
    - `corrected_line_number`: `['nullable', 'integer', 'between:1,99999']`
    - `is_cancellation`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Intrastat\Http\Resources\DeclarationLineResource`
  - `id`: `$this->id`
  - `section`: `$this->section`
  - `line_number`: `$this->line_number`
  - `partner_country_code`: `$this->partner_country_code`
  - `partner_vat_number`: `$this->partner_vat_number`
  - `amount_eur`: `$this->amount_eur`
  - `amount_currency`: `$this->amount_currency`
  - `transaction_nature_a`: `$this->transaction_nature_a`
  - `transaction_nature_b`: `$this->transaction_nature_b`
  - `cn8_code`: `$this->cn8_code`
  - `net_mass_kg`: `$this->net_mass_kg`
  - `supplementary_units`: `$this->supplementary_units`
  - `statistical_value_eur`: `$this->statistical_value_eur`
  - `delivery_terms`: `$this->delivery_terms`
  - `transport_mode`: `$this->transport_mode`
  - `goods_country_code`: `$this->goods_country_code`
  - `origin_country_code`: `$this->origin_country_code`
  - `province_code`: `$this->province_code`
  - `invoice_number`: `$this->invoice_number`
  - `invoice_date`: `$this->invoice_date?->toDateString()`
  - `service_code`: `$this->service_code`
  - `supply_mode`: `$this->supply_mode`
  - `payment_method`: `$this->payment_method`
  - `payment_country_code`: `$this->payment_country_code`
  - `corrected_month`: `$this->corrected_month`
  - `corrected_quarter`: `$this->corrected_quarter`
  - `corrected_year`: `$this->corrected_year`
  - `sign`: `$this->sign`
  - `corrected_customs_section`: `$this->corrected_customs_section`
  - `corrected_protocol_year`: `$this->corrected_protocol_year`
  - `corrected_protocol_number`: `$this->corrected_protocol_number`
  - `corrected_line_number`: `$this->corrected_line_number`
  - `is_cancellation`: `$this->is_cancellation`
  - `source_documents`: `$this->source_documents ?? []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($declaration instanceof JsonResponse)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/intrastat/declarations/{id}/lines/{lineId}`

- **Route Name**: `api.v1.intrastat.lines.destroy`
- **Action**: `Modules\Intrastat\Http\Controllers\DeclarationLineController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intrastat`

#### Parametri di Route e Query String
- **Route Params**: `id`, `lineId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: Sì (`DB::transaction`)
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($declaration instanceof JsonResponse)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/intrastat/declarations/{id}/submit`

- **Route Name**: `api.v1.intrastat.declarations.submit`
- **Action**: `Modules\Intrastat\Http\Controllers\DeclarationController@submit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intrastat`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Intrastat\Http\Requests\SubmitDeclarationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `protocol_number`: `['required', 'string', 'max:30']`
    - `submitted_at`: `['nullable', 'date', 'before_or_equal:now']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Intrastat\Http\Resources\DeclarationResource`
  - `id`: `$this->id`
  - `flow`: `$this->flow->value`
  - `model`: `$this->flow === IntrastatFlow::Sales ? 'INTRA-1' : 'INTRA-2'`
  - `year`: `$this->year`
  - `periodicity`: `$this->periodicity->value`
  - `period`: `$this->period`
  - `reference_number`: `$this->reference_number`
  - `content_code`: `$this->content_code`
  - `special_case_code`: `$this->special_case_code`
  - `obligated_vat_number`: `$this->obligated_vat_number`
  - `delegate_vat_number`: `$this->delegate_vat_number`
  - `includes_statistical_data`: `$this->includes_statistical_data`
  - `has_annual_flows_above_20_million`: `$this->has_annual_flows_above_20_million`
  - `status`: `$this->status->value`
  - `validated_at`: `$this->validated_at?->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `protocol_number`: `$this->protocol_number`
  - `notes`: `$this->notes`
  - `last_export_file_name`: `$this->last_export_file_name`
  - `last_exported_at`: `$this->last_exported_at?->toIso8601String()`
  - `generation_report`: `$this->generation_report`
  - `sections`: `$this->whenLoaded('lines', fn(): array => collect([1, 2, 3, 4])->map(fn(int $section): array => ['section' => $section, 'count' => $this->lines->where('section', $section)->count(), 'total_eur' => $this->lines->where('section', $section)->sum(static fn($line): int => $section === 2 && $line->sign === '-' ? -(int) $line->amount_eur : (int) $line->amount_eur)])->all())`
  - `lines`: `DeclarationLineResource::collection($this->whenLoaded('lines'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Intrastat\Http\Resources\DeclarationLineResource`**:
    - `id`: `$this->id`
    - `section`: `$this->section`
    - `line_number`: `$this->line_number`
    - `partner_country_code`: `$this->partner_country_code`
    - `partner_vat_number`: `$this->partner_vat_number`
    - `amount_eur`: `$this->amount_eur`
    - `amount_currency`: `$this->amount_currency`
    - `transaction_nature_a`: `$this->transaction_nature_a`
    - `transaction_nature_b`: `$this->transaction_nature_b`
    - `cn8_code`: `$this->cn8_code`
    - `net_mass_kg`: `$this->net_mass_kg`
    - `supplementary_units`: `$this->supplementary_units`
    - `statistical_value_eur`: `$this->statistical_value_eur`
    - `delivery_terms`: `$this->delivery_terms`
    - `transport_mode`: `$this->transport_mode`
    - `goods_country_code`: `$this->goods_country_code`
    - `origin_country_code`: `$this->origin_country_code`
    - `province_code`: `$this->province_code`
    - `invoice_number`: `$this->invoice_number`
    - `invoice_date`: `$this->invoice_date?->toDateString()`
    - `service_code`: `$this->service_code`
    - `supply_mode`: `$this->supply_mode`
    - `payment_method`: `$this->payment_method`
    - `payment_country_code`: `$this->payment_country_code`
    - `corrected_month`: `$this->corrected_month`
    - `corrected_quarter`: `$this->corrected_quarter`
    - `corrected_year`: `$this->corrected_year`
    - `sign`: `$this->sign`
    - `corrected_customs_section`: `$this->corrected_customs_section`
    - `corrected_protocol_year`: `$this->corrected_protocol_year`
    - `corrected_protocol_number`: `$this->corrected_protocol_number`
    - `corrected_line_number`: `$this->corrected_line_number`
    - `is_cancellation`: `$this->is_cancellation`
    - `source_documents`: `$this->source_documents ?? []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $declaration`
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($declaration->status !== DeclarationStatus::Validated)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/intrastat/declarations/{id}/transmissions`

- **Route Name**: `api.v1.intrastat.declarations.transmissions`
- **Action**: `Modules\Intrastat\Http\Controllers\TransmissionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intrastat`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Intrastat\Http\Resources\TransmissionResource`
  - `id`: `(string) $this->id`
  - `declaration_id`: `$this->declaration_id`
  - `channel`: `$this->channel`
  - `file_name`: `$this->file_name`
  - `content_sha256`: `$this->content_sha256`
  - `status`: `$this->status`
  - `protocol_number`: `$this->protocol_number`
  - `detail`: `$this->detail`
  - `attempted_at`: `$this->attempted_at->toIso8601String()`
  - `attempted_by`: `$this->attempted_by`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $declaration`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/intrastat/declarations/{id}/transmit`

- **Route Name**: `api.v1.intrastat.declarations.transmit`
- **Action**: `Modules\Intrastat\Http\Controllers\TransmissionController@transmit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intrastat`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Intrastat\Http\Requests\TransmitDeclarationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `file_channel`: `['required', 'in:entratel,customs']`
    - `user_code`: `['required_if:file_channel,customs', 'nullable', 'string', 'regex:/^[A-Za-z0-9]{4}$/']`
    - `customs_section_code`: `['required', 'string', 'regex:/^\d{1,6}$/']`
    - `sender_code`: `['nullable', 'string', 'max:16', 'regex:/^[A-Za-z0-9]+$/']`
    - `site_progressive`: `['required_if:file_channel,customs', 'nullable', 'integer', 'between:1,999']`
    - `transmission_date`: `['nullable', 'date']`
    - `sequence`: `['nullable', 'string', 'regex:/^[A-Za-z0-9]{2}$/']`
    - `transmission_channel`: `['nullable', Rule::in(TransmissionChannelManager::Channels)]`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Intrastat\Http\Resources\TransmissionResource`
  - `id`: `(string) $this->id`
  - `declaration_id`: `$this->declaration_id`
  - `channel`: `$this->channel`
  - `file_name`: `$this->file_name`
  - `content_sha256`: `$this->content_sha256`
  - `status`: `$this->status`
  - `protocol_number`: `$this->protocol_number`
  - `detail`: `$this->detail`
  - `attempted_at`: `$this->attempted_at->toIso8601String()`
  - `attempted_by`: `$this->attempted_by`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $declaration`
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (IntrastatTransmissionException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/intrastat/declarations/{id}/validate`

- **Route Name**: `api.v1.intrastat.declarations.validate`
- **Action**: `Modules\Intrastat\Http\Controllers\DeclarationController@check`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intrastat`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Intrastat\Http\Resources\DeclarationResource`
  - `id`: `$this->id`
  - `flow`: `$this->flow->value`
  - `model`: `$this->flow === IntrastatFlow::Sales ? 'INTRA-1' : 'INTRA-2'`
  - `year`: `$this->year`
  - `periodicity`: `$this->periodicity->value`
  - `period`: `$this->period`
  - `reference_number`: `$this->reference_number`
  - `content_code`: `$this->content_code`
  - `special_case_code`: `$this->special_case_code`
  - `obligated_vat_number`: `$this->obligated_vat_number`
  - `delegate_vat_number`: `$this->delegate_vat_number`
  - `includes_statistical_data`: `$this->includes_statistical_data`
  - `has_annual_flows_above_20_million`: `$this->has_annual_flows_above_20_million`
  - `status`: `$this->status->value`
  - `validated_at`: `$this->validated_at?->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `protocol_number`: `$this->protocol_number`
  - `notes`: `$this->notes`
  - `last_export_file_name`: `$this->last_export_file_name`
  - `last_exported_at`: `$this->last_exported_at?->toIso8601String()`
  - `generation_report`: `$this->generation_report`
  - `sections`: `$this->whenLoaded('lines', fn(): array => collect([1, 2, 3, 4])->map(fn(int $section): array => ['section' => $section, 'count' => $this->lines->where('section', $section)->count(), 'total_eur' => $this->lines->where('section', $section)->sum(static fn($line): int => $section === 2 && $line->sign === '-' ? -(int) $line->amount_eur : (int) $line->amount_eur)])->all())`
  - `lines`: `DeclarationLineResource::collection($this->whenLoaded('lines'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Intrastat\Http\Resources\DeclarationLineResource`**:
    - `id`: `$this->id`
    - `section`: `$this->section`
    - `line_number`: `$this->line_number`
    - `partner_country_code`: `$this->partner_country_code`
    - `partner_vat_number`: `$this->partner_vat_number`
    - `amount_eur`: `$this->amount_eur`
    - `amount_currency`: `$this->amount_currency`
    - `transaction_nature_a`: `$this->transaction_nature_a`
    - `transaction_nature_b`: `$this->transaction_nature_b`
    - `cn8_code`: `$this->cn8_code`
    - `net_mass_kg`: `$this->net_mass_kg`
    - `supplementary_units`: `$this->supplementary_units`
    - `statistical_value_eur`: `$this->statistical_value_eur`
    - `delivery_terms`: `$this->delivery_terms`
    - `transport_mode`: `$this->transport_mode`
    - `goods_country_code`: `$this->goods_country_code`
    - `origin_country_code`: `$this->origin_country_code`
    - `province_code`: `$this->province_code`
    - `invoice_number`: `$this->invoice_number`
    - `invoice_date`: `$this->invoice_date?->toDateString()`
    - `service_code`: `$this->service_code`
    - `supply_mode`: `$this->supply_mode`
    - `payment_method`: `$this->payment_method`
    - `payment_country_code`: `$this->payment_country_code`
    - `corrected_month`: `$this->corrected_month`
    - `corrected_quarter`: `$this->corrected_quarter`
    - `corrected_year`: `$this->corrected_year`
    - `sign`: `$this->sign`
    - `corrected_customs_section`: `$this->corrected_customs_section`
    - `corrected_protocol_year`: `$this->corrected_protocol_year`
    - `corrected_protocol_number`: `$this->corrected_protocol_number`
    - `corrected_line_number`: `$this->corrected_line_number`
    - `is_cancellation`: `$this->is_cancellation`
    - `source_documents`: `$this->source_documents ?? []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $declaration`
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$declaration->status->isEditable())`
  - Branch: `if ($errors !== [])`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/intrastat/exports`

- **Route Name**: `api.v1.intrastat.exports.store`
- **Action**: `Modules\Intrastat\Http\Controllers\ExportController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intrastat`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Intrastat\Http\Requests\ExportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `declaration_ids`: `['required', 'array', 'min:1', 'max:1000']`
    - `declaration_ids.*`: `['uuid', 'distinct', $this->tenantOwns('intrastat_declarations')]`
    - `channel`: `['required', 'in:entratel,customs']`
    - `user_code`: `['required_if:channel,customs', 'nullable', 'string', 'regex:/^[A-Za-z0-9]{4}$/']`
    - `customs_section_code`: `['required', 'string', 'regex:/^\d{1,6}$/']`
    - `sender_code`: `['nullable', 'string', 'max:16', 'regex:/^[A-Za-z0-9]+$/']`
    - `site_progressive`: `['required_if:channel,customs', 'nullable', 'integer', 'between:1,999']`
    - `transmission_date`: `['nullable', 'date']`
    - `sequence`: `['nullable', 'string', 'regex:/^[A-Za-z0-9]{2}$/']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $declaration`
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($declaration->status === DeclarationStatus::Draft)`
  - Branch: `if ($errors !== [])`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/intrastat/periodicity`

- **Route Name**: `api.v1.intrastat.periodicity`
- **Action**: `Modules\Intrastat\Http\Controllers\PeriodicityController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intrastat`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Intrastat\Http\Requests\PeriodicityRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['required', 'integer', 'between:' . PeriodicityRules::FirstSupportedYear . ',2099']`
    - `quarter`: `['required', 'integer', 'between:1,4']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($advisor->advise((int) $request->validated('year'), (int) $request->validated('quarter')), 'Periodicity advice')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', IntrastatDeclaration::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/intrastat/product-profiles`

- **Route Name**: `api.v1.intrastat.product-profiles.index`
- **Action**: `Modules\Intrastat\Http\Controllers\ProductProfileController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intrastat`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Intrastat\Http\Resources\ProductProfileResource`
  - `id`: `$this->id`
  - `product_id`: `$this->product_id`
  - `product_name`: `$this->whenLoaded('product', fn(): ?string => $this->product?->name)`
  - `supply_kind`: `$this->supply_kind->value`
  - `cn8_code`: `$this->cn8_code`
  - `net_mass_kg`: `$this->net_mass_kg`
  - `supplementary_units_per_unit`: `$this->supplementary_units_per_unit`
  - `service_code`: `$this->service_code`
  - `origin_country_code`: `$this->origin_country_code`
  - `origin_province_code`: `$this->origin_province_code`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', IntrastatProductProfile::class`
- **Eager Loading (`with`/`load`)**: `'product'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/intrastat/product-profiles/{productId}`

- **Route Name**: `api.v1.intrastat.product-profiles.upsert`
- **Action**: `Modules\Intrastat\Http\Controllers\ProductProfileController@upsert`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intrastat`

#### Parametri di Route e Query String
- **Route Params**: `productId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Intrastat\Http\Requests\ProductProfileRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `supply_kind`: `['required', Rule::enum(SupplyKind::class)]`
    - `cn8_code`: `['nullable', 'string', 'regex:/^\d{8}$/']`
    - `net_mass_kg`: `['nullable', 'numeric', 'min:0', 'max:9999999999']`
    - `supplementary_units_per_unit`: `['nullable', 'numeric', 'min:0', 'max:9999999999']`
    - `service_code`: `['nullable', 'string', 'regex:/^\d{6}$/']`
    - `origin_country_code`: `['nullable', 'string', 'regex:/^[A-Z]{2}$/']`
    - `origin_province_code`: `['nullable', 'string', 'regex:/^[A-Z]{2}$/']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Intrastat\Http\Resources\ProductProfileResource`
  - `id`: `$this->id`
  - `product_id`: `$this->product_id`
  - `product_name`: `$this->whenLoaded('product', fn(): ?string => $this->product?->name)`
  - `supply_kind`: `$this->supply_kind->value`
  - `cn8_code`: `$this->cn8_code`
  - `net_mass_kg`: `$this->net_mass_kg`
  - `supplementary_units_per_unit`: `$this->supplementary_units_per_unit`
  - `service_code`: `$this->service_code`
  - `origin_country_code`: `$this->origin_country_code`
  - `origin_province_code`: `$this->origin_province_code`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `$profile->exists ? 'update' : 'create', $profile->exists ? $profile : IntrastatProductProfile::class`
- **Eager Loading (`with`/`load`)**: `'product'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/intrastat/product-profiles/{productId}`

- **Route Name**: `api.v1.intrastat.product-profiles.destroy`
- **Action**: `Modules\Intrastat\Http\Controllers\ProductProfileController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intrastat`

#### Parametri di Route e Query String
- **Route Params**: `productId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $profile`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

