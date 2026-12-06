# Modulo: ELECTRONICS REPAIR

Totale endpoint: **51**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/erepair/board` | `erepair.board` | `Modules\ElectronicsRepair\Http\Controllers\TicketController@board` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair` |
| `GET|HEAD` | `/api/v1/erepair/buybacks` | `erepair.buybacks.index` | `Modules\ElectronicsRepair\Http\Controllers\BuybackController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair` |
| `POST` | `/api/v1/erepair/buybacks` | `erepair.buybacks.store` | `Modules\ElectronicsRepair\Http\Controllers\BuybackController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair` |
| `GET|HEAD` | `/api/v1/erepair/buybacks/{id}/deed` | `erepair.buybacks.deed` | `Modules\ElectronicsRepair\Http\Controllers\BuybackController@deed` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair` |
| `GET|HEAD` | `/api/v1/erepair/dashboard/stats` | `erepair.dashboard.stats` | `Modules\ElectronicsRepair\Http\Controllers\OverviewController@stats` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair` |
| `GET|HEAD` | `/api/v1/erepair/dealer-billing` | `erepair.dealer-billing` | `Modules\ElectronicsRepair\Http\Controllers\DealerController@billing` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair` |
| `POST` | `/api/v1/erepair/dealer-billing/close` | `erepair.dealer-billing.close` | `Modules\ElectronicsRepair\Http\Controllers\DealerController@markBilled` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair` |
| `GET|HEAD` | `/api/v1/erepair/dealer-orders` | `erepair.dealer-orders.index` | `Modules\ElectronicsRepair\Http\Controllers\DealerController@orders` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair` |
| `PUT` | `/api/v1/erepair/dealer-orders/{id}/status` | `erepair.dealer-orders.status` | `Modules\ElectronicsRepair\Http\Controllers\DealerController@setStatus` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair` |
| `GET|HEAD` | `/api/v1/erepair/dealers` | `erepair.dealers.index` | `Modules\ElectronicsRepair\Http\Controllers\DealerController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair` |
| `POST` | `/api/v1/erepair/dealers` | `erepair.dealers.store` | `Modules\ElectronicsRepair\Http\Controllers\DealerController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair` |
| `PUT` | `/api/v1/erepair/dealers/{id}` | `erepair.dealers.update` | `Modules\ElectronicsRepair\Http\Controllers\DealerController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair` |
| `DELETE` | `/api/v1/erepair/dealers/{id}` | `erepair.dealers.destroy` | `Modules\ElectronicsRepair\Http\Controllers\DealerController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair` |
| `POST` | `/api/v1/erepair/dealers/{id}/orders` | `erepair.dealers.orders.store` | `Modules\ElectronicsRepair\Http\Controllers\DealerController@submit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair` |
| `GET|HEAD` | `/api/v1/erepair/loaners` | `erepair.loaners.index` | `Modules\ElectronicsRepair\Http\Controllers\LoanerController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair` |
| `POST` | `/api/v1/erepair/loaners` | `erepair.loaners.store` | `Modules\ElectronicsRepair\Http\Controllers\LoanerController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair` |
| `PUT` | `/api/v1/erepair/loaners/{id}` | `erepair.loaners.update` | `Modules\ElectronicsRepair\Http\Controllers\LoanerController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair` |
| `DELETE` | `/api/v1/erepair/loaners/{id}` | `erepair.loaners.destroy` | `Modules\ElectronicsRepair\Http\Controllers\LoanerController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair` |
| `GET|HEAD` | `/api/v1/erepair/lookup` | `erepair.lookup` | `Modules\ElectronicsRepair\Http\Controllers\OverviewController@lookup` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair` |
| `GET|HEAD` | `/api/v1/erepair/parts` | `erepair.parts.index` | `Modules\ElectronicsRepair\Http\Controllers\PartsController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair` |
| `POST` | `/api/v1/erepair/parts` | `erepair.parts.store` | `Modules\ElectronicsRepair\Http\Controllers\PartsController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair` |
| `PUT` | `/api/v1/erepair/parts/{id}` | `erepair.parts.update` | `Modules\ElectronicsRepair\Http\Controllers\PartsController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair` |
| `POST` | `/api/v1/erepair/parts/{id}/stock` | `erepair.parts.stock` | `Modules\ElectronicsRepair\Http\Controllers\PartsController@adjustStock` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair` |
| `GET|HEAD` | `/api/v1/erepair/public/quotes/{token}` | `erepair.public.quote` | `Modules\ElectronicsRepair\Http\Controllers\PublicRepairController@quote` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:30,1, Modules\ElectronicsRepair\Http\Middleware\ResolvePublicRepair:quote` |
| `POST` | `/api/v1/erepair/public/quotes/{token}/approve` | `erepair.public.quote.approve` | `Modules\ElectronicsRepair\Http\Controllers\PublicRepairController@approve` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:30,1, Modules\ElectronicsRepair\Http\Middleware\ResolvePublicRepair:quote` |
| `GET|HEAD` | `/api/v1/erepair/public/quotes/{token}/photo` | `erepair.public.quote.photo` | `Modules\ElectronicsRepair\Http\Controllers\PublicRepairController@photo` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:30,1, Modules\ElectronicsRepair\Http\Middleware\ResolvePublicRepair:quote` |
| `POST` | `/api/v1/erepair/public/quotes/{token}/reject` | `erepair.public.quote.reject` | `Modules\ElectronicsRepair\Http\Controllers\PublicRepairController@reject` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:30,1, Modules\ElectronicsRepair\Http\Middleware\ResolvePublicRepair:quote` |
| `GET|HEAD` | `/api/v1/erepair/public/tickets/{token}` | `erepair.public.ticket` | `Modules\ElectronicsRepair\Http\Controllers\PublicRepairController@ticket` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:30,1, Modules\ElectronicsRepair\Http\Middleware\ResolvePublicRepair:ticket` |
| `GET|HEAD` | `/api/v1/erepair/reference` | `erepair.reference` | `Modules\ElectronicsRepair\Http\Controllers\OverviewController@reference` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair` |
| `GET|HEAD` | `/api/v1/erepair/rma-claims` | `erepair.rma.index` | `Modules\ElectronicsRepair\Http\Controllers\PartsController@claims` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair` |
| `PUT` | `/api/v1/erepair/rma-claims/{id}` | `erepair.rma.update` | `Modules\ElectronicsRepair\Http\Controllers\PartsController@updateClaim` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair` |
| `POST` | `/api/v1/erepair/tacs` | `erepair.tacs.store` | `Modules\ElectronicsRepair\Http\Controllers\OverviewController@storeTac` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair` |
| `DELETE` | `/api/v1/erepair/ticket-parts/{id}` | `erepair.ticket-parts.destroy` | `Modules\ElectronicsRepair\Http\Controllers\PartsController@remove` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair` |
| `POST` | `/api/v1/erepair/ticket-parts/{id}/defective` | `erepair.ticket-parts.defective` | `Modules\ElectronicsRepair\Http\Controllers\PartsController@flagDefective` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair` |
| `GET|HEAD` | `/api/v1/erepair/tickets` | `erepair.tickets.index` | `Modules\ElectronicsRepair\Http\Controllers\TicketController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair` |
| `POST` | `/api/v1/erepair/tickets` | `erepair.tickets.store` | `Modules\ElectronicsRepair\Http\Controllers\TicketController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair` |
| `GET|HEAD` | `/api/v1/erepair/tickets/{id}` | `erepair.tickets.show` | `Modules\ElectronicsRepair\Http\Controllers\TicketController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair` |
| `PUT` | `/api/v1/erepair/tickets/{id}` | `erepair.tickets.update` | `Modules\ElectronicsRepair\Http\Controllers\TicketController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair` |
| `POST` | `/api/v1/erepair/tickets/{id}/complete` | `erepair.tickets.complete` | `Modules\ElectronicsRepair\Http\Controllers\TicketController@complete` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair` |
| `POST` | `/api/v1/erepair/tickets/{id}/credentials/reveal` | `erepair.tickets.credentials` | `Modules\ElectronicsRepair\Http\Controllers\TicketController@revealCredentials` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair` |
| `POST` | `/api/v1/erepair/tickets/{id}/deliver` | `erepair.tickets.deliver` | `Modules\ElectronicsRepair\Http\Controllers\TicketController@deliver` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair` |
| `PUT` | `/api/v1/erepair/tickets/{id}/invoice` | `erepair.tickets.invoice` | `Modules\ElectronicsRepair\Http\Controllers\TicketController@attachInvoice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair` |
| `GET|HEAD` | `/api/v1/erepair/tickets/{id}/labels` | `erepair.tickets.labels` | `Modules\ElectronicsRepair\Http\Controllers\TicketController@labels` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair` |
| `POST` | `/api/v1/erepair/tickets/{id}/loaner` | `erepair.tickets.loaner` | `Modules\ElectronicsRepair\Http\Controllers\TicketController@assignLoaner` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair` |
| `POST` | `/api/v1/erepair/tickets/{id}/loaner/return` | `erepair.tickets.loaner-return` | `Modules\ElectronicsRepair\Http\Controllers\TicketController@returnLoaner` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair` |
| `POST` | `/api/v1/erepair/tickets/{id}/move` | `erepair.tickets.move` | `Modules\ElectronicsRepair\Http\Controllers\TicketController@move` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair` |
| `POST` | `/api/v1/erepair/tickets/{id}/parts` | `erepair.tickets.parts` | `Modules\ElectronicsRepair\Http\Controllers\PartsController@fit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair` |
| `POST` | `/api/v1/erepair/tickets/{id}/quote-updates` | `erepair.tickets.quote` | `Modules\ElectronicsRepair\Http\Controllers\TicketController@sendQuote` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair` |
| `GET|HEAD` | `/api/v1/erepair/tickets/{id}/wipe-logs` | `erepair.tickets.wipe-logs` | `Modules\ElectronicsRepair\Http\Controllers\TicketController@wipeLogs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair` |
| `GET|HEAD` | `/api/v1/erepair/unclaimed` | `erepair.unclaimed.index` | `Modules\ElectronicsRepair\Http\Controllers\OverviewController@unclaimed` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair` |
| `POST` | `/api/v1/erepair/unclaimed/reminders/run` | `erepair.unclaimed.run` | `Modules\ElectronicsRepair\Http\Controllers\OverviewController@runReminders` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/erepair/board`

- **Route Name**: `erepair.board`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\TicketController@board`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\ElectronicsRepair\Http\Resources\TicketResource`
  - `id`: `$this->id`
  - `ticket_number`: `$this->ticket_number`
  - `tracking_token`: `$this->tracking_token`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->customer_name`
  - `customer_phone`: `$this->customer_phone`
  - `customer_email`: `$this->customer_email`
  - `customer_locale`: `$this->customer_locale`
  - `notify_channel`: `$this->notify_channel->value`
  - `device_type`: `$this->device_type->value`
  - `device_brand`: `$this->device_brand`
  - `device_model`: `$this->device_model`
  - `imei_or_serial`: `$this->imei_or_serial`
  - `imei_valid`: `$this->imei_valid`
  - `fmi_status`: `$this->fmi_status->value`
  - `damage_type`: `$this->damage_type->value`
  - `problem_description`: `$this->problem_description`
  - `liquid_damage_no_warranty`: `$this->liquid_damage_no_warranty`
  - `untestable_on_intake_blank_screen`: `$this->untestable_on_intake_blank_screen`
  - `credentials_held`: `$this->hasStoredCredentials()`
  - `auto_wipe_on_pickup`: `$this->auto_wipe_on_pickup`
  - `passcode_wiped_at`: `$this->passcode_wiped_at?->toIso8601String()`
  - `esd_tray_number`: `$this->esd_tray_number`
  - `loaner_device_id`: `$this->loaner_device_id`
  - `loaner_label`: `$this->whenLoaded('loaner', fn() => $this->loaner?->label)`
  - `promised_minutes`: `$this->promised_minutes`
  - `estimated_completion_at`: `$this->estimated_completion_at?->toIso8601String()`
  - `seconds_remaining`: `$this->estimated_completion_at === null || !$this->status->isOnBench() ? null : (int) Carbon::now()->diffInSeconds($this->estimated_completion_at, false)`
  - `status`: `$this->status->value`
  - `quoted_amount`: `$this->quoted_amount`
  - `extra_quote_amount`: `$this->extra_quote_amount`
  - `total_due`: `$this->totalDue()`
  - `currency`: `$this->currency`
  - `b2b_dealer_account_id`: `$this->b2b_dealer_account_id`
  - `invoice_id`: `$this->invoice_id`
  - `intake_at`: `$this->intake_at?->toIso8601String()`
  - `ready_at`: `$this->ready_at?->toIso8601String()`
  - `delivered_at`: `$this->delivered_at?->toIso8601String()`
  - `checklists`: `ChecklistResource::collection($this->whenLoaded('checklists'))`
  - `parts`: `TicketPartResource::collection($this->whenLoaded('parts'))`
  - `quote_updates`: `QuoteUpdateResource::collection($this->whenLoaded('quoteUpdates'))`
  - **Nested Resource `Modules\ElectronicsRepair\Http\Resources\ChecklistResource`**:
    - `id`: `$this->id`
    - `phase`: `$this->phase->value`
    - `results`: `$this->results`
    - `battery_health_percent`: `$this->battery_health_percent`
    - `cosmetic_notes`: `$this->cosmetic_notes`
    - `bypassed`: `$this->bypassed`
    - `bypass_reason`: `$this->bypass_reason`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
  - **Nested Resource `Modules\ElectronicsRepair\Http\Resources\TicketPartResource`**:
    - `id`: `$this->id`
    - `ticket_id`: `$this->ticket_id`
    - `variant_id`: `$this->variant_id`
    - `barcode`: `$this->barcode`
    - `description`: `$this->description`
    - `quality_tier`: `$this->quality_tier?->value`
    - `serial_or_batch`: `$this->serial_or_batch`
    - `quantity`: `$this->quantity`
    - `unit_price`: `$this->unit_price`
    - `line_total`: `$this->lineTotal()`
    - `is_defective`: `$this->is_defective`
    - `defect_note`: `$this->defect_note`
    - `stock_deducted`: `$this->stock_deducted`
    - `rma`: `$this->whenLoaded('rmaClaim', fn() => $this->rmaClaim === null ? null : new RmaResource($this->rmaClaim))`
  - **Nested Resource `Modules\ElectronicsRepair\Http\Resources\QuoteUpdateResource`**:
    - `id`: `$this->id`
    - `ticket_id`: `$this->ticket_id`
    - `finding`: `$this->finding`
    - `quote_delta`: `$this->quote_delta`
    - `status`: `$this->status->value`
    - `sent_channel`: `$this->sent_channel?->value`
    - `sent_at`: `$this->sent_at?->toIso8601String()`
    - `expires_at`: `$this->expires_at?->toIso8601String()`
    - `responded_at`: `$this->responded_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/erepair/buybacks`

- **Route Name**: `erepair.buybacks.index`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\BuybackController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair`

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

### `POST /api/v1/erepair/buybacks`

- **Route Name**: `erepair.buybacks.store`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\BuybackController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ElectronicsRepair\Http\Requests\RecordBuybackRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `['nullable', 'uuid', $this->inTenant('contacts')]`
    - `seller_name`: `['required', 'string', 'max:160']`
    - `seller_tax_code`: `['nullable', 'string', 'max:40']`
    - `seller_document`: `['nullable', 'string', 'max:80']`
    - `seller_address`: `['nullable', 'string', 'max:255']`
    - `device_type`: `['nullable', Rule::in(DeviceType::values())]`
    - `device_brand`: `['nullable', 'string', 'max:60']`
    - `device_model`: `['nullable', 'string', 'max:120']`
    - `imei_or_serial`: `['required', 'string', 'max:40']`
    - `condition`: `['nullable', Rule::in(DeviceCondition::values())]`
    - `fmi_status`: `['nullable', Rule::in(FmiStatus::values())]`
    - `purchase_price`: `['required', 'numeric', 'gt:0', 'max:1000000']`
    - `expected_resale_price`: `['nullable', 'numeric', 'min:0', 'max:1000000']`
    - `currency`: `['nullable', Rule::in(['EUR', 'CHF'])]`
    - `purpose`: `['nullable', Rule::in(BuybackPurpose::values())]`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\ElectronicsRepair\Http\Resources\BuybackResource`
  - `id`: `$this->id`
  - `deed_number`: `$this->deed_number`
  - `contact_id`: `$this->contact_id`
  - `seller_name`: `$this->seller_name`
  - `seller_tax_code`: `$this->seller_tax_code`
  - `seller_document`: `$this->seller_document`
  - `seller_address`: `$this->seller_address`
  - `device_type`: `$this->device_type->value`
  - `device_brand`: `$this->device_brand`
  - `device_model`: `$this->device_model`
  - `imei_or_serial`: `$this->imei_or_serial`
  - `imei_valid`: `$this->imei_valid`
  - `condition`: `$this->condition->value`
  - `fmi_status`: `$this->fmi_status->value`
  - `purchase_price`: `$this->purchase_price`
  - `expected_resale_price`: `$this->expected_resale_price`
  - `currency`: `$this->currency`
  - `purpose`: `$this->purpose->value`
  - `vat_regime`: `$this->vat_regime`
  - `purchased_at`: `$this->purchased_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/erepair/buybacks/{id}/deed`

- **Route Name**: `erepair.buybacks.deed`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\BuybackController@deed`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `format`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->query('format') === 'html')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/erepair/dashboard/stats`

- **Route Name**: `erepair.dashboard.stats`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\OverviewController@stats`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($queries->stats(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/erepair/dealer-billing`

- **Route Name**: `erepair.dealer-billing`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\DealerController@billing`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `month`: `['required', 'date_format:Y-m']`
  - `dealer_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['month' => $data['month'], 'dealers' => $handler->billingExport((string) $data['month'], $data['dealer_id'] ?? null)], $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/erepair/dealer-billing/close`

- **Route Name**: `erepair.dealer-billing.close`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\DealerController@markBilled`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ElectronicsRepair\Http\Requests\MarkBilledRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `dealer_id`: `['required', 'uuid', $this->inTenant('erepair_b2b_dealer_accounts')]`
    - `month`: `['required', 'date_format:Y-m']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['closed' => $handler->markBilled((string) $request->validated('dealer_id'), (string) $request->validated('month'))], $this->message('dealer_billed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/erepair/dealer-orders`

- **Route Name**: `erepair.dealer-orders.index`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\DealerController@orders`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair`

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

### `PUT /api/v1/erepair/dealer-orders/{id}/status`

- **Route Name**: `erepair.dealer-orders.status`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\DealerController@setStatus`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ElectronicsRepair\Http\Requests\DealerOrderStatusRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['required', Rule::in(DealerOrderStatus::values())]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ElectronicsRepair\Http\Resources\DealerOrderResource`
  - `id`: `$this->id`
  - `dealer_account_id`: `$this->dealer_account_id`
  - `ticket_id`: `$this->ticket_id`
  - `order_number`: `$this->order_number`
  - `service_type`: `$this->service_type->value`
  - `device_label`: `$this->device_label`
  - `serial_or_imei`: `$this->serial_or_imei`
  - `fault_description`: `$this->fault_description`
  - `list_price`: `$this->list_price`
  - `price`: `$this->price`
  - `currency`: `$this->currency`
  - `status`: `$this->status->value`
  - `billing_month`: `$this->billing_month`
  - `billed_at`: `$this->billed_at?->toIso8601String()`
  - `dealer_name`: `$this->whenLoaded('dealer', fn() => $this->dealer?->name)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/erepair/dealers`

- **Route Name**: `erepair.dealers.index`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\DealerController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair`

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

### `POST /api/v1/erepair/dealers`

- **Route Name**: `erepair.dealers.store`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\DealerController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ElectronicsRepair\Http\Requests\SaveDealerRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `['nullable', 'uuid', $this->inTenant('contacts')]`
    - `name`: `['required', 'string', 'max:160', $this->uniqueInTenant('erepair_b2b_dealer_accounts', 'name', $this->route('id'))]`
    - `vat_number`: `['nullable', 'string', 'max:40']`
    - `email`: `['nullable', 'email', 'max:160']`
    - `phone`: `['nullable', 'string', 'max:40']`
    - `price_tier`: `['nullable', Rule::in(PriceTier::values())]`
    - `discount_percent`: `['nullable', 'numeric', 'between:0,100']`
    - `currency`: `['nullable', Rule::in(['EUR', 'CHF'])]`
    - `is_active`: `['nullable', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\ElectronicsRepair\Http\Resources\DealerResource`
  - `id`: `$this->id`
  - `contact_id`: `$this->contact_id`
  - `name`: `$this->name`
  - `vat_number`: `$this->vat_number`
  - `email`: `$this->email`
  - `phone`: `$this->phone`
  - `price_tier`: `$this->price_tier->value`
  - `discount_percent`: `$this->discount_percent`
  - `currency`: `$this->currency`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `orders_count`: `$this->whenCounted('orders')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/erepair/dealers/{id}`

- **Route Name**: `erepair.dealers.update`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\DealerController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ElectronicsRepair\Http\Requests\SaveDealerRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `['nullable', 'uuid', $this->inTenant('contacts')]`
    - `name`: `['required', 'string', 'max:160', $this->uniqueInTenant('erepair_b2b_dealer_accounts', 'name', $this->route('id'))]`
    - `vat_number`: `['nullable', 'string', 'max:40']`
    - `email`: `['nullable', 'email', 'max:160']`
    - `phone`: `['nullable', 'string', 'max:40']`
    - `price_tier`: `['nullable', Rule::in(PriceTier::values())]`
    - `discount_percent`: `['nullable', 'numeric', 'between:0,100']`
    - `currency`: `['nullable', Rule::in(['EUR', 'CHF'])]`
    - `is_active`: `['nullable', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ElectronicsRepair\Http\Resources\DealerResource`
  - `id`: `$this->id`
  - `contact_id`: `$this->contact_id`
  - `name`: `$this->name`
  - `vat_number`: `$this->vat_number`
  - `email`: `$this->email`
  - `phone`: `$this->phone`
  - `price_tier`: `$this->price_tier->value`
  - `discount_percent`: `$this->discount_percent`
  - `currency`: `$this->currency`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `orders_count`: `$this->whenCounted('orders')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/erepair/dealers/{id}`

- **Route Name**: `erepair.dealers.destroy`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\DealerController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('dealer_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/erepair/dealers/{id}/orders`

- **Route Name**: `erepair.dealers.orders.store`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\DealerController@submit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ElectronicsRepair\Http\Requests\SubmitDealerOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `service_type`: `['required', Rule::in(DealerServiceType::values())]`
    - `device_label`: `['required', 'string', 'max:160']`
    - `serial_or_imei`: `['nullable', 'string', 'max:40']`
    - `fault_description`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\ElectronicsRepair\Http\Resources\DealerOrderResource`
  - `id`: `$this->id`
  - `dealer_account_id`: `$this->dealer_account_id`
  - `ticket_id`: `$this->ticket_id`
  - `order_number`: `$this->order_number`
  - `service_type`: `$this->service_type->value`
  - `device_label`: `$this->device_label`
  - `serial_or_imei`: `$this->serial_or_imei`
  - `fault_description`: `$this->fault_description`
  - `list_price`: `$this->list_price`
  - `price`: `$this->price`
  - `currency`: `$this->currency`
  - `status`: `$this->status->value`
  - `billing_month`: `$this->billing_month`
  - `billed_at`: `$this->billed_at?->toIso8601String()`
  - `dealer_name`: `$this->whenLoaded('dealer', fn() => $this->dealer?->name)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/erepair/loaners`

- **Route Name**: `erepair.loaners.index`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\LoanerController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\ElectronicsRepair\Http\Resources\LoanerResource`
  - `id`: `$this->id`
  - `label`: `$this->label`
  - `device_type`: `$this->device_type->value`
  - `imei_or_serial`: `$this->imei_or_serial`
  - `condition`: `$this->condition->value`
  - `deposit_amount`: `$this->deposit_amount`
  - `is_active`: `$this->is_active`
  - `current_ticket_id`: `$this->current_ticket_id`
  - `assigned_at`: `$this->assigned_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `available`: `$this->isAvailable()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/erepair/loaners`

- **Route Name**: `erepair.loaners.store`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\LoanerController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ElectronicsRepair\Http\Requests\SaveLoanerRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `label`: `['required', 'string', 'max:80']`
    - `device_type`: `['nullable', Rule::in(DeviceType::values())]`
    - `imei_or_serial`: `['required', 'string', 'max:40', $this->uniqueInTenant('erepair_loaner_devices', 'imei_or_serial', $this->route('id'))]`
    - `condition`: `['nullable', Rule::in(DeviceCondition::values())]`
    - `deposit_amount`: `['nullable', 'numeric', 'min:0', 'max:100000']`
    - `is_active`: `['nullable', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\ElectronicsRepair\Http\Resources\LoanerResource`
  - `id`: `$this->id`
  - `label`: `$this->label`
  - `device_type`: `$this->device_type->value`
  - `imei_or_serial`: `$this->imei_or_serial`
  - `condition`: `$this->condition->value`
  - `deposit_amount`: `$this->deposit_amount`
  - `is_active`: `$this->is_active`
  - `current_ticket_id`: `$this->current_ticket_id`
  - `assigned_at`: `$this->assigned_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `available`: `$this->isAvailable()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/erepair/loaners/{id}`

- **Route Name**: `erepair.loaners.update`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\LoanerController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ElectronicsRepair\Http\Requests\SaveLoanerRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `label`: `['required', 'string', 'max:80']`
    - `device_type`: `['nullable', Rule::in(DeviceType::values())]`
    - `imei_or_serial`: `['required', 'string', 'max:40', $this->uniqueInTenant('erepair_loaner_devices', 'imei_or_serial', $this->route('id'))]`
    - `condition`: `['nullable', Rule::in(DeviceCondition::values())]`
    - `deposit_amount`: `['nullable', 'numeric', 'min:0', 'max:100000']`
    - `is_active`: `['nullable', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ElectronicsRepair\Http\Resources\LoanerResource`
  - `id`: `$this->id`
  - `label`: `$this->label`
  - `device_type`: `$this->device_type->value`
  - `imei_or_serial`: `$this->imei_or_serial`
  - `condition`: `$this->condition->value`
  - `deposit_amount`: `$this->deposit_amount`
  - `is_active`: `$this->is_active`
  - `current_ticket_id`: `$this->current_ticket_id`
  - `assigned_at`: `$this->assigned_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `available`: `$this->isAvailable()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/erepair/loaners/{id}`

- **Route Name**: `erepair.loaners.destroy`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\LoanerController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('loaner_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/erepair/lookup`

- **Route Name**: `erepair.lookup`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\OverviewController@lookup`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ElectronicsRepair\Http\Requests\LookupRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `imei`: `['required', 'string', 'max:40']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($lookup->lookup((string) $request->validated('imei')), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/erepair/parts`

- **Route Name**: `erepair.parts.index`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\PartsController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair`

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

### `POST /api/v1/erepair/parts`

- **Route Name**: `erepair.parts.store`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\PartsController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ElectronicsRepair\Http\Requests\SaveVariantRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `product_id`: `['nullable', 'uuid', $this->inTenant('products')]`
    - `sku`: `['required', 'string', 'max:60', $this->uniqueInTenant('erepair_part_quality_variants', 'sku', $this->route('id'))]`
    - `barcode`: `['nullable', 'string', 'max:64']`
    - `part_name`: `['required', 'string', 'max:160']`
    - `brand`: `['nullable', 'string', 'max:60']`
    - `device_model`: `['required', 'string', 'max:120']`
    - `quality_tier`: `['required', Rule::in(QualityTier::values())]`
    - `drawer_bin`: `['nullable', 'string', 'max:30']`
    - `stock_quantity`: `['nullable', 'integer', 'min:0', 'max:100000']`
    - `reorder_level`: `['nullable', 'integer', 'min:0', 'max:100000']`
    - `retail_price`: `['required', 'numeric', 'min:0', 'max:1000000']`
    - `b2b_price`: `['required', 'numeric', 'min:0', 'max:1000000']`
    - `unit_cost`: `['nullable', 'numeric', 'min:0', 'max:1000000']`
    - `supplier_warranty_months`: `['nullable', 'integer', 'between:0,120']`
    - `supplier_name`: `['nullable', 'string', 'max:160']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\ElectronicsRepair\Http\Resources\VariantResource`
  - `id`: `$this->id`
  - `product_id`: `$this->product_id`
  - `sku`: `$this->sku`
  - `barcode`: `$this->barcode`
  - `part_name`: `$this->part_name`
  - `brand`: `$this->brand`
  - `device_model`: `$this->device_model`
  - `quality_tier`: `$this->quality_tier->value`
  - `drawer_bin`: `$this->drawer_bin`
  - `stock_quantity`: `$this->stock_quantity`
  - `reorder_level`: `$this->reorder_level`
  - `low_stock`: `$this->isLowStock()`
  - `retail_price`: `$this->retail_price`
  - `b2b_price`: `$this->b2b_price`
  - `unit_cost`: `$this->unit_cost`
  - `supplier_warranty_months`: `$this->supplier_warranty_months`
  - `supplier_name`: `$this->supplier_name`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/erepair/parts/{id}`

- **Route Name**: `erepair.parts.update`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\PartsController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ElectronicsRepair\Http\Requests\SaveVariantRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `product_id`: `['nullable', 'uuid', $this->inTenant('products')]`
    - `sku`: `['required', 'string', 'max:60', $this->uniqueInTenant('erepair_part_quality_variants', 'sku', $this->route('id'))]`
    - `barcode`: `['nullable', 'string', 'max:64']`
    - `part_name`: `['required', 'string', 'max:160']`
    - `brand`: `['nullable', 'string', 'max:60']`
    - `device_model`: `['required', 'string', 'max:120']`
    - `quality_tier`: `['required', Rule::in(QualityTier::values())]`
    - `drawer_bin`: `['nullable', 'string', 'max:30']`
    - `stock_quantity`: `['nullable', 'integer', 'min:0', 'max:100000']`
    - `reorder_level`: `['nullable', 'integer', 'min:0', 'max:100000']`
    - `retail_price`: `['required', 'numeric', 'min:0', 'max:1000000']`
    - `b2b_price`: `['required', 'numeric', 'min:0', 'max:1000000']`
    - `unit_cost`: `['nullable', 'numeric', 'min:0', 'max:1000000']`
    - `supplier_warranty_months`: `['nullable', 'integer', 'between:0,120']`
    - `supplier_name`: `['nullable', 'string', 'max:160']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ElectronicsRepair\Http\Resources\VariantResource`
  - `id`: `$this->id`
  - `product_id`: `$this->product_id`
  - `sku`: `$this->sku`
  - `barcode`: `$this->barcode`
  - `part_name`: `$this->part_name`
  - `brand`: `$this->brand`
  - `device_model`: `$this->device_model`
  - `quality_tier`: `$this->quality_tier->value`
  - `drawer_bin`: `$this->drawer_bin`
  - `stock_quantity`: `$this->stock_quantity`
  - `reorder_level`: `$this->reorder_level`
  - `low_stock`: `$this->isLowStock()`
  - `retail_price`: `$this->retail_price`
  - `b2b_price`: `$this->b2b_price`
  - `unit_cost`: `$this->unit_cost`
  - `supplier_warranty_months`: `$this->supplier_warranty_months`
  - `supplier_name`: `$this->supplier_name`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/erepair/parts/{id}/stock`

- **Route Name**: `erepair.parts.stock`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\PartsController@adjustStock`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ElectronicsRepair\Http\Requests\AdjustStockRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `delta`: `['required', 'integer', 'between:-10000,10000', 'not_in:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ElectronicsRepair\Http\Resources\VariantResource`
  - `id`: `$this->id`
  - `product_id`: `$this->product_id`
  - `sku`: `$this->sku`
  - `barcode`: `$this->barcode`
  - `part_name`: `$this->part_name`
  - `brand`: `$this->brand`
  - `device_model`: `$this->device_model`
  - `quality_tier`: `$this->quality_tier->value`
  - `drawer_bin`: `$this->drawer_bin`
  - `stock_quantity`: `$this->stock_quantity`
  - `reorder_level`: `$this->reorder_level`
  - `low_stock`: `$this->isLowStock()`
  - `retail_price`: `$this->retail_price`
  - `b2b_price`: `$this->b2b_price`
  - `unit_cost`: `$this->unit_cost`
  - `supplier_warranty_months`: `$this->supplier_warranty_months`
  - `supplier_name`: `$this->supplier_name`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/erepair/public/quotes/{token}`

- **Route Name**: `erepair.public.quote`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\PublicRepairController@quote`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`, `Modules\ElectronicsRepair\Http\Middleware\ResolvePublicRepair:quote`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `successResponse($handler->quoteByToken($token), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/erepair/public/quotes/{token}/approve`

- **Route Name**: `erepair.public.quote.approve`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\PublicRepairController@approve`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`, `Modules\ElectronicsRepair\Http\Middleware\ResolvePublicRepair:quote`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ElectronicsRepair\Http\Requests\PublicQuoteAnswerRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 404, 422)
- **Inline Response**: `successResponse($view->quoteByToken($token), $this->message('quote_approved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/erepair/public/quotes/{token}/photo`

- **Route Name**: `erepair.public.quote.photo`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\PublicRepairController@photo`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`, `Modules\ElectronicsRepair\Http\Middleware\ResolvePublicRepair:quote`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/erepair/public/quotes/{token}/reject`

- **Route Name**: `erepair.public.quote.reject`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\PublicRepairController@reject`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`, `Modules\ElectronicsRepair\Http\Middleware\ResolvePublicRepair:quote`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ElectronicsRepair\Http\Requests\PublicQuoteAnswerRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 404, 422)
- **Inline Response**: `successResponse($view->quoteByToken($token), $this->message('quote_rejected'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/erepair/public/tickets/{token}`

- **Route Name**: `erepair.public.ticket`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\PublicRepairController@ticket`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`, `Modules\ElectronicsRepair\Http\Middleware\ResolvePublicRepair:ticket`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `successResponse($handler->ticket($token), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/erepair/reference`

- **Route Name**: `erepair.reference`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\OverviewController@reference`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['ticket_statuses' => TicketStatus::values(), 'quality_tiers' => QualityTier::values(), 'fmi_statuses' => FmiStatus::values(), 'damage_types' => DamageType::values(), 'device_types' => DeviceType::values(), 'device_conditions' => DeviceCondition::values(), 'channels' => NotifyChannel::values(), 'rma_statuses' => RmaStatus::values(), 'dealer_services' => DealerServiceType::values(), 'dealer_order_statuses' => DealerOrderStatus::values(), 'price_tiers' => PriceTier::values(), 'buyback_purposes' => BuybackPurpose::values()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/erepair/rma-claims`

- **Route Name**: `erepair.rma.index`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\PartsController@claims`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair`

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

### `PUT /api/v1/erepair/rma-claims/{id}`

- **Route Name**: `erepair.rma.update`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\PartsController@updateClaim`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ElectronicsRepair\Http\Requests\UpdateClaimRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['required', Rule::in(RmaStatus::values())]`
    - `tracking_code`: `['nullable', 'string', 'max:80']`
    - `credit_note_reference`: `['nullable', 'string', 'max:80']`
    - `credit_amount`: `['nullable', 'numeric', 'min:0', 'max:1000000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ElectronicsRepair\Http\Resources\RmaResource`
  - `id`: `$this->id`
  - `ticket_part_id`: `$this->ticket_part_id`
  - `rma_number`: `$this->rma_number`
  - `supplier_name`: `$this->supplier_name`
  - `status`: `$this->status->value`
  - `reason`: `$this->reason`
  - `tracking_code`: `$this->tracking_code`
  - `credit_note_reference`: `$this->credit_note_reference`
  - `credit_amount`: `$this->credit_amount`
  - `shipped_at`: `$this->shipped_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `ticket_number`: `$this->whenLoaded('part', fn() => $this->part?->ticket?->ticket_number)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/erepair/tacs`

- **Route Name**: `erepair.tacs.store`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\OverviewController@storeTac`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ElectronicsRepair\Http\Requests\SaveTacRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `tac`: `['required', 'string', 'size:8', 'regex:/^\d{8}$/', $this->uniqueInTenant('erepair_tac_models', 'tac')]`
    - `brand`: `['required', 'string', 'max:60']`
    - `model`: `['required', 'string', 'max:120']`
    - `device_type`: `['nullable', Rule::in(DeviceType::values())]`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\ElectronicsRepair\Http\Resources\TacResource`
  - `id`: `$this->id`
  - `tac`: `$this->tac`
  - `brand`: `$this->brand`
  - `model`: `$this->model`
  - `device_type`: `$this->device_type->value`
  - `is_global`: `$this->tenant_id === null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `DELETE /api/v1/erepair/ticket-parts/{id}`

- **Route Name**: `erepair.ticket-parts.destroy`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\PartsController@remove`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('part_removed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/erepair/ticket-parts/{id}/defective`

- **Route Name**: `erepair.ticket-parts.defective`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\PartsController@flagDefective`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ElectronicsRepair\Http\Requests\FlagDefectiveRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `note`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\ElectronicsRepair\Http\Resources\RmaResource`
  - `id`: `$this->id`
  - `ticket_part_id`: `$this->ticket_part_id`
  - `rma_number`: `$this->rma_number`
  - `supplier_name`: `$this->supplier_name`
  - `status`: `$this->status->value`
  - `reason`: `$this->reason`
  - `tracking_code`: `$this->tracking_code`
  - `credit_note_reference`: `$this->credit_note_reference`
  - `credit_amount`: `$this->credit_amount`
  - `shipped_at`: `$this->shipped_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `ticket_number`: `$this->whenLoaded('part', fn() => $this->part?->ticket?->ticket_number)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/erepair/tickets`

- **Route Name**: `erepair.tickets.index`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\TicketController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair`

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

### `POST /api/v1/erepair/tickets`

- **Route Name**: `erepair.tickets.store`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\TicketController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ElectronicsRepair\Http\Requests\IntakeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `customer_name`: `['required', 'string', 'max:160']`
    - `customer_phone`: `['nullable', 'string', 'max:40']`
    - `customer_email`: `['nullable', 'email', 'max:160']`
    - `customer_locale`: `['nullable', Rule::in(['it', 'de', 'fr', 'en'])]`
    - `contact_id`: `['nullable', 'uuid', $this->inTenant('contacts')]`
    - `notify_channel`: `['nullable', Rule::in(NotifyChannel::values())]`
    - `device_type`: `['nullable', Rule::in(DeviceType::values())]`
    - `device_brand`: `['nullable', 'string', 'max:60']`
    - `device_model`: `['nullable', 'string', 'max:120']`
    - `imei_or_serial`: `['required', 'string', 'max:40']`
    - `fmi_status`: `['nullable', Rule::in(FmiStatus::values())]`
    - `damage_type`: `['nullable', Rule::in(DamageType::values())]`
    - `problem_description`: `['nullable', 'string', 'max:2000']`
    - `liquid_damage_no_warranty`: `['nullable', 'boolean']`
    - `untestable_on_intake_blank_screen`: `['nullable', 'boolean']`
    - `passcode`: `['nullable', 'string', 'max:64']`
    - `pattern`: `['nullable', 'array', 'max:9']`
    - `pattern.*`: `['integer', 'between:0,8']`
    - `auto_wipe_on_pickup`: `['nullable', 'boolean']`
    - `esd_tray_number`: `['nullable', 'string', 'max:20']`
    - `loaner_device_id`: `['nullable', 'uuid', $this->inTenant('erepair_loaner_devices')]`
    - `signature_image`: `['required', 'string', 'starts_with:data:image/png;base64,', 'max:700000']`
    - `promised_minutes`: `['nullable', 'integer', 'between:' . config('erepair.express_minutes.min') . ',' . config('erepair.express_minutes.max')]`
    - `quoted_amount`: `['nullable', 'numeric', 'min:0', 'max:1000000']`
    - `currency`: `['nullable', Rule::in(['EUR', 'CHF'])]`
    - `b2b_dealer_account_id`: `['nullable', 'uuid', $this->inTenant('erepair_b2b_dealer_accounts')]`
    - `checklist`: `['nullable', 'array']`
    - `checklist.*`: `['nullable', Rule::in(['ok', 'fail', 'na'])]`
    - `battery_health_percent`: `['nullable', 'integer', 'between:0,100']`
    - `cosmetic_notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\ElectronicsRepair\Http\Resources\TicketResource`
  - `id`: `$this->id`
  - `ticket_number`: `$this->ticket_number`
  - `tracking_token`: `$this->tracking_token`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->customer_name`
  - `customer_phone`: `$this->customer_phone`
  - `customer_email`: `$this->customer_email`
  - `customer_locale`: `$this->customer_locale`
  - `notify_channel`: `$this->notify_channel->value`
  - `device_type`: `$this->device_type->value`
  - `device_brand`: `$this->device_brand`
  - `device_model`: `$this->device_model`
  - `imei_or_serial`: `$this->imei_or_serial`
  - `imei_valid`: `$this->imei_valid`
  - `fmi_status`: `$this->fmi_status->value`
  - `damage_type`: `$this->damage_type->value`
  - `problem_description`: `$this->problem_description`
  - `liquid_damage_no_warranty`: `$this->liquid_damage_no_warranty`
  - `untestable_on_intake_blank_screen`: `$this->untestable_on_intake_blank_screen`
  - `credentials_held`: `$this->hasStoredCredentials()`
  - `auto_wipe_on_pickup`: `$this->auto_wipe_on_pickup`
  - `passcode_wiped_at`: `$this->passcode_wiped_at?->toIso8601String()`
  - `esd_tray_number`: `$this->esd_tray_number`
  - `loaner_device_id`: `$this->loaner_device_id`
  - `loaner_label`: `$this->whenLoaded('loaner', fn() => $this->loaner?->label)`
  - `promised_minutes`: `$this->promised_minutes`
  - `estimated_completion_at`: `$this->estimated_completion_at?->toIso8601String()`
  - `seconds_remaining`: `$this->estimated_completion_at === null || !$this->status->isOnBench() ? null : (int) Carbon::now()->diffInSeconds($this->estimated_completion_at, false)`
  - `status`: `$this->status->value`
  - `quoted_amount`: `$this->quoted_amount`
  - `extra_quote_amount`: `$this->extra_quote_amount`
  - `total_due`: `$this->totalDue()`
  - `currency`: `$this->currency`
  - `b2b_dealer_account_id`: `$this->b2b_dealer_account_id`
  - `invoice_id`: `$this->invoice_id`
  - `intake_at`: `$this->intake_at?->toIso8601String()`
  - `ready_at`: `$this->ready_at?->toIso8601String()`
  - `delivered_at`: `$this->delivered_at?->toIso8601String()`
  - `checklists`: `ChecklistResource::collection($this->whenLoaded('checklists'))`
  - `parts`: `TicketPartResource::collection($this->whenLoaded('parts'))`
  - `quote_updates`: `QuoteUpdateResource::collection($this->whenLoaded('quoteUpdates'))`
  - **Nested Resource `Modules\ElectronicsRepair\Http\Resources\ChecklistResource`**:
    - `id`: `$this->id`
    - `phase`: `$this->phase->value`
    - `results`: `$this->results`
    - `battery_health_percent`: `$this->battery_health_percent`
    - `cosmetic_notes`: `$this->cosmetic_notes`
    - `bypassed`: `$this->bypassed`
    - `bypass_reason`: `$this->bypass_reason`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
  - **Nested Resource `Modules\ElectronicsRepair\Http\Resources\TicketPartResource`**:
    - `id`: `$this->id`
    - `ticket_id`: `$this->ticket_id`
    - `variant_id`: `$this->variant_id`
    - `barcode`: `$this->barcode`
    - `description`: `$this->description`
    - `quality_tier`: `$this->quality_tier?->value`
    - `serial_or_batch`: `$this->serial_or_batch`
    - `quantity`: `$this->quantity`
    - `unit_price`: `$this->unit_price`
    - `line_total`: `$this->lineTotal()`
    - `is_defective`: `$this->is_defective`
    - `defect_note`: `$this->defect_note`
    - `stock_deducted`: `$this->stock_deducted`
    - `rma`: `$this->whenLoaded('rmaClaim', fn() => $this->rmaClaim === null ? null : new RmaResource($this->rmaClaim))`
  - **Nested Resource `Modules\ElectronicsRepair\Http\Resources\QuoteUpdateResource`**:
    - `id`: `$this->id`
    - `ticket_id`: `$this->ticket_id`
    - `finding`: `$this->finding`
    - `quote_delta`: `$this->quote_delta`
    - `status`: `$this->status->value`
    - `sent_channel`: `$this->sent_channel?->value`
    - `sent_at`: `$this->sent_at?->toIso8601String()`
    - `expires_at`: `$this->expires_at?->toIso8601String()`
    - `responded_at`: `$this->responded_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['checklists', 'loaner']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/erepair/tickets/{id}`

- **Route Name**: `erepair.tickets.show`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\TicketController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ElectronicsRepair\Http\Resources\TicketResource`
  - `id`: `$this->id`
  - `ticket_number`: `$this->ticket_number`
  - `tracking_token`: `$this->tracking_token`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->customer_name`
  - `customer_phone`: `$this->customer_phone`
  - `customer_email`: `$this->customer_email`
  - `customer_locale`: `$this->customer_locale`
  - `notify_channel`: `$this->notify_channel->value`
  - `device_type`: `$this->device_type->value`
  - `device_brand`: `$this->device_brand`
  - `device_model`: `$this->device_model`
  - `imei_or_serial`: `$this->imei_or_serial`
  - `imei_valid`: `$this->imei_valid`
  - `fmi_status`: `$this->fmi_status->value`
  - `damage_type`: `$this->damage_type->value`
  - `problem_description`: `$this->problem_description`
  - `liquid_damage_no_warranty`: `$this->liquid_damage_no_warranty`
  - `untestable_on_intake_blank_screen`: `$this->untestable_on_intake_blank_screen`
  - `credentials_held`: `$this->hasStoredCredentials()`
  - `auto_wipe_on_pickup`: `$this->auto_wipe_on_pickup`
  - `passcode_wiped_at`: `$this->passcode_wiped_at?->toIso8601String()`
  - `esd_tray_number`: `$this->esd_tray_number`
  - `loaner_device_id`: `$this->loaner_device_id`
  - `loaner_label`: `$this->whenLoaded('loaner', fn() => $this->loaner?->label)`
  - `promised_minutes`: `$this->promised_minutes`
  - `estimated_completion_at`: `$this->estimated_completion_at?->toIso8601String()`
  - `seconds_remaining`: `$this->estimated_completion_at === null || !$this->status->isOnBench() ? null : (int) Carbon::now()->diffInSeconds($this->estimated_completion_at, false)`
  - `status`: `$this->status->value`
  - `quoted_amount`: `$this->quoted_amount`
  - `extra_quote_amount`: `$this->extra_quote_amount`
  - `total_due`: `$this->totalDue()`
  - `currency`: `$this->currency`
  - `b2b_dealer_account_id`: `$this->b2b_dealer_account_id`
  - `invoice_id`: `$this->invoice_id`
  - `intake_at`: `$this->intake_at?->toIso8601String()`
  - `ready_at`: `$this->ready_at?->toIso8601String()`
  - `delivered_at`: `$this->delivered_at?->toIso8601String()`
  - `checklists`: `ChecklistResource::collection($this->whenLoaded('checklists'))`
  - `parts`: `TicketPartResource::collection($this->whenLoaded('parts'))`
  - `quote_updates`: `QuoteUpdateResource::collection($this->whenLoaded('quoteUpdates'))`
  - **Nested Resource `Modules\ElectronicsRepair\Http\Resources\ChecklistResource`**:
    - `id`: `$this->id`
    - `phase`: `$this->phase->value`
    - `results`: `$this->results`
    - `battery_health_percent`: `$this->battery_health_percent`
    - `cosmetic_notes`: `$this->cosmetic_notes`
    - `bypassed`: `$this->bypassed`
    - `bypass_reason`: `$this->bypass_reason`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
  - **Nested Resource `Modules\ElectronicsRepair\Http\Resources\TicketPartResource`**:
    - `id`: `$this->id`
    - `ticket_id`: `$this->ticket_id`
    - `variant_id`: `$this->variant_id`
    - `barcode`: `$this->barcode`
    - `description`: `$this->description`
    - `quality_tier`: `$this->quality_tier?->value`
    - `serial_or_batch`: `$this->serial_or_batch`
    - `quantity`: `$this->quantity`
    - `unit_price`: `$this->unit_price`
    - `line_total`: `$this->lineTotal()`
    - `is_defective`: `$this->is_defective`
    - `defect_note`: `$this->defect_note`
    - `stock_deducted`: `$this->stock_deducted`
    - `rma`: `$this->whenLoaded('rmaClaim', fn() => $this->rmaClaim === null ? null : new RmaResource($this->rmaClaim))`
  - **Nested Resource `Modules\ElectronicsRepair\Http\Resources\QuoteUpdateResource`**:
    - `id`: `$this->id`
    - `ticket_id`: `$this->ticket_id`
    - `finding`: `$this->finding`
    - `quote_delta`: `$this->quote_delta`
    - `status`: `$this->status->value`
    - `sent_channel`: `$this->sent_channel?->value`
    - `sent_at`: `$this->sent_at?->toIso8601String()`
    - `expires_at`: `$this->expires_at?->toIso8601String()`
    - `responded_at`: `$this->responded_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/erepair/tickets/{id}`

- **Route Name**: `erepair.tickets.update`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\TicketController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ElectronicsRepair\Http\Requests\UpdateTicketRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `quoted_amount`: `['nullable', 'numeric', 'min:0', 'max:1000000']`
    - `promised_minutes`: `['nullable', 'integer', 'between:' . config('erepair.express_minutes.min') . ',' . config('erepair.express_minutes.max')]`
    - `esd_tray_number`: `['nullable', 'string', 'max:20']`
    - `problem_description`: `['nullable', 'string', 'max:2000']`
    - `b2b_dealer_account_id`: `['nullable', 'uuid', $this->inTenant('erepair_b2b_dealer_accounts')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ElectronicsRepair\Http\Resources\TicketResource`
  - `id`: `$this->id`
  - `ticket_number`: `$this->ticket_number`
  - `tracking_token`: `$this->tracking_token`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->customer_name`
  - `customer_phone`: `$this->customer_phone`
  - `customer_email`: `$this->customer_email`
  - `customer_locale`: `$this->customer_locale`
  - `notify_channel`: `$this->notify_channel->value`
  - `device_type`: `$this->device_type->value`
  - `device_brand`: `$this->device_brand`
  - `device_model`: `$this->device_model`
  - `imei_or_serial`: `$this->imei_or_serial`
  - `imei_valid`: `$this->imei_valid`
  - `fmi_status`: `$this->fmi_status->value`
  - `damage_type`: `$this->damage_type->value`
  - `problem_description`: `$this->problem_description`
  - `liquid_damage_no_warranty`: `$this->liquid_damage_no_warranty`
  - `untestable_on_intake_blank_screen`: `$this->untestable_on_intake_blank_screen`
  - `credentials_held`: `$this->hasStoredCredentials()`
  - `auto_wipe_on_pickup`: `$this->auto_wipe_on_pickup`
  - `passcode_wiped_at`: `$this->passcode_wiped_at?->toIso8601String()`
  - `esd_tray_number`: `$this->esd_tray_number`
  - `loaner_device_id`: `$this->loaner_device_id`
  - `loaner_label`: `$this->whenLoaded('loaner', fn() => $this->loaner?->label)`
  - `promised_minutes`: `$this->promised_minutes`
  - `estimated_completion_at`: `$this->estimated_completion_at?->toIso8601String()`
  - `seconds_remaining`: `$this->estimated_completion_at === null || !$this->status->isOnBench() ? null : (int) Carbon::now()->diffInSeconds($this->estimated_completion_at, false)`
  - `status`: `$this->status->value`
  - `quoted_amount`: `$this->quoted_amount`
  - `extra_quote_amount`: `$this->extra_quote_amount`
  - `total_due`: `$this->totalDue()`
  - `currency`: `$this->currency`
  - `b2b_dealer_account_id`: `$this->b2b_dealer_account_id`
  - `invoice_id`: `$this->invoice_id`
  - `intake_at`: `$this->intake_at?->toIso8601String()`
  - `ready_at`: `$this->ready_at?->toIso8601String()`
  - `delivered_at`: `$this->delivered_at?->toIso8601String()`
  - `checklists`: `ChecklistResource::collection($this->whenLoaded('checklists'))`
  - `parts`: `TicketPartResource::collection($this->whenLoaded('parts'))`
  - `quote_updates`: `QuoteUpdateResource::collection($this->whenLoaded('quoteUpdates'))`
  - **Nested Resource `Modules\ElectronicsRepair\Http\Resources\ChecklistResource`**:
    - `id`: `$this->id`
    - `phase`: `$this->phase->value`
    - `results`: `$this->results`
    - `battery_health_percent`: `$this->battery_health_percent`
    - `cosmetic_notes`: `$this->cosmetic_notes`
    - `bypassed`: `$this->bypassed`
    - `bypass_reason`: `$this->bypass_reason`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
  - **Nested Resource `Modules\ElectronicsRepair\Http\Resources\TicketPartResource`**:
    - `id`: `$this->id`
    - `ticket_id`: `$this->ticket_id`
    - `variant_id`: `$this->variant_id`
    - `barcode`: `$this->barcode`
    - `description`: `$this->description`
    - `quality_tier`: `$this->quality_tier?->value`
    - `serial_or_batch`: `$this->serial_or_batch`
    - `quantity`: `$this->quantity`
    - `unit_price`: `$this->unit_price`
    - `line_total`: `$this->lineTotal()`
    - `is_defective`: `$this->is_defective`
    - `defect_note`: `$this->defect_note`
    - `stock_deducted`: `$this->stock_deducted`
    - `rma`: `$this->whenLoaded('rmaClaim', fn() => $this->rmaClaim === null ? null : new RmaResource($this->rmaClaim))`
  - **Nested Resource `Modules\ElectronicsRepair\Http\Resources\QuoteUpdateResource`**:
    - `id`: `$this->id`
    - `ticket_id`: `$this->ticket_id`
    - `finding`: `$this->finding`
    - `quote_delta`: `$this->quote_delta`
    - `status`: `$this->status->value`
    - `sent_channel`: `$this->sent_channel?->value`
    - `sent_at`: `$this->sent_at?->toIso8601String()`
    - `expires_at`: `$this->expires_at?->toIso8601String()`
    - `responded_at`: `$this->responded_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/erepair/tickets/{id}/complete`

- **Route Name**: `erepair.tickets.complete`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\TicketController@complete`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ElectronicsRepair\Http\Requests\CompleteRepairRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `results`: `['present', 'array']`
    - `results.*`: `['nullable', Rule::in(['ok', 'fail', 'na'])]`
    - `battery_health_percent`: `['nullable', 'integer', 'between:0,100']`
    - `cosmetic_notes`: `['nullable', 'string', 'max:2000']`
    - `override_reason`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ElectronicsRepair\Http\Resources\TicketResource`
  - `id`: `$this->id`
  - `ticket_number`: `$this->ticket_number`
  - `tracking_token`: `$this->tracking_token`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->customer_name`
  - `customer_phone`: `$this->customer_phone`
  - `customer_email`: `$this->customer_email`
  - `customer_locale`: `$this->customer_locale`
  - `notify_channel`: `$this->notify_channel->value`
  - `device_type`: `$this->device_type->value`
  - `device_brand`: `$this->device_brand`
  - `device_model`: `$this->device_model`
  - `imei_or_serial`: `$this->imei_or_serial`
  - `imei_valid`: `$this->imei_valid`
  - `fmi_status`: `$this->fmi_status->value`
  - `damage_type`: `$this->damage_type->value`
  - `problem_description`: `$this->problem_description`
  - `liquid_damage_no_warranty`: `$this->liquid_damage_no_warranty`
  - `untestable_on_intake_blank_screen`: `$this->untestable_on_intake_blank_screen`
  - `credentials_held`: `$this->hasStoredCredentials()`
  - `auto_wipe_on_pickup`: `$this->auto_wipe_on_pickup`
  - `passcode_wiped_at`: `$this->passcode_wiped_at?->toIso8601String()`
  - `esd_tray_number`: `$this->esd_tray_number`
  - `loaner_device_id`: `$this->loaner_device_id`
  - `loaner_label`: `$this->whenLoaded('loaner', fn() => $this->loaner?->label)`
  - `promised_minutes`: `$this->promised_minutes`
  - `estimated_completion_at`: `$this->estimated_completion_at?->toIso8601String()`
  - `seconds_remaining`: `$this->estimated_completion_at === null || !$this->status->isOnBench() ? null : (int) Carbon::now()->diffInSeconds($this->estimated_completion_at, false)`
  - `status`: `$this->status->value`
  - `quoted_amount`: `$this->quoted_amount`
  - `extra_quote_amount`: `$this->extra_quote_amount`
  - `total_due`: `$this->totalDue()`
  - `currency`: `$this->currency`
  - `b2b_dealer_account_id`: `$this->b2b_dealer_account_id`
  - `invoice_id`: `$this->invoice_id`
  - `intake_at`: `$this->intake_at?->toIso8601String()`
  - `ready_at`: `$this->ready_at?->toIso8601String()`
  - `delivered_at`: `$this->delivered_at?->toIso8601String()`
  - `checklists`: `ChecklistResource::collection($this->whenLoaded('checklists'))`
  - `parts`: `TicketPartResource::collection($this->whenLoaded('parts'))`
  - `quote_updates`: `QuoteUpdateResource::collection($this->whenLoaded('quoteUpdates'))`
  - **Nested Resource `Modules\ElectronicsRepair\Http\Resources\ChecklistResource`**:
    - `id`: `$this->id`
    - `phase`: `$this->phase->value`
    - `results`: `$this->results`
    - `battery_health_percent`: `$this->battery_health_percent`
    - `cosmetic_notes`: `$this->cosmetic_notes`
    - `bypassed`: `$this->bypassed`
    - `bypass_reason`: `$this->bypass_reason`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
  - **Nested Resource `Modules\ElectronicsRepair\Http\Resources\TicketPartResource`**:
    - `id`: `$this->id`
    - `ticket_id`: `$this->ticket_id`
    - `variant_id`: `$this->variant_id`
    - `barcode`: `$this->barcode`
    - `description`: `$this->description`
    - `quality_tier`: `$this->quality_tier?->value`
    - `serial_or_batch`: `$this->serial_or_batch`
    - `quantity`: `$this->quantity`
    - `unit_price`: `$this->unit_price`
    - `line_total`: `$this->lineTotal()`
    - `is_defective`: `$this->is_defective`
    - `defect_note`: `$this->defect_note`
    - `stock_deducted`: `$this->stock_deducted`
    - `rma`: `$this->whenLoaded('rmaClaim', fn() => $this->rmaClaim === null ? null : new RmaResource($this->rmaClaim))`
  - **Nested Resource `Modules\ElectronicsRepair\Http\Resources\QuoteUpdateResource`**:
    - `id`: `$this->id`
    - `ticket_id`: `$this->ticket_id`
    - `finding`: `$this->finding`
    - `quote_delta`: `$this->quote_delta`
    - `status`: `$this->status->value`
    - `sent_channel`: `$this->sent_channel?->value`
    - `sent_at`: `$this->sent_at?->toIso8601String()`
    - `expires_at`: `$this->expires_at?->toIso8601String()`
    - `responded_at`: `$this->responded_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($override !== null && trim((string) $override) !== '')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/erepair/tickets/{id}/credentials/reveal`

- **Route Name**: `erepair.tickets.credentials`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\TicketController@revealCredentials`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ElectronicsRepair\Http\Requests\EmptyActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($handler->revealCredentials($id, $this->userId()), $this->message('credentials_revealed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/erepair/tickets/{id}/deliver`

- **Route Name**: `erepair.tickets.deliver`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\TicketController@deliver`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ElectronicsRepair\Http\Requests\DeliverRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `invoice_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ElectronicsRepair\Http\Resources\TicketResource`
  - `id`: `$this->id`
  - `ticket_number`: `$this->ticket_number`
  - `tracking_token`: `$this->tracking_token`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->customer_name`
  - `customer_phone`: `$this->customer_phone`
  - `customer_email`: `$this->customer_email`
  - `customer_locale`: `$this->customer_locale`
  - `notify_channel`: `$this->notify_channel->value`
  - `device_type`: `$this->device_type->value`
  - `device_brand`: `$this->device_brand`
  - `device_model`: `$this->device_model`
  - `imei_or_serial`: `$this->imei_or_serial`
  - `imei_valid`: `$this->imei_valid`
  - `fmi_status`: `$this->fmi_status->value`
  - `damage_type`: `$this->damage_type->value`
  - `problem_description`: `$this->problem_description`
  - `liquid_damage_no_warranty`: `$this->liquid_damage_no_warranty`
  - `untestable_on_intake_blank_screen`: `$this->untestable_on_intake_blank_screen`
  - `credentials_held`: `$this->hasStoredCredentials()`
  - `auto_wipe_on_pickup`: `$this->auto_wipe_on_pickup`
  - `passcode_wiped_at`: `$this->passcode_wiped_at?->toIso8601String()`
  - `esd_tray_number`: `$this->esd_tray_number`
  - `loaner_device_id`: `$this->loaner_device_id`
  - `loaner_label`: `$this->whenLoaded('loaner', fn() => $this->loaner?->label)`
  - `promised_minutes`: `$this->promised_minutes`
  - `estimated_completion_at`: `$this->estimated_completion_at?->toIso8601String()`
  - `seconds_remaining`: `$this->estimated_completion_at === null || !$this->status->isOnBench() ? null : (int) Carbon::now()->diffInSeconds($this->estimated_completion_at, false)`
  - `status`: `$this->status->value`
  - `quoted_amount`: `$this->quoted_amount`
  - `extra_quote_amount`: `$this->extra_quote_amount`
  - `total_due`: `$this->totalDue()`
  - `currency`: `$this->currency`
  - `b2b_dealer_account_id`: `$this->b2b_dealer_account_id`
  - `invoice_id`: `$this->invoice_id`
  - `intake_at`: `$this->intake_at?->toIso8601String()`
  - `ready_at`: `$this->ready_at?->toIso8601String()`
  - `delivered_at`: `$this->delivered_at?->toIso8601String()`
  - `checklists`: `ChecklistResource::collection($this->whenLoaded('checklists'))`
  - `parts`: `TicketPartResource::collection($this->whenLoaded('parts'))`
  - `quote_updates`: `QuoteUpdateResource::collection($this->whenLoaded('quoteUpdates'))`
  - **Nested Resource `Modules\ElectronicsRepair\Http\Resources\ChecklistResource`**:
    - `id`: `$this->id`
    - `phase`: `$this->phase->value`
    - `results`: `$this->results`
    - `battery_health_percent`: `$this->battery_health_percent`
    - `cosmetic_notes`: `$this->cosmetic_notes`
    - `bypassed`: `$this->bypassed`
    - `bypass_reason`: `$this->bypass_reason`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
  - **Nested Resource `Modules\ElectronicsRepair\Http\Resources\TicketPartResource`**:
    - `id`: `$this->id`
    - `ticket_id`: `$this->ticket_id`
    - `variant_id`: `$this->variant_id`
    - `barcode`: `$this->barcode`
    - `description`: `$this->description`
    - `quality_tier`: `$this->quality_tier?->value`
    - `serial_or_batch`: `$this->serial_or_batch`
    - `quantity`: `$this->quantity`
    - `unit_price`: `$this->unit_price`
    - `line_total`: `$this->lineTotal()`
    - `is_defective`: `$this->is_defective`
    - `defect_note`: `$this->defect_note`
    - `stock_deducted`: `$this->stock_deducted`
    - `rma`: `$this->whenLoaded('rmaClaim', fn() => $this->rmaClaim === null ? null : new RmaResource($this->rmaClaim))`
  - **Nested Resource `Modules\ElectronicsRepair\Http\Resources\QuoteUpdateResource`**:
    - `id`: `$this->id`
    - `ticket_id`: `$this->ticket_id`
    - `finding`: `$this->finding`
    - `quote_delta`: `$this->quote_delta`
    - `status`: `$this->status->value`
    - `sent_channel`: `$this->sent_channel?->value`
    - `sent_at`: `$this->sent_at?->toIso8601String()`
    - `expires_at`: `$this->expires_at?->toIso8601String()`
    - `responded_at`: `$this->responded_at?->toIso8601String()`
- **JsonResource**: `Modules\ElectronicsRepair\Http\Resources\WipeLogResource`
  - `id`: `$this->id`
  - `ticket_id`: `$this->ticket_id`
  - `event`: `$this->event->value`
  - `trigger`: `$this->trigger->value`
  - `had_passcode`: `$this->had_passcode`
  - `had_pattern`: `$this->had_pattern`
  - `proof_hash`: `$this->proof_hash`
  - `actor_id`: `$this->actor_id`
  - `occurred_at`: `$this->occurred_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/erepair/tickets/{id}/invoice`

- **Route Name**: `erepair.tickets.invoice`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\TicketController@attachInvoice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ElectronicsRepair\Http\Requests\AttachInvoiceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `invoice_id`: `['required', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ElectronicsRepair\Http\Resources\TicketResource`
  - `id`: `$this->id`
  - `ticket_number`: `$this->ticket_number`
  - `tracking_token`: `$this->tracking_token`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->customer_name`
  - `customer_phone`: `$this->customer_phone`
  - `customer_email`: `$this->customer_email`
  - `customer_locale`: `$this->customer_locale`
  - `notify_channel`: `$this->notify_channel->value`
  - `device_type`: `$this->device_type->value`
  - `device_brand`: `$this->device_brand`
  - `device_model`: `$this->device_model`
  - `imei_or_serial`: `$this->imei_or_serial`
  - `imei_valid`: `$this->imei_valid`
  - `fmi_status`: `$this->fmi_status->value`
  - `damage_type`: `$this->damage_type->value`
  - `problem_description`: `$this->problem_description`
  - `liquid_damage_no_warranty`: `$this->liquid_damage_no_warranty`
  - `untestable_on_intake_blank_screen`: `$this->untestable_on_intake_blank_screen`
  - `credentials_held`: `$this->hasStoredCredentials()`
  - `auto_wipe_on_pickup`: `$this->auto_wipe_on_pickup`
  - `passcode_wiped_at`: `$this->passcode_wiped_at?->toIso8601String()`
  - `esd_tray_number`: `$this->esd_tray_number`
  - `loaner_device_id`: `$this->loaner_device_id`
  - `loaner_label`: `$this->whenLoaded('loaner', fn() => $this->loaner?->label)`
  - `promised_minutes`: `$this->promised_minutes`
  - `estimated_completion_at`: `$this->estimated_completion_at?->toIso8601String()`
  - `seconds_remaining`: `$this->estimated_completion_at === null || !$this->status->isOnBench() ? null : (int) Carbon::now()->diffInSeconds($this->estimated_completion_at, false)`
  - `status`: `$this->status->value`
  - `quoted_amount`: `$this->quoted_amount`
  - `extra_quote_amount`: `$this->extra_quote_amount`
  - `total_due`: `$this->totalDue()`
  - `currency`: `$this->currency`
  - `b2b_dealer_account_id`: `$this->b2b_dealer_account_id`
  - `invoice_id`: `$this->invoice_id`
  - `intake_at`: `$this->intake_at?->toIso8601String()`
  - `ready_at`: `$this->ready_at?->toIso8601String()`
  - `delivered_at`: `$this->delivered_at?->toIso8601String()`
  - `checklists`: `ChecklistResource::collection($this->whenLoaded('checklists'))`
  - `parts`: `TicketPartResource::collection($this->whenLoaded('parts'))`
  - `quote_updates`: `QuoteUpdateResource::collection($this->whenLoaded('quoteUpdates'))`
  - **Nested Resource `Modules\ElectronicsRepair\Http\Resources\ChecklistResource`**:
    - `id`: `$this->id`
    - `phase`: `$this->phase->value`
    - `results`: `$this->results`
    - `battery_health_percent`: `$this->battery_health_percent`
    - `cosmetic_notes`: `$this->cosmetic_notes`
    - `bypassed`: `$this->bypassed`
    - `bypass_reason`: `$this->bypass_reason`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
  - **Nested Resource `Modules\ElectronicsRepair\Http\Resources\TicketPartResource`**:
    - `id`: `$this->id`
    - `ticket_id`: `$this->ticket_id`
    - `variant_id`: `$this->variant_id`
    - `barcode`: `$this->barcode`
    - `description`: `$this->description`
    - `quality_tier`: `$this->quality_tier?->value`
    - `serial_or_batch`: `$this->serial_or_batch`
    - `quantity`: `$this->quantity`
    - `unit_price`: `$this->unit_price`
    - `line_total`: `$this->lineTotal()`
    - `is_defective`: `$this->is_defective`
    - `defect_note`: `$this->defect_note`
    - `stock_deducted`: `$this->stock_deducted`
    - `rma`: `$this->whenLoaded('rmaClaim', fn() => $this->rmaClaim === null ? null : new RmaResource($this->rmaClaim))`
  - **Nested Resource `Modules\ElectronicsRepair\Http\Resources\QuoteUpdateResource`**:
    - `id`: `$this->id`
    - `ticket_id`: `$this->ticket_id`
    - `finding`: `$this->finding`
    - `quote_delta`: `$this->quote_delta`
    - `status`: `$this->status->value`
    - `sent_channel`: `$this->sent_channel?->value`
    - `sent_at`: `$this->sent_at?->toIso8601String()`
    - `expires_at`: `$this->expires_at?->toIso8601String()`
    - `responded_at`: `$this->responded_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/erepair/tickets/{id}/labels`

- **Route Name**: `erepair.tickets.labels`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\TicketController@labels`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($labels->build($ticket), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/erepair/tickets/{id}/loaner`

- **Route Name**: `erepair.tickets.loaner`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\TicketController@assignLoaner`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ElectronicsRepair\Http\Requests\AssignLoanerRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `loaner_device_id`: `['required', 'uuid', $this->inTenant('erepair_loaner_devices')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ElectronicsRepair\Http\Resources\TicketResource`
  - `id`: `$this->id`
  - `ticket_number`: `$this->ticket_number`
  - `tracking_token`: `$this->tracking_token`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->customer_name`
  - `customer_phone`: `$this->customer_phone`
  - `customer_email`: `$this->customer_email`
  - `customer_locale`: `$this->customer_locale`
  - `notify_channel`: `$this->notify_channel->value`
  - `device_type`: `$this->device_type->value`
  - `device_brand`: `$this->device_brand`
  - `device_model`: `$this->device_model`
  - `imei_or_serial`: `$this->imei_or_serial`
  - `imei_valid`: `$this->imei_valid`
  - `fmi_status`: `$this->fmi_status->value`
  - `damage_type`: `$this->damage_type->value`
  - `problem_description`: `$this->problem_description`
  - `liquid_damage_no_warranty`: `$this->liquid_damage_no_warranty`
  - `untestable_on_intake_blank_screen`: `$this->untestable_on_intake_blank_screen`
  - `credentials_held`: `$this->hasStoredCredentials()`
  - `auto_wipe_on_pickup`: `$this->auto_wipe_on_pickup`
  - `passcode_wiped_at`: `$this->passcode_wiped_at?->toIso8601String()`
  - `esd_tray_number`: `$this->esd_tray_number`
  - `loaner_device_id`: `$this->loaner_device_id`
  - `loaner_label`: `$this->whenLoaded('loaner', fn() => $this->loaner?->label)`
  - `promised_minutes`: `$this->promised_minutes`
  - `estimated_completion_at`: `$this->estimated_completion_at?->toIso8601String()`
  - `seconds_remaining`: `$this->estimated_completion_at === null || !$this->status->isOnBench() ? null : (int) Carbon::now()->diffInSeconds($this->estimated_completion_at, false)`
  - `status`: `$this->status->value`
  - `quoted_amount`: `$this->quoted_amount`
  - `extra_quote_amount`: `$this->extra_quote_amount`
  - `total_due`: `$this->totalDue()`
  - `currency`: `$this->currency`
  - `b2b_dealer_account_id`: `$this->b2b_dealer_account_id`
  - `invoice_id`: `$this->invoice_id`
  - `intake_at`: `$this->intake_at?->toIso8601String()`
  - `ready_at`: `$this->ready_at?->toIso8601String()`
  - `delivered_at`: `$this->delivered_at?->toIso8601String()`
  - `checklists`: `ChecklistResource::collection($this->whenLoaded('checklists'))`
  - `parts`: `TicketPartResource::collection($this->whenLoaded('parts'))`
  - `quote_updates`: `QuoteUpdateResource::collection($this->whenLoaded('quoteUpdates'))`
  - **Nested Resource `Modules\ElectronicsRepair\Http\Resources\ChecklistResource`**:
    - `id`: `$this->id`
    - `phase`: `$this->phase->value`
    - `results`: `$this->results`
    - `battery_health_percent`: `$this->battery_health_percent`
    - `cosmetic_notes`: `$this->cosmetic_notes`
    - `bypassed`: `$this->bypassed`
    - `bypass_reason`: `$this->bypass_reason`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
  - **Nested Resource `Modules\ElectronicsRepair\Http\Resources\TicketPartResource`**:
    - `id`: `$this->id`
    - `ticket_id`: `$this->ticket_id`
    - `variant_id`: `$this->variant_id`
    - `barcode`: `$this->barcode`
    - `description`: `$this->description`
    - `quality_tier`: `$this->quality_tier?->value`
    - `serial_or_batch`: `$this->serial_or_batch`
    - `quantity`: `$this->quantity`
    - `unit_price`: `$this->unit_price`
    - `line_total`: `$this->lineTotal()`
    - `is_defective`: `$this->is_defective`
    - `defect_note`: `$this->defect_note`
    - `stock_deducted`: `$this->stock_deducted`
    - `rma`: `$this->whenLoaded('rmaClaim', fn() => $this->rmaClaim === null ? null : new RmaResource($this->rmaClaim))`
  - **Nested Resource `Modules\ElectronicsRepair\Http\Resources\QuoteUpdateResource`**:
    - `id`: `$this->id`
    - `ticket_id`: `$this->ticket_id`
    - `finding`: `$this->finding`
    - `quote_delta`: `$this->quote_delta`
    - `status`: `$this->status->value`
    - `sent_channel`: `$this->sent_channel?->value`
    - `sent_at`: `$this->sent_at?->toIso8601String()`
    - `expires_at`: `$this->expires_at?->toIso8601String()`
    - `responded_at`: `$this->responded_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/erepair/tickets/{id}/loaner/return`

- **Route Name**: `erepair.tickets.loaner-return`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\TicketController@returnLoaner`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ElectronicsRepair\Http\Requests\EmptyActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ElectronicsRepair\Http\Resources\TicketResource`
  - `id`: `$this->id`
  - `ticket_number`: `$this->ticket_number`
  - `tracking_token`: `$this->tracking_token`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->customer_name`
  - `customer_phone`: `$this->customer_phone`
  - `customer_email`: `$this->customer_email`
  - `customer_locale`: `$this->customer_locale`
  - `notify_channel`: `$this->notify_channel->value`
  - `device_type`: `$this->device_type->value`
  - `device_brand`: `$this->device_brand`
  - `device_model`: `$this->device_model`
  - `imei_or_serial`: `$this->imei_or_serial`
  - `imei_valid`: `$this->imei_valid`
  - `fmi_status`: `$this->fmi_status->value`
  - `damage_type`: `$this->damage_type->value`
  - `problem_description`: `$this->problem_description`
  - `liquid_damage_no_warranty`: `$this->liquid_damage_no_warranty`
  - `untestable_on_intake_blank_screen`: `$this->untestable_on_intake_blank_screen`
  - `credentials_held`: `$this->hasStoredCredentials()`
  - `auto_wipe_on_pickup`: `$this->auto_wipe_on_pickup`
  - `passcode_wiped_at`: `$this->passcode_wiped_at?->toIso8601String()`
  - `esd_tray_number`: `$this->esd_tray_number`
  - `loaner_device_id`: `$this->loaner_device_id`
  - `loaner_label`: `$this->whenLoaded('loaner', fn() => $this->loaner?->label)`
  - `promised_minutes`: `$this->promised_minutes`
  - `estimated_completion_at`: `$this->estimated_completion_at?->toIso8601String()`
  - `seconds_remaining`: `$this->estimated_completion_at === null || !$this->status->isOnBench() ? null : (int) Carbon::now()->diffInSeconds($this->estimated_completion_at, false)`
  - `status`: `$this->status->value`
  - `quoted_amount`: `$this->quoted_amount`
  - `extra_quote_amount`: `$this->extra_quote_amount`
  - `total_due`: `$this->totalDue()`
  - `currency`: `$this->currency`
  - `b2b_dealer_account_id`: `$this->b2b_dealer_account_id`
  - `invoice_id`: `$this->invoice_id`
  - `intake_at`: `$this->intake_at?->toIso8601String()`
  - `ready_at`: `$this->ready_at?->toIso8601String()`
  - `delivered_at`: `$this->delivered_at?->toIso8601String()`
  - `checklists`: `ChecklistResource::collection($this->whenLoaded('checklists'))`
  - `parts`: `TicketPartResource::collection($this->whenLoaded('parts'))`
  - `quote_updates`: `QuoteUpdateResource::collection($this->whenLoaded('quoteUpdates'))`
  - **Nested Resource `Modules\ElectronicsRepair\Http\Resources\ChecklistResource`**:
    - `id`: `$this->id`
    - `phase`: `$this->phase->value`
    - `results`: `$this->results`
    - `battery_health_percent`: `$this->battery_health_percent`
    - `cosmetic_notes`: `$this->cosmetic_notes`
    - `bypassed`: `$this->bypassed`
    - `bypass_reason`: `$this->bypass_reason`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
  - **Nested Resource `Modules\ElectronicsRepair\Http\Resources\TicketPartResource`**:
    - `id`: `$this->id`
    - `ticket_id`: `$this->ticket_id`
    - `variant_id`: `$this->variant_id`
    - `barcode`: `$this->barcode`
    - `description`: `$this->description`
    - `quality_tier`: `$this->quality_tier?->value`
    - `serial_or_batch`: `$this->serial_or_batch`
    - `quantity`: `$this->quantity`
    - `unit_price`: `$this->unit_price`
    - `line_total`: `$this->lineTotal()`
    - `is_defective`: `$this->is_defective`
    - `defect_note`: `$this->defect_note`
    - `stock_deducted`: `$this->stock_deducted`
    - `rma`: `$this->whenLoaded('rmaClaim', fn() => $this->rmaClaim === null ? null : new RmaResource($this->rmaClaim))`
  - **Nested Resource `Modules\ElectronicsRepair\Http\Resources\QuoteUpdateResource`**:
    - `id`: `$this->id`
    - `ticket_id`: `$this->ticket_id`
    - `finding`: `$this->finding`
    - `quote_delta`: `$this->quote_delta`
    - `status`: `$this->status->value`
    - `sent_channel`: `$this->sent_channel?->value`
    - `sent_at`: `$this->sent_at?->toIso8601String()`
    - `expires_at`: `$this->expires_at?->toIso8601String()`
    - `responded_at`: `$this->responded_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/erepair/tickets/{id}/move`

- **Route Name**: `erepair.tickets.move`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\TicketController@move`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ElectronicsRepair\Http\Requests\MoveTicketRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['required', Rule::in(TicketStatus::values())]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ElectronicsRepair\Http\Resources\TicketResource`
  - `id`: `$this->id`
  - `ticket_number`: `$this->ticket_number`
  - `tracking_token`: `$this->tracking_token`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->customer_name`
  - `customer_phone`: `$this->customer_phone`
  - `customer_email`: `$this->customer_email`
  - `customer_locale`: `$this->customer_locale`
  - `notify_channel`: `$this->notify_channel->value`
  - `device_type`: `$this->device_type->value`
  - `device_brand`: `$this->device_brand`
  - `device_model`: `$this->device_model`
  - `imei_or_serial`: `$this->imei_or_serial`
  - `imei_valid`: `$this->imei_valid`
  - `fmi_status`: `$this->fmi_status->value`
  - `damage_type`: `$this->damage_type->value`
  - `problem_description`: `$this->problem_description`
  - `liquid_damage_no_warranty`: `$this->liquid_damage_no_warranty`
  - `untestable_on_intake_blank_screen`: `$this->untestable_on_intake_blank_screen`
  - `credentials_held`: `$this->hasStoredCredentials()`
  - `auto_wipe_on_pickup`: `$this->auto_wipe_on_pickup`
  - `passcode_wiped_at`: `$this->passcode_wiped_at?->toIso8601String()`
  - `esd_tray_number`: `$this->esd_tray_number`
  - `loaner_device_id`: `$this->loaner_device_id`
  - `loaner_label`: `$this->whenLoaded('loaner', fn() => $this->loaner?->label)`
  - `promised_minutes`: `$this->promised_minutes`
  - `estimated_completion_at`: `$this->estimated_completion_at?->toIso8601String()`
  - `seconds_remaining`: `$this->estimated_completion_at === null || !$this->status->isOnBench() ? null : (int) Carbon::now()->diffInSeconds($this->estimated_completion_at, false)`
  - `status`: `$this->status->value`
  - `quoted_amount`: `$this->quoted_amount`
  - `extra_quote_amount`: `$this->extra_quote_amount`
  - `total_due`: `$this->totalDue()`
  - `currency`: `$this->currency`
  - `b2b_dealer_account_id`: `$this->b2b_dealer_account_id`
  - `invoice_id`: `$this->invoice_id`
  - `intake_at`: `$this->intake_at?->toIso8601String()`
  - `ready_at`: `$this->ready_at?->toIso8601String()`
  - `delivered_at`: `$this->delivered_at?->toIso8601String()`
  - `checklists`: `ChecklistResource::collection($this->whenLoaded('checklists'))`
  - `parts`: `TicketPartResource::collection($this->whenLoaded('parts'))`
  - `quote_updates`: `QuoteUpdateResource::collection($this->whenLoaded('quoteUpdates'))`
  - **Nested Resource `Modules\ElectronicsRepair\Http\Resources\ChecklistResource`**:
    - `id`: `$this->id`
    - `phase`: `$this->phase->value`
    - `results`: `$this->results`
    - `battery_health_percent`: `$this->battery_health_percent`
    - `cosmetic_notes`: `$this->cosmetic_notes`
    - `bypassed`: `$this->bypassed`
    - `bypass_reason`: `$this->bypass_reason`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
  - **Nested Resource `Modules\ElectronicsRepair\Http\Resources\TicketPartResource`**:
    - `id`: `$this->id`
    - `ticket_id`: `$this->ticket_id`
    - `variant_id`: `$this->variant_id`
    - `barcode`: `$this->barcode`
    - `description`: `$this->description`
    - `quality_tier`: `$this->quality_tier?->value`
    - `serial_or_batch`: `$this->serial_or_batch`
    - `quantity`: `$this->quantity`
    - `unit_price`: `$this->unit_price`
    - `line_total`: `$this->lineTotal()`
    - `is_defective`: `$this->is_defective`
    - `defect_note`: `$this->defect_note`
    - `stock_deducted`: `$this->stock_deducted`
    - `rma`: `$this->whenLoaded('rmaClaim', fn() => $this->rmaClaim === null ? null : new RmaResource($this->rmaClaim))`
  - **Nested Resource `Modules\ElectronicsRepair\Http\Resources\QuoteUpdateResource`**:
    - `id`: `$this->id`
    - `ticket_id`: `$this->ticket_id`
    - `finding`: `$this->finding`
    - `quote_delta`: `$this->quote_delta`
    - `status`: `$this->status->value`
    - `sent_channel`: `$this->sent_channel?->value`
    - `sent_at`: `$this->sent_at?->toIso8601String()`
    - `expires_at`: `$this->expires_at?->toIso8601String()`
    - `responded_at`: `$this->responded_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/erepair/tickets/{id}/parts`

- **Route Name**: `erepair.tickets.parts`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\PartsController@fit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ElectronicsRepair\Http\Requests\FitPartRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `barcode`: `['required_without:variant_id', 'nullable', 'string', 'max:64']`
    - `variant_id`: `['required_without:barcode', 'nullable', 'uuid', $this->inTenant('erepair_part_quality_variants')]`
    - `quantity`: `['nullable', 'integer', 'between:1,20']`
    - `serial_or_batch`: `['nullable', 'string', 'max:80']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\ElectronicsRepair\Http\Resources\TicketPartResource`
  - `id`: `$this->id`
  - `ticket_id`: `$this->ticket_id`
  - `variant_id`: `$this->variant_id`
  - `barcode`: `$this->barcode`
  - `description`: `$this->description`
  - `quality_tier`: `$this->quality_tier?->value`
  - `serial_or_batch`: `$this->serial_or_batch`
  - `quantity`: `$this->quantity`
  - `unit_price`: `$this->unit_price`
  - `line_total`: `$this->lineTotal()`
  - `is_defective`: `$this->is_defective`
  - `defect_note`: `$this->defect_note`
  - `stock_deducted`: `$this->stock_deducted`
  - `rma`: `$this->whenLoaded('rmaClaim', fn() => $this->rmaClaim === null ? null : new RmaResource($this->rmaClaim))`
  - **Nested Resource `Modules\ElectronicsRepair\Http\Resources\RmaResource`**:
    - `id`: `$this->id`
    - `ticket_part_id`: `$this->ticket_part_id`
    - `rma_number`: `$this->rma_number`
    - `supplier_name`: `$this->supplier_name`
    - `status`: `$this->status->value`
    - `reason`: `$this->reason`
    - `tracking_code`: `$this->tracking_code`
    - `credit_note_reference`: `$this->credit_note_reference`
    - `credit_amount`: `$this->credit_amount`
    - `shipped_at`: `$this->shipped_at?->toIso8601String()`
    - `resolved_at`: `$this->resolved_at?->toIso8601String()`
    - `ticket_number`: `$this->whenLoaded('part', fn() => $this->part?->ticket?->ticket_number)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/erepair/tickets/{id}/quote-updates`

- **Route Name**: `erepair.tickets.quote`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\TicketController@sendQuote`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ElectronicsRepair\Http\Requests\SendQuoteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `photo`: `['required', 'file', 'image', 'mimes:jpg,jpeg,png,webp', 'max:8192']`
    - `finding`: `['nullable', 'string', 'max:255']`
    - `quote_delta`: `['required', 'numeric', 'gt:0', 'max:1000000']`
    - `channel`: `['nullable', Rule::in(NotifyChannel::values())]`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\ElectronicsRepair\Http\Resources\QuoteUpdateResource`
  - `id`: `$this->id`
  - `ticket_id`: `$this->ticket_id`
  - `finding`: `$this->finding`
  - `quote_delta`: `$this->quote_delta`
  - `status`: `$this->status->value`
  - `sent_channel`: `$this->sent_channel?->value`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `responded_at`: `$this->responded_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/erepair/tickets/{id}/wipe-logs`

- **Route Name**: `erepair.tickets.wipe-logs`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\TicketController@wipeLogs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ElectronicsRepair\Http\Resources\WipeLogResource`
  - `id`: `$this->id`
  - `ticket_id`: `$this->ticket_id`
  - `event`: `$this->event->value`
  - `trigger`: `$this->trigger->value`
  - `had_passcode`: `$this->had_passcode`
  - `had_pattern`: `$this->had_pattern`
  - `proof_hash`: `$this->proof_hash`
  - `actor_id`: `$this->actor_id`
  - `occurred_at`: `$this->occurred_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/erepair/unclaimed`

- **Route Name**: `erepair.unclaimed.index`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\OverviewController@unclaimed`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\ElectronicsRepair\Http\Resources\UnclaimedResource`
  - `id`: `$this->id`
  - `ticket_number`: `$this->ticket_number`
  - `customer_name`: `$this->customer_name`
  - `customer_phone`: `$this->customer_phone`
  - `device`: `trim(($this->device_brand ?? '') . ' ' . ($this->device_model ?? ''))`
  - `ready_at`: `$this->ready_at?->toIso8601String()`
  - `days_waiting`: `$days`
  - `balance_due`: `$this->totalDue()`
  - `currency`: `$this->currency`
  - `next_step`: `collect($ladder)->first(static fn(int $step): bool => $step > $days)`
  - `reminders`: `$this->reminders->map(static fn(UnclaimedReminder $reminder): array => ['days_threshold' => $reminder->days_threshold, 'channel' => $reminder->channel->value, 'status' => $reminder->status->value, 'sent_at' => $reminder->sent_at?->toIso8601String()])->values()->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/erepair/unclaimed/reminders/run`

- **Route Name**: `erepair.unclaimed.run`
- **Action**: `Modules\ElectronicsRepair\Http\Controllers\OverviewController@runReminders`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:erepair`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ElectronicsRepair\Http\Requests\EmptyActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->processDue(), $this->message('reminders_run'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

