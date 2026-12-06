# Modulo: TRANSPORTATION

Totale endpoint: **69**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/transportation/carriers` | `api.v1.transportation.carriers.index` | `Modules\Transportation\Http\Controllers\CarrierController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `POST` | `/api/v1/transportation/carriers` | `api.v1.transportation.carriers.store` | `Modules\Transportation\Http\Controllers\CarrierController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `GET|HEAD` | `/api/v1/transportation/carriers/{id}` | `api.v1.transportation.carriers.show` | `Modules\Transportation\Http\Controllers\CarrierController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `PUT` | `/api/v1/transportation/carriers/{id}` | `api.v1.transportation.carriers.update` | `Modules\Transportation\Http\Controllers\CarrierController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `DELETE` | `/api/v1/transportation/carriers/{id}` | `api.v1.transportation.carriers.destroy` | `Modules\Transportation\Http\Controllers\CarrierController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `GET|HEAD` | `/api/v1/transportation/dashboard` | `api.v1.transportation.dashboard` | `Modules\Transportation\Http\Controllers\DashboardController@summary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `GET|HEAD` | `/api/v1/transportation/freight-invoices` | `api.v1.transportation.freight-invoices.index` | `Modules\Transportation\Http\Controllers\FreightInvoiceController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `POST` | `/api/v1/transportation/freight-invoices` | `api.v1.transportation.freight-invoices.store` | `Modules\Transportation\Http\Controllers\FreightInvoiceController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `GET|HEAD` | `/api/v1/transportation/freight-invoices/{id}` | `api.v1.transportation.freight-invoices.show` | `Modules\Transportation\Http\Controllers\FreightInvoiceController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `PUT` | `/api/v1/transportation/freight-invoices/{id}` | `api.v1.transportation.freight-invoices.update` | `Modules\Transportation\Http\Controllers\FreightInvoiceController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `DELETE` | `/api/v1/transportation/freight-invoices/{id}` | `api.v1.transportation.freight-invoices.destroy` | `Modules\Transportation\Http\Controllers\FreightInvoiceController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `POST` | `/api/v1/transportation/freight-invoices/{id}/audit` | `api.v1.transportation.freight-invoices.audit` | `Modules\Transportation\Http\Controllers\FreightInvoiceController@audit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `POST` | `/api/v1/transportation/freight-invoices/{id}/dispute` | `api.v1.transportation.freight-invoices.dispute` | `Modules\Transportation\Http\Controllers\FreightInvoiceController@dispute` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `POST` | `/api/v1/transportation/freight-invoices/{id}/resolve-dispute` | `api.v1.transportation.freight-invoices.resolve-dispute` | `Modules\Transportation\Http\Controllers\FreightInvoiceController@resolveDispute` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `GET|HEAD` | `/api/v1/transportation/quotes` | `api.v1.transportation.quotes.index` | `Modules\Transportation\Http\Controllers\QuoteController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `POST` | `/api/v1/transportation/quotes` | `api.v1.transportation.quotes.store` | `Modules\Transportation\Http\Controllers\QuoteComparisonController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `GET|HEAD` | `/api/v1/transportation/quotes/{id}` | `api.v1.transportation.quotes.show` | `Modules\Transportation\Http\Controllers\QuoteController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `DELETE` | `/api/v1/transportation/quotes/{id}` | `api.v1.transportation.quotes.destroy` | `Modules\Transportation\Http\Controllers\QuoteController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `POST` | `/api/v1/transportation/quotes/{id}/award` | `api.v1.transportation.quotes.award` | `Modules\Transportation\Http\Controllers\QuoteComparisonController@award` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `POST` | `/api/v1/transportation/rates/calculate` | `api.v1.transportation.rates.calculate` | `Modules\Transportation\Http\Controllers\RateController@calculate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `GET|HEAD` | `/api/v1/transportation/tariff-bands` | `api.v1.transportation.tariff-bands.index` | `Modules\Transportation\Http\Controllers\TariffBandController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `POST` | `/api/v1/transportation/tariff-bands` | `api.v1.transportation.tariff-bands.store` | `Modules\Transportation\Http\Controllers\TariffBandController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `GET|HEAD` | `/api/v1/transportation/tariff-bands/{id}` | `api.v1.transportation.tariff-bands.show` | `Modules\Transportation\Http\Controllers\TariffBandController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `PUT` | `/api/v1/transportation/tariff-bands/{id}` | `api.v1.transportation.tariff-bands.update` | `Modules\Transportation\Http\Controllers\TariffBandController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `DELETE` | `/api/v1/transportation/tariff-bands/{id}` | `api.v1.transportation.tariff-bands.destroy` | `Modules\Transportation\Http\Controllers\TariffBandController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `GET|HEAD` | `/api/v1/transportation/tariff-surcharges` | `api.v1.transportation.tariff-surcharges.index` | `Modules\Transportation\Http\Controllers\TariffSurchargeController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `POST` | `/api/v1/transportation/tariff-surcharges` | `api.v1.transportation.tariff-surcharges.store` | `Modules\Transportation\Http\Controllers\TariffSurchargeController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `GET|HEAD` | `/api/v1/transportation/tariff-surcharges/{id}` | `api.v1.transportation.tariff-surcharges.show` | `Modules\Transportation\Http\Controllers\TariffSurchargeController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `PUT` | `/api/v1/transportation/tariff-surcharges/{id}` | `api.v1.transportation.tariff-surcharges.update` | `Modules\Transportation\Http\Controllers\TariffSurchargeController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `DELETE` | `/api/v1/transportation/tariff-surcharges/{id}` | `api.v1.transportation.tariff-surcharges.destroy` | `Modules\Transportation\Http\Controllers\TariffSurchargeController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `GET|HEAD` | `/api/v1/transportation/tariff-tables` | `api.v1.transportation.tariff-tables.index` | `Modules\Transportation\Http\Controllers\TariffTableController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `POST` | `/api/v1/transportation/tariff-tables` | `api.v1.transportation.tariff-tables.store` | `Modules\Transportation\Http\Controllers\TariffTableController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `GET|HEAD` | `/api/v1/transportation/tariff-tables/{id}` | `api.v1.transportation.tariff-tables.show` | `Modules\Transportation\Http\Controllers\TariffTableController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `PUT` | `/api/v1/transportation/tariff-tables/{id}` | `api.v1.transportation.tariff-tables.update` | `Modules\Transportation\Http\Controllers\TariffTableController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `DELETE` | `/api/v1/transportation/tariff-tables/{id}` | `api.v1.transportation.tariff-tables.destroy` | `Modules\Transportation\Http\Controllers\TariffTableController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `GET|HEAD` | `/api/v1/transportation/tracking-events` | `api.v1.transportation.tracking-events.index` | `Modules\Transportation\Http\Controllers\TrackingEventController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `POST` | `/api/v1/transportation/tracking-events` | `api.v1.transportation.tracking-events.store` | `Modules\Transportation\Http\Controllers\TrackingEventController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `GET|HEAD` | `/api/v1/transportation/tracking-events/{id}` | `api.v1.transportation.tracking-events.show` | `Modules\Transportation\Http\Controllers\TrackingEventController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `GET|HEAD` | `/api/v1/transportation/transport-orders` | `api.v1.transportation.transport-orders.index` | `Modules\Transportation\Http\Controllers\TransportOrderController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `POST` | `/api/v1/transportation/transport-orders` | `api.v1.transportation.transport-orders.store` | `Modules\Transportation\Http\Controllers\TransportOrderController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `GET|HEAD` | `/api/v1/transportation/transport-orders/{id}` | `api.v1.transportation.transport-orders.show` | `Modules\Transportation\Http\Controllers\TransportOrderController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `PUT` | `/api/v1/transportation/transport-orders/{id}` | `api.v1.transportation.transport-orders.update` | `Modules\Transportation\Http\Controllers\TransportOrderController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `DELETE` | `/api/v1/transportation/transport-orders/{id}` | `api.v1.transportation.transport-orders.destroy` | `Modules\Transportation\Http\Controllers\TransportOrderController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `POST` | `/api/v1/transportation/transport-orders/{id}/assign-carrier` | `api.v1.transportation.transport-orders.assign-carrier` | `Modules\Transportation\Http\Controllers\TransportOrderActionController@assignCarrier` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `POST` | `/api/v1/transportation/transport-orders/{id}/cancel` | `api.v1.transportation.transport-orders.cancel` | `Modules\Transportation\Http\Controllers\TransportOrderActionController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `POST` | `/api/v1/transportation/transport-orders/{id}/plan` | `api.v1.transportation.transport-orders.plan` | `Modules\Transportation\Http\Controllers\TransportOrderActionController@plan` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `GET|HEAD` | `/api/v1/transportation/trips` | `api.v1.transportation.trips.index` | `Modules\Transportation\Http\Controllers\TripController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `POST` | `/api/v1/transportation/trips` | `api.v1.transportation.trips.store` | `Modules\Transportation\Http\Controllers\TripController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `GET|HEAD` | `/api/v1/transportation/trips/{id}` | `api.v1.transportation.trips.show` | `Modules\Transportation\Http\Controllers\TripController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `PUT` | `/api/v1/transportation/trips/{id}` | `api.v1.transportation.trips.update` | `Modules\Transportation\Http\Controllers\TripController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `DELETE` | `/api/v1/transportation/trips/{id}` | `api.v1.transportation.trips.destroy` | `Modules\Transportation\Http\Controllers\TripController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `POST` | `/api/v1/transportation/trips/{id}/cancel` | `api.v1.transportation.trips.cancel` | `Modules\Transportation\Http\Controllers\TripActionController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `POST` | `/api/v1/transportation/trips/{id}/complete` | `api.v1.transportation.trips.complete` | `Modules\Transportation\Http\Controllers\TripActionController@complete` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `POST` | `/api/v1/transportation/trips/{id}/dispatch` | `api.v1.transportation.trips.dispatch` | `Modules\Transportation\Http\Controllers\TripActionController@dispatch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `POST` | `/api/v1/transportation/trips/{id}/orders` | `api.v1.transportation.trips.orders.add` | `Modules\Transportation\Http\Controllers\TripActionController@addOrders` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `DELETE` | `/api/v1/transportation/trips/{id}/orders/{orderId}` | `api.v1.transportation.trips.orders.remove` | `Modules\Transportation\Http\Controllers\TripActionController@removeOrder` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `POST` | `/api/v1/transportation/trips/{id}/start` | `api.v1.transportation.trips.start` | `Modules\Transportation\Http\Controllers\TripActionController@start` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `PUT` | `/api/v1/transportation/trips/{id}/stops/sequence` | `api.v1.transportation.trips.stops.sequence` | `Modules\Transportation\Http\Controllers\TripActionController@reorderStops` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `POST` | `/api/v1/transportation/trips/{id}/stops/{stopId}/complete` | `api.v1.transportation.trips.stops.complete` | `Modules\Transportation\Http\Controllers\TripActionController@completeStop` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `GET|HEAD` | `/api/v1/transportation/zone-prefixes` | `api.v1.transportation.zone-prefixes.index` | `Modules\Transportation\Http\Controllers\ZonePrefixController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `POST` | `/api/v1/transportation/zone-prefixes` | `api.v1.transportation.zone-prefixes.store` | `Modules\Transportation\Http\Controllers\ZonePrefixController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `PUT` | `/api/v1/transportation/zone-prefixes/{id}` | `api.v1.transportation.zone-prefixes.update` | `Modules\Transportation\Http\Controllers\ZonePrefixController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `DELETE` | `/api/v1/transportation/zone-prefixes/{id}` | `api.v1.transportation.zone-prefixes.destroy` | `Modules\Transportation\Http\Controllers\ZonePrefixController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `GET|HEAD` | `/api/v1/transportation/zones` | `api.v1.transportation.zones.index` | `Modules\Transportation\Http\Controllers\ZoneController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `POST` | `/api/v1/transportation/zones` | `api.v1.transportation.zones.store` | `Modules\Transportation\Http\Controllers\ZoneController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `GET|HEAD` | `/api/v1/transportation/zones/resolve` | `api.v1.transportation.zones.resolve` | `Modules\Transportation\Http\Controllers\ZoneController@resolve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `GET|HEAD` | `/api/v1/transportation/zones/{id}` | `api.v1.transportation.zones.show` | `Modules\Transportation\Http\Controllers\ZoneController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `PUT` | `/api/v1/transportation/zones/{id}` | `api.v1.transportation.zones.update` | `Modules\Transportation\Http\Controllers\ZoneController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |
| `DELETE` | `/api/v1/transportation/zones/{id}` | `api.v1.transportation.zones.destroy` | `Modules\Transportation\Http\Controllers\ZoneController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/transportation/carriers`

- **Route Name**: `api.v1.transportation.carriers.index`
- **Action**: `Modules\Transportation\Http\Controllers\CarrierController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `mode`: `['nullable', Rule::in(TmsCarrier::Modes)]`
  - `is_active`: `['nullable', 'boolean']`
  - `search`: `['nullable', 'string', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Transportation\Http\Resources\CarrierResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `mode`: `$this->mode`
  - `service_level`: `$this->service_level`
  - `currency`: `$this->currency`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `volumetric_kg_per_cbm`: `$this->volumetric_kg_per_cbm`
  - `ldm_weight_kg`: `$this->ldm_weight_kg`
  - `weight_tolerance_percent`: `$this->weight_tolerance_percent`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', TmsCarrier::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/transportation/carriers`

- **Route Name**: `api.v1.transportation.carriers.store`
- **Action**: `Modules\Transportation\Http\Controllers\CarrierController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Transportation\Http\Requests\CarrierRequest`
  - `prepareForValidation()`: `if (is_string($this->input('code'))) {
    $this->merge(['code' => strtoupper(trim($this->input('code')))]);
}`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['code' => ['required', 'string', 'max:30', $this->uniqueIn('tms_carriers', 'code')], 'name' => ['required', 'string', 'max:160'], 'mode' => ['sometimes', Rule::in(TmsCarrier::Modes)], 'service_level' => ['nullable', 'string', 'max:60'], 'currency' => ['sometimes', 'string', 'max:3', 'size:3'], 'is_active' => ['sometimes', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000'], 'volumetric_kg_per_cbm' => ['nullable', 'numeric', 'min:0', 'max:99999999'], 'ldm_weight_kg' => ['nullable', 'numeric', 'min:0', 'max:99999999'], 'weight_tolerance_percent' => ['sometimes', 'numeric', 'min:0', 'max:100']]);
return $rules;`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Transportation\Http\Resources\CarrierResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `mode`: `$this->mode`
  - `service_level`: `$this->service_level`
  - `currency`: `$this->currency`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `volumetric_kg_per_cbm`: `$this->volumetric_kg_per_cbm`
  - `ldm_weight_kg`: `$this->ldm_weight_kg`
  - `weight_tolerance_percent`: `$this->weight_tolerance_percent`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', TmsCarrier::class`
- **Service / Action Calls**: `$this->service->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/transportation/carriers/{id}`

- **Route Name**: `api.v1.transportation.carriers.show`
- **Action**: `Modules\Transportation\Http\Controllers\CarrierController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Transportation\Http\Resources\CarrierResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `mode`: `$this->mode`
  - `service_level`: `$this->service_level`
  - `currency`: `$this->currency`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `volumetric_kg_per_cbm`: `$this->volumetric_kg_per_cbm`
  - `ldm_weight_kg`: `$this->ldm_weight_kg`
  - `weight_tolerance_percent`: `$this->weight_tolerance_percent`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $record`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/transportation/carriers/{id}`

- **Route Name**: `api.v1.transportation.carriers.update`
- **Action**: `Modules\Transportation\Http\Controllers\CarrierController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Transportation\Http\Requests\CarrierRequest`
  - `prepareForValidation()`: `if (is_string($this->input('code'))) {
    $this->merge(['code' => strtoupper(trim($this->input('code')))]);
}`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['code' => ['required', 'string', 'max:30', $this->uniqueIn('tms_carriers', 'code')], 'name' => ['required', 'string', 'max:160'], 'mode' => ['sometimes', Rule::in(TmsCarrier::Modes)], 'service_level' => ['nullable', 'string', 'max:60'], 'currency' => ['sometimes', 'string', 'max:3', 'size:3'], 'is_active' => ['sometimes', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000'], 'volumetric_kg_per_cbm' => ['nullable', 'numeric', 'min:0', 'max:99999999'], 'ldm_weight_kg' => ['nullable', 'numeric', 'min:0', 'max:99999999'], 'weight_tolerance_percent' => ['sometimes', 'numeric', 'min:0', 'max:100']]);
return $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Transportation\Http\Resources\CarrierResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `mode`: `$this->mode`
  - `service_level`: `$this->service_level`
  - `currency`: `$this->currency`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `volumetric_kg_per_cbm`: `$this->volumetric_kg_per_cbm`
  - `ldm_weight_kg`: `$this->ldm_weight_kg`
  - `weight_tolerance_percent`: `$this->weight_tolerance_percent`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->service->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/transportation/carriers/{id}`

- **Route Name**: `api.v1.transportation.carriers.destroy`
- **Action**: `Modules\Transportation\Http\Controllers\CarrierController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $record`
- **Service / Action Calls**: `$this->service->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/transportation/dashboard`

- **Route Name**: `api.v1.transportation.dashboard`
- **Action**: `Modules\Transportation\Http\Controllers\DashboardController@summary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `days`: `['nullable', 'integer', 'min:1', 'max:365']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->dashboard->summary($this->tenantId(), (int) ($data['days'] ?? 30))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', TmsTransportOrder::class`
- **Service / Action Calls**: `$this->dashboard->summary()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/transportation/freight-invoices`

- **Route Name**: `api.v1.transportation.freight-invoices.index`
- **Action**: `Modules\Transportation\Http\Controllers\FreightInvoiceController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `carrier_id`: `['nullable', 'uuid']`
  - `audit_status`: `['nullable', Rule::in(TmsFreightInvoice::AuditStatuses)]`
  - `dispute_status`: `['nullable', Rule::in(TmsFreightInvoice::DisputeStatuses)]`
  - `from`: `['nullable', 'date_format:Y-m-d']`
  - `to`: `['nullable', 'date_format:Y-m-d']`
  - `search`: `['nullable', 'string', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Transportation\Http\Resources\FreightInvoiceResource`
  - `id`: `$this->id`
  - `carrier_id`: `$this->carrier_id`
  - `invoice_number`: `$this->invoice_number`
  - `invoice_date`: `$this->invoice_date->toDateString()`
  - `currency`: `$this->currency`
  - `total_amount`: `$this->total_amount`
  - `expected_total`: `$this->expected_total`
  - `variance_amount`: `$this->variance_amount`
  - `tolerance_percent`: `$this->tolerance_percent`
  - `audit_status`: `$this->audit_status`
  - `dispute_status`: `$this->dispute_status`
  - `dispute_reason`: `$this->dispute_reason`
  - `resolution_note`: `$this->resolution_note`
  - `credited_amount`: `$this->credited_amount`
  - `audited_at`: `$this->audited_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `carrier`: `$this->whenLoaded('carrier', fn(): ?array => $this->carrier !== null ? ['id' => $this->carrier->id, 'code' => $this->carrier->code, 'name' => $this->carrier->name] : null)`
  - `lines`: `FreightInvoiceLineResource::collection($this->whenLoaded('lines'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Transportation\Http\Resources\FreightInvoiceLineResource`**:
    - `id`: `$this->id`
    - `freight_invoice_id`: `$this->freight_invoice_id`
    - `transport_order_id`: `$this->transport_order_id`
    - `description`: `$this->description`
    - `billed_amount`: `$this->billed_amount`
    - `expected_amount`: `$this->expected_amount`
    - `variance_amount`: `$this->variance_amount`
    - `variance_percent`: `$this->variance_percent`
    - `audit_status`: `$this->audit_status`
    - `billed_weight_kg`: `$this->billed_weight_kg`
    - `expected_weight_kg`: `$this->expected_weight_kg`
    - `chargeable_weight_kg`: `$this->chargeable_weight_kg`
    - `weight_variance_kg`: `$this->weight_variance_kg`
    - `weight_finding`: `$this->weight_finding`
    - `purchase_order_id`: `$this->purchase_order_id`
    - `delivery_note_reference`: `$this->delivery_note_reference`
    - `order_number`: `$this->whenLoaded('transportOrder', fn(): ?string => $this->transportOrder?->number)`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', TmsFreightInvoice::class`
- **Eager Loading (`with`/`load`)**: `['carrier:id,code,name', 'lines.transportOrder:id,number']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/transportation/freight-invoices`

- **Route Name**: `api.v1.transportation.freight-invoices.store`
- **Action**: `Modules\Transportation\Http\Controllers\FreightInvoiceController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Transportation\Http\Requests\FreightInvoiceRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['invoice_number' => ['required', 'string', 'max:60', $this->uniqueIn('tms_freight_invoices', 'invoice_number', ['carrier_id'])], 'invoice_date' => ['required', 'date_format:Y-m-d'], 'currency' => ['nullable', 'string', 'size:3'], 'notes' => ['nullable', 'string', 'max:5000']]);
$lines = ['lines' => [$this->isMethod('POST') ? 'required' : 'sometimes', 'array', 'min:1', 'max:500'], 'lines.*.transport_order_id' => ['nullable', 'uuid', $this->ownRow('tms_transport_orders')], 'lines.*.description' => ['nullable', 'string', 'max:255'], 'lines.*.billed_amount' => ['required', 'numeric', 'min:0', 'max:9999999999'], 'lines.*.billed_weight_kg' => ['nullable', 'numeric', 'min:0', 'max:9999999'], 'lines.*.purchase_order_id' => ['nullable', 'uuid', $this->ownRow('purchase_orders')], 'lines.*.delivery_note_reference' => ['nullable', 'string', 'max:60']];
return $this->isMethod('POST') ? ['carrier_id' => ['required', 'uuid', $this->ownRow('tms_carriers')], ...$rules, ...$lines] : [...$rules, ...$lines];`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Transportation\Http\Resources\FreightInvoiceResource`
  - `id`: `$this->id`
  - `carrier_id`: `$this->carrier_id`
  - `invoice_number`: `$this->invoice_number`
  - `invoice_date`: `$this->invoice_date->toDateString()`
  - `currency`: `$this->currency`
  - `total_amount`: `$this->total_amount`
  - `expected_total`: `$this->expected_total`
  - `variance_amount`: `$this->variance_amount`
  - `tolerance_percent`: `$this->tolerance_percent`
  - `audit_status`: `$this->audit_status`
  - `dispute_status`: `$this->dispute_status`
  - `dispute_reason`: `$this->dispute_reason`
  - `resolution_note`: `$this->resolution_note`
  - `credited_amount`: `$this->credited_amount`
  - `audited_at`: `$this->audited_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `carrier`: `$this->whenLoaded('carrier', fn(): ?array => $this->carrier !== null ? ['id' => $this->carrier->id, 'code' => $this->carrier->code, 'name' => $this->carrier->name] : null)`
  - `lines`: `FreightInvoiceLineResource::collection($this->whenLoaded('lines'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Transportation\Http\Resources\FreightInvoiceLineResource`**:
    - `id`: `$this->id`
    - `freight_invoice_id`: `$this->freight_invoice_id`
    - `transport_order_id`: `$this->transport_order_id`
    - `description`: `$this->description`
    - `billed_amount`: `$this->billed_amount`
    - `expected_amount`: `$this->expected_amount`
    - `variance_amount`: `$this->variance_amount`
    - `variance_percent`: `$this->variance_percent`
    - `audit_status`: `$this->audit_status`
    - `billed_weight_kg`: `$this->billed_weight_kg`
    - `expected_weight_kg`: `$this->expected_weight_kg`
    - `chargeable_weight_kg`: `$this->chargeable_weight_kg`
    - `weight_variance_kg`: `$this->weight_variance_kg`
    - `weight_finding`: `$this->weight_finding`
    - `purchase_order_id`: `$this->purchase_order_id`
    - `delivery_note_reference`: `$this->delivery_note_reference`
    - `order_number`: `$this->whenLoaded('transportOrder', fn(): ?string => $this->transportOrder?->number)`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', TmsFreightInvoice::class`
- **Service / Action Calls**: `$this->invoices->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/transportation/freight-invoices/{id}`

- **Route Name**: `api.v1.transportation.freight-invoices.show`
- **Action**: `Modules\Transportation\Http\Controllers\FreightInvoiceController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Transportation\Http\Resources\FreightInvoiceResource`
  - `id`: `$this->id`
  - `carrier_id`: `$this->carrier_id`
  - `invoice_number`: `$this->invoice_number`
  - `invoice_date`: `$this->invoice_date->toDateString()`
  - `currency`: `$this->currency`
  - `total_amount`: `$this->total_amount`
  - `expected_total`: `$this->expected_total`
  - `variance_amount`: `$this->variance_amount`
  - `tolerance_percent`: `$this->tolerance_percent`
  - `audit_status`: `$this->audit_status`
  - `dispute_status`: `$this->dispute_status`
  - `dispute_reason`: `$this->dispute_reason`
  - `resolution_note`: `$this->resolution_note`
  - `credited_amount`: `$this->credited_amount`
  - `audited_at`: `$this->audited_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `carrier`: `$this->whenLoaded('carrier', fn(): ?array => $this->carrier !== null ? ['id' => $this->carrier->id, 'code' => $this->carrier->code, 'name' => $this->carrier->name] : null)`
  - `lines`: `FreightInvoiceLineResource::collection($this->whenLoaded('lines'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Transportation\Http\Resources\FreightInvoiceLineResource`**:
    - `id`: `$this->id`
    - `freight_invoice_id`: `$this->freight_invoice_id`
    - `transport_order_id`: `$this->transport_order_id`
    - `description`: `$this->description`
    - `billed_amount`: `$this->billed_amount`
    - `expected_amount`: `$this->expected_amount`
    - `variance_amount`: `$this->variance_amount`
    - `variance_percent`: `$this->variance_percent`
    - `audit_status`: `$this->audit_status`
    - `billed_weight_kg`: `$this->billed_weight_kg`
    - `expected_weight_kg`: `$this->expected_weight_kg`
    - `chargeable_weight_kg`: `$this->chargeable_weight_kg`
    - `weight_variance_kg`: `$this->weight_variance_kg`
    - `weight_finding`: `$this->weight_finding`
    - `purchase_order_id`: `$this->purchase_order_id`
    - `delivery_note_reference`: `$this->delivery_note_reference`
    - `order_number`: `$this->whenLoaded('transportOrder', fn(): ?string => $this->transportOrder?->number)`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $record`
- **Eager Loading (`with`/`load`)**: `['carrier:id,code,name', 'lines.transportOrder:id,number']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/transportation/freight-invoices/{id}`

- **Route Name**: `api.v1.transportation.freight-invoices.update`
- **Action**: `Modules\Transportation\Http\Controllers\FreightInvoiceController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Transportation\Http\Requests\FreightInvoiceRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['invoice_number' => ['required', 'string', 'max:60', $this->uniqueIn('tms_freight_invoices', 'invoice_number', ['carrier_id'])], 'invoice_date' => ['required', 'date_format:Y-m-d'], 'currency' => ['nullable', 'string', 'size:3'], 'notes' => ['nullable', 'string', 'max:5000']]);
$lines = ['lines' => [$this->isMethod('POST') ? 'required' : 'sometimes', 'array', 'min:1', 'max:500'], 'lines.*.transport_order_id' => ['nullable', 'uuid', $this->ownRow('tms_transport_orders')], 'lines.*.description' => ['nullable', 'string', 'max:255'], 'lines.*.billed_amount' => ['required', 'numeric', 'min:0', 'max:9999999999'], 'lines.*.billed_weight_kg' => ['nullable', 'numeric', 'min:0', 'max:9999999'], 'lines.*.purchase_order_id' => ['nullable', 'uuid', $this->ownRow('purchase_orders')], 'lines.*.delivery_note_reference' => ['nullable', 'string', 'max:60']];
return $this->isMethod('POST') ? ['carrier_id' => ['required', 'uuid', $this->ownRow('tms_carriers')], ...$rules, ...$lines] : [...$rules, ...$lines];`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Transportation\Http\Resources\FreightInvoiceResource`
  - `id`: `$this->id`
  - `carrier_id`: `$this->carrier_id`
  - `invoice_number`: `$this->invoice_number`
  - `invoice_date`: `$this->invoice_date->toDateString()`
  - `currency`: `$this->currency`
  - `total_amount`: `$this->total_amount`
  - `expected_total`: `$this->expected_total`
  - `variance_amount`: `$this->variance_amount`
  - `tolerance_percent`: `$this->tolerance_percent`
  - `audit_status`: `$this->audit_status`
  - `dispute_status`: `$this->dispute_status`
  - `dispute_reason`: `$this->dispute_reason`
  - `resolution_note`: `$this->resolution_note`
  - `credited_amount`: `$this->credited_amount`
  - `audited_at`: `$this->audited_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `carrier`: `$this->whenLoaded('carrier', fn(): ?array => $this->carrier !== null ? ['id' => $this->carrier->id, 'code' => $this->carrier->code, 'name' => $this->carrier->name] : null)`
  - `lines`: `FreightInvoiceLineResource::collection($this->whenLoaded('lines'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Transportation\Http\Resources\FreightInvoiceLineResource`**:
    - `id`: `$this->id`
    - `freight_invoice_id`: `$this->freight_invoice_id`
    - `transport_order_id`: `$this->transport_order_id`
    - `description`: `$this->description`
    - `billed_amount`: `$this->billed_amount`
    - `expected_amount`: `$this->expected_amount`
    - `variance_amount`: `$this->variance_amount`
    - `variance_percent`: `$this->variance_percent`
    - `audit_status`: `$this->audit_status`
    - `billed_weight_kg`: `$this->billed_weight_kg`
    - `expected_weight_kg`: `$this->expected_weight_kg`
    - `chargeable_weight_kg`: `$this->chargeable_weight_kg`
    - `weight_variance_kg`: `$this->weight_variance_kg`
    - `weight_finding`: `$this->weight_finding`
    - `purchase_order_id`: `$this->purchase_order_id`
    - `delivery_note_reference`: `$this->delivery_note_reference`
    - `order_number`: `$this->whenLoaded('transportOrder', fn(): ?string => $this->transportOrder?->number)`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->invoices->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/transportation/freight-invoices/{id}`

- **Route Name**: `api.v1.transportation.freight-invoices.destroy`
- **Action**: `Modules\Transportation\Http\Controllers\FreightInvoiceController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $record`
- **Service / Action Calls**: `$this->invoices->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/transportation/freight-invoices/{id}/audit`

- **Route Name**: `api.v1.transportation.freight-invoices.audit`
- **Action**: `Modules\Transportation\Http\Controllers\FreightInvoiceController@audit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `tolerance_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Transportation\Http\Resources\FreightInvoiceResource`
  - `id`: `$this->id`
  - `carrier_id`: `$this->carrier_id`
  - `invoice_number`: `$this->invoice_number`
  - `invoice_date`: `$this->invoice_date->toDateString()`
  - `currency`: `$this->currency`
  - `total_amount`: `$this->total_amount`
  - `expected_total`: `$this->expected_total`
  - `variance_amount`: `$this->variance_amount`
  - `tolerance_percent`: `$this->tolerance_percent`
  - `audit_status`: `$this->audit_status`
  - `dispute_status`: `$this->dispute_status`
  - `dispute_reason`: `$this->dispute_reason`
  - `resolution_note`: `$this->resolution_note`
  - `credited_amount`: `$this->credited_amount`
  - `audited_at`: `$this->audited_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `carrier`: `$this->whenLoaded('carrier', fn(): ?array => $this->carrier !== null ? ['id' => $this->carrier->id, 'code' => $this->carrier->code, 'name' => $this->carrier->name] : null)`
  - `lines`: `FreightInvoiceLineResource::collection($this->whenLoaded('lines'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Transportation\Http\Resources\FreightInvoiceLineResource`**:
    - `id`: `$this->id`
    - `freight_invoice_id`: `$this->freight_invoice_id`
    - `transport_order_id`: `$this->transport_order_id`
    - `description`: `$this->description`
    - `billed_amount`: `$this->billed_amount`
    - `expected_amount`: `$this->expected_amount`
    - `variance_amount`: `$this->variance_amount`
    - `variance_percent`: `$this->variance_percent`
    - `audit_status`: `$this->audit_status`
    - `billed_weight_kg`: `$this->billed_weight_kg`
    - `expected_weight_kg`: `$this->expected_weight_kg`
    - `chargeable_weight_kg`: `$this->chargeable_weight_kg`
    - `weight_variance_kg`: `$this->weight_variance_kg`
    - `weight_finding`: `$this->weight_finding`
    - `purchase_order_id`: `$this->purchase_order_id`
    - `delivery_note_reference`: `$this->delivery_note_reference`
    - `order_number`: `$this->whenLoaded('transportOrder', fn(): ?string => $this->transportOrder?->number)`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->invoices->audit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/transportation/freight-invoices/{id}/dispute`

- **Route Name**: `api.v1.transportation.freight-invoices.dispute`
- **Action**: `Modules\Transportation\Http\Controllers\FreightInvoiceController@dispute`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `reason`: `['required', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Transportation\Http\Resources\FreightInvoiceResource`
  - `id`: `$this->id`
  - `carrier_id`: `$this->carrier_id`
  - `invoice_number`: `$this->invoice_number`
  - `invoice_date`: `$this->invoice_date->toDateString()`
  - `currency`: `$this->currency`
  - `total_amount`: `$this->total_amount`
  - `expected_total`: `$this->expected_total`
  - `variance_amount`: `$this->variance_amount`
  - `tolerance_percent`: `$this->tolerance_percent`
  - `audit_status`: `$this->audit_status`
  - `dispute_status`: `$this->dispute_status`
  - `dispute_reason`: `$this->dispute_reason`
  - `resolution_note`: `$this->resolution_note`
  - `credited_amount`: `$this->credited_amount`
  - `audited_at`: `$this->audited_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `carrier`: `$this->whenLoaded('carrier', fn(): ?array => $this->carrier !== null ? ['id' => $this->carrier->id, 'code' => $this->carrier->code, 'name' => $this->carrier->name] : null)`
  - `lines`: `FreightInvoiceLineResource::collection($this->whenLoaded('lines'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Transportation\Http\Resources\FreightInvoiceLineResource`**:
    - `id`: `$this->id`
    - `freight_invoice_id`: `$this->freight_invoice_id`
    - `transport_order_id`: `$this->transport_order_id`
    - `description`: `$this->description`
    - `billed_amount`: `$this->billed_amount`
    - `expected_amount`: `$this->expected_amount`
    - `variance_amount`: `$this->variance_amount`
    - `variance_percent`: `$this->variance_percent`
    - `audit_status`: `$this->audit_status`
    - `billed_weight_kg`: `$this->billed_weight_kg`
    - `expected_weight_kg`: `$this->expected_weight_kg`
    - `chargeable_weight_kg`: `$this->chargeable_weight_kg`
    - `weight_variance_kg`: `$this->weight_variance_kg`
    - `weight_finding`: `$this->weight_finding`
    - `purchase_order_id`: `$this->purchase_order_id`
    - `delivery_note_reference`: `$this->delivery_note_reference`
    - `order_number`: `$this->whenLoaded('transportOrder', fn(): ?string => $this->transportOrder?->number)`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->invoices->dispute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/transportation/freight-invoices/{id}/resolve-dispute`

- **Route Name**: `api.v1.transportation.freight-invoices.resolve-dispute`
- **Action**: `Modules\Transportation\Http\Controllers\FreightInvoiceController@resolveDispute`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `resolution`: `['required', Rule::in(['accepted', 'credited', 'rejected'])]`
  - `note`: `['required', 'string', 'max:2000']`
  - `credited_amount`: `['nullable', 'numeric', 'gt:0', 'max:9999999999']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Transportation\Http\Resources\FreightInvoiceResource`
  - `id`: `$this->id`
  - `carrier_id`: `$this->carrier_id`
  - `invoice_number`: `$this->invoice_number`
  - `invoice_date`: `$this->invoice_date->toDateString()`
  - `currency`: `$this->currency`
  - `total_amount`: `$this->total_amount`
  - `expected_total`: `$this->expected_total`
  - `variance_amount`: `$this->variance_amount`
  - `tolerance_percent`: `$this->tolerance_percent`
  - `audit_status`: `$this->audit_status`
  - `dispute_status`: `$this->dispute_status`
  - `dispute_reason`: `$this->dispute_reason`
  - `resolution_note`: `$this->resolution_note`
  - `credited_amount`: `$this->credited_amount`
  - `audited_at`: `$this->audited_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `carrier`: `$this->whenLoaded('carrier', fn(): ?array => $this->carrier !== null ? ['id' => $this->carrier->id, 'code' => $this->carrier->code, 'name' => $this->carrier->name] : null)`
  - `lines`: `FreightInvoiceLineResource::collection($this->whenLoaded('lines'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Transportation\Http\Resources\FreightInvoiceLineResource`**:
    - `id`: `$this->id`
    - `freight_invoice_id`: `$this->freight_invoice_id`
    - `transport_order_id`: `$this->transport_order_id`
    - `description`: `$this->description`
    - `billed_amount`: `$this->billed_amount`
    - `expected_amount`: `$this->expected_amount`
    - `variance_amount`: `$this->variance_amount`
    - `variance_percent`: `$this->variance_percent`
    - `audit_status`: `$this->audit_status`
    - `billed_weight_kg`: `$this->billed_weight_kg`
    - `expected_weight_kg`: `$this->expected_weight_kg`
    - `chargeable_weight_kg`: `$this->chargeable_weight_kg`
    - `weight_variance_kg`: `$this->weight_variance_kg`
    - `weight_finding`: `$this->weight_finding`
    - `purchase_order_id`: `$this->purchase_order_id`
    - `delivery_note_reference`: `$this->delivery_note_reference`
    - `order_number`: `$this->whenLoaded('transportOrder', fn(): ?string => $this->transportOrder?->number)`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->invoices->resolveDispute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/transportation/quotes`

- **Route Name**: `api.v1.transportation.quotes.index`
- **Action**: `Modules\Transportation\Http\Controllers\QuoteController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', Rule::in(TmsQuote::Statuses)]`
  - `transport_order_id`: `['nullable', 'uuid']`
  - `from`: `['nullable', 'date_format:Y-m-d']`
  - `to`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Transportation\Http\Resources\QuoteResource`
  - `id`: `$this->id`
  - `reference`: `$this->reference`
  - `transport_order_id`: `$this->transport_order_id`
  - `ship_date`: `$this->ship_date->toDateString()`
  - `weight_kg`: `$this->weight_kg`
  - `distance_km`: `$this->distance_km`
  - `origin_zone`: `$this->origin_zone`
  - `destination_zone`: `$this->destination_zone`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `offers`: `$this->offers`
  - `awarded_carrier_id`: `$this->awarded_carrier_id`
  - `awarded_amount`: `$this->awarded_amount`
  - `awarded_at`: `$this->awarded_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', TmsQuote::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/transportation/quotes`

- **Route Name**: `api.v1.transportation.quotes.store`
- **Action**: `Modules\Transportation\Http\Controllers\QuoteComparisonController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `reference`: `['nullable', 'string', 'max:100']`
  - `transport_order_id`: `['nullable', 'uuid', Rule::exists('tms_transport_orders', 'id')->where('tenant_id', $this->tenantId())->whereNull('deleted_at')]`
  - `weight_kg`: `['required_without:transport_order_id', 'nullable', 'numeric', 'gt:0', 'max:9999999']`
  - `distance_km`: `['nullable', 'numeric', 'min:0', 'max:99999']`
  - `origin_zone`: `['nullable', 'string', 'max:30']`
  - `destination_zone`: `['nullable', 'string', 'max:30']`
  - `ship_date`: `['nullable', 'date_format:Y-m-d']`
  - `currency`: `['nullable', 'string', 'size:3']`
  - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Transportation\Http\Resources\QuoteResource`
  - `id`: `$this->id`
  - `reference`: `$this->reference`
  - `transport_order_id`: `$this->transport_order_id`
  - `ship_date`: `$this->ship_date->toDateString()`
  - `weight_kg`: `$this->weight_kg`
  - `distance_km`: `$this->distance_km`
  - `origin_zone`: `$this->origin_zone`
  - `destination_zone`: `$this->destination_zone`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `offers`: `$this->offers`
  - `awarded_carrier_id`: `$this->awarded_carrier_id`
  - `awarded_amount`: `$this->awarded_amount`
  - `awarded_at`: `$this->awarded_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', TmsQuote::class`
- **Service / Action Calls**: `$this->quotes->compare()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/transportation/quotes/{id}`

- **Route Name**: `api.v1.transportation.quotes.show`
- **Action**: `Modules\Transportation\Http\Controllers\QuoteController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Transportation\Http\Resources\QuoteResource`
  - `id`: `$this->id`
  - `reference`: `$this->reference`
  - `transport_order_id`: `$this->transport_order_id`
  - `ship_date`: `$this->ship_date->toDateString()`
  - `weight_kg`: `$this->weight_kg`
  - `distance_km`: `$this->distance_km`
  - `origin_zone`: `$this->origin_zone`
  - `destination_zone`: `$this->destination_zone`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `offers`: `$this->offers`
  - `awarded_carrier_id`: `$this->awarded_carrier_id`
  - `awarded_amount`: `$this->awarded_amount`
  - `awarded_at`: `$this->awarded_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $record`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/transportation/quotes/{id}`

- **Route Name**: `api.v1.transportation.quotes.destroy`
- **Action**: `Modules\Transportation\Http\Controllers\QuoteController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $record`
- **Service / Action Calls**: `$this->service->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/transportation/quotes/{id}/award`

- **Route Name**: `api.v1.transportation.quotes.award`
- **Action**: `Modules\Transportation\Http\Controllers\QuoteComparisonController@award`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `carrier_id`: `['required', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Transportation\Http\Resources\QuoteResource`
  - `id`: `$this->id`
  - `reference`: `$this->reference`
  - `transport_order_id`: `$this->transport_order_id`
  - `ship_date`: `$this->ship_date->toDateString()`
  - `weight_kg`: `$this->weight_kg`
  - `distance_km`: `$this->distance_km`
  - `origin_zone`: `$this->origin_zone`
  - `destination_zone`: `$this->destination_zone`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `offers`: `$this->offers`
  - `awarded_carrier_id`: `$this->awarded_carrier_id`
  - `awarded_amount`: `$this->awarded_amount`
  - `awarded_at`: `$this->awarded_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->quotes->award()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/transportation/rates/calculate`

- **Route Name**: `api.v1.transportation.rates.calculate`
- **Action**: `Modules\Transportation\Http\Controllers\RateController@calculate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Transportation\Http\Requests\RateCalculationRequest`
  - **Regole**:
    - `carrier_id`: `['required', 'uuid', Rule::exists('tms_carriers', 'id')->where('tenant_id', (string) app(TenantContext::class)->getTenantId())->whereNull('deleted_at')]`
    - `weight_kg`: `['required', 'numeric', 'gt:0', 'max:9999999']`
    - `volume_cbm`: `['nullable', 'numeric', 'min:0', 'max:9999999']`
    - `loading_meters`: `['nullable', 'numeric', 'min:0', 'max:9999']`
    - `distance_km`: `['nullable', 'numeric', 'min:0', 'max:99999']`
    - `origin_zone`: `['nullable', 'string', 'max:30']`
    - `destination_zone`: `['nullable', 'string', 'max:30']`
    - `origin_country`: `['nullable', 'string', 'size:2']`
    - `origin_postcode`: `['nullable', 'string', 'max:12']`
    - `destination_country`: `['nullable', 'string', 'size:2']`
    - `destination_postcode`: `['nullable', 'string', 'max:12']`
    - `surcharges`: `['nullable', 'array', 'max:10']`
    - `surcharges.*`: `['string', Rule::in(TmsTariffSurcharge::OnRequest)]`
    - `date`: `['nullable', 'date_format:Y-m-d']`
    - `currency`: `['nullable', 'string', 'size:3']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $offer])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', TmsTariffTable::class`
- **Service / Action Calls**: `$this->rates->chargeableWeight()`, `$this->rates->zoneOf()`, `$this->rates->rate()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($offer === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/transportation/tariff-bands`

- **Route Name**: `api.v1.transportation.tariff-bands.index`
- **Action**: `Modules\Transportation\Http\Controllers\TariffBandController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `tariff_table_id`: `['nullable', 'uuid']`
  - `origin_zone`: `['nullable', 'string', 'max:100']`
  - `destination_zone`: `['nullable', 'string', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Transportation\Http\Resources\TariffBandResource`
  - `id`: `$this->id`
  - `tariff_table_id`: `$this->tariff_table_id`
  - `origin_zone`: `$this->origin_zone`
  - `destination_zone`: `$this->destination_zone`
  - `weight_from_kg`: `$this->weight_from_kg`
  - `weight_to_kg`: `$this->weight_to_kg`
  - `distance_from_km`: `$this->distance_from_km`
  - `distance_to_km`: `$this->distance_to_km`
  - `fixed_amount`: `$this->fixed_amount`
  - `price_per_kg`: `$this->price_per_kg`
  - `price_per_km`: `$this->price_per_km`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', TmsTariffBand::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/transportation/tariff-bands`

- **Route Name**: `api.v1.transportation.tariff-bands.store`
- **Action**: `Modules\Transportation\Http\Controllers\TariffBandController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Transportation\Http\Requests\TariffBandRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['origin_zone' => ['nullable', 'string', 'max:30'], 'destination_zone' => ['nullable', 'string', 'max:30'], 'weight_from_kg' => ['sometimes', 'numeric', 'min:0', 'max:9999999999'], 'weight_to_kg' => ['nullable', 'numeric', 'min:0', 'max:9999999999'], 'distance_from_km' => ['sometimes', 'numeric', 'min:0', 'max:9999999999'], 'distance_to_km' => ['nullable', 'numeric', 'min:0', 'max:9999999999'], 'fixed_amount' => ['sometimes', 'numeric', 'min:0', 'max:9999999999'], 'price_per_kg' => ['sometimes', 'numeric', 'min:0', 'max:9999999999'], 'price_per_km' => ['sometimes', 'numeric', 'min:0', 'max:9999999999']]);
return $this->isMethod('POST') ? ['tariff_table_id' => ['required', 'uuid', $this->ownRow('tms_tariff_tables')], ...$rules] : $rules;`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Transportation\Http\Resources\TariffBandResource`
  - `id`: `$this->id`
  - `tariff_table_id`: `$this->tariff_table_id`
  - `origin_zone`: `$this->origin_zone`
  - `destination_zone`: `$this->destination_zone`
  - `weight_from_kg`: `$this->weight_from_kg`
  - `weight_to_kg`: `$this->weight_to_kg`
  - `distance_from_km`: `$this->distance_from_km`
  - `distance_to_km`: `$this->distance_to_km`
  - `fixed_amount`: `$this->fixed_amount`
  - `price_per_kg`: `$this->price_per_kg`
  - `price_per_km`: `$this->price_per_km`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', TmsTariffBand::class`
- **Service / Action Calls**: `$this->service->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/transportation/tariff-bands/{id}`

- **Route Name**: `api.v1.transportation.tariff-bands.show`
- **Action**: `Modules\Transportation\Http\Controllers\TariffBandController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Transportation\Http\Resources\TariffBandResource`
  - `id`: `$this->id`
  - `tariff_table_id`: `$this->tariff_table_id`
  - `origin_zone`: `$this->origin_zone`
  - `destination_zone`: `$this->destination_zone`
  - `weight_from_kg`: `$this->weight_from_kg`
  - `weight_to_kg`: `$this->weight_to_kg`
  - `distance_from_km`: `$this->distance_from_km`
  - `distance_to_km`: `$this->distance_to_km`
  - `fixed_amount`: `$this->fixed_amount`
  - `price_per_kg`: `$this->price_per_kg`
  - `price_per_km`: `$this->price_per_km`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $record`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/transportation/tariff-bands/{id}`

- **Route Name**: `api.v1.transportation.tariff-bands.update`
- **Action**: `Modules\Transportation\Http\Controllers\TariffBandController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Transportation\Http\Requests\TariffBandRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['origin_zone' => ['nullable', 'string', 'max:30'], 'destination_zone' => ['nullable', 'string', 'max:30'], 'weight_from_kg' => ['sometimes', 'numeric', 'min:0', 'max:9999999999'], 'weight_to_kg' => ['nullable', 'numeric', 'min:0', 'max:9999999999'], 'distance_from_km' => ['sometimes', 'numeric', 'min:0', 'max:9999999999'], 'distance_to_km' => ['nullable', 'numeric', 'min:0', 'max:9999999999'], 'fixed_amount' => ['sometimes', 'numeric', 'min:0', 'max:9999999999'], 'price_per_kg' => ['sometimes', 'numeric', 'min:0', 'max:9999999999'], 'price_per_km' => ['sometimes', 'numeric', 'min:0', 'max:9999999999']]);
return $this->isMethod('POST') ? ['tariff_table_id' => ['required', 'uuid', $this->ownRow('tms_tariff_tables')], ...$rules] : $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Transportation\Http\Resources\TariffBandResource`
  - `id`: `$this->id`
  - `tariff_table_id`: `$this->tariff_table_id`
  - `origin_zone`: `$this->origin_zone`
  - `destination_zone`: `$this->destination_zone`
  - `weight_from_kg`: `$this->weight_from_kg`
  - `weight_to_kg`: `$this->weight_to_kg`
  - `distance_from_km`: `$this->distance_from_km`
  - `distance_to_km`: `$this->distance_to_km`
  - `fixed_amount`: `$this->fixed_amount`
  - `price_per_kg`: `$this->price_per_kg`
  - `price_per_km`: `$this->price_per_km`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->service->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/transportation/tariff-bands/{id}`

- **Route Name**: `api.v1.transportation.tariff-bands.destroy`
- **Action**: `Modules\Transportation\Http\Controllers\TariffBandController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $record`
- **Service / Action Calls**: `$this->service->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/transportation/tariff-surcharges`

- **Route Name**: `api.v1.transportation.tariff-surcharges.index`
- **Action**: `Modules\Transportation\Http\Controllers\TariffSurchargeController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `carrier_id`: `['nullable', 'uuid']`
  - `tariff_table_id`: `['nullable', 'uuid']`
  - `surcharge_type`: `['nullable', Rule::in(TmsTariffSurcharge::Types)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Transportation\Http\Resources\TariffSurchargeResource`
  - `id`: `$this->id`
  - `carrier_id`: `$this->carrier_id`
  - `tariff_table_id`: `$this->tariff_table_id`
  - `surcharge_type`: `$this->surcharge_type`
  - `calc_mode`: `$this->calc_mode`
  - `value`: `$this->value`
  - `label`: `$this->label`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', TmsTariffSurcharge::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/transportation/tariff-surcharges`

- **Route Name**: `api.v1.transportation.tariff-surcharges.store`
- **Action**: `Modules\Transportation\Http\Controllers\TariffSurchargeController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Transportation\Http\Requests\TariffSurchargeRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['surcharge_type' => ['required', Rule::in(TmsTariffSurcharge::Types)], 'calc_mode' => ['required', Rule::in(TmsTariffSurcharge::Modes)], 'value' => ['required', 'numeric', 'min:0', 'max:9999999999'], 'label' => ['nullable', 'string', 'max:120'], 'is_active' => ['sometimes', 'boolean'], 'tariff_table_id' => ['nullable', 'uuid', $this->ownRow('tms_tariff_tables')]]);
return $this->isMethod('POST') ? ['carrier_id' => ['required', 'uuid', $this->ownRow('tms_carriers')], ...$rules] : $rules;`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Transportation\Http\Resources\TariffSurchargeResource`
  - `id`: `$this->id`
  - `carrier_id`: `$this->carrier_id`
  - `tariff_table_id`: `$this->tariff_table_id`
  - `surcharge_type`: `$this->surcharge_type`
  - `calc_mode`: `$this->calc_mode`
  - `value`: `$this->value`
  - `label`: `$this->label`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', TmsTariffSurcharge::class`
- **Service / Action Calls**: `$this->service->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/transportation/tariff-surcharges/{id}`

- **Route Name**: `api.v1.transportation.tariff-surcharges.show`
- **Action**: `Modules\Transportation\Http\Controllers\TariffSurchargeController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Transportation\Http\Resources\TariffSurchargeResource`
  - `id`: `$this->id`
  - `carrier_id`: `$this->carrier_id`
  - `tariff_table_id`: `$this->tariff_table_id`
  - `surcharge_type`: `$this->surcharge_type`
  - `calc_mode`: `$this->calc_mode`
  - `value`: `$this->value`
  - `label`: `$this->label`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $record`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/transportation/tariff-surcharges/{id}`

- **Route Name**: `api.v1.transportation.tariff-surcharges.update`
- **Action**: `Modules\Transportation\Http\Controllers\TariffSurchargeController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Transportation\Http\Requests\TariffSurchargeRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['surcharge_type' => ['required', Rule::in(TmsTariffSurcharge::Types)], 'calc_mode' => ['required', Rule::in(TmsTariffSurcharge::Modes)], 'value' => ['required', 'numeric', 'min:0', 'max:9999999999'], 'label' => ['nullable', 'string', 'max:120'], 'is_active' => ['sometimes', 'boolean'], 'tariff_table_id' => ['nullable', 'uuid', $this->ownRow('tms_tariff_tables')]]);
return $this->isMethod('POST') ? ['carrier_id' => ['required', 'uuid', $this->ownRow('tms_carriers')], ...$rules] : $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Transportation\Http\Resources\TariffSurchargeResource`
  - `id`: `$this->id`
  - `carrier_id`: `$this->carrier_id`
  - `tariff_table_id`: `$this->tariff_table_id`
  - `surcharge_type`: `$this->surcharge_type`
  - `calc_mode`: `$this->calc_mode`
  - `value`: `$this->value`
  - `label`: `$this->label`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->service->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/transportation/tariff-surcharges/{id}`

- **Route Name**: `api.v1.transportation.tariff-surcharges.destroy`
- **Action**: `Modules\Transportation\Http\Controllers\TariffSurchargeController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $record`
- **Service / Action Calls**: `$this->service->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/transportation/tariff-tables`

- **Route Name**: `api.v1.transportation.tariff-tables.index`
- **Action**: `Modules\Transportation\Http\Controllers\TariffTableController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `carrier_id`: `['nullable', 'uuid']`
  - `rate_basis`: `['nullable', Rule::in(TmsTariffTable::RateBases)]`
  - `is_active`: `['nullable', 'boolean']`
  - `search`: `['nullable', 'string', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Transportation\Http\Resources\TariffTableResource`
  - `id`: `$this->id`
  - `carrier_id`: `$this->carrier_id`
  - `name`: `$this->name`
  - `currency`: `$this->currency`
  - `valid_from`: `$this->valid_from->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `rate_basis`: `$this->rate_basis`
  - `fuel_surcharge_percent`: `$this->fuel_surcharge_percent`
  - `minimum_charge`: `$this->minimum_charge`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `carrier`: `$this->whenLoaded('carrier', fn(): ?array => $this->carrier !== null ? ['id' => $this->carrier->id, 'code' => $this->carrier->code, 'name' => $this->carrier->name] : null)`
  - `band_count`: `$this->whenCounted('bands')`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', TmsTariffTable::class`
- **Eager Loading (`with`/`load`)**: `['carrier:id,code,name']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/transportation/tariff-tables`

- **Route Name**: `api.v1.transportation.tariff-tables.store`
- **Action**: `Modules\Transportation\Http\Controllers\TariffTableController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Transportation\Http\Requests\TariffTableRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['name' => ['required', 'string', 'max:160'], 'currency' => ['sometimes', 'string', 'max:3', 'size:3'], 'valid_from' => ['required', 'date_format:Y-m-d'], 'valid_to' => ['nullable', 'date_format:Y-m-d'], 'rate_basis' => ['sometimes', Rule::in(TmsTariffTable::RateBases)], 'fuel_surcharge_percent' => ['sometimes', 'numeric', 'min:0', 'max:100'], 'minimum_charge' => ['sometimes', 'numeric', 'min:0', 'max:9999999999'], 'is_active' => ['sometimes', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']]);
return $this->isMethod('POST') ? ['carrier_id' => ['required', 'uuid', $this->ownRow('tms_carriers')], ...$rules] : $rules;`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Transportation\Http\Resources\TariffTableResource`
  - `id`: `$this->id`
  - `carrier_id`: `$this->carrier_id`
  - `name`: `$this->name`
  - `currency`: `$this->currency`
  - `valid_from`: `$this->valid_from->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `rate_basis`: `$this->rate_basis`
  - `fuel_surcharge_percent`: `$this->fuel_surcharge_percent`
  - `minimum_charge`: `$this->minimum_charge`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `carrier`: `$this->whenLoaded('carrier', fn(): ?array => $this->carrier !== null ? ['id' => $this->carrier->id, 'code' => $this->carrier->code, 'name' => $this->carrier->name] : null)`
  - `band_count`: `$this->whenCounted('bands')`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', TmsTariffTable::class`
- **Eager Loading (`with`/`load`)**: `['carrier:id,code,name']`
- **Service / Action Calls**: `$this->service->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/transportation/tariff-tables/{id}`

- **Route Name**: `api.v1.transportation.tariff-tables.show`
- **Action**: `Modules\Transportation\Http\Controllers\TariffTableController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Transportation\Http\Resources\TariffTableResource`
  - `id`: `$this->id`
  - `carrier_id`: `$this->carrier_id`
  - `name`: `$this->name`
  - `currency`: `$this->currency`
  - `valid_from`: `$this->valid_from->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `rate_basis`: `$this->rate_basis`
  - `fuel_surcharge_percent`: `$this->fuel_surcharge_percent`
  - `minimum_charge`: `$this->minimum_charge`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `carrier`: `$this->whenLoaded('carrier', fn(): ?array => $this->carrier !== null ? ['id' => $this->carrier->id, 'code' => $this->carrier->code, 'name' => $this->carrier->name] : null)`
  - `band_count`: `$this->whenCounted('bands')`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $record`
- **Eager Loading (`with`/`load`)**: `['carrier:id,code,name']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/transportation/tariff-tables/{id}`

- **Route Name**: `api.v1.transportation.tariff-tables.update`
- **Action**: `Modules\Transportation\Http\Controllers\TariffTableController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Transportation\Http\Requests\TariffTableRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['name' => ['required', 'string', 'max:160'], 'currency' => ['sometimes', 'string', 'max:3', 'size:3'], 'valid_from' => ['required', 'date_format:Y-m-d'], 'valid_to' => ['nullable', 'date_format:Y-m-d'], 'rate_basis' => ['sometimes', Rule::in(TmsTariffTable::RateBases)], 'fuel_surcharge_percent' => ['sometimes', 'numeric', 'min:0', 'max:100'], 'minimum_charge' => ['sometimes', 'numeric', 'min:0', 'max:9999999999'], 'is_active' => ['sometimes', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']]);
return $this->isMethod('POST') ? ['carrier_id' => ['required', 'uuid', $this->ownRow('tms_carriers')], ...$rules] : $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Transportation\Http\Resources\TariffTableResource`
  - `id`: `$this->id`
  - `carrier_id`: `$this->carrier_id`
  - `name`: `$this->name`
  - `currency`: `$this->currency`
  - `valid_from`: `$this->valid_from->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `rate_basis`: `$this->rate_basis`
  - `fuel_surcharge_percent`: `$this->fuel_surcharge_percent`
  - `minimum_charge`: `$this->minimum_charge`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `carrier`: `$this->whenLoaded('carrier', fn(): ?array => $this->carrier !== null ? ['id' => $this->carrier->id, 'code' => $this->carrier->code, 'name' => $this->carrier->name] : null)`
  - `band_count`: `$this->whenCounted('bands')`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Eager Loading (`with`/`load`)**: `['carrier:id,code,name']`
- **Service / Action Calls**: `$this->service->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/transportation/tariff-tables/{id}`

- **Route Name**: `api.v1.transportation.tariff-tables.destroy`
- **Action**: `Modules\Transportation\Http\Controllers\TariffTableController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $record`
- **Service / Action Calls**: `$this->service->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/transportation/tracking-events`

- **Route Name**: `api.v1.transportation.tracking-events.index`
- **Action**: `Modules\Transportation\Http\Controllers\TrackingEventController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `transport_order_id`: `['nullable', 'uuid']`
  - `event_type`: `['nullable', Rule::in(TmsTrackingEvent::EventTypes)]`
  - `from`: `['nullable', 'date_format:Y-m-d']`
  - `to`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Transportation\Http\Resources\TrackingEventResource`
  - `id`: `$this->id`
  - `transport_order_id`: `$this->transport_order_id`
  - `event_type`: `$this->event_type`
  - `location`: `$this->location`
  - `occurred_at`: `$this->occurred_at->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', TmsTrackingEvent::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/transportation/tracking-events`

- **Route Name**: `api.v1.transportation.tracking-events.store`
- **Action**: `Modules\Transportation\Http\Controllers\TrackingEventController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Transportation\Http\Requests\TrackingEventRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['event_type' => ['required', Rule::in(TmsTrackingEvent::EventTypes)], 'location' => ['nullable', 'string', 'max:160'], 'occurred_at' => ['required', 'date'], 'notes' => ['nullable', 'string', 'max:5000']]);
return $this->isMethod('POST') ? ['transport_order_id' => ['required', 'uuid', $this->ownRow('tms_transport_orders')], ...$rules] : $rules;`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Transportation\Http\Resources\TrackingEventResource`
  - `id`: `$this->id`
  - `transport_order_id`: `$this->transport_order_id`
  - `event_type`: `$this->event_type`
  - `location`: `$this->location`
  - `occurred_at`: `$this->occurred_at->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', TmsTrackingEvent::class`
- **Service / Action Calls**: `$this->service->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/transportation/tracking-events/{id}`

- **Route Name**: `api.v1.transportation.tracking-events.show`
- **Action**: `Modules\Transportation\Http\Controllers\TrackingEventController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Transportation\Http\Resources\TrackingEventResource`
  - `id`: `$this->id`
  - `transport_order_id`: `$this->transport_order_id`
  - `event_type`: `$this->event_type`
  - `location`: `$this->location`
  - `occurred_at`: `$this->occurred_at->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $record`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/transportation/transport-orders`

- **Route Name**: `api.v1.transportation.transport-orders.index`
- **Action**: `Modules\Transportation\Http\Controllers\TransportOrderController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', Rule::in(TmsTransportOrder::Statuses)]`
  - `carrier_id`: `['nullable', 'uuid']`
  - `trip_id`: `['nullable', 'uuid']`
  - `from`: `['nullable', 'date_format:Y-m-d']`
  - `to`: `['nullable', 'date_format:Y-m-d']`
  - `search`: `['nullable', 'string', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Transportation\Http\Resources\TransportOrderResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `reference`: `$this->reference`
  - `status`: `$this->status`
  - `origin_name`: `$this->origin_name`
  - `origin_location`: `$this->origin_location`
  - `origin_city`: `$this->origin_city`
  - `origin_zone`: `$this->origin_zone`
  - `destination_name`: `$this->destination_name`
  - `destination_location`: `$this->destination_location`
  - `destination_city`: `$this->destination_city`
  - `destination_zone`: `$this->destination_zone`
  - `pickup_from`: `$this->pickup_from?->toIso8601String()`
  - `pickup_to`: `$this->pickup_to?->toIso8601String()`
  - `delivery_from`: `$this->delivery_from?->toIso8601String()`
  - `delivery_to`: `$this->delivery_to?->toIso8601String()`
  - `weight_kg`: `$this->weight_kg`
  - `volume_cbm`: `$this->volume_cbm`
  - `loading_meters`: `$this->loading_meters`
  - `origin_country`: `$this->origin_country`
  - `origin_postcode`: `$this->origin_postcode`
  - `destination_country`: `$this->destination_country`
  - `destination_postcode`: `$this->destination_postcode`
  - `surcharge_types`: `(array) ($this->surcharge_types ?? [])`
  - `pallets`: `$this->pallets`
  - `distance_km`: `$this->distance_km`
  - `goods_description`: `$this->goods_description`
  - `adr_items`: `(array) ($this->adr_items ?? [])`
  - `adr`: `[...AdrAssessment::fromStored($this->adr_assessment)->toArray(), 'checked_at' => $this->adr_checked_at?->toIso8601String()]`
  - `carrier_id`: `$this->carrier_id`
  - `currency`: `$this->currency`
  - `expected_cost`: `$this->expected_cost`
  - `actual_cost`: `$this->actual_cost`
  - `trip_id`: `$this->trip_id`
  - `delivered_at`: `$this->delivered_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `carrier`: `$this->whenLoaded('carrier', fn(): ?array => $this->carrier !== null ? ['id' => $this->carrier->id, 'code' => $this->carrier->code, 'name' => $this->carrier->name] : null)`
  - `trip`: `$this->whenLoaded('trip', fn(): ?array => $this->trip !== null ? ['id' => $this->trip->id, 'number' => $this->trip->number, 'status' => $this->trip->status] : null)`
  - `is_on_time`: `$this->isOnTime()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', TmsTransportOrder::class`
- **Eager Loading (`with`/`load`)**: `['carrier:id,code,name', 'trip:id,number,status']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/transportation/transport-orders`

- **Route Name**: `api.v1.transportation.transport-orders.store`
- **Action**: `Modules\Transportation\Http\Controllers\TransportOrderController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Transportation\Http\Requests\TransportOrderRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['reference' => ['nullable', 'string', 'max:100'], 'origin_name' => ['required', 'string', 'max:160'], 'origin_location' => ['required', 'string', 'max:255'], 'origin_city' => ['nullable', 'string', 'max:100'], 'origin_zone' => ['nullable', 'string', 'max:30'], 'destination_name' => ['required', 'string', 'max:160'], 'destination_location' => ['required', 'string', 'max:255'], 'destination_city' => ['nullable', 'string', 'max:100'], 'destination_zone' => ['nullable', 'string', 'max:30'], 'pickup_from' => ['nullable', 'date'], 'pickup_to' => ['nullable', 'date'], 'delivery_from' => ['nullable', 'date'], 'delivery_to' => ['nullable', 'date'], 'weight_kg' => ['required', 'numeric', 'gt:0', 'max:9999999999'], 'volume_cbm' => ['sometimes', 'numeric', 'min:0', 'max:9999999999'], 'loading_meters' => ['nullable', 'numeric', 'min:0', 'max:9999'], 'origin_country' => ['nullable', 'string', 'size:2'], 'origin_postcode' => ['nullable', 'string', 'max:12'], 'destination_country' => ['nullable', 'string', 'size:2'], 'destination_postcode' => ['nullable', 'string', 'max:12'], 'surcharge_types' => ['nullable', 'array', 'max:10'], 'surcharge_types.*' => ['string', Rule::in(TmsTariffSurcharge::OnRequest)], 'pallets' => ['sometimes', 'integer', 'min:0', 'max:100000'], 'distance_km' => ['nullable', 'numeric', 'min:0', 'max:9999999999'], 'goods_description' => ['nullable', 'string', 'max:255'], 'adr_items' => ['nullable', 'array', 'max:200'], 'adr_items.*.product_id' => ['required', 'uuid', $this->ownRow('products')], 'adr_items.*.quantity' => ['required', 'numeric', 'gt:0'], 'currency' => ['sometimes', 'string', 'max:3', 'size:3'], 'notes' => ['nullable', 'string', 'max:5000']]);
return $rules;`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Transportation\Http\Resources\TransportOrderResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `reference`: `$this->reference`
  - `status`: `$this->status`
  - `origin_name`: `$this->origin_name`
  - `origin_location`: `$this->origin_location`
  - `origin_city`: `$this->origin_city`
  - `origin_zone`: `$this->origin_zone`
  - `destination_name`: `$this->destination_name`
  - `destination_location`: `$this->destination_location`
  - `destination_city`: `$this->destination_city`
  - `destination_zone`: `$this->destination_zone`
  - `pickup_from`: `$this->pickup_from?->toIso8601String()`
  - `pickup_to`: `$this->pickup_to?->toIso8601String()`
  - `delivery_from`: `$this->delivery_from?->toIso8601String()`
  - `delivery_to`: `$this->delivery_to?->toIso8601String()`
  - `weight_kg`: `$this->weight_kg`
  - `volume_cbm`: `$this->volume_cbm`
  - `loading_meters`: `$this->loading_meters`
  - `origin_country`: `$this->origin_country`
  - `origin_postcode`: `$this->origin_postcode`
  - `destination_country`: `$this->destination_country`
  - `destination_postcode`: `$this->destination_postcode`
  - `surcharge_types`: `(array) ($this->surcharge_types ?? [])`
  - `pallets`: `$this->pallets`
  - `distance_km`: `$this->distance_km`
  - `goods_description`: `$this->goods_description`
  - `adr_items`: `(array) ($this->adr_items ?? [])`
  - `adr`: `[...AdrAssessment::fromStored($this->adr_assessment)->toArray(), 'checked_at' => $this->adr_checked_at?->toIso8601String()]`
  - `carrier_id`: `$this->carrier_id`
  - `currency`: `$this->currency`
  - `expected_cost`: `$this->expected_cost`
  - `actual_cost`: `$this->actual_cost`
  - `trip_id`: `$this->trip_id`
  - `delivered_at`: `$this->delivered_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `carrier`: `$this->whenLoaded('carrier', fn(): ?array => $this->carrier !== null ? ['id' => $this->carrier->id, 'code' => $this->carrier->code, 'name' => $this->carrier->name] : null)`
  - `trip`: `$this->whenLoaded('trip', fn(): ?array => $this->trip !== null ? ['id' => $this->trip->id, 'number' => $this->trip->number, 'status' => $this->trip->status] : null)`
  - `is_on_time`: `$this->isOnTime()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', TmsTransportOrder::class`
- **Eager Loading (`with`/`load`)**: `['carrier:id,code,name', 'trip:id,number,status']`
- **Service / Action Calls**: `$this->service->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/transportation/transport-orders/{id}`

- **Route Name**: `api.v1.transportation.transport-orders.show`
- **Action**: `Modules\Transportation\Http\Controllers\TransportOrderController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Transportation\Http\Resources\TransportOrderResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `reference`: `$this->reference`
  - `status`: `$this->status`
  - `origin_name`: `$this->origin_name`
  - `origin_location`: `$this->origin_location`
  - `origin_city`: `$this->origin_city`
  - `origin_zone`: `$this->origin_zone`
  - `destination_name`: `$this->destination_name`
  - `destination_location`: `$this->destination_location`
  - `destination_city`: `$this->destination_city`
  - `destination_zone`: `$this->destination_zone`
  - `pickup_from`: `$this->pickup_from?->toIso8601String()`
  - `pickup_to`: `$this->pickup_to?->toIso8601String()`
  - `delivery_from`: `$this->delivery_from?->toIso8601String()`
  - `delivery_to`: `$this->delivery_to?->toIso8601String()`
  - `weight_kg`: `$this->weight_kg`
  - `volume_cbm`: `$this->volume_cbm`
  - `loading_meters`: `$this->loading_meters`
  - `origin_country`: `$this->origin_country`
  - `origin_postcode`: `$this->origin_postcode`
  - `destination_country`: `$this->destination_country`
  - `destination_postcode`: `$this->destination_postcode`
  - `surcharge_types`: `(array) ($this->surcharge_types ?? [])`
  - `pallets`: `$this->pallets`
  - `distance_km`: `$this->distance_km`
  - `goods_description`: `$this->goods_description`
  - `adr_items`: `(array) ($this->adr_items ?? [])`
  - `adr`: `[...AdrAssessment::fromStored($this->adr_assessment)->toArray(), 'checked_at' => $this->adr_checked_at?->toIso8601String()]`
  - `carrier_id`: `$this->carrier_id`
  - `currency`: `$this->currency`
  - `expected_cost`: `$this->expected_cost`
  - `actual_cost`: `$this->actual_cost`
  - `trip_id`: `$this->trip_id`
  - `delivered_at`: `$this->delivered_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `carrier`: `$this->whenLoaded('carrier', fn(): ?array => $this->carrier !== null ? ['id' => $this->carrier->id, 'code' => $this->carrier->code, 'name' => $this->carrier->name] : null)`
  - `trip`: `$this->whenLoaded('trip', fn(): ?array => $this->trip !== null ? ['id' => $this->trip->id, 'number' => $this->trip->number, 'status' => $this->trip->status] : null)`
  - `is_on_time`: `$this->isOnTime()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $record`
- **Eager Loading (`with`/`load`)**: `['carrier:id,code,name', 'trip:id,number,status']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/transportation/transport-orders/{id}`

- **Route Name**: `api.v1.transportation.transport-orders.update`
- **Action**: `Modules\Transportation\Http\Controllers\TransportOrderController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Transportation\Http\Requests\TransportOrderRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['reference' => ['nullable', 'string', 'max:100'], 'origin_name' => ['required', 'string', 'max:160'], 'origin_location' => ['required', 'string', 'max:255'], 'origin_city' => ['nullable', 'string', 'max:100'], 'origin_zone' => ['nullable', 'string', 'max:30'], 'destination_name' => ['required', 'string', 'max:160'], 'destination_location' => ['required', 'string', 'max:255'], 'destination_city' => ['nullable', 'string', 'max:100'], 'destination_zone' => ['nullable', 'string', 'max:30'], 'pickup_from' => ['nullable', 'date'], 'pickup_to' => ['nullable', 'date'], 'delivery_from' => ['nullable', 'date'], 'delivery_to' => ['nullable', 'date'], 'weight_kg' => ['required', 'numeric', 'gt:0', 'max:9999999999'], 'volume_cbm' => ['sometimes', 'numeric', 'min:0', 'max:9999999999'], 'loading_meters' => ['nullable', 'numeric', 'min:0', 'max:9999'], 'origin_country' => ['nullable', 'string', 'size:2'], 'origin_postcode' => ['nullable', 'string', 'max:12'], 'destination_country' => ['nullable', 'string', 'size:2'], 'destination_postcode' => ['nullable', 'string', 'max:12'], 'surcharge_types' => ['nullable', 'array', 'max:10'], 'surcharge_types.*' => ['string', Rule::in(TmsTariffSurcharge::OnRequest)], 'pallets' => ['sometimes', 'integer', 'min:0', 'max:100000'], 'distance_km' => ['nullable', 'numeric', 'min:0', 'max:9999999999'], 'goods_description' => ['nullable', 'string', 'max:255'], 'adr_items' => ['nullable', 'array', 'max:200'], 'adr_items.*.product_id' => ['required', 'uuid', $this->ownRow('products')], 'adr_items.*.quantity' => ['required', 'numeric', 'gt:0'], 'currency' => ['sometimes', 'string', 'max:3', 'size:3'], 'notes' => ['nullable', 'string', 'max:5000']]);
return $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Transportation\Http\Resources\TransportOrderResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `reference`: `$this->reference`
  - `status`: `$this->status`
  - `origin_name`: `$this->origin_name`
  - `origin_location`: `$this->origin_location`
  - `origin_city`: `$this->origin_city`
  - `origin_zone`: `$this->origin_zone`
  - `destination_name`: `$this->destination_name`
  - `destination_location`: `$this->destination_location`
  - `destination_city`: `$this->destination_city`
  - `destination_zone`: `$this->destination_zone`
  - `pickup_from`: `$this->pickup_from?->toIso8601String()`
  - `pickup_to`: `$this->pickup_to?->toIso8601String()`
  - `delivery_from`: `$this->delivery_from?->toIso8601String()`
  - `delivery_to`: `$this->delivery_to?->toIso8601String()`
  - `weight_kg`: `$this->weight_kg`
  - `volume_cbm`: `$this->volume_cbm`
  - `loading_meters`: `$this->loading_meters`
  - `origin_country`: `$this->origin_country`
  - `origin_postcode`: `$this->origin_postcode`
  - `destination_country`: `$this->destination_country`
  - `destination_postcode`: `$this->destination_postcode`
  - `surcharge_types`: `(array) ($this->surcharge_types ?? [])`
  - `pallets`: `$this->pallets`
  - `distance_km`: `$this->distance_km`
  - `goods_description`: `$this->goods_description`
  - `adr_items`: `(array) ($this->adr_items ?? [])`
  - `adr`: `[...AdrAssessment::fromStored($this->adr_assessment)->toArray(), 'checked_at' => $this->adr_checked_at?->toIso8601String()]`
  - `carrier_id`: `$this->carrier_id`
  - `currency`: `$this->currency`
  - `expected_cost`: `$this->expected_cost`
  - `actual_cost`: `$this->actual_cost`
  - `trip_id`: `$this->trip_id`
  - `delivered_at`: `$this->delivered_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `carrier`: `$this->whenLoaded('carrier', fn(): ?array => $this->carrier !== null ? ['id' => $this->carrier->id, 'code' => $this->carrier->code, 'name' => $this->carrier->name] : null)`
  - `trip`: `$this->whenLoaded('trip', fn(): ?array => $this->trip !== null ? ['id' => $this->trip->id, 'number' => $this->trip->number, 'status' => $this->trip->status] : null)`
  - `is_on_time`: `$this->isOnTime()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Eager Loading (`with`/`load`)**: `['carrier:id,code,name', 'trip:id,number,status']`
- **Service / Action Calls**: `$this->service->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/transportation/transport-orders/{id}`

- **Route Name**: `api.v1.transportation.transport-orders.destroy`
- **Action**: `Modules\Transportation\Http\Controllers\TransportOrderController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $record`
- **Service / Action Calls**: `$this->service->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/transportation/transport-orders/{id}/assign-carrier`

- **Route Name**: `api.v1.transportation.transport-orders.assign-carrier`
- **Action**: `Modules\Transportation\Http\Controllers\TransportOrderActionController@assignCarrier`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `carrier_id`: `['required', 'uuid', Rule::exists('tms_carriers', 'id')->where('tenant_id', $this->tenantId())->whereNull('deleted_at')]`
  - `expected_cost`: `['nullable', 'numeric', 'min:0', 'max:9999999999']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Transportation\Http\Resources\TransportOrderResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `reference`: `$this->reference`
  - `status`: `$this->status`
  - `origin_name`: `$this->origin_name`
  - `origin_location`: `$this->origin_location`
  - `origin_city`: `$this->origin_city`
  - `origin_zone`: `$this->origin_zone`
  - `destination_name`: `$this->destination_name`
  - `destination_location`: `$this->destination_location`
  - `destination_city`: `$this->destination_city`
  - `destination_zone`: `$this->destination_zone`
  - `pickup_from`: `$this->pickup_from?->toIso8601String()`
  - `pickup_to`: `$this->pickup_to?->toIso8601String()`
  - `delivery_from`: `$this->delivery_from?->toIso8601String()`
  - `delivery_to`: `$this->delivery_to?->toIso8601String()`
  - `weight_kg`: `$this->weight_kg`
  - `volume_cbm`: `$this->volume_cbm`
  - `loading_meters`: `$this->loading_meters`
  - `origin_country`: `$this->origin_country`
  - `origin_postcode`: `$this->origin_postcode`
  - `destination_country`: `$this->destination_country`
  - `destination_postcode`: `$this->destination_postcode`
  - `surcharge_types`: `(array) ($this->surcharge_types ?? [])`
  - `pallets`: `$this->pallets`
  - `distance_km`: `$this->distance_km`
  - `goods_description`: `$this->goods_description`
  - `adr_items`: `(array) ($this->adr_items ?? [])`
  - `adr`: `[...AdrAssessment::fromStored($this->adr_assessment)->toArray(), 'checked_at' => $this->adr_checked_at?->toIso8601String()]`
  - `carrier_id`: `$this->carrier_id`
  - `currency`: `$this->currency`
  - `expected_cost`: `$this->expected_cost`
  - `actual_cost`: `$this->actual_cost`
  - `trip_id`: `$this->trip_id`
  - `delivered_at`: `$this->delivered_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `carrier`: `$this->whenLoaded('carrier', fn(): ?array => $this->carrier !== null ? ['id' => $this->carrier->id, 'code' => $this->carrier->code, 'name' => $this->carrier->name] : null)`
  - `trip`: `$this->whenLoaded('trip', fn(): ?array => $this->trip !== null ? ['id' => $this->trip->id, 'number' => $this->trip->number, 'status' => $this->trip->status] : null)`
  - `is_on_time`: `$this->isOnTime()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->orders->assignCarrier()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/transportation/transport-orders/{id}/cancel`

- **Route Name**: `api.v1.transportation.transport-orders.cancel`
- **Action**: `Modules\Transportation\Http\Controllers\TransportOrderActionController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Transportation\Http\Resources\TransportOrderResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `reference`: `$this->reference`
  - `status`: `$this->status`
  - `origin_name`: `$this->origin_name`
  - `origin_location`: `$this->origin_location`
  - `origin_city`: `$this->origin_city`
  - `origin_zone`: `$this->origin_zone`
  - `destination_name`: `$this->destination_name`
  - `destination_location`: `$this->destination_location`
  - `destination_city`: `$this->destination_city`
  - `destination_zone`: `$this->destination_zone`
  - `pickup_from`: `$this->pickup_from?->toIso8601String()`
  - `pickup_to`: `$this->pickup_to?->toIso8601String()`
  - `delivery_from`: `$this->delivery_from?->toIso8601String()`
  - `delivery_to`: `$this->delivery_to?->toIso8601String()`
  - `weight_kg`: `$this->weight_kg`
  - `volume_cbm`: `$this->volume_cbm`
  - `loading_meters`: `$this->loading_meters`
  - `origin_country`: `$this->origin_country`
  - `origin_postcode`: `$this->origin_postcode`
  - `destination_country`: `$this->destination_country`
  - `destination_postcode`: `$this->destination_postcode`
  - `surcharge_types`: `(array) ($this->surcharge_types ?? [])`
  - `pallets`: `$this->pallets`
  - `distance_km`: `$this->distance_km`
  - `goods_description`: `$this->goods_description`
  - `adr_items`: `(array) ($this->adr_items ?? [])`
  - `adr`: `[...AdrAssessment::fromStored($this->adr_assessment)->toArray(), 'checked_at' => $this->adr_checked_at?->toIso8601String()]`
  - `carrier_id`: `$this->carrier_id`
  - `currency`: `$this->currency`
  - `expected_cost`: `$this->expected_cost`
  - `actual_cost`: `$this->actual_cost`
  - `trip_id`: `$this->trip_id`
  - `delivered_at`: `$this->delivered_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `carrier`: `$this->whenLoaded('carrier', fn(): ?array => $this->carrier !== null ? ['id' => $this->carrier->id, 'code' => $this->carrier->code, 'name' => $this->carrier->name] : null)`
  - `trip`: `$this->whenLoaded('trip', fn(): ?array => $this->trip !== null ? ['id' => $this->trip->id, 'number' => $this->trip->number, 'status' => $this->trip->status] : null)`
  - `is_on_time`: `$this->isOnTime()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->orders->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/transportation/transport-orders/{id}/plan`

- **Route Name**: `api.v1.transportation.transport-orders.plan`
- **Action**: `Modules\Transportation\Http\Controllers\TransportOrderActionController@plan`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Transportation\Http\Resources\TransportOrderResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `reference`: `$this->reference`
  - `status`: `$this->status`
  - `origin_name`: `$this->origin_name`
  - `origin_location`: `$this->origin_location`
  - `origin_city`: `$this->origin_city`
  - `origin_zone`: `$this->origin_zone`
  - `destination_name`: `$this->destination_name`
  - `destination_location`: `$this->destination_location`
  - `destination_city`: `$this->destination_city`
  - `destination_zone`: `$this->destination_zone`
  - `pickup_from`: `$this->pickup_from?->toIso8601String()`
  - `pickup_to`: `$this->pickup_to?->toIso8601String()`
  - `delivery_from`: `$this->delivery_from?->toIso8601String()`
  - `delivery_to`: `$this->delivery_to?->toIso8601String()`
  - `weight_kg`: `$this->weight_kg`
  - `volume_cbm`: `$this->volume_cbm`
  - `loading_meters`: `$this->loading_meters`
  - `origin_country`: `$this->origin_country`
  - `origin_postcode`: `$this->origin_postcode`
  - `destination_country`: `$this->destination_country`
  - `destination_postcode`: `$this->destination_postcode`
  - `surcharge_types`: `(array) ($this->surcharge_types ?? [])`
  - `pallets`: `$this->pallets`
  - `distance_km`: `$this->distance_km`
  - `goods_description`: `$this->goods_description`
  - `adr_items`: `(array) ($this->adr_items ?? [])`
  - `adr`: `[...AdrAssessment::fromStored($this->adr_assessment)->toArray(), 'checked_at' => $this->adr_checked_at?->toIso8601String()]`
  - `carrier_id`: `$this->carrier_id`
  - `currency`: `$this->currency`
  - `expected_cost`: `$this->expected_cost`
  - `actual_cost`: `$this->actual_cost`
  - `trip_id`: `$this->trip_id`
  - `delivered_at`: `$this->delivered_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `carrier`: `$this->whenLoaded('carrier', fn(): ?array => $this->carrier !== null ? ['id' => $this->carrier->id, 'code' => $this->carrier->code, 'name' => $this->carrier->name] : null)`
  - `trip`: `$this->whenLoaded('trip', fn(): ?array => $this->trip !== null ? ['id' => $this->trip->id, 'number' => $this->trip->number, 'status' => $this->trip->status] : null)`
  - `is_on_time`: `$this->isOnTime()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->orders->plan()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/transportation/trips`

- **Route Name**: `api.v1.transportation.trips.index`
- **Action**: `Modules\Transportation\Http\Controllers\TripController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `carrier_id`: `['nullable', 'uuid']`
  - `status`: `['nullable', Rule::in(TmsTrip::Statuses)]`
  - `vehicle_id`: `['nullable', 'uuid']`
  - `from`: `['nullable', 'date_format:Y-m-d']`
  - `to`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Transportation\Http\Resources\TripResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `status`: `$this->status`
  - `carrier_id`: `$this->carrier_id`
  - `vehicle_id`: `$this->vehicle_id`
  - `planned_start_at`: `$this->planned_start_at?->toIso8601String()`
  - `planned_end_at`: `$this->planned_end_at?->toIso8601String()`
  - `actual_start_at`: `$this->actual_start_at?->toIso8601String()`
  - `actual_end_at`: `$this->actual_end_at?->toIso8601String()`
  - `capacity_weight_kg`: `$this->capacity_weight_kg`
  - `capacity_volume_cbm`: `$this->capacity_volume_cbm`
  - `planned_distance_km`: `$this->planned_distance_km`
  - `actual_distance_km`: `$this->actual_distance_km`
  - `actual_cost`: `$this->actual_cost`
  - `currency`: `$this->currency`
  - `total_weight_kg`: `$this->total_weight_kg`
  - `total_volume_cbm`: `$this->total_volume_cbm`
  - `utilization_percent`: `$this->utilization_percent`
  - `notes`: `$this->notes`
  - `carrier`: `$this->whenLoaded('carrier', fn(): ?array => $this->carrier !== null ? ['id' => $this->carrier->id, 'code' => $this->carrier->code, 'name' => $this->carrier->name] : null)`
  - `stops`: `TripStopResource::collection($this->whenLoaded('stops'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Transportation\Http\Resources\TripStopResource`**:
    - `id`: `$this->id`
    - `trip_id`: `$this->trip_id`
    - `sequence`: `$this->sequence`
    - `stop_type`: `$this->stop_type`
    - `transport_order_id`: `$this->transport_order_id`
    - `location`: `$this->location`
    - `city`: `$this->city`
    - `planned_arrival_at`: `$this->planned_arrival_at?->toIso8601String()`
    - `actual_arrival_at`: `$this->actual_arrival_at?->toIso8601String()`
    - `actual_departure_at`: `$this->actual_departure_at?->toIso8601String()`
    - `status`: `$this->status`
    - `order_number`: `$this->whenLoaded('transportOrder', fn(): ?string => $this->transportOrder?->number)`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', TmsTrip::class`
- **Eager Loading (`with`/`load`)**: `['carrier:id,code,name', 'stops']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/transportation/trips`

- **Route Name**: `api.v1.transportation.trips.store`
- **Action**: `Modules\Transportation\Http\Controllers\TripController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Transportation\Http\Requests\TripRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['carrier_id' => ['nullable', 'uuid', $this->ownRow('tms_carriers')], 'vehicle_id' => ['nullable', 'uuid', $this->ownRow('fleet_vehicles')], 'planned_start_at' => ['nullable', 'date'], 'planned_end_at' => ['nullable', 'date'], 'capacity_weight_kg' => ['nullable', 'numeric', 'gt:0', 'max:9999999999'], 'capacity_volume_cbm' => ['nullable', 'numeric', 'gt:0', 'max:9999999999'], 'planned_distance_km' => ['nullable', 'numeric', 'min:0', 'max:9999999999'], 'currency' => ['sometimes', 'string', 'max:3', 'size:3'], 'notes' => ['nullable', 'string', 'max:5000']]);
return $rules;`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Transportation\Http\Resources\TripResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `status`: `$this->status`
  - `carrier_id`: `$this->carrier_id`
  - `vehicle_id`: `$this->vehicle_id`
  - `planned_start_at`: `$this->planned_start_at?->toIso8601String()`
  - `planned_end_at`: `$this->planned_end_at?->toIso8601String()`
  - `actual_start_at`: `$this->actual_start_at?->toIso8601String()`
  - `actual_end_at`: `$this->actual_end_at?->toIso8601String()`
  - `capacity_weight_kg`: `$this->capacity_weight_kg`
  - `capacity_volume_cbm`: `$this->capacity_volume_cbm`
  - `planned_distance_km`: `$this->planned_distance_km`
  - `actual_distance_km`: `$this->actual_distance_km`
  - `actual_cost`: `$this->actual_cost`
  - `currency`: `$this->currency`
  - `total_weight_kg`: `$this->total_weight_kg`
  - `total_volume_cbm`: `$this->total_volume_cbm`
  - `utilization_percent`: `$this->utilization_percent`
  - `notes`: `$this->notes`
  - `carrier`: `$this->whenLoaded('carrier', fn(): ?array => $this->carrier !== null ? ['id' => $this->carrier->id, 'code' => $this->carrier->code, 'name' => $this->carrier->name] : null)`
  - `stops`: `TripStopResource::collection($this->whenLoaded('stops'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Transportation\Http\Resources\TripStopResource`**:
    - `id`: `$this->id`
    - `trip_id`: `$this->trip_id`
    - `sequence`: `$this->sequence`
    - `stop_type`: `$this->stop_type`
    - `transport_order_id`: `$this->transport_order_id`
    - `location`: `$this->location`
    - `city`: `$this->city`
    - `planned_arrival_at`: `$this->planned_arrival_at?->toIso8601String()`
    - `actual_arrival_at`: `$this->actual_arrival_at?->toIso8601String()`
    - `actual_departure_at`: `$this->actual_departure_at?->toIso8601String()`
    - `status`: `$this->status`
    - `order_number`: `$this->whenLoaded('transportOrder', fn(): ?string => $this->transportOrder?->number)`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', TmsTrip::class`
- **Eager Loading (`with`/`load`)**: `['carrier:id,code,name', 'stops']`
- **Service / Action Calls**: `$this->service->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/transportation/trips/{id}`

- **Route Name**: `api.v1.transportation.trips.show`
- **Action**: `Modules\Transportation\Http\Controllers\TripController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Transportation\Http\Resources\TripResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `status`: `$this->status`
  - `carrier_id`: `$this->carrier_id`
  - `vehicle_id`: `$this->vehicle_id`
  - `planned_start_at`: `$this->planned_start_at?->toIso8601String()`
  - `planned_end_at`: `$this->planned_end_at?->toIso8601String()`
  - `actual_start_at`: `$this->actual_start_at?->toIso8601String()`
  - `actual_end_at`: `$this->actual_end_at?->toIso8601String()`
  - `capacity_weight_kg`: `$this->capacity_weight_kg`
  - `capacity_volume_cbm`: `$this->capacity_volume_cbm`
  - `planned_distance_km`: `$this->planned_distance_km`
  - `actual_distance_km`: `$this->actual_distance_km`
  - `actual_cost`: `$this->actual_cost`
  - `currency`: `$this->currency`
  - `total_weight_kg`: `$this->total_weight_kg`
  - `total_volume_cbm`: `$this->total_volume_cbm`
  - `utilization_percent`: `$this->utilization_percent`
  - `notes`: `$this->notes`
  - `carrier`: `$this->whenLoaded('carrier', fn(): ?array => $this->carrier !== null ? ['id' => $this->carrier->id, 'code' => $this->carrier->code, 'name' => $this->carrier->name] : null)`
  - `stops`: `TripStopResource::collection($this->whenLoaded('stops'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Transportation\Http\Resources\TripStopResource`**:
    - `id`: `$this->id`
    - `trip_id`: `$this->trip_id`
    - `sequence`: `$this->sequence`
    - `stop_type`: `$this->stop_type`
    - `transport_order_id`: `$this->transport_order_id`
    - `location`: `$this->location`
    - `city`: `$this->city`
    - `planned_arrival_at`: `$this->planned_arrival_at?->toIso8601String()`
    - `actual_arrival_at`: `$this->actual_arrival_at?->toIso8601String()`
    - `actual_departure_at`: `$this->actual_departure_at?->toIso8601String()`
    - `status`: `$this->status`
    - `order_number`: `$this->whenLoaded('transportOrder', fn(): ?string => $this->transportOrder?->number)`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $record`
- **Eager Loading (`with`/`load`)**: `['carrier:id,code,name', 'stops']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/transportation/trips/{id}`

- **Route Name**: `api.v1.transportation.trips.update`
- **Action**: `Modules\Transportation\Http\Controllers\TripController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Transportation\Http\Requests\TripRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['carrier_id' => ['nullable', 'uuid', $this->ownRow('tms_carriers')], 'vehicle_id' => ['nullable', 'uuid', $this->ownRow('fleet_vehicles')], 'planned_start_at' => ['nullable', 'date'], 'planned_end_at' => ['nullable', 'date'], 'capacity_weight_kg' => ['nullable', 'numeric', 'gt:0', 'max:9999999999'], 'capacity_volume_cbm' => ['nullable', 'numeric', 'gt:0', 'max:9999999999'], 'planned_distance_km' => ['nullable', 'numeric', 'min:0', 'max:9999999999'], 'currency' => ['sometimes', 'string', 'max:3', 'size:3'], 'notes' => ['nullable', 'string', 'max:5000']]);
return $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Transportation\Http\Resources\TripResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `status`: `$this->status`
  - `carrier_id`: `$this->carrier_id`
  - `vehicle_id`: `$this->vehicle_id`
  - `planned_start_at`: `$this->planned_start_at?->toIso8601String()`
  - `planned_end_at`: `$this->planned_end_at?->toIso8601String()`
  - `actual_start_at`: `$this->actual_start_at?->toIso8601String()`
  - `actual_end_at`: `$this->actual_end_at?->toIso8601String()`
  - `capacity_weight_kg`: `$this->capacity_weight_kg`
  - `capacity_volume_cbm`: `$this->capacity_volume_cbm`
  - `planned_distance_km`: `$this->planned_distance_km`
  - `actual_distance_km`: `$this->actual_distance_km`
  - `actual_cost`: `$this->actual_cost`
  - `currency`: `$this->currency`
  - `total_weight_kg`: `$this->total_weight_kg`
  - `total_volume_cbm`: `$this->total_volume_cbm`
  - `utilization_percent`: `$this->utilization_percent`
  - `notes`: `$this->notes`
  - `carrier`: `$this->whenLoaded('carrier', fn(): ?array => $this->carrier !== null ? ['id' => $this->carrier->id, 'code' => $this->carrier->code, 'name' => $this->carrier->name] : null)`
  - `stops`: `TripStopResource::collection($this->whenLoaded('stops'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Transportation\Http\Resources\TripStopResource`**:
    - `id`: `$this->id`
    - `trip_id`: `$this->trip_id`
    - `sequence`: `$this->sequence`
    - `stop_type`: `$this->stop_type`
    - `transport_order_id`: `$this->transport_order_id`
    - `location`: `$this->location`
    - `city`: `$this->city`
    - `planned_arrival_at`: `$this->planned_arrival_at?->toIso8601String()`
    - `actual_arrival_at`: `$this->actual_arrival_at?->toIso8601String()`
    - `actual_departure_at`: `$this->actual_departure_at?->toIso8601String()`
    - `status`: `$this->status`
    - `order_number`: `$this->whenLoaded('transportOrder', fn(): ?string => $this->transportOrder?->number)`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Eager Loading (`with`/`load`)**: `['carrier:id,code,name', 'stops']`
- **Service / Action Calls**: `$this->service->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/transportation/trips/{id}`

- **Route Name**: `api.v1.transportation.trips.destroy`
- **Action**: `Modules\Transportation\Http\Controllers\TripController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $record`
- **Service / Action Calls**: `$this->service->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/transportation/trips/{id}/cancel`

- **Route Name**: `api.v1.transportation.trips.cancel`
- **Action**: `Modules\Transportation\Http\Controllers\TripActionController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Transportation\Http\Resources\TripResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `status`: `$this->status`
  - `carrier_id`: `$this->carrier_id`
  - `vehicle_id`: `$this->vehicle_id`
  - `planned_start_at`: `$this->planned_start_at?->toIso8601String()`
  - `planned_end_at`: `$this->planned_end_at?->toIso8601String()`
  - `actual_start_at`: `$this->actual_start_at?->toIso8601String()`
  - `actual_end_at`: `$this->actual_end_at?->toIso8601String()`
  - `capacity_weight_kg`: `$this->capacity_weight_kg`
  - `capacity_volume_cbm`: `$this->capacity_volume_cbm`
  - `planned_distance_km`: `$this->planned_distance_km`
  - `actual_distance_km`: `$this->actual_distance_km`
  - `actual_cost`: `$this->actual_cost`
  - `currency`: `$this->currency`
  - `total_weight_kg`: `$this->total_weight_kg`
  - `total_volume_cbm`: `$this->total_volume_cbm`
  - `utilization_percent`: `$this->utilization_percent`
  - `notes`: `$this->notes`
  - `carrier`: `$this->whenLoaded('carrier', fn(): ?array => $this->carrier !== null ? ['id' => $this->carrier->id, 'code' => $this->carrier->code, 'name' => $this->carrier->name] : null)`
  - `stops`: `TripStopResource::collection($this->whenLoaded('stops'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Transportation\Http\Resources\TripStopResource`**:
    - `id`: `$this->id`
    - `trip_id`: `$this->trip_id`
    - `sequence`: `$this->sequence`
    - `stop_type`: `$this->stop_type`
    - `transport_order_id`: `$this->transport_order_id`
    - `location`: `$this->location`
    - `city`: `$this->city`
    - `planned_arrival_at`: `$this->planned_arrival_at?->toIso8601String()`
    - `actual_arrival_at`: `$this->actual_arrival_at?->toIso8601String()`
    - `actual_departure_at`: `$this->actual_departure_at?->toIso8601String()`
    - `status`: `$this->status`
    - `order_number`: `$this->whenLoaded('transportOrder', fn(): ?string => $this->transportOrder?->number)`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->trips->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/transportation/trips/{id}/complete`

- **Route Name**: `api.v1.transportation.trips.complete`
- **Action**: `Modules\Transportation\Http\Controllers\TripActionController@complete`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `actual_distance_km`: `['nullable', 'numeric', 'gt:0', 'max:999999']`
  - `actual_cost`: `['nullable', 'numeric', 'min:0', 'max:9999999999']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Transportation\Http\Resources\TripResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `status`: `$this->status`
  - `carrier_id`: `$this->carrier_id`
  - `vehicle_id`: `$this->vehicle_id`
  - `planned_start_at`: `$this->planned_start_at?->toIso8601String()`
  - `planned_end_at`: `$this->planned_end_at?->toIso8601String()`
  - `actual_start_at`: `$this->actual_start_at?->toIso8601String()`
  - `actual_end_at`: `$this->actual_end_at?->toIso8601String()`
  - `capacity_weight_kg`: `$this->capacity_weight_kg`
  - `capacity_volume_cbm`: `$this->capacity_volume_cbm`
  - `planned_distance_km`: `$this->planned_distance_km`
  - `actual_distance_km`: `$this->actual_distance_km`
  - `actual_cost`: `$this->actual_cost`
  - `currency`: `$this->currency`
  - `total_weight_kg`: `$this->total_weight_kg`
  - `total_volume_cbm`: `$this->total_volume_cbm`
  - `utilization_percent`: `$this->utilization_percent`
  - `notes`: `$this->notes`
  - `carrier`: `$this->whenLoaded('carrier', fn(): ?array => $this->carrier !== null ? ['id' => $this->carrier->id, 'code' => $this->carrier->code, 'name' => $this->carrier->name] : null)`
  - `stops`: `TripStopResource::collection($this->whenLoaded('stops'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Transportation\Http\Resources\TripStopResource`**:
    - `id`: `$this->id`
    - `trip_id`: `$this->trip_id`
    - `sequence`: `$this->sequence`
    - `stop_type`: `$this->stop_type`
    - `transport_order_id`: `$this->transport_order_id`
    - `location`: `$this->location`
    - `city`: `$this->city`
    - `planned_arrival_at`: `$this->planned_arrival_at?->toIso8601String()`
    - `actual_arrival_at`: `$this->actual_arrival_at?->toIso8601String()`
    - `actual_departure_at`: `$this->actual_departure_at?->toIso8601String()`
    - `status`: `$this->status`
    - `order_number`: `$this->whenLoaded('transportOrder', fn(): ?string => $this->transportOrder?->number)`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->trips->complete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/transportation/trips/{id}/dispatch`

- **Route Name**: `api.v1.transportation.trips.dispatch`
- **Action**: `Modules\Transportation\Http\Controllers\TripActionController@dispatch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Transportation\Http\Resources\TripResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `status`: `$this->status`
  - `carrier_id`: `$this->carrier_id`
  - `vehicle_id`: `$this->vehicle_id`
  - `planned_start_at`: `$this->planned_start_at?->toIso8601String()`
  - `planned_end_at`: `$this->planned_end_at?->toIso8601String()`
  - `actual_start_at`: `$this->actual_start_at?->toIso8601String()`
  - `actual_end_at`: `$this->actual_end_at?->toIso8601String()`
  - `capacity_weight_kg`: `$this->capacity_weight_kg`
  - `capacity_volume_cbm`: `$this->capacity_volume_cbm`
  - `planned_distance_km`: `$this->planned_distance_km`
  - `actual_distance_km`: `$this->actual_distance_km`
  - `actual_cost`: `$this->actual_cost`
  - `currency`: `$this->currency`
  - `total_weight_kg`: `$this->total_weight_kg`
  - `total_volume_cbm`: `$this->total_volume_cbm`
  - `utilization_percent`: `$this->utilization_percent`
  - `notes`: `$this->notes`
  - `carrier`: `$this->whenLoaded('carrier', fn(): ?array => $this->carrier !== null ? ['id' => $this->carrier->id, 'code' => $this->carrier->code, 'name' => $this->carrier->name] : null)`
  - `stops`: `TripStopResource::collection($this->whenLoaded('stops'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Transportation\Http\Resources\TripStopResource`**:
    - `id`: `$this->id`
    - `trip_id`: `$this->trip_id`
    - `sequence`: `$this->sequence`
    - `stop_type`: `$this->stop_type`
    - `transport_order_id`: `$this->transport_order_id`
    - `location`: `$this->location`
    - `city`: `$this->city`
    - `planned_arrival_at`: `$this->planned_arrival_at?->toIso8601String()`
    - `actual_arrival_at`: `$this->actual_arrival_at?->toIso8601String()`
    - `actual_departure_at`: `$this->actual_departure_at?->toIso8601String()`
    - `status`: `$this->status`
    - `order_number`: `$this->whenLoaded('transportOrder', fn(): ?string => $this->transportOrder?->number)`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->trips->dispatch()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/transportation/trips/{id}/orders`

- **Route Name**: `api.v1.transportation.trips.orders.add`
- **Action**: `Modules\Transportation\Http\Controllers\TripActionController@addOrders`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `order_ids`: `['required', 'array', 'min:1', 'max:100']`
  - `order_ids.*`: `['uuid', 'distinct']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Transportation\Http\Resources\TripResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `status`: `$this->status`
  - `carrier_id`: `$this->carrier_id`
  - `vehicle_id`: `$this->vehicle_id`
  - `planned_start_at`: `$this->planned_start_at?->toIso8601String()`
  - `planned_end_at`: `$this->planned_end_at?->toIso8601String()`
  - `actual_start_at`: `$this->actual_start_at?->toIso8601String()`
  - `actual_end_at`: `$this->actual_end_at?->toIso8601String()`
  - `capacity_weight_kg`: `$this->capacity_weight_kg`
  - `capacity_volume_cbm`: `$this->capacity_volume_cbm`
  - `planned_distance_km`: `$this->planned_distance_km`
  - `actual_distance_km`: `$this->actual_distance_km`
  - `actual_cost`: `$this->actual_cost`
  - `currency`: `$this->currency`
  - `total_weight_kg`: `$this->total_weight_kg`
  - `total_volume_cbm`: `$this->total_volume_cbm`
  - `utilization_percent`: `$this->utilization_percent`
  - `notes`: `$this->notes`
  - `carrier`: `$this->whenLoaded('carrier', fn(): ?array => $this->carrier !== null ? ['id' => $this->carrier->id, 'code' => $this->carrier->code, 'name' => $this->carrier->name] : null)`
  - `stops`: `TripStopResource::collection($this->whenLoaded('stops'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Transportation\Http\Resources\TripStopResource`**:
    - `id`: `$this->id`
    - `trip_id`: `$this->trip_id`
    - `sequence`: `$this->sequence`
    - `stop_type`: `$this->stop_type`
    - `transport_order_id`: `$this->transport_order_id`
    - `location`: `$this->location`
    - `city`: `$this->city`
    - `planned_arrival_at`: `$this->planned_arrival_at?->toIso8601String()`
    - `actual_arrival_at`: `$this->actual_arrival_at?->toIso8601String()`
    - `actual_departure_at`: `$this->actual_departure_at?->toIso8601String()`
    - `status`: `$this->status`
    - `order_number`: `$this->whenLoaded('transportOrder', fn(): ?string => $this->transportOrder?->number)`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->trips->addOrders()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/transportation/trips/{id}/orders/{orderId}`

- **Route Name**: `api.v1.transportation.trips.orders.remove`
- **Action**: `Modules\Transportation\Http\Controllers\TripActionController@removeOrder`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: `id`, `orderId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Transportation\Http\Resources\TripResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `status`: `$this->status`
  - `carrier_id`: `$this->carrier_id`
  - `vehicle_id`: `$this->vehicle_id`
  - `planned_start_at`: `$this->planned_start_at?->toIso8601String()`
  - `planned_end_at`: `$this->planned_end_at?->toIso8601String()`
  - `actual_start_at`: `$this->actual_start_at?->toIso8601String()`
  - `actual_end_at`: `$this->actual_end_at?->toIso8601String()`
  - `capacity_weight_kg`: `$this->capacity_weight_kg`
  - `capacity_volume_cbm`: `$this->capacity_volume_cbm`
  - `planned_distance_km`: `$this->planned_distance_km`
  - `actual_distance_km`: `$this->actual_distance_km`
  - `actual_cost`: `$this->actual_cost`
  - `currency`: `$this->currency`
  - `total_weight_kg`: `$this->total_weight_kg`
  - `total_volume_cbm`: `$this->total_volume_cbm`
  - `utilization_percent`: `$this->utilization_percent`
  - `notes`: `$this->notes`
  - `carrier`: `$this->whenLoaded('carrier', fn(): ?array => $this->carrier !== null ? ['id' => $this->carrier->id, 'code' => $this->carrier->code, 'name' => $this->carrier->name] : null)`
  - `stops`: `TripStopResource::collection($this->whenLoaded('stops'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Transportation\Http\Resources\TripStopResource`**:
    - `id`: `$this->id`
    - `trip_id`: `$this->trip_id`
    - `sequence`: `$this->sequence`
    - `stop_type`: `$this->stop_type`
    - `transport_order_id`: `$this->transport_order_id`
    - `location`: `$this->location`
    - `city`: `$this->city`
    - `planned_arrival_at`: `$this->planned_arrival_at?->toIso8601String()`
    - `actual_arrival_at`: `$this->actual_arrival_at?->toIso8601String()`
    - `actual_departure_at`: `$this->actual_departure_at?->toIso8601String()`
    - `status`: `$this->status`
    - `order_number`: `$this->whenLoaded('transportOrder', fn(): ?string => $this->transportOrder?->number)`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->trips->removeOrder()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/transportation/trips/{id}/start`

- **Route Name**: `api.v1.transportation.trips.start`
- **Action**: `Modules\Transportation\Http\Controllers\TripActionController@start`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Transportation\Http\Resources\TripResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `status`: `$this->status`
  - `carrier_id`: `$this->carrier_id`
  - `vehicle_id`: `$this->vehicle_id`
  - `planned_start_at`: `$this->planned_start_at?->toIso8601String()`
  - `planned_end_at`: `$this->planned_end_at?->toIso8601String()`
  - `actual_start_at`: `$this->actual_start_at?->toIso8601String()`
  - `actual_end_at`: `$this->actual_end_at?->toIso8601String()`
  - `capacity_weight_kg`: `$this->capacity_weight_kg`
  - `capacity_volume_cbm`: `$this->capacity_volume_cbm`
  - `planned_distance_km`: `$this->planned_distance_km`
  - `actual_distance_km`: `$this->actual_distance_km`
  - `actual_cost`: `$this->actual_cost`
  - `currency`: `$this->currency`
  - `total_weight_kg`: `$this->total_weight_kg`
  - `total_volume_cbm`: `$this->total_volume_cbm`
  - `utilization_percent`: `$this->utilization_percent`
  - `notes`: `$this->notes`
  - `carrier`: `$this->whenLoaded('carrier', fn(): ?array => $this->carrier !== null ? ['id' => $this->carrier->id, 'code' => $this->carrier->code, 'name' => $this->carrier->name] : null)`
  - `stops`: `TripStopResource::collection($this->whenLoaded('stops'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Transportation\Http\Resources\TripStopResource`**:
    - `id`: `$this->id`
    - `trip_id`: `$this->trip_id`
    - `sequence`: `$this->sequence`
    - `stop_type`: `$this->stop_type`
    - `transport_order_id`: `$this->transport_order_id`
    - `location`: `$this->location`
    - `city`: `$this->city`
    - `planned_arrival_at`: `$this->planned_arrival_at?->toIso8601String()`
    - `actual_arrival_at`: `$this->actual_arrival_at?->toIso8601String()`
    - `actual_departure_at`: `$this->actual_departure_at?->toIso8601String()`
    - `status`: `$this->status`
    - `order_number`: `$this->whenLoaded('transportOrder', fn(): ?string => $this->transportOrder?->number)`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->trips->start()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/transportation/trips/{id}/stops/sequence`

- **Route Name**: `api.v1.transportation.trips.stops.sequence`
- **Action**: `Modules\Transportation\Http\Controllers\TripActionController@reorderStops`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `stop_ids`: `['required', 'array', 'min:1']`
  - `stop_ids.*`: `['uuid', 'distinct']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Transportation\Http\Resources\TripResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `status`: `$this->status`
  - `carrier_id`: `$this->carrier_id`
  - `vehicle_id`: `$this->vehicle_id`
  - `planned_start_at`: `$this->planned_start_at?->toIso8601String()`
  - `planned_end_at`: `$this->planned_end_at?->toIso8601String()`
  - `actual_start_at`: `$this->actual_start_at?->toIso8601String()`
  - `actual_end_at`: `$this->actual_end_at?->toIso8601String()`
  - `capacity_weight_kg`: `$this->capacity_weight_kg`
  - `capacity_volume_cbm`: `$this->capacity_volume_cbm`
  - `planned_distance_km`: `$this->planned_distance_km`
  - `actual_distance_km`: `$this->actual_distance_km`
  - `actual_cost`: `$this->actual_cost`
  - `currency`: `$this->currency`
  - `total_weight_kg`: `$this->total_weight_kg`
  - `total_volume_cbm`: `$this->total_volume_cbm`
  - `utilization_percent`: `$this->utilization_percent`
  - `notes`: `$this->notes`
  - `carrier`: `$this->whenLoaded('carrier', fn(): ?array => $this->carrier !== null ? ['id' => $this->carrier->id, 'code' => $this->carrier->code, 'name' => $this->carrier->name] : null)`
  - `stops`: `TripStopResource::collection($this->whenLoaded('stops'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Transportation\Http\Resources\TripStopResource`**:
    - `id`: `$this->id`
    - `trip_id`: `$this->trip_id`
    - `sequence`: `$this->sequence`
    - `stop_type`: `$this->stop_type`
    - `transport_order_id`: `$this->transport_order_id`
    - `location`: `$this->location`
    - `city`: `$this->city`
    - `planned_arrival_at`: `$this->planned_arrival_at?->toIso8601String()`
    - `actual_arrival_at`: `$this->actual_arrival_at?->toIso8601String()`
    - `actual_departure_at`: `$this->actual_departure_at?->toIso8601String()`
    - `status`: `$this->status`
    - `order_number`: `$this->whenLoaded('transportOrder', fn(): ?string => $this->transportOrder?->number)`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->trips->reorderStops()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/transportation/trips/{id}/stops/{stopId}/complete`

- **Route Name**: `api.v1.transportation.trips.stops.complete`
- **Action**: `Modules\Transportation\Http\Controllers\TripActionController@completeStop`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: `id`, `stopId`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `arrived_at`: `['nullable', 'date']`
  - `departed_at`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Transportation\Http\Resources\TripResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `status`: `$this->status`
  - `carrier_id`: `$this->carrier_id`
  - `vehicle_id`: `$this->vehicle_id`
  - `planned_start_at`: `$this->planned_start_at?->toIso8601String()`
  - `planned_end_at`: `$this->planned_end_at?->toIso8601String()`
  - `actual_start_at`: `$this->actual_start_at?->toIso8601String()`
  - `actual_end_at`: `$this->actual_end_at?->toIso8601String()`
  - `capacity_weight_kg`: `$this->capacity_weight_kg`
  - `capacity_volume_cbm`: `$this->capacity_volume_cbm`
  - `planned_distance_km`: `$this->planned_distance_km`
  - `actual_distance_km`: `$this->actual_distance_km`
  - `actual_cost`: `$this->actual_cost`
  - `currency`: `$this->currency`
  - `total_weight_kg`: `$this->total_weight_kg`
  - `total_volume_cbm`: `$this->total_volume_cbm`
  - `utilization_percent`: `$this->utilization_percent`
  - `notes`: `$this->notes`
  - `carrier`: `$this->whenLoaded('carrier', fn(): ?array => $this->carrier !== null ? ['id' => $this->carrier->id, 'code' => $this->carrier->code, 'name' => $this->carrier->name] : null)`
  - `stops`: `TripStopResource::collection($this->whenLoaded('stops'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Transportation\Http\Resources\TripStopResource`**:
    - `id`: `$this->id`
    - `trip_id`: `$this->trip_id`
    - `sequence`: `$this->sequence`
    - `stop_type`: `$this->stop_type`
    - `transport_order_id`: `$this->transport_order_id`
    - `location`: `$this->location`
    - `city`: `$this->city`
    - `planned_arrival_at`: `$this->planned_arrival_at?->toIso8601String()`
    - `actual_arrival_at`: `$this->actual_arrival_at?->toIso8601String()`
    - `actual_departure_at`: `$this->actual_departure_at?->toIso8601String()`
    - `status`: `$this->status`
    - `order_number`: `$this->whenLoaded('transportOrder', fn(): ?string => $this->transportOrder?->number)`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->trips->completeStop()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/transportation/zone-prefixes`

- **Route Name**: `api.v1.transportation.zone-prefixes.index`
- **Action**: `Modules\Transportation\Http\Controllers\ZonePrefixController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `zone_id`: `['nullable', 'uuid']`
  - `country`: `['nullable', 'string', 'size:2']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Transportation\Http\Resources\ZonePrefixResource`
  - `id`: `$this->id`
  - `zone_id`: `$this->zone_id`
  - `country`: `$this->country`
  - `postcode_prefix`: `$this->postcode_prefix`
  - `is_global`: `$this->tenant_id === null`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', TmsZonePrefix::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/transportation/zone-prefixes`

- **Route Name**: `api.v1.transportation.zone-prefixes.store`
- **Action**: `Modules\Transportation\Http\Controllers\ZonePrefixController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Transportation\Http\Requests\ZonePrefixRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['postcode_prefix' => ['required', 'string', 'max:12', 'regex:/^[A-Za-z0-9 -]+$/']]);
return $this->isMethod('POST') ? ['zone_id' => ['required', 'uuid', $this->ownRow('tms_zones')], ...$rules] : $rules;`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Transportation\Http\Resources\ZonePrefixResource`
  - `id`: `$this->id`
  - `zone_id`: `$this->zone_id`
  - `country`: `$this->country`
  - `postcode_prefix`: `$this->postcode_prefix`
  - `is_global`: `$this->tenant_id === null`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', TmsZonePrefix::class`
- **Service / Action Calls**: `$this->service->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/transportation/zone-prefixes/{id}`

- **Route Name**: `api.v1.transportation.zone-prefixes.update`
- **Action**: `Modules\Transportation\Http\Controllers\ZonePrefixController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Transportation\Http\Requests\ZonePrefixRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['postcode_prefix' => ['required', 'string', 'max:12', 'regex:/^[A-Za-z0-9 -]+$/']]);
return $this->isMethod('POST') ? ['zone_id' => ['required', 'uuid', $this->ownRow('tms_zones')], ...$rules] : $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Transportation\Http\Resources\ZonePrefixResource`
  - `id`: `$this->id`
  - `zone_id`: `$this->zone_id`
  - `country`: `$this->country`
  - `postcode_prefix`: `$this->postcode_prefix`
  - `is_global`: `$this->tenant_id === null`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->service->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/transportation/zone-prefixes/{id}`

- **Route Name**: `api.v1.transportation.zone-prefixes.destroy`
- **Action**: `Modules\Transportation\Http\Controllers\ZonePrefixController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $record`
- **Service / Action Calls**: `$this->service->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/transportation/zones`

- **Route Name**: `api.v1.transportation.zones.index`
- **Action**: `Modules\Transportation\Http\Controllers\ZoneController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `country`: `['nullable', 'string', 'size:2']`
  - `search`: `['nullable', 'string', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Transportation\Http\Resources\ZoneResource`
  - `id`: `$this->id`
  - `country`: `$this->country`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `is_active`: `$this->is_active`
  - `is_global`: `$this->tenant_id === null`
  - `prefixes`: `$this->whenLoaded('prefixes', fn(): array => $this->prefixes->map(static fn($prefix): array => ['id' => $prefix->id, 'postcode_prefix' => $prefix->postcode_prefix])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', TmsZone::class`
- **Eager Loading (`with`/`load`)**: `'prefixes'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/transportation/zones`

- **Route Name**: `api.v1.transportation.zones.store`
- **Action**: `Modules\Transportation\Http\Controllers\ZoneController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Transportation\Http\Requests\ZoneRequest`
  - `prepareForValidation()`: `$merge = [];
foreach (['code', 'country'] as $field) {
    if (is_string($this->input($field))) {
        $merge[$field] = strtoupper(trim($this->input($field)));
    }
}
$this->merge($merge);`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['country' => ['required', 'string', 'size:2', 'alpha'], 'code' => ['required', 'string', 'max:30', $this->uniqueIn('tms_zones', 'code', ['country'])], 'name' => ['required', 'string', 'max:120'], 'is_active' => ['sometimes', 'boolean']]);`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Transportation\Http\Resources\ZoneResource`
  - `id`: `$this->id`
  - `country`: `$this->country`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `is_active`: `$this->is_active`
  - `is_global`: `$this->tenant_id === null`
  - `prefixes`: `$this->whenLoaded('prefixes', fn(): array => $this->prefixes->map(static fn($prefix): array => ['id' => $prefix->id, 'postcode_prefix' => $prefix->postcode_prefix])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', TmsZone::class`
- **Eager Loading (`with`/`load`)**: `'prefixes'`
- **Service / Action Calls**: `$this->service->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/transportation/zones/resolve`

- **Route Name**: `api.v1.transportation.zones.resolve`
- **Action**: `Modules\Transportation\Http\Controllers\ZoneController@resolve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `country`: `['required', 'string', 'size:2']`
  - `postcode`: `['required', 'string', 'max:12']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => ['zone' => $this->resolver->resolve($this->tenantId(), $data['country'], $data['postcode'])]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', TmsZone::class`
- **Service / Action Calls**: `$this->resolver->resolve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/transportation/zones/{id}`

- **Route Name**: `api.v1.transportation.zones.show`
- **Action**: `Modules\Transportation\Http\Controllers\ZoneController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Transportation\Http\Resources\ZoneResource`
  - `id`: `$this->id`
  - `country`: `$this->country`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `is_active`: `$this->is_active`
  - `is_global`: `$this->tenant_id === null`
  - `prefixes`: `$this->whenLoaded('prefixes', fn(): array => $this->prefixes->map(static fn($prefix): array => ['id' => $prefix->id, 'postcode_prefix' => $prefix->postcode_prefix])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'prefixes'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/transportation/zones/{id}`

- **Route Name**: `api.v1.transportation.zones.update`
- **Action**: `Modules\Transportation\Http\Controllers\ZoneController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Transportation\Http\Requests\ZoneRequest`
  - `prepareForValidation()`: `$merge = [];
foreach (['code', 'country'] as $field) {
    if (is_string($this->input($field))) {
        $merge[$field] = strtoupper(trim($this->input($field)));
    }
}
$this->merge($merge);`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['country' => ['required', 'string', 'size:2', 'alpha'], 'code' => ['required', 'string', 'max:30', $this->uniqueIn('tms_zones', 'code', ['country'])], 'name' => ['required', 'string', 'max:120'], 'is_active' => ['sometimes', 'boolean']]);`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Transportation\Http\Resources\ZoneResource`
  - `id`: `$this->id`
  - `country`: `$this->country`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `is_active`: `$this->is_active`
  - `is_global`: `$this->tenant_id === null`
  - `prefixes`: `$this->whenLoaded('prefixes', fn(): array => $this->prefixes->map(static fn($prefix): array => ['id' => $prefix->id, 'postcode_prefix' => $prefix->postcode_prefix])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Eager Loading (`with`/`load`)**: `'prefixes'`
- **Service / Action Calls**: `$this->service->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/transportation/zones/{id}`

- **Route Name**: `api.v1.transportation.zones.destroy`
- **Action**: `Modules\Transportation\Http\Controllers\ZoneController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transportation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $record`
- **Service / Action Calls**: `$this->service->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

