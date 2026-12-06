# Modulo: OLIVE MILL AND GRAIN MILL

Totale endpoint: **31**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/olive-mill/mill-byproducts` | `olive-mill.byproducts.index` | `Modules\OliveMillAndGrainMill\Http\Controllers\ByproductController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill` |
| `POST` | `/api/v1/olive-mill/mill-byproducts` | `olive-mill.byproducts.store` | `Modules\OliveMillAndGrainMill\Http\Controllers\ByproductController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill` |
| `GET|HEAD` | `/api/v1/olive-mill/mill-dashboard/stats` | `olive-mill.dashboard.stats` | `Modules\OliveMillAndGrainMill\Http\Controllers\OverviewController@stats` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill` |
| `GET|HEAD` | `/api/v1/olive-mill/milling-cycles` | `olive-mill.cycles.index` | `Modules\OliveMillAndGrainMill\Http\Controllers\MillingController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill` |
| `POST` | `/api/v1/olive-mill/milling-cycles` | `olive-mill.cycles.store` | `Modules\OliveMillAndGrainMill\Http\Controllers\MillingController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill` |
| `GET|HEAD` | `/api/v1/olive-mill/milling-cycles/{id}` | `olive-mill.cycles.show` | `Modules\OliveMillAndGrainMill\Http\Controllers\MillingController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill` |
| `POST` | `/api/v1/olive-mill/milling-cycles/{id}/complete` | `olive-mill.cycles.complete` | `Modules\OliveMillAndGrainMill\Http\Controllers\MillingController@complete` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill` |
| `POST` | `/api/v1/olive-mill/milling-cycles/{id}/preview-settlement` | `olive-mill.settlements.preview` | `Modules\OliveMillAndGrainMill\Http\Controllers\SettlementController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill,read` |
| `POST` | `/api/v1/olive-mill/milling-cycles/{id}/settle` | `olive-mill.settlements.settle` | `Modules\OliveMillAndGrainMill\Http\Controllers\SettlementController@settle` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill` |
| `GET|HEAD` | `/api/v1/olive-mill/milling-schedule` | `olive-mill.schedule` | `Modules\OliveMillAndGrainMill\Http\Controllers\MillingController@schedule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill` |
| `GET|HEAD` | `/api/v1/olive-mill/olive-deliveries` | `olive-mill.deliveries.index` | `Modules\OliveMillAndGrainMill\Http\Controllers\DeliveryController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill` |
| `POST` | `/api/v1/olive-mill/olive-deliveries` | `olive-mill.deliveries.store` | `Modules\OliveMillAndGrainMill\Http\Controllers\DeliveryController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill` |
| `GET|HEAD` | `/api/v1/olive-mill/olive-deliveries/{id}` | `olive-mill.deliveries.show` | `Modules\OliveMillAndGrainMill\Http\Controllers\DeliveryController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill` |
| `PUT` | `/api/v1/olive-mill/olive-deliveries/{id}` | `olive-mill.deliveries.update` | `Modules\OliveMillAndGrainMill\Http\Controllers\DeliveryController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill` |
| `DELETE` | `/api/v1/olive-mill/olive-deliveries/{id}` | `olive-mill.deliveries.destroy` | `Modules\OliveMillAndGrainMill\Http\Controllers\DeliveryController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill` |
| `POST` | `/api/v1/olive-mill/olive-deliveries/{id}/send-sms-reminder` | `olive-mill.deliveries.sms` | `Modules\OliveMillAndGrainMill\Http\Controllers\DeliveryController@sendSmsReminder` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill` |
| `POST` | `/api/v1/olive-mill/olive-deliveries/{id}/weigh` | `olive-mill.deliveries.weigh` | `Modules\OliveMillAndGrainMill\Http\Controllers\DeliveryController@weigh` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill` |
| `GET|HEAD` | `/api/v1/olive-mill/reference` | `olive-mill.reference` | `Modules\OliveMillAndGrainMill\Http\Controllers\OverviewController@reference` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill` |
| `GET|HEAD` | `/api/v1/olive-mill/settlements` | `olive-mill.settlements.index` | `Modules\OliveMillAndGrainMill\Http\Controllers\SettlementController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill` |
| `GET|HEAD` | `/api/v1/olive-mill/sian-movements` | `olive-mill.sian.index` | `Modules\OliveMillAndGrainMill\Http\Controllers\SianController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill` |
| `GET|HEAD` | `/api/v1/olive-mill/sian-movements/compliance-alerts` | `olive-mill.sian.alerts` | `Modules\OliveMillAndGrainMill\Http\Controllers\SianController@alerts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill` |
| `POST` | `/api/v1/olive-mill/sian-movements/export/{format}` | `olive-mill.sian.export` | `Modules\OliveMillAndGrainMill\Http\Controllers\SianController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill` |
| `POST` | `/api/v1/olive-mill/sian-movements/transmit` | `olive-mill.sian.transmit` | `Modules\OliveMillAndGrainMill\Http\Controllers\SianController@transmit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill` |
| `GET|HEAD` | `/api/v1/olive-mill/sian-tanks` | `olive-mill.tanks.index` | `Modules\OliveMillAndGrainMill\Http\Controllers\TankController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill` |
| `POST` | `/api/v1/olive-mill/sian-tanks` | `olive-mill.tanks.store` | `Modules\OliveMillAndGrainMill\Http\Controllers\TankController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill` |
| `POST` | `/api/v1/olive-mill/sian-tanks/adjust` | `olive-mill.tanks.adjust` | `Modules\OliveMillAndGrainMill\Http\Controllers\TankController@adjust` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill` |
| `POST` | `/api/v1/olive-mill/sian-tanks/package` | `olive-mill.tanks.package` | `Modules\OliveMillAndGrainMill\Http\Controllers\TankController@package` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill` |
| `POST` | `/api/v1/olive-mill/sian-tanks/transfer` | `olive-mill.tanks.transfer` | `Modules\OliveMillAndGrainMill\Http\Controllers\TankController@transfer` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill` |
| `GET|HEAD` | `/api/v1/olive-mill/sian-tanks/{id}` | `olive-mill.tanks.show` | `Modules\OliveMillAndGrainMill\Http\Controllers\TankController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill` |
| `PUT` | `/api/v1/olive-mill/sian-tanks/{id}` | `olive-mill.tanks.update` | `Modules\OliveMillAndGrainMill\Http\Controllers\TankController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill` |
| `DELETE` | `/api/v1/olive-mill/sian-tanks/{id}` | `olive-mill.tanks.destroy` | `Modules\OliveMillAndGrainMill\Http\Controllers\TankController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/olive-mill/mill-byproducts`

- **Route Name**: `olive-mill.byproducts.index`
- **Action**: `Modules\OliveMillAndGrainMill\Http\Controllers\ByproductController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill`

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

### `POST /api/v1/olive-mill/mill-byproducts`

- **Route Name**: `olive-mill.byproducts.store`
- **Action**: `Modules\OliveMillAndGrainMill\Http\Controllers\ByproductController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OliveMillAndGrainMill\Http\Requests\RecordByproductRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `byproduct_type`: `['required', Rule::enum(ByproductType::class)]`
    - `movement_date`: `['required', 'date']`
    - `quantity`: `['required', 'numeric', 'gt:0']`
    - `delivery_id`: `['nullable', 'uuid', Rule::exists('mill_deliveries', 'id')->where('tenant_id', $tenantId)]`
    - `cycle_id`: `['nullable', 'uuid', Rule::exists('mill_milling_cycles', 'id')->where('tenant_id', $tenantId)]`
    - `counterparty_contact_id`: `['nullable', 'uuid', Rule::exists('contacts', 'id')->where('tenant_id', $tenantId)]`
    - `counterparty_name`: `['nullable', 'string', 'max:160']`
    - `destination_type`: `['nullable', Rule::in(['SANSIFICIO', 'BIOMASS', 'LAND_SPREADING', 'FEED', 'OTHER'])]`
    - `transport_document`: `['nullable', 'string', 'max:80']`
    - `cadastral_parcel`: `['nullable', 'string', 'max:80']`
    - `parcel_area_ha`: `['nullable', 'numeric', 'gt:0']`
    - `notes`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\OliveMillAndGrainMill\Http\Resources\ByproductResource`
  - `id`: `$this->id`
  - `byproduct_type`: `$this->byproduct_type->value`
  - `movement_date`: `$this->movement_date->format('Y-m-d')`
  - `quantity`: `$this->quantity`
  - `unit`: `$this->unit`
  - `delivery_id`: `$this->delivery_id`
  - `cycle_id`: `$this->cycle_id`
  - `counterparty_contact_id`: `$this->counterparty_contact_id`
  - `counterparty_name`: `$this->counterparty_name`
  - `destination_type`: `$this->destination_type`
  - `transport_document`: `$this->transport_document`
  - `cadastral_parcel`: `$this->cadastral_parcel`
  - `parcel_area_ha`: `$this->parcel_area_ha`
  - `m3_per_ha`: `$this->m3_per_ha`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/olive-mill/mill-dashboard/stats`

- **Route Name**: `olive-mill.dashboard.stats`
- **Action**: `Modules\OliveMillAndGrainMill\Http\Controllers\OverviewController@stats`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `campaign_year`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($queries->stats(is_numeric($year) ? (int) $year : null), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/olive-mill/milling-cycles`

- **Route Name**: `olive-mill.cycles.index`
- **Action**: `Modules\OliveMillAndGrainMill\Http\Controllers\MillingController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill`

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

### `POST /api/v1/olive-mill/milling-cycles`

- **Route Name**: `olive-mill.cycles.store`
- **Action**: `Modules\OliveMillAndGrainMill\Http\Controllers\MillingController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OliveMillAndGrainMill\Http\Requests\StartCycleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `delivery_id`: `['required', 'uuid', Rule::exists('mill_deliveries', 'id')->where('tenant_id', $tenantId)]`
    - `line_code`: `['nullable', 'string', 'max:30']`
    - `started_at`: `['nullable', 'date']`
    - `malaxation_temperature_c`: `['nullable', 'numeric', 'min:0', 'max:60']`
    - `water_added_l`: `['nullable', 'numeric', 'min:0']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\OliveMillAndGrainMill\Http\Resources\CycleResource`
  - `id`: `$this->id`
  - `delivery_id`: `$this->delivery_id`
  - `line_code`: `$this->line_code`
  - `status`: `$this->status->value`
  - `started_at`: `$this->started_at->toIso8601String()`
  - `ended_at`: `$this->ended_at?->toIso8601String()`
  - `malaxation_temperature_c`: `$this->malaxation_temperature_c`
  - `water_added_l`: `$this->water_added_l`
  - `input_net_kg`: `$this->input_net_kg`
  - `output_kg`: `$this->output_kg`
  - `output_liters`: `$this->output_liters`
  - `density_kg_per_l`: `$this->density_kg_per_l`
  - `yield_percent`: `$this->yield_percent`
  - `cold_extraction`: `$this->cold_extraction`
  - `acidity_pct`: `$this->acidity_pct`
  - `peroxides`: `$this->peroxides`
  - `polyphenols_mg_kg`: `$this->polyphenols_mg_kg`
  - `panel_notes`: `$this->panel_notes`
  - `quality_class`: `$this->quality_class`
  - `quality_warnings`: `$this->quality_warnings`
  - `sansa_kg`: `$this->sansa_kg`
  - `nocciolino_kg`: `$this->nocciolino_kg`
  - `vegetation_water_l`: `$this->vegetation_water_l`
  - `bran_kg`: `$this->bran_kg`
  - `pickup_kg`: `$this->pickup_kg`
  - `molenda_kg`: `$this->molenda_kg`
  - `mill_stock_kg`: `$this->mill_stock_kg`
  - `target_tank_id`: `$this->target_tank_id`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `lot_code`: `$this->whenLoaded('delivery', fn(): string => $this->delivery->lot_code)`
  - `commodity`: `$this->whenLoaded('delivery', fn(): string => $this->delivery->commodity->value)`
  - `processing_mode`: `$this->whenLoaded('delivery', fn(): string => $this->delivery->processing_mode->value)`
  - `certification`: `$this->whenLoaded('delivery', fn(): string => $this->delivery->certification->value)`
  - `farmer_name`: `$this->whenLoaded('delivery', fn(): ?string => $this->delivery->relationLoaded('farmer') ? $this->farmerName($this->delivery->farmer) : null)`
  - `settlement_id`: `$this->whenLoaded('settlement', fn(): ?string => $this->settlement?->id)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/olive-mill/milling-cycles/{id}`

- **Route Name**: `olive-mill.cycles.show`
- **Action**: `Modules\OliveMillAndGrainMill\Http\Controllers\MillingController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\OliveMillAndGrainMill\Http\Resources\CycleResource`
  - `id`: `$this->id`
  - `delivery_id`: `$this->delivery_id`
  - `line_code`: `$this->line_code`
  - `status`: `$this->status->value`
  - `started_at`: `$this->started_at->toIso8601String()`
  - `ended_at`: `$this->ended_at?->toIso8601String()`
  - `malaxation_temperature_c`: `$this->malaxation_temperature_c`
  - `water_added_l`: `$this->water_added_l`
  - `input_net_kg`: `$this->input_net_kg`
  - `output_kg`: `$this->output_kg`
  - `output_liters`: `$this->output_liters`
  - `density_kg_per_l`: `$this->density_kg_per_l`
  - `yield_percent`: `$this->yield_percent`
  - `cold_extraction`: `$this->cold_extraction`
  - `acidity_pct`: `$this->acidity_pct`
  - `peroxides`: `$this->peroxides`
  - `polyphenols_mg_kg`: `$this->polyphenols_mg_kg`
  - `panel_notes`: `$this->panel_notes`
  - `quality_class`: `$this->quality_class`
  - `quality_warnings`: `$this->quality_warnings`
  - `sansa_kg`: `$this->sansa_kg`
  - `nocciolino_kg`: `$this->nocciolino_kg`
  - `vegetation_water_l`: `$this->vegetation_water_l`
  - `bran_kg`: `$this->bran_kg`
  - `pickup_kg`: `$this->pickup_kg`
  - `molenda_kg`: `$this->molenda_kg`
  - `mill_stock_kg`: `$this->mill_stock_kg`
  - `target_tank_id`: `$this->target_tank_id`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `lot_code`: `$this->whenLoaded('delivery', fn(): string => $this->delivery->lot_code)`
  - `commodity`: `$this->whenLoaded('delivery', fn(): string => $this->delivery->commodity->value)`
  - `processing_mode`: `$this->whenLoaded('delivery', fn(): string => $this->delivery->processing_mode->value)`
  - `certification`: `$this->whenLoaded('delivery', fn(): string => $this->delivery->certification->value)`
  - `farmer_name`: `$this->whenLoaded('delivery', fn(): ?string => $this->delivery->relationLoaded('farmer') ? $this->farmerName($this->delivery->farmer) : null)`
  - `settlement_id`: `$this->whenLoaded('settlement', fn(): ?string => $this->settlement?->id)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/olive-mill/milling-cycles/{id}/complete`

- **Route Name**: `olive-mill.cycles.complete`
- **Action**: `Modules\OliveMillAndGrainMill\Http\Controllers\MillingController@complete`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OliveMillAndGrainMill\Http\Requests\CompleteCycleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `ended_at`: `['nullable', 'date']`
    - `output_kg`: `['required_without:output_liters', 'nullable', 'numeric', 'gt:0']`
    - `output_liters`: `['required_without:output_kg', 'nullable', 'numeric', 'gt:0']`
    - `malaxation_temperature_c`: `['nullable', 'numeric', 'min:0', 'max:60']`
    - `water_added_l`: `['nullable', 'numeric', 'min:0']`
    - `acidity_pct`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `peroxides`: `['nullable', 'numeric', 'min:0']`
    - `polyphenols_mg_kg`: `['nullable', 'numeric', 'min:0']`
    - `panel_notes`: `['nullable', 'string', 'max:2000']`
    - `sansa_kg`: `['nullable', 'numeric', 'min:0']`
    - `nocciolino_kg`: `['nullable', 'numeric', 'min:0']`
    - `vegetation_water_l`: `['nullable', 'numeric', 'min:0']`
    - `bran_kg`: `['nullable', 'numeric', 'min:0']`
    - `pickup_kg`: `['nullable', 'numeric', 'min:0']`
    - `molenda_kg`: `['nullable', 'numeric', 'min:0']`
    - `mill_stock_kg`: `['nullable', 'numeric', 'min:0']`
    - `target_tank_id`: `['nullable', 'uuid', Rule::exists('mill_tanks', 'id')->where('tenant_id', $tenantId)]`
    - `origin_designation`: `['nullable', Rule::enum(OriginDesignation::class)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\OliveMillAndGrainMill\Http\Resources\CycleResource`
  - `id`: `$this->id`
  - `delivery_id`: `$this->delivery_id`
  - `line_code`: `$this->line_code`
  - `status`: `$this->status->value`
  - `started_at`: `$this->started_at->toIso8601String()`
  - `ended_at`: `$this->ended_at?->toIso8601String()`
  - `malaxation_temperature_c`: `$this->malaxation_temperature_c`
  - `water_added_l`: `$this->water_added_l`
  - `input_net_kg`: `$this->input_net_kg`
  - `output_kg`: `$this->output_kg`
  - `output_liters`: `$this->output_liters`
  - `density_kg_per_l`: `$this->density_kg_per_l`
  - `yield_percent`: `$this->yield_percent`
  - `cold_extraction`: `$this->cold_extraction`
  - `acidity_pct`: `$this->acidity_pct`
  - `peroxides`: `$this->peroxides`
  - `polyphenols_mg_kg`: `$this->polyphenols_mg_kg`
  - `panel_notes`: `$this->panel_notes`
  - `quality_class`: `$this->quality_class`
  - `quality_warnings`: `$this->quality_warnings`
  - `sansa_kg`: `$this->sansa_kg`
  - `nocciolino_kg`: `$this->nocciolino_kg`
  - `vegetation_water_l`: `$this->vegetation_water_l`
  - `bran_kg`: `$this->bran_kg`
  - `pickup_kg`: `$this->pickup_kg`
  - `molenda_kg`: `$this->molenda_kg`
  - `mill_stock_kg`: `$this->mill_stock_kg`
  - `target_tank_id`: `$this->target_tank_id`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `lot_code`: `$this->whenLoaded('delivery', fn(): string => $this->delivery->lot_code)`
  - `commodity`: `$this->whenLoaded('delivery', fn(): string => $this->delivery->commodity->value)`
  - `processing_mode`: `$this->whenLoaded('delivery', fn(): string => $this->delivery->processing_mode->value)`
  - `certification`: `$this->whenLoaded('delivery', fn(): string => $this->delivery->certification->value)`
  - `farmer_name`: `$this->whenLoaded('delivery', fn(): ?string => $this->delivery->relationLoaded('farmer') ? $this->farmerName($this->delivery->farmer) : null)`
  - `settlement_id`: `$this->whenLoaded('settlement', fn(): ?string => $this->settlement?->id)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/olive-mill/milling-cycles/{id}/preview-settlement`

- **Route Name**: `olive-mill.settlements.preview`
- **Action**: `Modules\OliveMillAndGrainMill\Http\Controllers\SettlementController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill,read`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OliveMillAndGrainMill\Http\Requests\SettleCycleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `tariff_mode`: `['required', Rule::enum(TariffMode::class)]`
    - `tariff_value`: `['required', 'numeric', 'min:0']`
    - `service_vat_rate`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `settlement_mode`: `['required', Rule::enum(SettlementMode::class)]`
    - `molenda_percent`: `['nullable', 'numeric', 'gt:0', 'max:100']`
    - `fixed_retained_kg`: `['nullable', 'numeric', 'gt:0']`
    - `oil_price_per_kg`: `['required_unless:settlement_mode,' . SettlementMode::CashOrBank->value, 'nullable', 'numeric', 'min:0']`
    - `purchase_vat_rate`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `tank_id`: `['nullable', 'uuid', Rule::exists('mill_tanks', 'id')->where('tenant_id', $tenantId)]`
    - `notes`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($handler->preview(SettleMillingCycleCommand::fromArray(['cycle_id' => $id] + $request->validated(), $this->userId())), $this->message('settlement_previewed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/olive-mill/milling-cycles/{id}/settle`

- **Route Name**: `olive-mill.settlements.settle`
- **Action**: `Modules\OliveMillAndGrainMill\Http\Controllers\SettlementController@settle`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OliveMillAndGrainMill\Http\Requests\SettleCycleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `tariff_mode`: `['required', Rule::enum(TariffMode::class)]`
    - `tariff_value`: `['required', 'numeric', 'min:0']`
    - `service_vat_rate`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `settlement_mode`: `['required', Rule::enum(SettlementMode::class)]`
    - `molenda_percent`: `['nullable', 'numeric', 'gt:0', 'max:100']`
    - `fixed_retained_kg`: `['nullable', 'numeric', 'gt:0']`
    - `oil_price_per_kg`: `['required_unless:settlement_mode,' . SettlementMode::CashOrBank->value, 'nullable', 'numeric', 'min:0']`
    - `purchase_vat_rate`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `tank_id`: `['nullable', 'uuid', Rule::exists('mill_tanks', 'id')->where('tenant_id', $tenantId)]`
    - `notes`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\OliveMillAndGrainMill\Http\Resources\SettlementResource`
  - `id`: `$this->id`
  - `delivery_id`: `$this->delivery_id`
  - `cycle_id`: `$this->cycle_id`
  - `tariff_mode`: `$this->tariff_mode->value`
  - `tariff_value`: `$this->tariff_value`
  - `service_net`: `$this->service_net`
  - `service_vat_rate`: `$this->service_vat_rate`
  - `service_vat`: `$this->service_vat`
  - `service_total`: `$this->service_total`
  - `settlement_mode`: `$this->settlement_mode->value`
  - `molenda_percent`: `$this->molenda_percent`
  - `retained_kg`: `$this->retained_kg`
  - `oil_price_per_kg`: `$this->oil_price_per_kg`
  - `retained_value_net`: `$this->retained_value_net`
  - `purchase_vat_rate`: `$this->purchase_vat_rate`
  - `purchase_vat`: `$this->purchase_vat`
  - `purchase_total`: `$this->purchase_total`
  - `cash_balance`: `$this->cash_balance`
  - `compensation_amount`: `$this->compensation_amount`
  - `tank_id`: `$this->tank_id`
  - `service_invoice_id`: `$this->service_invoice_id`
  - `purchase_doc_id`: `$this->purchase_doc_id`
  - `sian_movement_id`: `$this->sian_movement_id`
  - `status`: `$this->status`
  - `settled_at`: `$this->settled_at?->toIso8601String()`
  - `lot_code`: `$this->whenLoaded('delivery', fn(): string => $this->delivery->lot_code)`
  - `farmer_name`: `$this->whenLoaded('delivery', fn(): ?string => $this->delivery->relationLoaded('farmer') ? $this->farmerName($this->delivery->farmer) : null)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/olive-mill/milling-schedule`

- **Route Name**: `olive-mill.schedule`
- **Action**: `Modules\OliveMillAndGrainMill\Http\Controllers\MillingController@schedule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `from` (default: `now(`)
  - `to` (default: `$from->copy(`)
  - `line`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\OliveMillAndGrainMill\Http\Resources\DeliveryResource`
  - `id`: `$this->id`
  - `campaign_year`: `$this->campaign_year`
  - `lot_code`: `$this->lot_code`
  - `delivered_at`: `$this->delivered_at->toIso8601String()`
  - `processing_mode`: `$this->processing_mode->value`
  - `commodity`: `$this->commodity->value`
  - `grain_type`: `$this->grain_type`
  - `farmer_contact_id`: `$this->farmer_contact_id`
  - `cultivar`: `$this->cultivar`
  - `origin_municipality`: `$this->origin_municipality`
  - `cadastral_reference`: `$this->cadastral_reference`
  - `sian_origin_code`: `$this->sian_origin_code`
  - `certification`: `$this->certification->value`
  - `gross_weight_kg`: `$this->gross_weight_kg`
  - `tare_kg`: `$this->tare_kg`
  - `crate_count`: `$this->crate_count`
  - `crate_unit_tare_kg`: `$this->crate_unit_tare_kg`
  - `net_weight_kg`: `$this->net_weight_kg`
  - `weighbridge_ticket`: `$this->weighbridge_ticket`
  - `scale_payload`: `$this->scale_payload`
  - `scale_read_at`: `$this->scale_read_at?->toIso8601String()`
  - `scheduled_at`: `$this->scheduled_at?->toIso8601String()`
  - `estimated_duration_minutes`: `$this->estimated_duration_minutes`
  - `hopper_line`: `$this->hopper_line`
  - `status`: `$this->status->value`
  - `sms_reminder_sent_at`: `$this->sms_reminder_sent_at?->toIso8601String()`
  - `sms_recipient_phone`: `$this->sms_recipient_phone`
  - `sms_status`: `$this->sms_status`
  - `notes`: `$this->notes`
  - `farmer_name`: `$this->whenLoaded('farmer', fn(): ?string => $this->farmerName($this->farmer))`
  - `cycle`: `$this->whenLoaded('cycle', fn(): ?array => $this->cycle === null ? null : ['id' => $this->cycle->id, 'status' => $this->cycle->status->value, 'yield_percent' => $this->cycle->yield_percent, 'output_kg' => $this->cycle->output_kg])`
  - `settlement_id`: `$this->whenLoaded('settlement', fn(): ?string => $this->settlement?->id)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/olive-mill/olive-deliveries`

- **Route Name**: `olive-mill.deliveries.index`
- **Action**: `Modules\OliveMillAndGrainMill\Http\Controllers\DeliveryController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill`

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

### `POST /api/v1/olive-mill/olive-deliveries`

- **Route Name**: `olive-mill.deliveries.store`
- **Action**: `Modules\OliveMillAndGrainMill\Http\Controllers\DeliveryController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OliveMillAndGrainMill\Http\Requests\SaveDeliveryRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `if (is_array($this->input('weighing'))) {
    $weighing = $this->input('weighing');
    $weighing['tare_kg'] ??= 0;
    $weighing['crate_count'] ??= 0;
    $weighing['crate_unit_tare_kg'] ??= 0;
    $this->merge(['weighing' => $weighing]);
}`
  - **Regole**:
    - `delivered_at`: `['required', 'date']`
    - `processing_mode`: `['required', Rule::enum(ProcessingMode::class)]`
    - `commodity`: `['required', Rule::enum(Commodity::class)]`
    - `grain_type`: `['nullable', 'string', 'max:40']`
    - `farmer_contact_id`: `['required_if:processing_mode,' . ProcessingMode::ContoTerzi->value, 'nullable', 'uuid', Rule::exists('contacts', 'id')->where('tenant_id', $tenantId)]`
    - `cultivar`: `['nullable', 'string', 'max:80']`
    - `origin_municipality`: `['nullable', 'string', 'max:120']`
    - `cadastral_reference`: `['nullable', 'string', 'max:80']`
    - `sian_origin_code`: `['nullable', 'string', 'max:40']`
    - `certification`: `['required', Rule::enum(Certification::class)]`
    - `scheduled_at`: `['nullable', 'date']`
    - `estimated_duration_minutes`: `['nullable', 'integer', 'min:5', 'max:1440']`
    - `hopper_line`: `['nullable', 'string', 'max:30']`
    - `sms_recipient_phone`: `['nullable', 'string', 'max:40', 'regex:/^\+?[0-9 ()\-]{6,40}$/']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `weighing`: `['nullable', 'array']`
    - `weighing.gross_weight_kg`: `['required_with:weighing', 'numeric', 'gt:0']`
    - `weighing.tare_kg`: `['nullable', 'numeric', 'min:0']`
    - `weighing.crate_count`: `['nullable', 'integer', 'min:0']`
    - `weighing.crate_unit_tare_kg`: `['nullable', 'numeric', 'min:0']`
    - `weighing.weighbridge_ticket`: `['nullable', 'string', 'max:60']`
    - `weighing.scale_payload`: `['nullable', 'array']`
    - `weighing.scale_read_at`: `['nullable', 'date']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\OliveMillAndGrainMill\Http\Resources\DeliveryResource`
  - `id`: `$this->id`
  - `campaign_year`: `$this->campaign_year`
  - `lot_code`: `$this->lot_code`
  - `delivered_at`: `$this->delivered_at->toIso8601String()`
  - `processing_mode`: `$this->processing_mode->value`
  - `commodity`: `$this->commodity->value`
  - `grain_type`: `$this->grain_type`
  - `farmer_contact_id`: `$this->farmer_contact_id`
  - `cultivar`: `$this->cultivar`
  - `origin_municipality`: `$this->origin_municipality`
  - `cadastral_reference`: `$this->cadastral_reference`
  - `sian_origin_code`: `$this->sian_origin_code`
  - `certification`: `$this->certification->value`
  - `gross_weight_kg`: `$this->gross_weight_kg`
  - `tare_kg`: `$this->tare_kg`
  - `crate_count`: `$this->crate_count`
  - `crate_unit_tare_kg`: `$this->crate_unit_tare_kg`
  - `net_weight_kg`: `$this->net_weight_kg`
  - `weighbridge_ticket`: `$this->weighbridge_ticket`
  - `scale_payload`: `$this->scale_payload`
  - `scale_read_at`: `$this->scale_read_at?->toIso8601String()`
  - `scheduled_at`: `$this->scheduled_at?->toIso8601String()`
  - `estimated_duration_minutes`: `$this->estimated_duration_minutes`
  - `hopper_line`: `$this->hopper_line`
  - `status`: `$this->status->value`
  - `sms_reminder_sent_at`: `$this->sms_reminder_sent_at?->toIso8601String()`
  - `sms_recipient_phone`: `$this->sms_recipient_phone`
  - `sms_status`: `$this->sms_status`
  - `notes`: `$this->notes`
  - `farmer_name`: `$this->whenLoaded('farmer', fn(): ?string => $this->farmerName($this->farmer))`
  - `cycle`: `$this->whenLoaded('cycle', fn(): ?array => $this->cycle === null ? null : ['id' => $this->cycle->id, 'status' => $this->cycle->status->value, 'yield_percent' => $this->cycle->yield_percent, 'output_kg' => $this->cycle->output_kg])`
  - `settlement_id`: `$this->whenLoaded('settlement', fn(): ?string => $this->settlement?->id)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'farmer'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/olive-mill/olive-deliveries/{id}`

- **Route Name**: `olive-mill.deliveries.show`
- **Action**: `Modules\OliveMillAndGrainMill\Http\Controllers\DeliveryController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\OliveMillAndGrainMill\Http\Resources\DeliveryResource`
  - `id`: `$this->id`
  - `campaign_year`: `$this->campaign_year`
  - `lot_code`: `$this->lot_code`
  - `delivered_at`: `$this->delivered_at->toIso8601String()`
  - `processing_mode`: `$this->processing_mode->value`
  - `commodity`: `$this->commodity->value`
  - `grain_type`: `$this->grain_type`
  - `farmer_contact_id`: `$this->farmer_contact_id`
  - `cultivar`: `$this->cultivar`
  - `origin_municipality`: `$this->origin_municipality`
  - `cadastral_reference`: `$this->cadastral_reference`
  - `sian_origin_code`: `$this->sian_origin_code`
  - `certification`: `$this->certification->value`
  - `gross_weight_kg`: `$this->gross_weight_kg`
  - `tare_kg`: `$this->tare_kg`
  - `crate_count`: `$this->crate_count`
  - `crate_unit_tare_kg`: `$this->crate_unit_tare_kg`
  - `net_weight_kg`: `$this->net_weight_kg`
  - `weighbridge_ticket`: `$this->weighbridge_ticket`
  - `scale_payload`: `$this->scale_payload`
  - `scale_read_at`: `$this->scale_read_at?->toIso8601String()`
  - `scheduled_at`: `$this->scheduled_at?->toIso8601String()`
  - `estimated_duration_minutes`: `$this->estimated_duration_minutes`
  - `hopper_line`: `$this->hopper_line`
  - `status`: `$this->status->value`
  - `sms_reminder_sent_at`: `$this->sms_reminder_sent_at?->toIso8601String()`
  - `sms_recipient_phone`: `$this->sms_recipient_phone`
  - `sms_status`: `$this->sms_status`
  - `notes`: `$this->notes`
  - `farmer_name`: `$this->whenLoaded('farmer', fn(): ?string => $this->farmerName($this->farmer))`
  - `cycle`: `$this->whenLoaded('cycle', fn(): ?array => $this->cycle === null ? null : ['id' => $this->cycle->id, 'status' => $this->cycle->status->value, 'yield_percent' => $this->cycle->yield_percent, 'output_kg' => $this->cycle->output_kg])`
  - `settlement_id`: `$this->whenLoaded('settlement', fn(): ?string => $this->settlement?->id)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/olive-mill/olive-deliveries/{id}`

- **Route Name**: `olive-mill.deliveries.update`
- **Action**: `Modules\OliveMillAndGrainMill\Http\Controllers\DeliveryController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OliveMillAndGrainMill\Http\Requests\SaveDeliveryRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `if (is_array($this->input('weighing'))) {
    $weighing = $this->input('weighing');
    $weighing['tare_kg'] ??= 0;
    $weighing['crate_count'] ??= 0;
    $weighing['crate_unit_tare_kg'] ??= 0;
    $this->merge(['weighing' => $weighing]);
}`
  - **Regole**:
    - `delivered_at`: `['required', 'date']`
    - `processing_mode`: `['required', Rule::enum(ProcessingMode::class)]`
    - `commodity`: `['required', Rule::enum(Commodity::class)]`
    - `grain_type`: `['nullable', 'string', 'max:40']`
    - `farmer_contact_id`: `['required_if:processing_mode,' . ProcessingMode::ContoTerzi->value, 'nullable', 'uuid', Rule::exists('contacts', 'id')->where('tenant_id', $tenantId)]`
    - `cultivar`: `['nullable', 'string', 'max:80']`
    - `origin_municipality`: `['nullable', 'string', 'max:120']`
    - `cadastral_reference`: `['nullable', 'string', 'max:80']`
    - `sian_origin_code`: `['nullable', 'string', 'max:40']`
    - `certification`: `['required', Rule::enum(Certification::class)]`
    - `scheduled_at`: `['nullable', 'date']`
    - `estimated_duration_minutes`: `['nullable', 'integer', 'min:5', 'max:1440']`
    - `hopper_line`: `['nullable', 'string', 'max:30']`
    - `sms_recipient_phone`: `['nullable', 'string', 'max:40', 'regex:/^\+?[0-9 ()\-]{6,40}$/']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `weighing`: `['nullable', 'array']`
    - `weighing.gross_weight_kg`: `['required_with:weighing', 'numeric', 'gt:0']`
    - `weighing.tare_kg`: `['nullable', 'numeric', 'min:0']`
    - `weighing.crate_count`: `['nullable', 'integer', 'min:0']`
    - `weighing.crate_unit_tare_kg`: `['nullable', 'numeric', 'min:0']`
    - `weighing.weighbridge_ticket`: `['nullable', 'string', 'max:60']`
    - `weighing.scale_payload`: `['nullable', 'array']`
    - `weighing.scale_read_at`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\OliveMillAndGrainMill\Http\Resources\DeliveryResource`
  - `id`: `$this->id`
  - `campaign_year`: `$this->campaign_year`
  - `lot_code`: `$this->lot_code`
  - `delivered_at`: `$this->delivered_at->toIso8601String()`
  - `processing_mode`: `$this->processing_mode->value`
  - `commodity`: `$this->commodity->value`
  - `grain_type`: `$this->grain_type`
  - `farmer_contact_id`: `$this->farmer_contact_id`
  - `cultivar`: `$this->cultivar`
  - `origin_municipality`: `$this->origin_municipality`
  - `cadastral_reference`: `$this->cadastral_reference`
  - `sian_origin_code`: `$this->sian_origin_code`
  - `certification`: `$this->certification->value`
  - `gross_weight_kg`: `$this->gross_weight_kg`
  - `tare_kg`: `$this->tare_kg`
  - `crate_count`: `$this->crate_count`
  - `crate_unit_tare_kg`: `$this->crate_unit_tare_kg`
  - `net_weight_kg`: `$this->net_weight_kg`
  - `weighbridge_ticket`: `$this->weighbridge_ticket`
  - `scale_payload`: `$this->scale_payload`
  - `scale_read_at`: `$this->scale_read_at?->toIso8601String()`
  - `scheduled_at`: `$this->scheduled_at?->toIso8601String()`
  - `estimated_duration_minutes`: `$this->estimated_duration_minutes`
  - `hopper_line`: `$this->hopper_line`
  - `status`: `$this->status->value`
  - `sms_reminder_sent_at`: `$this->sms_reminder_sent_at?->toIso8601String()`
  - `sms_recipient_phone`: `$this->sms_recipient_phone`
  - `sms_status`: `$this->sms_status`
  - `notes`: `$this->notes`
  - `farmer_name`: `$this->whenLoaded('farmer', fn(): ?string => $this->farmerName($this->farmer))`
  - `cycle`: `$this->whenLoaded('cycle', fn(): ?array => $this->cycle === null ? null : ['id' => $this->cycle->id, 'status' => $this->cycle->status->value, 'yield_percent' => $this->cycle->yield_percent, 'output_kg' => $this->cycle->output_kg])`
  - `settlement_id`: `$this->whenLoaded('settlement', fn(): ?string => $this->settlement?->id)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'farmer'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/olive-mill/olive-deliveries/{id}`

- **Route Name**: `olive-mill.deliveries.destroy`
- **Action**: `Modules\OliveMillAndGrainMill\Http\Controllers\DeliveryController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404, 409)
- **Inline Response**: `successResponse(null, $this->message('delivery_cancelled'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!in_array($delivery->status, [DeliveryStatus::Booked, DeliveryStatus::Weighed], true))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/olive-mill/olive-deliveries/{id}/send-sms-reminder`

- **Route Name**: `olive-mill.deliveries.sms`
- **Action**: `Modules\OliveMillAndGrainMill\Http\Controllers\DeliveryController@sendSmsReminder`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\OliveMillAndGrainMill\Http\Resources\DeliveryResource`
  - `id`: `$this->id`
  - `campaign_year`: `$this->campaign_year`
  - `lot_code`: `$this->lot_code`
  - `delivered_at`: `$this->delivered_at->toIso8601String()`
  - `processing_mode`: `$this->processing_mode->value`
  - `commodity`: `$this->commodity->value`
  - `grain_type`: `$this->grain_type`
  - `farmer_contact_id`: `$this->farmer_contact_id`
  - `cultivar`: `$this->cultivar`
  - `origin_municipality`: `$this->origin_municipality`
  - `cadastral_reference`: `$this->cadastral_reference`
  - `sian_origin_code`: `$this->sian_origin_code`
  - `certification`: `$this->certification->value`
  - `gross_weight_kg`: `$this->gross_weight_kg`
  - `tare_kg`: `$this->tare_kg`
  - `crate_count`: `$this->crate_count`
  - `crate_unit_tare_kg`: `$this->crate_unit_tare_kg`
  - `net_weight_kg`: `$this->net_weight_kg`
  - `weighbridge_ticket`: `$this->weighbridge_ticket`
  - `scale_payload`: `$this->scale_payload`
  - `scale_read_at`: `$this->scale_read_at?->toIso8601String()`
  - `scheduled_at`: `$this->scheduled_at?->toIso8601String()`
  - `estimated_duration_minutes`: `$this->estimated_duration_minutes`
  - `hopper_line`: `$this->hopper_line`
  - `status`: `$this->status->value`
  - `sms_reminder_sent_at`: `$this->sms_reminder_sent_at?->toIso8601String()`
  - `sms_recipient_phone`: `$this->sms_recipient_phone`
  - `sms_status`: `$this->sms_status`
  - `notes`: `$this->notes`
  - `farmer_name`: `$this->whenLoaded('farmer', fn(): ?string => $this->farmerName($this->farmer))`
  - `cycle`: `$this->whenLoaded('cycle', fn(): ?array => $this->cycle === null ? null : ['id' => $this->cycle->id, 'status' => $this->cycle->status->value, 'yield_percent' => $this->cycle->yield_percent, 'output_kg' => $this->cycle->output_kg])`
  - `settlement_id`: `$this->whenLoaded('settlement', fn(): ?string => $this->settlement?->id)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'farmer:id,company_name,first_name,last_name,phone'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/olive-mill/olive-deliveries/{id}/weigh`

- **Route Name**: `olive-mill.deliveries.weigh`
- **Action**: `Modules\OliveMillAndGrainMill\Http\Controllers\DeliveryController@weigh`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OliveMillAndGrainMill\Http\Requests\WeighDeliveryRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `$this->merge(['tare_kg' => $this->input('tare_kg', 0), 'crate_count' => $this->input('crate_count', 0), 'crate_unit_tare_kg' => $this->input('crate_unit_tare_kg', 0)]);`
  - **Regole**:
    - `gross_weight_kg`: `['required', 'numeric', 'gt:0']`
    - `tare_kg`: `['required', 'numeric', 'min:0']`
    - `crate_count`: `['required', 'integer', 'min:0']`
    - `crate_unit_tare_kg`: `['required', 'numeric', 'min:0']`
    - `weighbridge_ticket`: `['nullable', 'string', 'max:60']`
    - `scale_payload`: `['nullable', 'array']`
    - `scale_read_at`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\OliveMillAndGrainMill\Http\Resources\DeliveryResource`
  - `id`: `$this->id`
  - `campaign_year`: `$this->campaign_year`
  - `lot_code`: `$this->lot_code`
  - `delivered_at`: `$this->delivered_at->toIso8601String()`
  - `processing_mode`: `$this->processing_mode->value`
  - `commodity`: `$this->commodity->value`
  - `grain_type`: `$this->grain_type`
  - `farmer_contact_id`: `$this->farmer_contact_id`
  - `cultivar`: `$this->cultivar`
  - `origin_municipality`: `$this->origin_municipality`
  - `cadastral_reference`: `$this->cadastral_reference`
  - `sian_origin_code`: `$this->sian_origin_code`
  - `certification`: `$this->certification->value`
  - `gross_weight_kg`: `$this->gross_weight_kg`
  - `tare_kg`: `$this->tare_kg`
  - `crate_count`: `$this->crate_count`
  - `crate_unit_tare_kg`: `$this->crate_unit_tare_kg`
  - `net_weight_kg`: `$this->net_weight_kg`
  - `weighbridge_ticket`: `$this->weighbridge_ticket`
  - `scale_payload`: `$this->scale_payload`
  - `scale_read_at`: `$this->scale_read_at?->toIso8601String()`
  - `scheduled_at`: `$this->scheduled_at?->toIso8601String()`
  - `estimated_duration_minutes`: `$this->estimated_duration_minutes`
  - `hopper_line`: `$this->hopper_line`
  - `status`: `$this->status->value`
  - `sms_reminder_sent_at`: `$this->sms_reminder_sent_at?->toIso8601String()`
  - `sms_recipient_phone`: `$this->sms_recipient_phone`
  - `sms_status`: `$this->sms_status`
  - `notes`: `$this->notes`
  - `farmer_name`: `$this->whenLoaded('farmer', fn(): ?string => $this->farmerName($this->farmer))`
  - `cycle`: `$this->whenLoaded('cycle', fn(): ?array => $this->cycle === null ? null : ['id' => $this->cycle->id, 'status' => $this->cycle->status->value, 'yield_percent' => $this->cycle->yield_percent, 'output_kg' => $this->cycle->output_kg])`
  - `settlement_id`: `$this->whenLoaded('settlement', fn(): ?string => $this->settlement?->id)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'farmer'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/olive-mill/reference`

- **Route Name**: `olive-mill.reference`
- **Action**: `Modules\OliveMillAndGrainMill\Http\Controllers\OverviewController@reference`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['processing_modes' => ProcessingMode::values(), 'commodities' => Commodity::values(), 'certifications' => Certification::values(), 'oil_categories' => OilCategory::values(), 'origin_designations' => OriginDesignation::values(), 'delivery_statuses' => DeliveryStatus::values(), 'cycle_statuses' => CycleStatus::values(), 'sian_causals' => SianCausalCode::values(), 'sian_statuses' => SianStatus::values(), 'tariff_modes' => TariffMode::values(), 'settlement_modes' => SettlementMode::values(), 'byproduct_types' => ByproductType::values(), 'bottle_formats' => BottleFormat::values()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/olive-mill/settlements`

- **Route Name**: `olive-mill.settlements.index`
- **Action**: `Modules\OliveMillAndGrainMill\Http\Controllers\SettlementController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill`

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

### `GET|HEAD /api/v1/olive-mill/sian-movements`

- **Route Name**: `olive-mill.sian.index`
- **Action**: `Modules\OliveMillAndGrainMill\Http\Controllers\SianController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill`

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

### `GET|HEAD /api/v1/olive-mill/sian-movements/compliance-alerts`

- **Route Name**: `olive-mill.sian.alerts`
- **Action**: `Modules\OliveMillAndGrainMill\Http\Controllers\SianController@alerts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($queries->complianceAlerts(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/olive-mill/sian-movements/export/{format}`

- **Route Name**: `olive-mill.sian.export`
- **Action**: `Modules\OliveMillAndGrainMill\Http\Controllers\SianController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill`

#### Parametri di Route e Query String
- **Route Params**: `format`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OliveMillAndGrainMill\Http\Requests\TransmitSianRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `movement_ids`: `['nullable', 'array', 'max:500']`
    - `movement_ids.*`: `['uuid']`
    - `date_to`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/olive-mill/sian-movements/transmit`

- **Route Name**: `olive-mill.sian.transmit`
- **Action**: `Modules\OliveMillAndGrainMill\Http\Controllers\SianController@transmit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OliveMillAndGrainMill\Http\Requests\TransmitSianRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `movement_ids`: `['nullable', 'array', 'max:500']`
    - `movement_ids.*`: `['uuid']`
    - `date_to`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($result, $this->message($result['accepted'] ? 'sian_transmitted' : 'sian_not_transmitted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/olive-mill/sian-tanks`

- **Route Name**: `olive-mill.tanks.index`
- **Action**: `Modules\OliveMillAndGrainMill\Http\Controllers\TankController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\OliveMillAndGrainMill\Http\Resources\TankResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `description`: `$this->description`
  - `material`: `$this->material`
  - `capacity_kg`: `$this->capacity_kg`
  - `capacity_l`: `$this->capacity_l`
  - `stock_kg`: `$this->stock_kg`
  - `stock_l`: `$this->stock_l`
  - `category`: `$this->category?->value`
  - `origin_designation`: `$this->origin_designation?->value`
  - `lot_composition`: `$this->lot_composition`
  - `temperature_c`: `$this->temperature_c`
  - `is_active`: `$this->is_active`
  - `grid_row`: `$this->grid_row`
  - `grid_col`: `$this->grid_col`
  - `zone_label`: `$this->zone_label`
  - `fill_percent`: `$this->fillPercent()`
  - `free_kg`: `$this->freeKg()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/olive-mill/sian-tanks`

- **Route Name**: `olive-mill.tanks.store`
- **Action**: `Modules\OliveMillAndGrainMill\Http\Controllers\TankController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OliveMillAndGrainMill\Http\Requests\SaveTankRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['required', 'string', 'max:40', Rule::unique('mill_tanks', 'code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($id)]`
    - `description`: `['nullable', 'string', 'max:160']`
    - `material`: `['nullable', Rule::in(['INOX_AISI_304', 'INOX_AISI_316', 'CONCRETE', 'OTHER'])]`
    - `capacity_kg`: `['required', 'numeric', 'gt:0']`
    - `capacity_l`: `['nullable', 'numeric', 'gt:0']`
    - `temperature_c`: `['nullable', 'numeric', 'min:-10', 'max:60']`
    - `is_active`: `['nullable', 'boolean']`
    - `grid_row`: `['nullable', 'integer', 'min:1', 'max:50']`
    - `grid_col`: `['nullable', 'integer', 'min:1', 'max:50']`
    - `zone_label`: `['nullable', 'string', 'max:60']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\OliveMillAndGrainMill\Http\Resources\TankResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `description`: `$this->description`
  - `material`: `$this->material`
  - `capacity_kg`: `$this->capacity_kg`
  - `capacity_l`: `$this->capacity_l`
  - `stock_kg`: `$this->stock_kg`
  - `stock_l`: `$this->stock_l`
  - `category`: `$this->category?->value`
  - `origin_designation`: `$this->origin_designation?->value`
  - `lot_composition`: `$this->lot_composition`
  - `temperature_c`: `$this->temperature_c`
  - `is_active`: `$this->is_active`
  - `grid_row`: `$this->grid_row`
  - `grid_col`: `$this->grid_col`
  - `zone_label`: `$this->zone_label`
  - `fill_percent`: `$this->fillPercent()`
  - `free_kg`: `$this->freeKg()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/olive-mill/sian-tanks/adjust`

- **Route Name**: `olive-mill.tanks.adjust`
- **Action**: `Modules\OliveMillAndGrainMill\Http\Controllers\TankController@adjust`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OliveMillAndGrainMill\Http\Requests\AdjustTankRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `tank_id`: `['required', 'uuid', Rule::exists('mill_tanks', 'id')->where('tenant_id', $tenantId)]`
    - `quantity_kg`: `['required', 'numeric', 'gt:0']`
    - `operation_date`: `['nullable', 'date']`
    - `reason`: `['required', 'string', 'max:500']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\OliveMillAndGrainMill\Http\Resources\SianMovementResource`
  - `id`: `$this->id`
  - `progressive`: `$this->progressive`
  - `operation_date`: `$this->operation_date->format('Y-m-d')`
  - `transmission_deadline`: `$this->transmission_deadline->format('Y-m-d')`
  - `causal`: `$this->causal->value`
  - `from_tank_id`: `$this->from_tank_id`
  - `to_tank_id`: `$this->to_tank_id`
  - `counterparty_contact_id`: `$this->counterparty_contact_id`
  - `counterparty_name`: `$this->counterparty_name`
  - `counterparty_cuaa`: `$this->counterparty_cuaa`
  - `quantity_kg`: `$this->quantity_kg`
  - `quantity_l`: `$this->quantity_l`
  - `category`: `$this->category?->value`
  - `origin_designation`: `$this->origin_designation?->value`
  - `lot_code`: `$this->lot_code`
  - `bottle_format`: `$this->bottle_format`
  - `bottle_count`: `$this->bottle_count`
  - `package_lot`: `$this->package_lot`
  - `best_before`: `$this->best_before?->format('Y-m-d')`
  - `status`: `$this->status->value`
  - `sian_protocol`: `$this->sian_protocol`
  - `transmitted_at`: `$this->transmitted_at?->toIso8601String()`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `error_message`: `$this->error_message`
  - `notes`: `$this->notes`
  - `from_tank_code`: `$this->whenLoaded('fromTank', fn(): ?string => $this->fromTank?->code)`
  - `to_tank_code`: `$this->whenLoaded('toTank', fn(): ?string => $this->toTank?->code)`
  - `days_left`: `$this->status->isPending() ? $compliance->daysLeft($this->transmission_deadline) : null`
  - `alert_level`: `$this->status->isPending() ? $compliance->alertLevel($this->transmission_deadline) : 'none'`
- **JsonResource**: `Modules\OliveMillAndGrainMill\Http\Resources\TankResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `description`: `$this->description`
  - `material`: `$this->material`
  - `capacity_kg`: `$this->capacity_kg`
  - `capacity_l`: `$this->capacity_l`
  - `stock_kg`: `$this->stock_kg`
  - `stock_l`: `$this->stock_l`
  - `category`: `$this->category?->value`
  - `origin_designation`: `$this->origin_designation?->value`
  - `lot_composition`: `$this->lot_composition`
  - `temperature_c`: `$this->temperature_c`
  - `is_active`: `$this->is_active`
  - `grid_row`: `$this->grid_row`
  - `grid_col`: `$this->grid_col`
  - `zone_label`: `$this->zone_label`
  - `fill_percent`: `$this->fillPercent()`
  - `free_kg`: `$this->freeKg()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/olive-mill/sian-tanks/package`

- **Route Name**: `olive-mill.tanks.package`
- **Action**: `Modules\OliveMillAndGrainMill\Http\Controllers\TankController@package`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OliveMillAndGrainMill\Http\Requests\PackageTankRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `tank_id`: `['required', 'uuid', Rule::exists('mill_tanks', 'id')->where('tenant_id', $tenantId)]`
    - `bottle_format`: `['required', Rule::enum(BottleFormat::class)]`
    - `bottle_count`: `['required', 'integer', 'min:1', 'max:1000000']`
    - `operation_date`: `['nullable', 'date']`
    - `package_lot`: `['nullable', 'string', 'max:60']`
    - `notes`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\OliveMillAndGrainMill\Http\Resources\SianMovementResource`
  - `id`: `$this->id`
  - `progressive`: `$this->progressive`
  - `operation_date`: `$this->operation_date->format('Y-m-d')`
  - `transmission_deadline`: `$this->transmission_deadline->format('Y-m-d')`
  - `causal`: `$this->causal->value`
  - `from_tank_id`: `$this->from_tank_id`
  - `to_tank_id`: `$this->to_tank_id`
  - `counterparty_contact_id`: `$this->counterparty_contact_id`
  - `counterparty_name`: `$this->counterparty_name`
  - `counterparty_cuaa`: `$this->counterparty_cuaa`
  - `quantity_kg`: `$this->quantity_kg`
  - `quantity_l`: `$this->quantity_l`
  - `category`: `$this->category?->value`
  - `origin_designation`: `$this->origin_designation?->value`
  - `lot_code`: `$this->lot_code`
  - `bottle_format`: `$this->bottle_format`
  - `bottle_count`: `$this->bottle_count`
  - `package_lot`: `$this->package_lot`
  - `best_before`: `$this->best_before?->format('Y-m-d')`
  - `status`: `$this->status->value`
  - `sian_protocol`: `$this->sian_protocol`
  - `transmitted_at`: `$this->transmitted_at?->toIso8601String()`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `error_message`: `$this->error_message`
  - `notes`: `$this->notes`
  - `from_tank_code`: `$this->whenLoaded('fromTank', fn(): ?string => $this->fromTank?->code)`
  - `to_tank_code`: `$this->whenLoaded('toTank', fn(): ?string => $this->toTank?->code)`
  - `days_left`: `$this->status->isPending() ? $compliance->daysLeft($this->transmission_deadline) : null`
  - `alert_level`: `$this->status->isPending() ? $compliance->alertLevel($this->transmission_deadline) : 'none'`
- **JsonResource**: `Modules\OliveMillAndGrainMill\Http\Resources\TankResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `description`: `$this->description`
  - `material`: `$this->material`
  - `capacity_kg`: `$this->capacity_kg`
  - `capacity_l`: `$this->capacity_l`
  - `stock_kg`: `$this->stock_kg`
  - `stock_l`: `$this->stock_l`
  - `category`: `$this->category?->value`
  - `origin_designation`: `$this->origin_designation?->value`
  - `lot_composition`: `$this->lot_composition`
  - `temperature_c`: `$this->temperature_c`
  - `is_active`: `$this->is_active`
  - `grid_row`: `$this->grid_row`
  - `grid_col`: `$this->grid_col`
  - `zone_label`: `$this->zone_label`
  - `fill_percent`: `$this->fillPercent()`
  - `free_kg`: `$this->freeKg()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/olive-mill/sian-tanks/transfer`

- **Route Name**: `olive-mill.tanks.transfer`
- **Action**: `Modules\OliveMillAndGrainMill\Http\Controllers\TankController@transfer`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OliveMillAndGrainMill\Http\Requests\TransferTanksRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from_tank_id`: `['required', 'uuid', Rule::exists('mill_tanks', 'id')->where('tenant_id', $tenantId)]`
    - `to_tank_id`: `['required', 'uuid', 'different:from_tank_id', Rule::exists('mill_tanks', 'id')->where('tenant_id', $tenantId)]`
    - `quantity_kg`: `['required', 'numeric', 'gt:0']`
    - `operation_date`: `['nullable', 'date']`
    - `notes`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\OliveMillAndGrainMill\Http\Resources\SianMovementResource`
  - `id`: `$this->id`
  - `progressive`: `$this->progressive`
  - `operation_date`: `$this->operation_date->format('Y-m-d')`
  - `transmission_deadline`: `$this->transmission_deadline->format('Y-m-d')`
  - `causal`: `$this->causal->value`
  - `from_tank_id`: `$this->from_tank_id`
  - `to_tank_id`: `$this->to_tank_id`
  - `counterparty_contact_id`: `$this->counterparty_contact_id`
  - `counterparty_name`: `$this->counterparty_name`
  - `counterparty_cuaa`: `$this->counterparty_cuaa`
  - `quantity_kg`: `$this->quantity_kg`
  - `quantity_l`: `$this->quantity_l`
  - `category`: `$this->category?->value`
  - `origin_designation`: `$this->origin_designation?->value`
  - `lot_code`: `$this->lot_code`
  - `bottle_format`: `$this->bottle_format`
  - `bottle_count`: `$this->bottle_count`
  - `package_lot`: `$this->package_lot`
  - `best_before`: `$this->best_before?->format('Y-m-d')`
  - `status`: `$this->status->value`
  - `sian_protocol`: `$this->sian_protocol`
  - `transmitted_at`: `$this->transmitted_at?->toIso8601String()`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `error_message`: `$this->error_message`
  - `notes`: `$this->notes`
  - `from_tank_code`: `$this->whenLoaded('fromTank', fn(): ?string => $this->fromTank?->code)`
  - `to_tank_code`: `$this->whenLoaded('toTank', fn(): ?string => $this->toTank?->code)`
  - `days_left`: `$this->status->isPending() ? $compliance->daysLeft($this->transmission_deadline) : null`
  - `alert_level`: `$this->status->isPending() ? $compliance->alertLevel($this->transmission_deadline) : 'none'`
- **JsonResource**: `Modules\OliveMillAndGrainMill\Http\Resources\TankResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `description`: `$this->description`
  - `material`: `$this->material`
  - `capacity_kg`: `$this->capacity_kg`
  - `capacity_l`: `$this->capacity_l`
  - `stock_kg`: `$this->stock_kg`
  - `stock_l`: `$this->stock_l`
  - `category`: `$this->category?->value`
  - `origin_designation`: `$this->origin_designation?->value`
  - `lot_composition`: `$this->lot_composition`
  - `temperature_c`: `$this->temperature_c`
  - `is_active`: `$this->is_active`
  - `grid_row`: `$this->grid_row`
  - `grid_col`: `$this->grid_col`
  - `zone_label`: `$this->zone_label`
  - `fill_percent`: `$this->fillPercent()`
  - `free_kg`: `$this->freeKg()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/olive-mill/sian-tanks/{id}`

- **Route Name**: `olive-mill.tanks.show`
- **Action**: `Modules\OliveMillAndGrainMill\Http\Controllers\TankController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\OliveMillAndGrainMill\Http\Resources\TankResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `description`: `$this->description`
  - `material`: `$this->material`
  - `capacity_kg`: `$this->capacity_kg`
  - `capacity_l`: `$this->capacity_l`
  - `stock_kg`: `$this->stock_kg`
  - `stock_l`: `$this->stock_l`
  - `category`: `$this->category?->value`
  - `origin_designation`: `$this->origin_designation?->value`
  - `lot_composition`: `$this->lot_composition`
  - `temperature_c`: `$this->temperature_c`
  - `is_active`: `$this->is_active`
  - `grid_row`: `$this->grid_row`
  - `grid_col`: `$this->grid_col`
  - `zone_label`: `$this->zone_label`
  - `fill_percent`: `$this->fillPercent()`
  - `free_kg`: `$this->freeKg()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/olive-mill/sian-tanks/{id}`

- **Route Name**: `olive-mill.tanks.update`
- **Action**: `Modules\OliveMillAndGrainMill\Http\Controllers\TankController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OliveMillAndGrainMill\Http\Requests\SaveTankRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['required', 'string', 'max:40', Rule::unique('mill_tanks', 'code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($id)]`
    - `description`: `['nullable', 'string', 'max:160']`
    - `material`: `['nullable', Rule::in(['INOX_AISI_304', 'INOX_AISI_316', 'CONCRETE', 'OTHER'])]`
    - `capacity_kg`: `['required', 'numeric', 'gt:0']`
    - `capacity_l`: `['nullable', 'numeric', 'gt:0']`
    - `temperature_c`: `['nullable', 'numeric', 'min:-10', 'max:60']`
    - `is_active`: `['nullable', 'boolean']`
    - `grid_row`: `['nullable', 'integer', 'min:1', 'max:50']`
    - `grid_col`: `['nullable', 'integer', 'min:1', 'max:50']`
    - `zone_label`: `['nullable', 'string', 'max:60']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\OliveMillAndGrainMill\Http\Resources\TankResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `description`: `$this->description`
  - `material`: `$this->material`
  - `capacity_kg`: `$this->capacity_kg`
  - `capacity_l`: `$this->capacity_l`
  - `stock_kg`: `$this->stock_kg`
  - `stock_l`: `$this->stock_l`
  - `category`: `$this->category?->value`
  - `origin_designation`: `$this->origin_designation?->value`
  - `lot_composition`: `$this->lot_composition`
  - `temperature_c`: `$this->temperature_c`
  - `is_active`: `$this->is_active`
  - `grid_row`: `$this->grid_row`
  - `grid_col`: `$this->grid_col`
  - `zone_label`: `$this->zone_label`
  - `fill_percent`: `$this->fillPercent()`
  - `free_kg`: `$this->freeKg()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/olive-mill/sian-tanks/{id}`

- **Route Name**: `olive-mill.tanks.destroy`
- **Action**: `Modules\OliveMillAndGrainMill\Http\Controllers\TankController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:olive_mill`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('tank_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

