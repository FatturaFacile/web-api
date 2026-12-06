# Modulo: MARKETING AUTOMATION

Totale endpoint: **34**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/marketing-automation/blueprints` | `marketing-automation.blueprints` | `Modules\MarketingAutomation\Http\Controllers\MarketingHubController@blueprints` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation,read` |
| `GET|HEAD` | `/api/v1/marketing-automation/campaigns` | `marketing-automation.campaigns.index` | `Modules\MarketingAutomation\Http\Controllers\CampaignController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation,read` |
| `POST` | `/api/v1/marketing-automation/campaigns` | `marketing-automation.campaigns.store` | `Modules\MarketingAutomation\Http\Controllers\CampaignController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation` |
| `GET|HEAD` | `/api/v1/marketing-automation/campaigns/{id}` | `marketing-automation.campaigns.show` | `Modules\MarketingAutomation\Http\Controllers\CampaignController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation,read` |
| `PUT` | `/api/v1/marketing-automation/campaigns/{id}` | `marketing-automation.campaigns.update` | `Modules\MarketingAutomation\Http\Controllers\CampaignController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation` |
| `DELETE` | `/api/v1/marketing-automation/campaigns/{id}` | `marketing-automation.campaigns.destroy` | `Modules\MarketingAutomation\Http\Controllers\CampaignController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation` |
| `GET|HEAD` | `/api/v1/marketing-automation/campaigns/{id}/ab-stats` | `marketing-automation.campaigns.ab-stats` | `Modules\MarketingAutomation\Http\Controllers\CampaignController@abStats` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation,read` |
| `POST` | `/api/v1/marketing-automation/campaigns/{id}/activate` | `marketing-automation.campaigns.activate` | `Modules\MarketingAutomation\Http\Controllers\CampaignController@activate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation` |
| `POST` | `/api/v1/marketing-automation/campaigns/{id}/archive` | `marketing-automation.campaigns.archive` | `Modules\MarketingAutomation\Http\Controllers\CampaignController@archive` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation` |
| `PUT` | `/api/v1/marketing-automation/campaigns/{id}/journey` | `marketing-automation.campaigns.journey` | `Modules\MarketingAutomation\Http\Controllers\CampaignController@saveJourney` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation` |
| `GET|HEAD` | `/api/v1/marketing-automation/campaigns/{id}/logs` | `marketing-automation.campaigns.logs` | `Modules\MarketingAutomation\Http\Controllers\CampaignController@logs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation,read` |
| `POST` | `/api/v1/marketing-automation/campaigns/{id}/pause` | `marketing-automation.campaigns.pause` | `Modules\MarketingAutomation\Http\Controllers\CampaignController@pause` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation` |
| `POST` | `/api/v1/marketing-automation/campaigns/{id}/schedule` | `marketing-automation.campaigns.schedule` | `Modules\MarketingAutomation\Http\Controllers\CampaignController@schedule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation` |
| `GET|HEAD` | `/api/v1/marketing-automation/catalog/products` | `marketing-automation.catalog.products` | `Modules\MarketingAutomation\Http\Controllers\MarketingHubController@catalogProducts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation,read` |
| `GET|HEAD` | `/api/v1/marketing-automation/compliance/strategies` | `marketing-automation.compliance.strategies` | `Modules\MarketingAutomation\Http\Controllers\MarketingHubController@strategies` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation,read` |
| `GET|HEAD` | `/api/v1/marketing-automation/consent-events` | `marketing-automation.consent-events` | `Modules\MarketingAutomation\Http\Controllers\ConsentController@events` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation,read` |
| `GET|HEAD` | `/api/v1/marketing-automation/consents` | `marketing-automation.consents.index` | `Modules\MarketingAutomation\Http\Controllers\ConsentController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation,read` |
| `GET|HEAD` | `/api/v1/marketing-automation/consents/{contactId}` | `marketing-automation.consents.show` | `Modules\MarketingAutomation\Http\Controllers\ConsentController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation,read` |
| `PUT` | `/api/v1/marketing-automation/consents/{contactId}` | `marketing-automation.consents.update` | `Modules\MarketingAutomation\Http\Controllers\ConsentController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation` |
| `GET|HEAD` | `/api/v1/marketing-automation/dashboard` | `marketing-automation.dashboard` | `Modules\MarketingAutomation\Http\Controllers\MarketingHubController@dashboard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation,read` |
| `GET|HEAD` | `/api/v1/marketing-automation/segments` | `marketing-automation.segments.index` | `Modules\MarketingAutomation\Http\Controllers\SegmentController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation,read` |
| `POST` | `/api/v1/marketing-automation/segments` | `marketing-automation.segments.store` | `Modules\MarketingAutomation\Http\Controllers\SegmentController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation` |
| `POST` | `/api/v1/marketing-automation/segments/preview` | `marketing-automation.segments.preview` | `Modules\MarketingAutomation\Http\Controllers\SegmentController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation` |
| `GET|HEAD` | `/api/v1/marketing-automation/segments/{id}` | `marketing-automation.segments.show` | `Modules\MarketingAutomation\Http\Controllers\SegmentController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation,read` |
| `PUT` | `/api/v1/marketing-automation/segments/{id}` | `marketing-automation.segments.update` | `Modules\MarketingAutomation\Http\Controllers\SegmentController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation` |
| `DELETE` | `/api/v1/marketing-automation/segments/{id}` | `marketing-automation.segments.destroy` | `Modules\MarketingAutomation\Http\Controllers\SegmentController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation` |
| `POST` | `/api/v1/marketing-automation/segments/{id}/evaluate` | `marketing-automation.segments.evaluate` | `Modules\MarketingAutomation\Http\Controllers\SegmentController@evaluate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation` |
| `GET|HEAD` | `/api/v1/marketing-automation/segments/{id}/rfm-matrix` | `marketing-automation.segments.rfm-matrix` | `Modules\MarketingAutomation\Http\Controllers\SegmentController@rfmMatrix` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation,read` |
| `POST` | `/api/v1/marketing-automation/template-preview` | `marketing-automation.template-preview` | `Modules\MarketingAutomation\Http\Controllers\CampaignController@previewTemplate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation` |
| `GET|HEAD` | `/api/v1/marketing/t/c/{token}` | `marketing.track.click` | `Modules\MarketingAutomation\Http\Controllers\TrackingController@click` | `api, Illuminate\Routing\Middleware\ThrottleRequests:240,1` |
| `GET|HEAD` | `/api/v1/marketing/t/o/{token}.gif` | `marketing.track.open` | `Modules\MarketingAutomation\Http\Controllers\TrackingController@open` | `api, Illuminate\Routing\Middleware\ThrottleRequests:240,1` |
| `GET|HEAD` | `/api/v1/marketing/u/{token}` | `marketing.unsubscribe` | `Modules\MarketingAutomation\Http\Controllers\TrackingController@unsubscribe` | `api, Illuminate\Routing\Middleware\ThrottleRequests:240,1` |
| `POST` | `/api/v1/marketing/u/{token}` | `marketing.unsubscribe.one-click` | `Modules\MarketingAutomation\Http\Controllers\TrackingController@unsubscribeOneClick` | `api, Illuminate\Routing\Middleware\ThrottleRequests:240,1` |
| `POST` | `/api/v1/marketing/webhooks/{provider}` | `marketing.webhooks` | `Modules\MarketingAutomation\Http\Controllers\TrackingController@webhook` | `api, Illuminate\Routing\Middleware\ThrottleRequests:240,1` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/marketing-automation/blueprints`

- **Route Name**: `marketing-automation.blueprints`
- **Action**: `Modules\MarketingAutomation\Http\Controllers\MarketingHubController@blueprints`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `kind`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\MarketingAutomation\Http\Resources\BlueprintResource`
  - `id`: `$this->id`
  - `kind`: `$this->kind`
  - `code`: `$this->code`
  - `texts`: `$this->texts ?? new \stdClass()`
  - `payload`: `$this->payload ?? new \stdClass()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/marketing-automation/campaigns`

- **Route Name**: `marketing-automation.campaigns.index`
- **Action**: `Modules\MarketingAutomation\Http\Controllers\CampaignController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `status`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\MarketingAutomation\Http\Resources\CampaignResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `status`: `$this->status`
  - `channel`: `$this->channel`
  - `trigger_type`: `$this->trigger_type`
  - `segment_id`: `$this->segment_id`
  - `sender_name`: `$this->sender_name`
  - `sender_email`: `$this->sender_email`
  - `sender_postal_address`: `$this->sender_postal_address`
  - `provider`: `$this->provider`
  - `template_mjml_json`: `$this->template_mjml_json ?? new \stdClass()`
  - `ab_test_split_variant_json`: `$this->ab_test_split_variant_json`
  - `utm_campaign_code`: `$this->utm_campaign_code`
  - `attribution_model`: `$this->attribution_model`
  - `attribution_window_days`: `$this->attribution_window_days`
  - `currency`: `$this->currency`
  - `campaign_cost`: `(float) $this->campaign_cost`
  - `coupon_code`: `$this->coupon_code`
  - `scheduled_at`: `$this->scheduled_at?->toIso8601String()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `steps`: `JourneyStepResource::collection($this->whenLoaded('steps'))`
  - `metric`: `$this->whenLoaded('metric', fn(): ?array => $this->metric === null ? null : (new CampaignMetricResource($this->metric))->toArray($request))`
  - **Nested Resource `Modules\MarketingAutomation\Http\Resources\JourneyStepResource`**:
    - `id`: `$this->id`
    - `step_key`: `$this->step_key`
    - `type`: `$this->type`
    - `config`: `$this->config ?? new \stdClass()`
    - `next_step_key`: `$this->next_step_key`
    - `true_step_key`: `$this->true_step_key`
    - `false_step_key`: `$this->false_step_key`
    - `is_entry`: `$this->is_entry`
    - `pos_x`: `$this->pos_x`
    - `pos_y`: `$this->pos_y`
  - **Nested Resource `Modules\MarketingAutomation\Http\Resources\CampaignMetricResource`**:
    - `campaign_id`: `$this->campaign_id`
    - `sent_count`: `$this->sent_count`
    - `delivered_count`: `$this->delivered_count`
    - `unique_opens_count`: `$this->unique_opens_count`
    - `unique_clicks_count`: `$this->unique_clicks_count`
    - `unsubscribes_count`: `$this->unsubscribes_count`
    - `hard_bounces_count`: `$this->hard_bounces_count`
    - `soft_bounces_count`: `$this->soft_bounces_count`
    - `spam_complaints_count`: `$this->spam_complaints_count`
    - `attributed_quotes_count`: `$this->attributed_quotes_count`
    - `attributed_quotes_value`: `(float) $this->attributed_quotes_value`
    - `attributed_sales_orders_count`: `$this->attributed_sales_orders_count`
    - `attributed_net_revenue_amount`: `(float) $this->attributed_net_revenue_amount`
    - `attributed_invoiced_amount`: `(float) $this->attributed_invoiced_amount`
    - `attributed_collected_amount`: `(float) $this->attributed_collected_amount`
    - `attributed_gross_margin_amount`: `(float) $this->attributed_gross_margin_amount`
    - `campaign_cost`: `(float) $this->campaign_cost`
    - `calculated_roi_percentage`: `$this->calculated_roi_percentage === null ? null : (float) $this->calculated_roi_percentage`
    - `roi_state`: `$this->roi_state`
    - `currency`: `$this->currency`
    - `calculated_at`: `$this->calculated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'metric'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/marketing-automation/campaigns`

- **Route Name**: `marketing-automation.campaigns.store`
- **Action**: `Modules\MarketingAutomation\Http\Controllers\CampaignController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MarketingAutomation\Http\Requests\SaveCampaignRequest`
  - `authorize()`: `// Role access to the module is enforced by the module.access middleware of the route group.
return $this->user() !== null;`
  - **Regole**:
    - `name`: `[$partial, 'string', 'max:160']`
    - `channel`: `[$partial, Rule::in(CampaignChannel::values())]`
    - `trigger_type`: `[$partial, Rule::in(TriggerType::values())]`
    - `segment_id`: `['nullable', 'uuid', Rule::exists('ma_segments', 'id')->where('tenant_id', $tenantId)]`
    - `sender_name`: `['nullable', 'string', 'max:120']`
    - `sender_email`: `['nullable', 'email', 'max:190']`
    - `sender_postal_address`: `['nullable', 'string', 'max:255']`
    - `provider`: `['sometimes', Rule::in(MailProvider::values())]`
    - `template_mjml_json`: `['sometimes', 'nullable', 'array']`
    - `template_mjml_json.blocks`: `['sometimes', 'array']`
    - `template_mjml_json.blocks.*.type`: `['required_with:template_mjml_json.blocks', 'string', 'in:heading,text,image,button,divider,spacer,product,html']`
    - `ab_test_split_variant_json`: `['sometimes', 'nullable', 'array']`
    - `ab_test_split_variant_json.variants`: `['sometimes', 'array', 'max:4']`
    - `ab_test_split_variant_json.variants.*.key`: `['required_with:ab_test_split_variant_json.variants', 'string', 'max:20']`
    - `ab_test_split_variant_json.variants.*.percent`: `['required_with:ab_test_split_variant_json.variants', 'integer', 'min:1', 'max:100']`
    - `ab_test_split_variant_json.winner_criteria`: `['sometimes', 'in:open_rate,click_rate,revenue']`
    - `utm_campaign_code`: `['nullable', 'string', 'max:80', 'regex:/^[A-Za-z0-9_\-]+$/']`
    - `attribution_model`: `['sometimes', Rule::in(AttributionModel::values())]`
    - `attribution_window_days`: `['sometimes', 'integer', 'min:1', 'max:365']`
    - `currency`: `['sometimes', 'string', 'size:3', Rule::in(['CHF', 'EUR'])]`
    - `campaign_cost`: `['sometimes', 'numeric', 'min:0']`
    - `coupon_code`: `['nullable', 'string', 'max:60']`
    - `scheduled_at`: `['nullable', 'date']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\MarketingAutomation\Http\Resources\CampaignResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `status`: `$this->status`
  - `channel`: `$this->channel`
  - `trigger_type`: `$this->trigger_type`
  - `segment_id`: `$this->segment_id`
  - `sender_name`: `$this->sender_name`
  - `sender_email`: `$this->sender_email`
  - `sender_postal_address`: `$this->sender_postal_address`
  - `provider`: `$this->provider`
  - `template_mjml_json`: `$this->template_mjml_json ?? new \stdClass()`
  - `ab_test_split_variant_json`: `$this->ab_test_split_variant_json`
  - `utm_campaign_code`: `$this->utm_campaign_code`
  - `attribution_model`: `$this->attribution_model`
  - `attribution_window_days`: `$this->attribution_window_days`
  - `currency`: `$this->currency`
  - `campaign_cost`: `(float) $this->campaign_cost`
  - `coupon_code`: `$this->coupon_code`
  - `scheduled_at`: `$this->scheduled_at?->toIso8601String()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `steps`: `JourneyStepResource::collection($this->whenLoaded('steps'))`
  - `metric`: `$this->whenLoaded('metric', fn(): ?array => $this->metric === null ? null : (new CampaignMetricResource($this->metric))->toArray($request))`
  - **Nested Resource `Modules\MarketingAutomation\Http\Resources\JourneyStepResource`**:
    - `id`: `$this->id`
    - `step_key`: `$this->step_key`
    - `type`: `$this->type`
    - `config`: `$this->config ?? new \stdClass()`
    - `next_step_key`: `$this->next_step_key`
    - `true_step_key`: `$this->true_step_key`
    - `false_step_key`: `$this->false_step_key`
    - `is_entry`: `$this->is_entry`
    - `pos_x`: `$this->pos_x`
    - `pos_y`: `$this->pos_y`
  - **Nested Resource `Modules\MarketingAutomation\Http\Resources\CampaignMetricResource`**:
    - `campaign_id`: `$this->campaign_id`
    - `sent_count`: `$this->sent_count`
    - `delivered_count`: `$this->delivered_count`
    - `unique_opens_count`: `$this->unique_opens_count`
    - `unique_clicks_count`: `$this->unique_clicks_count`
    - `unsubscribes_count`: `$this->unsubscribes_count`
    - `hard_bounces_count`: `$this->hard_bounces_count`
    - `soft_bounces_count`: `$this->soft_bounces_count`
    - `spam_complaints_count`: `$this->spam_complaints_count`
    - `attributed_quotes_count`: `$this->attributed_quotes_count`
    - `attributed_quotes_value`: `(float) $this->attributed_quotes_value`
    - `attributed_sales_orders_count`: `$this->attributed_sales_orders_count`
    - `attributed_net_revenue_amount`: `(float) $this->attributed_net_revenue_amount`
    - `attributed_invoiced_amount`: `(float) $this->attributed_invoiced_amount`
    - `attributed_collected_amount`: `(float) $this->attributed_collected_amount`
    - `attributed_gross_margin_amount`: `(float) $this->attributed_gross_margin_amount`
    - `campaign_cost`: `(float) $this->campaign_cost`
    - `calculated_roi_percentage`: `$this->calculated_roi_percentage === null ? null : (float) $this->calculated_roi_percentage`
    - `roi_state`: `$this->roi_state`
    - `currency`: `$this->currency`
    - `calculated_at`: `$this->calculated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'metric'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/marketing-automation/campaigns/{id}`

- **Route Name**: `marketing-automation.campaigns.show`
- **Action**: `Modules\MarketingAutomation\Http\Controllers\CampaignController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation,read`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\MarketingAutomation\Http\Resources\CampaignResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `status`: `$this->status`
  - `channel`: `$this->channel`
  - `trigger_type`: `$this->trigger_type`
  - `segment_id`: `$this->segment_id`
  - `sender_name`: `$this->sender_name`
  - `sender_email`: `$this->sender_email`
  - `sender_postal_address`: `$this->sender_postal_address`
  - `provider`: `$this->provider`
  - `template_mjml_json`: `$this->template_mjml_json ?? new \stdClass()`
  - `ab_test_split_variant_json`: `$this->ab_test_split_variant_json`
  - `utm_campaign_code`: `$this->utm_campaign_code`
  - `attribution_model`: `$this->attribution_model`
  - `attribution_window_days`: `$this->attribution_window_days`
  - `currency`: `$this->currency`
  - `campaign_cost`: `(float) $this->campaign_cost`
  - `coupon_code`: `$this->coupon_code`
  - `scheduled_at`: `$this->scheduled_at?->toIso8601String()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `steps`: `JourneyStepResource::collection($this->whenLoaded('steps'))`
  - `metric`: `$this->whenLoaded('metric', fn(): ?array => $this->metric === null ? null : (new CampaignMetricResource($this->metric))->toArray($request))`
  - **Nested Resource `Modules\MarketingAutomation\Http\Resources\JourneyStepResource`**:
    - `id`: `$this->id`
    - `step_key`: `$this->step_key`
    - `type`: `$this->type`
    - `config`: `$this->config ?? new \stdClass()`
    - `next_step_key`: `$this->next_step_key`
    - `true_step_key`: `$this->true_step_key`
    - `false_step_key`: `$this->false_step_key`
    - `is_entry`: `$this->is_entry`
    - `pos_x`: `$this->pos_x`
    - `pos_y`: `$this->pos_y`
  - **Nested Resource `Modules\MarketingAutomation\Http\Resources\CampaignMetricResource`**:
    - `campaign_id`: `$this->campaign_id`
    - `sent_count`: `$this->sent_count`
    - `delivered_count`: `$this->delivered_count`
    - `unique_opens_count`: `$this->unique_opens_count`
    - `unique_clicks_count`: `$this->unique_clicks_count`
    - `unsubscribes_count`: `$this->unsubscribes_count`
    - `hard_bounces_count`: `$this->hard_bounces_count`
    - `soft_bounces_count`: `$this->soft_bounces_count`
    - `spam_complaints_count`: `$this->spam_complaints_count`
    - `attributed_quotes_count`: `$this->attributed_quotes_count`
    - `attributed_quotes_value`: `(float) $this->attributed_quotes_value`
    - `attributed_sales_orders_count`: `$this->attributed_sales_orders_count`
    - `attributed_net_revenue_amount`: `(float) $this->attributed_net_revenue_amount`
    - `attributed_invoiced_amount`: `(float) $this->attributed_invoiced_amount`
    - `attributed_collected_amount`: `(float) $this->attributed_collected_amount`
    - `attributed_gross_margin_amount`: `(float) $this->attributed_gross_margin_amount`
    - `campaign_cost`: `(float) $this->campaign_cost`
    - `calculated_roi_percentage`: `$this->calculated_roi_percentage === null ? null : (float) $this->calculated_roi_percentage`
    - `roi_state`: `$this->roi_state`
    - `currency`: `$this->currency`
    - `calculated_at`: `$this->calculated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['steps', 'metric']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/marketing-automation/campaigns/{id}`

- **Route Name**: `marketing-automation.campaigns.update`
- **Action**: `Modules\MarketingAutomation\Http\Controllers\CampaignController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MarketingAutomation\Http\Requests\SaveCampaignRequest`
  - `authorize()`: `// Role access to the module is enforced by the module.access middleware of the route group.
return $this->user() !== null;`
  - **Regole**:
    - `name`: `[$partial, 'string', 'max:160']`
    - `channel`: `[$partial, Rule::in(CampaignChannel::values())]`
    - `trigger_type`: `[$partial, Rule::in(TriggerType::values())]`
    - `segment_id`: `['nullable', 'uuid', Rule::exists('ma_segments', 'id')->where('tenant_id', $tenantId)]`
    - `sender_name`: `['nullable', 'string', 'max:120']`
    - `sender_email`: `['nullable', 'email', 'max:190']`
    - `sender_postal_address`: `['nullable', 'string', 'max:255']`
    - `provider`: `['sometimes', Rule::in(MailProvider::values())]`
    - `template_mjml_json`: `['sometimes', 'nullable', 'array']`
    - `template_mjml_json.blocks`: `['sometimes', 'array']`
    - `template_mjml_json.blocks.*.type`: `['required_with:template_mjml_json.blocks', 'string', 'in:heading,text,image,button,divider,spacer,product,html']`
    - `ab_test_split_variant_json`: `['sometimes', 'nullable', 'array']`
    - `ab_test_split_variant_json.variants`: `['sometimes', 'array', 'max:4']`
    - `ab_test_split_variant_json.variants.*.key`: `['required_with:ab_test_split_variant_json.variants', 'string', 'max:20']`
    - `ab_test_split_variant_json.variants.*.percent`: `['required_with:ab_test_split_variant_json.variants', 'integer', 'min:1', 'max:100']`
    - `ab_test_split_variant_json.winner_criteria`: `['sometimes', 'in:open_rate,click_rate,revenue']`
    - `utm_campaign_code`: `['nullable', 'string', 'max:80', 'regex:/^[A-Za-z0-9_\-]+$/']`
    - `attribution_model`: `['sometimes', Rule::in(AttributionModel::values())]`
    - `attribution_window_days`: `['sometimes', 'integer', 'min:1', 'max:365']`
    - `currency`: `['sometimes', 'string', 'size:3', Rule::in(['CHF', 'EUR'])]`
    - `campaign_cost`: `['sometimes', 'numeric', 'min:0']`
    - `coupon_code`: `['nullable', 'string', 'max:60']`
    - `scheduled_at`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\MarketingAutomation\Http\Resources\CampaignResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `status`: `$this->status`
  - `channel`: `$this->channel`
  - `trigger_type`: `$this->trigger_type`
  - `segment_id`: `$this->segment_id`
  - `sender_name`: `$this->sender_name`
  - `sender_email`: `$this->sender_email`
  - `sender_postal_address`: `$this->sender_postal_address`
  - `provider`: `$this->provider`
  - `template_mjml_json`: `$this->template_mjml_json ?? new \stdClass()`
  - `ab_test_split_variant_json`: `$this->ab_test_split_variant_json`
  - `utm_campaign_code`: `$this->utm_campaign_code`
  - `attribution_model`: `$this->attribution_model`
  - `attribution_window_days`: `$this->attribution_window_days`
  - `currency`: `$this->currency`
  - `campaign_cost`: `(float) $this->campaign_cost`
  - `coupon_code`: `$this->coupon_code`
  - `scheduled_at`: `$this->scheduled_at?->toIso8601String()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `steps`: `JourneyStepResource::collection($this->whenLoaded('steps'))`
  - `metric`: `$this->whenLoaded('metric', fn(): ?array => $this->metric === null ? null : (new CampaignMetricResource($this->metric))->toArray($request))`
  - **Nested Resource `Modules\MarketingAutomation\Http\Resources\JourneyStepResource`**:
    - `id`: `$this->id`
    - `step_key`: `$this->step_key`
    - `type`: `$this->type`
    - `config`: `$this->config ?? new \stdClass()`
    - `next_step_key`: `$this->next_step_key`
    - `true_step_key`: `$this->true_step_key`
    - `false_step_key`: `$this->false_step_key`
    - `is_entry`: `$this->is_entry`
    - `pos_x`: `$this->pos_x`
    - `pos_y`: `$this->pos_y`
  - **Nested Resource `Modules\MarketingAutomation\Http\Resources\CampaignMetricResource`**:
    - `campaign_id`: `$this->campaign_id`
    - `sent_count`: `$this->sent_count`
    - `delivered_count`: `$this->delivered_count`
    - `unique_opens_count`: `$this->unique_opens_count`
    - `unique_clicks_count`: `$this->unique_clicks_count`
    - `unsubscribes_count`: `$this->unsubscribes_count`
    - `hard_bounces_count`: `$this->hard_bounces_count`
    - `soft_bounces_count`: `$this->soft_bounces_count`
    - `spam_complaints_count`: `$this->spam_complaints_count`
    - `attributed_quotes_count`: `$this->attributed_quotes_count`
    - `attributed_quotes_value`: `(float) $this->attributed_quotes_value`
    - `attributed_sales_orders_count`: `$this->attributed_sales_orders_count`
    - `attributed_net_revenue_amount`: `(float) $this->attributed_net_revenue_amount`
    - `attributed_invoiced_amount`: `(float) $this->attributed_invoiced_amount`
    - `attributed_collected_amount`: `(float) $this->attributed_collected_amount`
    - `attributed_gross_margin_amount`: `(float) $this->attributed_gross_margin_amount`
    - `campaign_cost`: `(float) $this->campaign_cost`
    - `calculated_roi_percentage`: `$this->calculated_roi_percentage === null ? null : (float) $this->calculated_roi_percentage`
    - `roi_state`: `$this->roi_state`
    - `currency`: `$this->currency`
    - `calculated_at`: `$this->calculated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'metric'`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (in_array($campaign->status, ['completed', 'archived'], true))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/marketing-automation/campaigns/{id}`

- **Route Name**: `marketing-automation.campaigns.destroy`
- **Action**: `Modules\MarketingAutomation\Http\Controllers\CampaignController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Campaign deleted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($campaign->status !== CampaignStatus::Draft->value)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/marketing-automation/campaigns/{id}/ab-stats`

- **Route Name**: `marketing-automation.campaigns.ab-stats`
- **Action**: `Modules\MarketingAutomation\Http\Controllers\CampaignController@abStats`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation,read`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($handler->handle($campaign))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/marketing-automation/campaigns/{id}/activate`

- **Route Name**: `marketing-automation.campaigns.activate`
- **Action**: `Modules\MarketingAutomation\Http\Controllers\CampaignController@activate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation`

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

### `POST /api/v1/marketing-automation/campaigns/{id}/archive`

- **Route Name**: `marketing-automation.campaigns.archive`
- **Action**: `Modules\MarketingAutomation\Http\Controllers\CampaignController@archive`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation`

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

### `PUT /api/v1/marketing-automation/campaigns/{id}/journey`

- **Route Name**: `marketing-automation.campaigns.journey`
- **Action**: `Modules\MarketingAutomation\Http\Controllers\CampaignController@saveJourney`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MarketingAutomation\Http\Requests\SaveJourneyRequest`
  - `authorize()`: `// Role access to the module is enforced by the module.access middleware of the route group.
return $this->user() !== null;`
  - **Regole**:
    - `steps`: `['required', 'array', 'min:1', 'max:60']`
    - `steps.*.step_key`: `['required', 'string', 'max:60', 'regex:/^[A-Za-z0-9_\-]+$/', 'distinct']`
    - `steps.*.type`: `['required', Rule::in(JourneyStepType::values())]`
    - `steps.*.config`: `['nullable', 'array']`
    - `steps.*.next_step_key`: `['nullable', 'string', 'max:60']`
    - `steps.*.true_step_key`: `['nullable', 'string', 'max:60']`
    - `steps.*.false_step_key`: `['nullable', 'string', 'max:60']`
    - `steps.*.is_entry`: `['sometimes', 'boolean']`
    - `steps.*.pos_x`: `['sometimes', 'integer']`
    - `steps.*.pos_y`: `['sometimes', 'integer']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\MarketingAutomation\Http\Resources\CampaignResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `status`: `$this->status`
  - `channel`: `$this->channel`
  - `trigger_type`: `$this->trigger_type`
  - `segment_id`: `$this->segment_id`
  - `sender_name`: `$this->sender_name`
  - `sender_email`: `$this->sender_email`
  - `sender_postal_address`: `$this->sender_postal_address`
  - `provider`: `$this->provider`
  - `template_mjml_json`: `$this->template_mjml_json ?? new \stdClass()`
  - `ab_test_split_variant_json`: `$this->ab_test_split_variant_json`
  - `utm_campaign_code`: `$this->utm_campaign_code`
  - `attribution_model`: `$this->attribution_model`
  - `attribution_window_days`: `$this->attribution_window_days`
  - `currency`: `$this->currency`
  - `campaign_cost`: `(float) $this->campaign_cost`
  - `coupon_code`: `$this->coupon_code`
  - `scheduled_at`: `$this->scheduled_at?->toIso8601String()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `steps`: `JourneyStepResource::collection($this->whenLoaded('steps'))`
  - `metric`: `$this->whenLoaded('metric', fn(): ?array => $this->metric === null ? null : (new CampaignMetricResource($this->metric))->toArray($request))`
  - **Nested Resource `Modules\MarketingAutomation\Http\Resources\JourneyStepResource`**:
    - `id`: `$this->id`
    - `step_key`: `$this->step_key`
    - `type`: `$this->type`
    - `config`: `$this->config ?? new \stdClass()`
    - `next_step_key`: `$this->next_step_key`
    - `true_step_key`: `$this->true_step_key`
    - `false_step_key`: `$this->false_step_key`
    - `is_entry`: `$this->is_entry`
    - `pos_x`: `$this->pos_x`
    - `pos_y`: `$this->pos_y`
  - **Nested Resource `Modules\MarketingAutomation\Http\Resources\CampaignMetricResource`**:
    - `campaign_id`: `$this->campaign_id`
    - `sent_count`: `$this->sent_count`
    - `delivered_count`: `$this->delivered_count`
    - `unique_opens_count`: `$this->unique_opens_count`
    - `unique_clicks_count`: `$this->unique_clicks_count`
    - `unsubscribes_count`: `$this->unsubscribes_count`
    - `hard_bounces_count`: `$this->hard_bounces_count`
    - `soft_bounces_count`: `$this->soft_bounces_count`
    - `spam_complaints_count`: `$this->spam_complaints_count`
    - `attributed_quotes_count`: `$this->attributed_quotes_count`
    - `attributed_quotes_value`: `(float) $this->attributed_quotes_value`
    - `attributed_sales_orders_count`: `$this->attributed_sales_orders_count`
    - `attributed_net_revenue_amount`: `(float) $this->attributed_net_revenue_amount`
    - `attributed_invoiced_amount`: `(float) $this->attributed_invoiced_amount`
    - `attributed_collected_amount`: `(float) $this->attributed_collected_amount`
    - `attributed_gross_margin_amount`: `(float) $this->attributed_gross_margin_amount`
    - `campaign_cost`: `(float) $this->campaign_cost`
    - `calculated_roi_percentage`: `$this->calculated_roi_percentage === null ? null : (float) $this->calculated_roi_percentage`
    - `roi_state`: `$this->roi_state`
    - `currency`: `$this->currency`
    - `calculated_at`: `$this->calculated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['steps', 'metric']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/marketing-automation/campaigns/{id}/logs`

- **Route Name**: `marketing-automation.campaigns.logs`
- **Action**: `Modules\MarketingAutomation\Http\Controllers\CampaignController@logs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation,read`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\MarketingAutomation\Http\Resources\StepLogResource`
  - `id`: `$this->id`
  - `enrollment_id`: `$this->enrollment_id`
  - `step_key`: `$this->step_key`
  - `type`: `$this->type`
  - `outcome`: `$this->outcome`
  - `detail`: `$this->detail`
  - `executed_at`: `$this->executed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/marketing-automation/campaigns/{id}/pause`

- **Route Name**: `marketing-automation.campaigns.pause`
- **Action**: `Modules\MarketingAutomation\Http\Controllers\CampaignController@pause`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation`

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

### `POST /api/v1/marketing-automation/campaigns/{id}/schedule`

- **Route Name**: `marketing-automation.campaigns.schedule`
- **Action**: `Modules\MarketingAutomation\Http\Controllers\CampaignController@schedule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation`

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

### `GET|HEAD /api/v1/marketing-automation/catalog/products`

- **Route Name**: `marketing-automation.catalog.products`
- **Action**: `Modules\MarketingAutomation\Http\Controllers\MarketingHubController@catalogProducts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `q` (default: `''`)
  - `limit` (default: `20`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($handler->handle($this->tenantId(), (string) $request->query('q', ''), (int) $request->query('limit', 20)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/marketing-automation/compliance/strategies`

- **Route Name**: `marketing-automation.compliance.strategies`
- **Action**: `Modules\MarketingAutomation\Http\Controllers\MarketingHubController@strategies`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(array_map(static fn($strategy): array => ['code' => $strategy->code(), 'jurisdictions' => $strategy->supports('CH') ? ['CH'] : ['IT', 'EU'], 'footer_keys' => $strategy->requiredFooterKeys()], $resolver->all()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/marketing-automation/consent-events`

- **Route Name**: `marketing-automation.consent-events`
- **Action**: `Modules\MarketingAutomation\Http\Controllers\ConsentController@events`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `contact_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\MarketingAutomation\Http\Resources\ConsentEventResource`
  - `id`: `$this->id`
  - `contact_id`: `$this->contact_id`
  - `event_type`: `$this->event_type`
  - `lawful_basis`: `$this->lawful_basis`
  - `strategy_code`: `$this->strategy_code`
  - `source`: `$this->source`
  - `ip_address`: `$this->ip_address`
  - `user_agent`: `$this->user_agent`
  - `occurred_at`: `$this->occurred_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/marketing-automation/consents`

- **Route Name**: `marketing-automation.consents.index`
- **Action**: `Modules\MarketingAutomation\Http\Controllers\ConsentController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `unsubscribed`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\MarketingAutomation\Http\Resources\ConsentResource`
  - `contact_id`: `$this->contact_id`
  - `marketing_opt_in`: `$this->marketing_opt_in`
  - `profiling_opt_in`: `$this->profiling_opt_in`
  - `soft_opt_in_eligible`: `$this->soft_opt_in_eligible`
  - `double_opt_in_confirmed`: `$this->double_opt_in_confirmed`
  - `channel_preferences`: `$this->channel_preferences ?? new \stdClass()`
  - `locale`: `$this->locale`
  - `unsubscribed_at`: `$this->unsubscribed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/marketing-automation/consents/{contactId}`

- **Route Name**: `marketing-automation.consents.show`
- **Action**: `Modules\MarketingAutomation\Http\Controllers\ConsentController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation,read`

#### Parametri di Route e Query String
- **Route Params**: `contactId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\MarketingAutomation\Http\Resources\ConsentResource`
  - `contact_id`: `$this->contact_id`
  - `marketing_opt_in`: `$this->marketing_opt_in`
  - `profiling_opt_in`: `$this->profiling_opt_in`
  - `soft_opt_in_eligible`: `$this->soft_opt_in_eligible`
  - `double_opt_in_confirmed`: `$this->double_opt_in_confirmed`
  - `channel_preferences`: `$this->channel_preferences ?? new \stdClass()`
  - `locale`: `$this->locale`
  - `unsubscribed_at`: `$this->unsubscribed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/marketing-automation/consents/{contactId}`

- **Route Name**: `marketing-automation.consents.update`
- **Action**: `Modules\MarketingAutomation\Http\Controllers\ConsentController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation`

#### Parametri di Route e Query String
- **Route Params**: `contactId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MarketingAutomation\Http\Requests\UpdateConsentRequest`
  - `authorize()`: `// Role access to the module is enforced by the module.access middleware of the route group.
return $this->user() !== null;`
  - **Regole**:
    - `marketing_opt_in`: `['sometimes', 'boolean']`
    - `profiling_opt_in`: `['sometimes', 'boolean']`
    - `soft_opt_in_eligible`: `['sometimes', 'boolean']`
    - `double_opt_in_confirmed`: `['sometimes', 'boolean']`
    - `channel_preferences`: `['sometimes', 'array']`
    - `channel_preferences.email`: `['sometimes', 'boolean']`
    - `channel_preferences.whatsapp`: `['sometimes', 'boolean']`
    - `channel_preferences.sms`: `['sometimes', 'boolean']`
    - `locale`: `['sometimes', 'in:it,de,fr,en']`
    - `source`: `['nullable', 'string', 'max:60']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\MarketingAutomation\Http\Resources\ConsentResource`
  - `contact_id`: `$this->contact_id`
  - `marketing_opt_in`: `$this->marketing_opt_in`
  - `profiling_opt_in`: `$this->profiling_opt_in`
  - `soft_opt_in_eligible`: `$this->soft_opt_in_eligible`
  - `double_opt_in_confirmed`: `$this->double_opt_in_confirmed`
  - `channel_preferences`: `$this->channel_preferences ?? new \stdClass()`
  - `locale`: `$this->locale`
  - `unsubscribed_at`: `$this->unsubscribed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/marketing-automation/dashboard`

- **Route Name**: `marketing-automation.dashboard`
- **Action**: `Modules\MarketingAutomation\Http\Controllers\MarketingHubController@dashboard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `currency`
  - `campaign_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($handler->handle(new GetMarketingRoiDashboardQuery($this->tenantId(), is_string($currency) && strlen($currency) === 3 ? $currency : null, is_string($campaign) && $campaign !== '' ? $campaign : null)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/marketing-automation/segments`

- **Route Name**: `marketing-automation.segments.index`
- **Action**: `Modules\MarketingAutomation\Http\Controllers\SegmentController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\MarketingAutomation\Http\Resources\SegmentResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `criteria`: `$this->criteria ?? []`
  - `auto_refresh_hourly`: `$this->auto_refresh_hourly`
  - `eligible_contacts_count`: `$this->eligible_contacts_count`
  - `excluded_insolvent_count`: `$this->excluded_insolvent_count`
  - `excluded_no_consent_count`: `$this->excluded_no_consent_count`
  - `rfm_breakdown`: `$this->rfm_breakdown ?? []`
  - `last_evaluated_at`: `$this->last_evaluated_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/marketing-automation/segments`

- **Route Name**: `marketing-automation.segments.store`
- **Action**: `Modules\MarketingAutomation\Http\Controllers\SegmentController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MarketingAutomation\Http\Requests\SaveSegmentRequest`
  - `authorize()`: `// Role access to the module is enforced by the module.access middleware of the route group.
return $this->user() !== null;`
  - **Regole**:
    - `name`: `[$partial, 'string', 'max:160']`
    - `code`: `['nullable', 'string', 'max:80']`
    - `description`: `['nullable', 'string', 'max:2000']`
    - `auto_refresh_hourly`: `['sometimes', 'boolean']`
    - `criteria`: `['sometimes', 'array']`
    - `criteria.recency_days_min`: `['nullable', 'integer', 'min:0']`
    - `criteria.recency_days_max`: `['nullable', 'integer', 'min:0']`
    - `criteria.frequency_min`: `['nullable', 'integer', 'min:0']`
    - `criteria.frequency_max`: `['nullable', 'integer', 'min:0']`
    - `criteria.monetary_min`: `['nullable', 'numeric', 'min:0']`
    - `criteria.monetary_max`: `['nullable', 'numeric', 'min:0']`
    - `criteria.exclude_insolvent`: `['sometimes', 'boolean']`
    - `criteria.max_overdue_balance`: `['nullable', 'numeric', 'min:0']`
    - `criteria.purchased_product_category_ids`: `['sometimes', 'array']`
    - `criteria.purchased_product_category_ids.*`: `['uuid']`
    - `criteria.purchased_skus`: `['sometimes', 'array']`
    - `criteria.purchased_skus.*`: `['string', 'max:80']`
    - `criteria.purchased_window_months`: `['sometimes', 'array']`
    - `criteria.purchased_window_months.min`: `['nullable', 'integer', 'min:0']`
    - `criteria.purchased_window_months.max`: `['nullable', 'integer', 'min:0']`
    - `criteria.geographic_canton_or_province`: `['sometimes', 'array']`
    - `criteria.geographic_canton_or_province.*`: `['string', 'max:10']`
    - `criteria.locale`: `['nullable', 'in:it,de,fr,en']`
    - `criteria.rfm_labels`: `['sometimes', 'array']`
    - `criteria.rfm_labels.*`: `['in:champions,loyal,promising,new_customers,at_risk,hibernating,lost']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\MarketingAutomation\Http\Resources\SegmentResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `criteria`: `$this->criteria ?? []`
  - `auto_refresh_hourly`: `$this->auto_refresh_hourly`
  - `eligible_contacts_count`: `$this->eligible_contacts_count`
  - `excluded_insolvent_count`: `$this->excluded_insolvent_count`
  - `excluded_no_consent_count`: `$this->excluded_no_consent_count`
  - `rfm_breakdown`: `$this->rfm_breakdown ?? []`
  - `last_evaluated_at`: `$this->last_evaluated_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/marketing-automation/segments/preview`

- **Route Name**: `marketing-automation.segments.preview`
- **Action**: `Modules\MarketingAutomation\Http\Controllers\SegmentController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MarketingAutomation\Http\Requests\SaveSegmentRequest`
  - `authorize()`: `// Role access to the module is enforced by the module.access middleware of the route group.
return $this->user() !== null;`
  - **Regole**:
    - `name`: `[$partial, 'string', 'max:160']`
    - `code`: `['nullable', 'string', 'max:80']`
    - `description`: `['nullable', 'string', 'max:2000']`
    - `auto_refresh_hourly`: `['sometimes', 'boolean']`
    - `criteria`: `['sometimes', 'array']`
    - `criteria.recency_days_min`: `['nullable', 'integer', 'min:0']`
    - `criteria.recency_days_max`: `['nullable', 'integer', 'min:0']`
    - `criteria.frequency_min`: `['nullable', 'integer', 'min:0']`
    - `criteria.frequency_max`: `['nullable', 'integer', 'min:0']`
    - `criteria.monetary_min`: `['nullable', 'numeric', 'min:0']`
    - `criteria.monetary_max`: `['nullable', 'numeric', 'min:0']`
    - `criteria.exclude_insolvent`: `['sometimes', 'boolean']`
    - `criteria.max_overdue_balance`: `['nullable', 'numeric', 'min:0']`
    - `criteria.purchased_product_category_ids`: `['sometimes', 'array']`
    - `criteria.purchased_product_category_ids.*`: `['uuid']`
    - `criteria.purchased_skus`: `['sometimes', 'array']`
    - `criteria.purchased_skus.*`: `['string', 'max:80']`
    - `criteria.purchased_window_months`: `['sometimes', 'array']`
    - `criteria.purchased_window_months.min`: `['nullable', 'integer', 'min:0']`
    - `criteria.purchased_window_months.max`: `['nullable', 'integer', 'min:0']`
    - `criteria.geographic_canton_or_province`: `['sometimes', 'array']`
    - `criteria.geographic_canton_or_province.*`: `['string', 'max:10']`
    - `criteria.locale`: `['nullable', 'in:it,de,fr,en']`
    - `criteria.rfm_labels`: `['sometimes', 'array']`
    - `criteria.rfm_labels.*`: `['in:champions,loyal,promising,new_customers,at_risk,hibernating,lost']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['eligible_contacts_count' => $result['eligible'], 'excluded_insolvent_count' => $result['excluded_insolvent'], 'excluded_no_consent_count' => $result['excluded_no_consent'], 'rfm_breakdown' => $result['breakdown']])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/marketing-automation/segments/{id}`

- **Route Name**: `marketing-automation.segments.show`
- **Action**: `Modules\MarketingAutomation\Http\Controllers\SegmentController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation,read`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\MarketingAutomation\Http\Resources\SegmentResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `criteria`: `$this->criteria ?? []`
  - `auto_refresh_hourly`: `$this->auto_refresh_hourly`
  - `eligible_contacts_count`: `$this->eligible_contacts_count`
  - `excluded_insolvent_count`: `$this->excluded_insolvent_count`
  - `excluded_no_consent_count`: `$this->excluded_no_consent_count`
  - `rfm_breakdown`: `$this->rfm_breakdown ?? []`
  - `last_evaluated_at`: `$this->last_evaluated_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/marketing-automation/segments/{id}`

- **Route Name**: `marketing-automation.segments.update`
- **Action**: `Modules\MarketingAutomation\Http\Controllers\SegmentController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MarketingAutomation\Http\Requests\SaveSegmentRequest`
  - `authorize()`: `// Role access to the module is enforced by the module.access middleware of the route group.
return $this->user() !== null;`
  - **Regole**:
    - `name`: `[$partial, 'string', 'max:160']`
    - `code`: `['nullable', 'string', 'max:80']`
    - `description`: `['nullable', 'string', 'max:2000']`
    - `auto_refresh_hourly`: `['sometimes', 'boolean']`
    - `criteria`: `['sometimes', 'array']`
    - `criteria.recency_days_min`: `['nullable', 'integer', 'min:0']`
    - `criteria.recency_days_max`: `['nullable', 'integer', 'min:0']`
    - `criteria.frequency_min`: `['nullable', 'integer', 'min:0']`
    - `criteria.frequency_max`: `['nullable', 'integer', 'min:0']`
    - `criteria.monetary_min`: `['nullable', 'numeric', 'min:0']`
    - `criteria.monetary_max`: `['nullable', 'numeric', 'min:0']`
    - `criteria.exclude_insolvent`: `['sometimes', 'boolean']`
    - `criteria.max_overdue_balance`: `['nullable', 'numeric', 'min:0']`
    - `criteria.purchased_product_category_ids`: `['sometimes', 'array']`
    - `criteria.purchased_product_category_ids.*`: `['uuid']`
    - `criteria.purchased_skus`: `['sometimes', 'array']`
    - `criteria.purchased_skus.*`: `['string', 'max:80']`
    - `criteria.purchased_window_months`: `['sometimes', 'array']`
    - `criteria.purchased_window_months.min`: `['nullable', 'integer', 'min:0']`
    - `criteria.purchased_window_months.max`: `['nullable', 'integer', 'min:0']`
    - `criteria.geographic_canton_or_province`: `['sometimes', 'array']`
    - `criteria.geographic_canton_or_province.*`: `['string', 'max:10']`
    - `criteria.locale`: `['nullable', 'in:it,de,fr,en']`
    - `criteria.rfm_labels`: `['sometimes', 'array']`
    - `criteria.rfm_labels.*`: `['in:champions,loyal,promising,new_customers,at_risk,hibernating,lost']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\MarketingAutomation\Http\Resources\SegmentResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `criteria`: `$this->criteria ?? []`
  - `auto_refresh_hourly`: `$this->auto_refresh_hourly`
  - `eligible_contacts_count`: `$this->eligible_contacts_count`
  - `excluded_insolvent_count`: `$this->excluded_insolvent_count`
  - `excluded_no_consent_count`: `$this->excluded_no_consent_count`
  - `rfm_breakdown`: `$this->rfm_breakdown ?? []`
  - `last_evaluated_at`: `$this->last_evaluated_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/marketing-automation/segments/{id}`

- **Route Name**: `marketing-automation.segments.destroy`
- **Action**: `Modules\MarketingAutomation\Http\Controllers\SegmentController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Segment deleted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/marketing-automation/segments/{id}/evaluate`

- **Route Name**: `marketing-automation.segments.evaluate`
- **Action**: `Modules\MarketingAutomation\Http\Controllers\SegmentController@evaluate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\MarketingAutomation\Http\Resources\SegmentResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `criteria`: `$this->criteria ?? []`
  - `auto_refresh_hourly`: `$this->auto_refresh_hourly`
  - `eligible_contacts_count`: `$this->eligible_contacts_count`
  - `excluded_insolvent_count`: `$this->excluded_insolvent_count`
  - `excluded_no_consent_count`: `$this->excluded_no_consent_count`
  - `rfm_breakdown`: `$this->rfm_breakdown ?? []`
  - `last_evaluated_at`: `$this->last_evaluated_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/marketing-automation/segments/{id}/rfm-matrix`

- **Route Name**: `marketing-automation.segments.rfm-matrix`
- **Action**: `Modules\MarketingAutomation\Http\Controllers\SegmentController@rfmMatrix`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation,read`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($handler->handle(new GetRfmMatrixQuery($this->tenantId(), $id)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/marketing-automation/template-preview`

- **Route Name**: `marketing-automation.template-preview`
- **Action**: `Modules\MarketingAutomation\Http\Controllers\CampaignController@previewTemplate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketing_automation`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MarketingAutomation\Http\Requests\PreviewTemplateRequest`
  - `authorize()`: `// Role access to the module is enforced by the module.access middleware of the route group.
return $this->user() !== null;`
  - **Regole**:
    - `locale`: `['required', 'in:it,de,fr,en']`
    - `variant`: `['nullable', 'string', 'max:20']`
    - `template`: `['required', 'array']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($rendered)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (InvalidArgumentException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/marketing/t/c/{token}`

- **Route Name**: `marketing.track.click`
- **Action**: `Modules\MarketingAutomation\Http\Controllers\TrackingController@click`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:240,1`

#### Parametri di Route e Query String
- **Route Params**: `token`
- **Query/Input Estratti**:
  - `u` (default: `''`)
  - `s` (default: `''`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($target === null)`
  - Branch: `if ($message !== null)`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/marketing/t/o/{token}.gif`

- **Route Name**: `marketing.track.open`
- **Action**: `Modules\MarketingAutomation\Http\Controllers\TrackingController@open`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:240,1`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($message !== null)`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/marketing/u/{token}`

- **Route Name**: `marketing.unsubscribe`
- **Action**: `Modules\MarketingAutomation\Http\Controllers\TrackingController@unsubscribe`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:240,1`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($message !== null)`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/marketing/u/{token}`

- **Route Name**: `marketing.unsubscribe.one-click`
- **Action**: `Modules\MarketingAutomation\Http\Controllers\TrackingController@unsubscribeOneClick`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:240,1`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `response()->json(['success' => false], 404)`
- **Inline Response**: `response()->json(['success' => true])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($message === null)`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/marketing/webhooks/{provider}`

- **Route Name**: `marketing.webhooks`
- **Action**: `Modules\MarketingAutomation\Http\Controllers\TrackingController@webhook`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:240,1`

#### Parametri di Route e Query String
- **Route Params**: `provider`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MarketingAutomation\Http\Requests\ProviderWebhookRequest`
  - `authorize()`: `$secret = (string) config('marketing_automation.webhook_secret', '');
$given = (string) ($this->header('X-Webhook-Secret') ?? $this->query('secret', ''));
return $secret !== '' && hash_equals($secret, $given);`

#### Response Schema (Status: 200, 404, 422)
- **Inline Response**: `response()->json(['success' => true, 'handled' => $handled], 202)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

