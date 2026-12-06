# Modulo: CUSTOM FIELDS

Totale endpoint: **44**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/custom-fields/definitions` | `custom-fields.definitions.index` | `Modules\CustomFields\Http\Controllers\DefinitionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:custom_fields` |
| `POST` | `/api/v1/custom-fields/definitions` | `custom-fields.definitions.store` | `Modules\CustomFields\Http\Controllers\DefinitionController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:custom_fields` |
| `POST` | `/api/v1/custom-fields/definitions/reorder` | `custom-fields.definitions.reorder` | `Modules\CustomFields\Http\Controllers\DefinitionController@reorder` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:custom_fields` |
| `GET|HEAD` | `/api/v1/custom-fields/definitions/{id}` | `custom-fields.definitions.show` | `Modules\CustomFields\Http\Controllers\DefinitionController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:custom_fields` |
| `PUT` | `/api/v1/custom-fields/definitions/{id}` | `custom-fields.definitions.update` | `Modules\CustomFields\Http\Controllers\DefinitionController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:custom_fields` |
| `DELETE` | `/api/v1/custom-fields/definitions/{id}` | `custom-fields.definitions.destroy` | `Modules\CustomFields\Http\Controllers\DefinitionController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:custom_fields` |
| `POST` | `/api/v1/custom-fields/definitions/{id}/restore` | `custom-fields.definitions.restore` | `Modules\CustomFields\Http\Controllers\DefinitionController@restore` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:custom_fields` |
| `GET|HEAD` | `/api/v1/custom-fields/dictionary` | `custom-fields.dictionary` | `Modules\CustomFields\Http\Controllers\DictionaryController@dictionary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:custom_fields` |
| `GET|HEAD` | `/api/v1/custom-fields/documents/delivery_note/{id}/pdf` | `custom-fields.documents.delivery_note.pdf` | `Modules\CustomFields\Http\Controllers\PrintTemplateController@documentPdf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `PUT` | `/api/v1/custom-fields/documents/delivery_note/{id}/template` | `custom-fields.documents.delivery_note.template` | `Modules\CustomFields\Http\Controllers\PrintTemplateController@assign` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/custom-fields/documents/invoice/{id}/pdf` | `custom-fields.documents.invoice.pdf` | `Modules\CustomFields\Http\Controllers\PrintTemplateController@documentPdf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `PUT` | `/api/v1/custom-fields/documents/invoice/{id}/template` | `custom-fields.documents.invoice.template` | `Modules\CustomFields\Http\Controllers\PrintTemplateController@assign` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/custom-fields/documents/quote/{id}/pdf` | `custom-fields.documents.quote.pdf` | `Modules\CustomFields\Http\Controllers\PrintTemplateController@documentPdf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `PUT` | `/api/v1/custom-fields/documents/quote/{id}/template` | `custom-fields.documents.quote.template` | `Modules\CustomFields\Http\Controllers\PrintTemplateController@assign` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/custom-fields/export/customer` | `custom-fields.export.customer` | `Modules\CustomFields\Http\Controllers\RecordController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/custom-fields/export/delivery_note` | `custom-fields.export.delivery_note` | `Modules\CustomFields\Http\Controllers\RecordController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/custom-fields/export/invoice` | `custom-fields.export.invoice` | `Modules\CustomFields\Http\Controllers\RecordController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/custom-fields/export/product` | `custom-fields.export.product` | `Modules\CustomFields\Http\Controllers\RecordController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/custom-fields/export/quote` | `custom-fields.export.quote` | `Modules\CustomFields\Http\Controllers\RecordController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/custom-fields/forms/{entity}` | `custom-fields.forms.show` | `Modules\CustomFields\Http\Controllers\DictionaryController@form` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:custom_fields` |
| `POST` | `/api/v1/custom-fields/formula/evaluate` | `custom-fields.formula.evaluate` | `Modules\CustomFields\Http\Controllers\DictionaryController@evaluate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:custom_fields` |
| `GET|HEAD` | `/api/v1/custom-fields/layouts/{entity}` | `custom-fields.layouts.show` | `Modules\CustomFields\Http\Controllers\DefinitionController@layout` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:custom_fields` |
| `PUT` | `/api/v1/custom-fields/layouts/{entity}` | `custom-fields.layouts.update` | `Modules\CustomFields\Http\Controllers\DefinitionController@saveLayout` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:custom_fields` |
| `GET|HEAD` | `/api/v1/custom-fields/print-templates` | `custom-fields.print-templates.index` | `Modules\CustomFields\Http\Controllers\PrintTemplateController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:custom_fields` |
| `POST` | `/api/v1/custom-fields/print-templates` | `custom-fields.print-templates.store` | `Modules\CustomFields\Http\Controllers\PrintTemplateController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:custom_fields` |
| `POST` | `/api/v1/custom-fields/print-templates/import` | `custom-fields.print-templates.import` | `Modules\CustomFields\Http\Controllers\PrintTemplateController@import` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:custom_fields` |
| `POST` | `/api/v1/custom-fields/print-templates/preview` | `custom-fields.print-templates.preview` | `Modules\CustomFields\Http\Controllers\PrintTemplateController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:custom_fields` |
| `GET|HEAD` | `/api/v1/custom-fields/print-templates/{id}` | `custom-fields.print-templates.show` | `Modules\CustomFields\Http\Controllers\PrintTemplateController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:custom_fields` |
| `PUT` | `/api/v1/custom-fields/print-templates/{id}` | `custom-fields.print-templates.update` | `Modules\CustomFields\Http\Controllers\PrintTemplateController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:custom_fields` |
| `DELETE` | `/api/v1/custom-fields/print-templates/{id}` | `custom-fields.print-templates.destroy` | `Modules\CustomFields\Http\Controllers\PrintTemplateController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:custom_fields` |
| `POST` | `/api/v1/custom-fields/print-templates/{id}/default` | `custom-fields.print-templates.default` | `Modules\CustomFields\Http\Controllers\PrintTemplateController@setDefault` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:custom_fields` |
| `POST` | `/api/v1/custom-fields/print-templates/{id}/duplicate` | `custom-fields.print-templates.duplicate` | `Modules\CustomFields\Http\Controllers\PrintTemplateController@duplicate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:custom_fields` |
| `GET|HEAD` | `/api/v1/custom-fields/print-templates/{id}/export` | `custom-fields.print-templates.export` | `Modules\CustomFields\Http\Controllers\PrintTemplateController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:custom_fields` |
| `GET|HEAD` | `/api/v1/custom-fields/records/customer/{id}` | `custom-fields.records.customer.show` | `Modules\CustomFields\Http\Controllers\RecordController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `PUT` | `/api/v1/custom-fields/records/customer/{id}` | `custom-fields.records.customer.update` | `Modules\CustomFields\Http\Controllers\RecordController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/custom-fields/records/delivery_note/{id}` | `custom-fields.records.delivery_note.show` | `Modules\CustomFields\Http\Controllers\RecordController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `PUT` | `/api/v1/custom-fields/records/delivery_note/{id}` | `custom-fields.records.delivery_note.update` | `Modules\CustomFields\Http\Controllers\RecordController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/custom-fields/records/invoice/{id}` | `custom-fields.records.invoice.show` | `Modules\CustomFields\Http\Controllers\RecordController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `PUT` | `/api/v1/custom-fields/records/invoice/{id}` | `custom-fields.records.invoice.update` | `Modules\CustomFields\Http\Controllers\RecordController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/custom-fields/records/product/{id}` | `custom-fields.records.product.show` | `Modules\CustomFields\Http\Controllers\RecordController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `PUT` | `/api/v1/custom-fields/records/product/{id}` | `custom-fields.records.product.update` | `Modules\CustomFields\Http\Controllers\RecordController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/custom-fields/records/quote/{id}` | `custom-fields.records.quote.show` | `Modules\CustomFields\Http\Controllers\RecordController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `PUT` | `/api/v1/custom-fields/records/quote/{id}` | `custom-fields.records.quote.update` | `Modules\CustomFields\Http\Controllers\RecordController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/custom-fields/references/{target}` | `custom-fields.references` | `Modules\CustomFields\Http\Controllers\DictionaryController@references` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:custom_fields` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/custom-fields/definitions`

- **Route Name**: `custom-fields.definitions.index`
- **Action**: `Modules\CustomFields\Http\Controllers\DefinitionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:custom_fields`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `with_archived`
  - `entity_type`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\CustomFields\Http\Resources\CustomFieldDefinitionResource`
  - `id`: `$this->id`
  - `entity_type`: `$this->entity_type`
  - `key`: `$this->key`
  - `label`: `$this->label`
  - `type`: `$this->type`
  - `config`: `(object) ($this->config ?? [])`
  - `default_value`: `$this->default_value`
  - `is_required`: `$this->is_required`
  - `required_rule`: `$this->required_rule`
  - `visibility_rule`: `$this->visibility_rule`
  - `tab_key`: `$this->tab_key`
  - `section_key`: `$this->section_key`
  - `position`: `$this->position`
  - `grid_span`: `$this->grid_span`
  - `is_active`: `$this->is_active`
  - `show_in_grid`: `$this->show_in_grid`
  - `archived_at`: `$this->deleted_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->boolean('with_archived'))`
  - Branch: `if ($request->filled('entity_type') && CustomFieldEntity::tryFrom((string) $request->query('entity_type')) !== null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/custom-fields/definitions`

- **Route Name**: `custom-fields.definitions.store`
- **Action**: `Modules\CustomFields\Http\Controllers\DefinitionController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:custom_fields`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CustomFields\Http\Requests\SaveCustomFieldDefinitionRequest`
  - **Regole**:
    - `entity_type`: `[$creating ? 'required' : 'sometimes', Rule::in(CustomFieldEntity::values())]`
    - `key`: `[$creating ? 'required' : 'sometimes', 'string', 'regex:/^[a-z][a-z0-9_]{0,62}$/', function (string $attribute, mixed $value, Closure $fail) use ($creating): void {
    if (!$creating) {
        return;
    }
    $entity = CustomFieldEntity::tryFrom((string) $this->input('entity_type'));
    $reserved = $entity !== null && (in_array($value, [...$entity->standardFields(), 'custom'], true) || CustomFieldDefinition::withTrashed()->where('entity_type', $entity->value)->where('key', $value)->exists());
    if ($reserved) {
        $fail(app(CustomFieldsDictionary::class)->error('key_taken'));
    }
}]`
    - `label`: `['required', 'string', 'max:160']`
    - `type`: `[$creating ? 'required' : 'sometimes', Rule::in(CustomFieldType::values())]`
    - `config`: `['nullable', 'array']`
    - `default_value`: `['nullable']`
    - `is_required`: `['sometimes', 'boolean']`
    - `required_rule`: `['nullable', 'array']`
    - `visibility_rule`: `['nullable', 'array']`
    - `tab_key`: `['nullable', 'string', 'max:64']`
    - `section_key`: `['nullable', 'string', 'max:64']`
    - `position`: `['sometimes', 'integer', 'min:0']`
    - `grid_span`: `['sometimes', 'integer', 'between:1,12']`
    - `is_active`: `['sometimes', 'boolean']`
    - `show_in_grid`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\CustomFields\Http\Resources\CustomFieldDefinitionResource`
  - `id`: `$this->id`
  - `entity_type`: `$this->entity_type`
  - `key`: `$this->key`
  - `label`: `$this->label`
  - `type`: `$this->type`
  - `config`: `(object) ($this->config ?? [])`
  - `default_value`: `$this->default_value`
  - `is_required`: `$this->is_required`
  - `required_rule`: `$this->required_rule`
  - `visibility_rule`: `$this->visibility_rule`
  - `tab_key`: `$this->tab_key`
  - `section_key`: `$this->section_key`
  - `position`: `$this->position`
  - `grid_span`: `$this->grid_span`
  - `is_active`: `$this->is_active`
  - `show_in_grid`: `$this->show_in_grid`
  - `archived_at`: `$this->deleted_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/custom-fields/definitions/reorder`

- **Route Name**: `custom-fields.definitions.reorder`
- **Action**: `Modules\CustomFields\Http\Controllers\DefinitionController@reorder`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:custom_fields`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CustomFields\Http\Requests\ReorderDefinitionsRequest`
  - **Regole**:
    - `entity_type`: `['required', Rule::in(CustomFieldEntity::values())]`
    - `items`: `['required', 'array', 'max:500']`
    - `items.*.id`: `['required', 'uuid']`
    - `items.*.position`: `['sometimes', 'integer', 'min:0']`
    - `items.*.tab_key`: `['sometimes', 'nullable', 'string', 'max:64']`
    - `items.*.section_key`: `['sometimes', 'nullable', 'string', 'max:64']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(null, $this->message('definition_saved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/custom-fields/definitions/{id}`

- **Route Name**: `custom-fields.definitions.show`
- **Action**: `Modules\CustomFields\Http\Controllers\DefinitionController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:custom_fields`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CustomFields\Http\Resources\CustomFieldDefinitionResource`
  - `id`: `$this->id`
  - `entity_type`: `$this->entity_type`
  - `key`: `$this->key`
  - `label`: `$this->label`
  - `type`: `$this->type`
  - `config`: `(object) ($this->config ?? [])`
  - `default_value`: `$this->default_value`
  - `is_required`: `$this->is_required`
  - `required_rule`: `$this->required_rule`
  - `visibility_rule`: `$this->visibility_rule`
  - `tab_key`: `$this->tab_key`
  - `section_key`: `$this->section_key`
  - `position`: `$this->position`
  - `grid_span`: `$this->grid_span`
  - `is_active`: `$this->is_active`
  - `show_in_grid`: `$this->show_in_grid`
  - `archived_at`: `$this->deleted_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/custom-fields/definitions/{id}`

- **Route Name**: `custom-fields.definitions.update`
- **Action**: `Modules\CustomFields\Http\Controllers\DefinitionController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:custom_fields`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CustomFields\Http\Requests\SaveCustomFieldDefinitionRequest`
  - **Regole**:
    - `entity_type`: `[$creating ? 'required' : 'sometimes', Rule::in(CustomFieldEntity::values())]`
    - `key`: `[$creating ? 'required' : 'sometimes', 'string', 'regex:/^[a-z][a-z0-9_]{0,62}$/', function (string $attribute, mixed $value, Closure $fail) use ($creating): void {
    if (!$creating) {
        return;
    }
    $entity = CustomFieldEntity::tryFrom((string) $this->input('entity_type'));
    $reserved = $entity !== null && (in_array($value, [...$entity->standardFields(), 'custom'], true) || CustomFieldDefinition::withTrashed()->where('entity_type', $entity->value)->where('key', $value)->exists());
    if ($reserved) {
        $fail(app(CustomFieldsDictionary::class)->error('key_taken'));
    }
}]`
    - `label`: `['required', 'string', 'max:160']`
    - `type`: `[$creating ? 'required' : 'sometimes', Rule::in(CustomFieldType::values())]`
    - `config`: `['nullable', 'array']`
    - `default_value`: `['nullable']`
    - `is_required`: `['sometimes', 'boolean']`
    - `required_rule`: `['nullable', 'array']`
    - `visibility_rule`: `['nullable', 'array']`
    - `tab_key`: `['nullable', 'string', 'max:64']`
    - `section_key`: `['nullable', 'string', 'max:64']`
    - `position`: `['sometimes', 'integer', 'min:0']`
    - `grid_span`: `['sometimes', 'integer', 'between:1,12']`
    - `is_active`: `['sometimes', 'boolean']`
    - `show_in_grid`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CustomFields\Http\Resources\CustomFieldDefinitionResource`
  - `id`: `$this->id`
  - `entity_type`: `$this->entity_type`
  - `key`: `$this->key`
  - `label`: `$this->label`
  - `type`: `$this->type`
  - `config`: `(object) ($this->config ?? [])`
  - `default_value`: `$this->default_value`
  - `is_required`: `$this->is_required`
  - `required_rule`: `$this->required_rule`
  - `visibility_rule`: `$this->visibility_rule`
  - `tab_key`: `$this->tab_key`
  - `section_key`: `$this->section_key`
  - `position`: `$this->position`
  - `grid_span`: `$this->grid_span`
  - `is_active`: `$this->is_active`
  - `show_in_grid`: `$this->show_in_grid`
  - `archived_at`: `$this->deleted_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/custom-fields/definitions/{id}`

- **Route Name**: `custom-fields.definitions.destroy`
- **Action**: `Modules\CustomFields\Http\Controllers\DefinitionController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:custom_fields`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('definition_archived'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/custom-fields/definitions/{id}/restore`

- **Route Name**: `custom-fields.definitions.restore`
- **Action**: `Modules\CustomFields\Http\Controllers\DefinitionController@restore`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:custom_fields`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CustomFields\Http\Resources\CustomFieldDefinitionResource`
  - `id`: `$this->id`
  - `entity_type`: `$this->entity_type`
  - `key`: `$this->key`
  - `label`: `$this->label`
  - `type`: `$this->type`
  - `config`: `(object) ($this->config ?? [])`
  - `default_value`: `$this->default_value`
  - `is_required`: `$this->is_required`
  - `required_rule`: `$this->required_rule`
  - `visibility_rule`: `$this->visibility_rule`
  - `tab_key`: `$this->tab_key`
  - `section_key`: `$this->section_key`
  - `position`: `$this->position`
  - `grid_span`: `$this->grid_span`
  - `is_active`: `$this->is_active`
  - `show_in_grid`: `$this->show_in_grid`
  - `archived_at`: `$this->deleted_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/custom-fields/dictionary`

- **Route Name**: `custom-fields.dictionary`
- **Action**: `Modules\CustomFields\Http\Controllers\DictionaryController@dictionary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:custom_fields`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['locale' => $dictionary->language(), 'texts' => $dictionary->texts(), 'catalogs' => ['entities' => $entities, 'field_types' => CustomFieldType::values(), 'reference_targets' => ReferenceResolver::targets(), 'condition_operators' => ConditionEvaluator::OPERATORS, 'filter_operators' => CustomFieldQueryFilter::OPERATORS, 'formula_functions' => self::FORMULA_FUNCTIONS, 'document_types' => PrintTemplate::DOCUMENT_TYPES, 'blocks' => BlockRegistry::catalog(), 'variables' => BlockRegistry::variables()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/custom-fields/documents/delivery_note/{id}/pdf`

- **Route Name**: `custom-fields.documents.delivery_note.pdf`
- **Action**: `Modules\CustomFields\Http\Controllers\PrintTemplateController@documentPdf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `template_id`
  - `locale`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('template_id'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/custom-fields/documents/delivery_note/{id}/template`

- **Route Name**: `custom-fields.documents.delivery_note.template`
- **Action**: `Modules\CustomFields\Http\Controllers\PrintTemplateController@assign`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CustomFields\Http\Requests\AssignDocumentTemplateRequest`
  - **Regole**:
    - `print_template_id`: `['present', 'nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(['print_template_id' => $templateId], $this->message('template_assigned'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($templateId !== null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/custom-fields/documents/invoice/{id}/pdf`

- **Route Name**: `custom-fields.documents.invoice.pdf`
- **Action**: `Modules\CustomFields\Http\Controllers\PrintTemplateController@documentPdf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `template_id`
  - `locale`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('template_id'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/custom-fields/documents/invoice/{id}/template`

- **Route Name**: `custom-fields.documents.invoice.template`
- **Action**: `Modules\CustomFields\Http\Controllers\PrintTemplateController@assign`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CustomFields\Http\Requests\AssignDocumentTemplateRequest`
  - **Regole**:
    - `print_template_id`: `['present', 'nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(['print_template_id' => $templateId], $this->message('template_assigned'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($templateId !== null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/custom-fields/documents/quote/{id}/pdf`

- **Route Name**: `custom-fields.documents.quote.pdf`
- **Action**: `Modules\CustomFields\Http\Controllers\PrintTemplateController@documentPdf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `template_id`
  - `locale`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('template_id'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/custom-fields/documents/quote/{id}/template`

- **Route Name**: `custom-fields.documents.quote.template`
- **Action**: `Modules\CustomFields\Http\Controllers\PrintTemplateController@assign`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CustomFields\Http\Requests\AssignDocumentTemplateRequest`
  - **Regole**:
    - `print_template_id`: `['present', 'nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(['print_template_id' => $templateId], $this->message('template_assigned'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($templateId !== null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/custom-fields/export/customer`

- **Route Name**: `custom-fields.export.customer`
- **Action**: `Modules\CustomFields\Http\Controllers\RecordController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CustomFields\Http\Requests\ExportRecordsRequest`
  - **Regole**:
    - `format`: `['sometimes', Rule::in(['csv', 'xlsx'])]`
    - `columns`: `['sometimes', 'array', 'max:100']`
    - `columns.*`: `['string', 'regex:/^(cf\.)?[a-z][a-z0-9_]{0,62}$/']`
    - `ids`: `['sometimes', 'array', 'max:5000']`
    - `ids.*`: `['uuid']`
    - `cf_filter`: `['sometimes', 'array', 'max:20']`
    - `cf_filter.*`: `['nullable']`
    - `cf_sort`: `['sometimes', 'nullable', 'string', 'regex:/^-?[a-z][a-z0-9_]{0,62}$/']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/custom-fields/export/delivery_note`

- **Route Name**: `custom-fields.export.delivery_note`
- **Action**: `Modules\CustomFields\Http\Controllers\RecordController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CustomFields\Http\Requests\ExportRecordsRequest`
  - **Regole**:
    - `format`: `['sometimes', Rule::in(['csv', 'xlsx'])]`
    - `columns`: `['sometimes', 'array', 'max:100']`
    - `columns.*`: `['string', 'regex:/^(cf\.)?[a-z][a-z0-9_]{0,62}$/']`
    - `ids`: `['sometimes', 'array', 'max:5000']`
    - `ids.*`: `['uuid']`
    - `cf_filter`: `['sometimes', 'array', 'max:20']`
    - `cf_filter.*`: `['nullable']`
    - `cf_sort`: `['sometimes', 'nullable', 'string', 'regex:/^-?[a-z][a-z0-9_]{0,62}$/']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/custom-fields/export/invoice`

- **Route Name**: `custom-fields.export.invoice`
- **Action**: `Modules\CustomFields\Http\Controllers\RecordController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CustomFields\Http\Requests\ExportRecordsRequest`
  - **Regole**:
    - `format`: `['sometimes', Rule::in(['csv', 'xlsx'])]`
    - `columns`: `['sometimes', 'array', 'max:100']`
    - `columns.*`: `['string', 'regex:/^(cf\.)?[a-z][a-z0-9_]{0,62}$/']`
    - `ids`: `['sometimes', 'array', 'max:5000']`
    - `ids.*`: `['uuid']`
    - `cf_filter`: `['sometimes', 'array', 'max:20']`
    - `cf_filter.*`: `['nullable']`
    - `cf_sort`: `['sometimes', 'nullable', 'string', 'regex:/^-?[a-z][a-z0-9_]{0,62}$/']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/custom-fields/export/product`

- **Route Name**: `custom-fields.export.product`
- **Action**: `Modules\CustomFields\Http\Controllers\RecordController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CustomFields\Http\Requests\ExportRecordsRequest`
  - **Regole**:
    - `format`: `['sometimes', Rule::in(['csv', 'xlsx'])]`
    - `columns`: `['sometimes', 'array', 'max:100']`
    - `columns.*`: `['string', 'regex:/^(cf\.)?[a-z][a-z0-9_]{0,62}$/']`
    - `ids`: `['sometimes', 'array', 'max:5000']`
    - `ids.*`: `['uuid']`
    - `cf_filter`: `['sometimes', 'array', 'max:20']`
    - `cf_filter.*`: `['nullable']`
    - `cf_sort`: `['sometimes', 'nullable', 'string', 'regex:/^-?[a-z][a-z0-9_]{0,62}$/']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/custom-fields/export/quote`

- **Route Name**: `custom-fields.export.quote`
- **Action**: `Modules\CustomFields\Http\Controllers\RecordController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CustomFields\Http\Requests\ExportRecordsRequest`
  - **Regole**:
    - `format`: `['sometimes', Rule::in(['csv', 'xlsx'])]`
    - `columns`: `['sometimes', 'array', 'max:100']`
    - `columns.*`: `['string', 'regex:/^(cf\.)?[a-z][a-z0-9_]{0,62}$/']`
    - `ids`: `['sometimes', 'array', 'max:5000']`
    - `ids.*`: `['uuid']`
    - `cf_filter`: `['sometimes', 'array', 'max:20']`
    - `cf_filter.*`: `['nullable']`
    - `cf_sort`: `['sometimes', 'nullable', 'string', 'regex:/^-?[a-z][a-z0-9_]{0,62}$/']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/custom-fields/forms/{entity}`

- **Route Name**: `custom-fields.forms.show`
- **Action**: `Modules\CustomFields\Http\Controllers\DictionaryController@form`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:custom_fields`

#### Parametri di Route e Query String
- **Route Params**: `entity`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CustomFields\Http\Resources\CustomFieldDefinitionResource`
  - `id`: `$this->id`
  - `entity_type`: `$this->entity_type`
  - `key`: `$this->key`
  - `label`: `$this->label`
  - `type`: `$this->type`
  - `config`: `(object) ($this->config ?? [])`
  - `default_value`: `$this->default_value`
  - `is_required`: `$this->is_required`
  - `required_rule`: `$this->required_rule`
  - `visibility_rule`: `$this->visibility_rule`
  - `tab_key`: `$this->tab_key`
  - `section_key`: `$this->section_key`
  - `position`: `$this->position`
  - `grid_span`: `$this->grid_span`
  - `is_active`: `$this->is_active`
  - `show_in_grid`: `$this->show_in_grid`
  - `archived_at`: `$this->deleted_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/custom-fields/formula/evaluate`

- **Route Name**: `custom-fields.formula.evaluate`
- **Action**: `Modules\CustomFields\Http\Controllers\DictionaryController@evaluate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:custom_fields`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CustomFields\Http\Requests\FormulaPreviewRequest`
  - **Regole**:
    - `entity_type`: `['required', Rule::in(CustomFieldEntity::values())]`
    - `expression`: `['required', 'string', 'max:' . FormulaEvaluator::MAX_LENGTH, function (string $attribute, mixed $value, \Closure $fail): void {
    try {
        app(FormulaEvaluator::class)->assertValid((string) $value);
    } catch (FormulaException $exception) {
        $fail(app(CustomFieldsDictionary::class)->error('formula_' . $exception->getMessage()));
    }
}]`
    - `context`: `['nullable', 'array']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['result' => $formulas->evaluate((string) $request->validated('expression'), (array) ($request->validated('context') ?? [])), 'variables' => $formulas->variables((string) $request->validated('expression'))], $this->message('formula_evaluated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/custom-fields/layouts/{entity}`

- **Route Name**: `custom-fields.layouts.show`
- **Action**: `Modules\CustomFields\Http\Controllers\DefinitionController@layout`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:custom_fields`

#### Parametri di Route e Query String
- **Route Params**: `entity`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(['entity_type' => $entity, 'layout' => $service->layout($this->entity($entity))], $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/custom-fields/layouts/{entity}`

- **Route Name**: `custom-fields.layouts.update`
- **Action**: `Modules\CustomFields\Http\Controllers\DefinitionController@saveLayout`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:custom_fields`

#### Parametri di Route e Query String
- **Route Params**: `entity`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CustomFields\Http\Requests\SaveCustomFormLayoutRequest`
  - **Regole**:
    - `layout`: `['required', 'array']`
    - `layout.tabs`: `['required', 'array', 'min:1', 'max:20']`
    - `layout.tabs.*.key`: `['required', 'string', 'regex:/^[a-z][a-z0-9_]{0,62}$/', 'distinct']`
    - `layout.tabs.*.label`: `['required', 'string', 'max:120']`
    - `layout.tabs.*.sections`: `['required', 'array', 'max:30']`
    - `layout.tabs.*.sections.*.key`: `['required', 'string', 'regex:/^[a-z][a-z0-9_]{0,62}$/']`
    - `layout.tabs.*.sections.*.label`: `['nullable', 'string', 'max:120']`
    - `layout.tabs.*.sections.*.collapsible`: `['sometimes', 'boolean']`
    - `layout.tabs.*.sections.*.collapsed`: `['sometimes', 'boolean']`
    - `layout.tabs.*.sections.*.columns`: `['sometimes', 'integer', 'between:1,4']`
    - `layout.tabs.*.sections.*.fields`: `['present', 'array']`
    - `layout.tabs.*.sections.*.fields.*`: `['string', 'distinct:strict']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(['entity_type' => $entity, 'layout' => $service->layout($this->entity($entity))], $this->message('layout_saved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/custom-fields/print-templates`

- **Route Name**: `custom-fields.print-templates.index`
- **Action**: `Modules\CustomFields\Http\Controllers\PrintTemplateController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:custom_fields`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\CustomFields\Http\Resources\PrintTemplateResource`
  - `id`: `$this->id`
  - `document_type`: `$this->document_type`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `language`: `$this->language`
  - `brand`: `$this->brand`
  - `product_line`: `$this->product_line`
  - `page_format`: `$this->page_format`
  - `orientation`: `$this->orientation`
  - `is_default`: `$this->is_default`
  - `is_system`: `$this->is_system`
  - `is_active`: `$this->is_active`
  - `version`: `$this->version`
  - `margins`: `(object) ($this->margins ?? [])`
  - `fonts`: `(object) ($this->fonts ?? [])`
  - `palette`: `(object) ($this->palette ?? [])`
  - `blocks`: `$full ? $this->blocks : null`
  - `custom_css`: `$full ? $this->custom_css : null`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled($filter))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/custom-fields/print-templates`

- **Route Name**: `custom-fields.print-templates.store`
- **Action**: `Modules\CustomFields\Http\Controllers\PrintTemplateController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:custom_fields`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CustomFields\Http\Requests\SavePrintTemplateRequest`
  - **Regole**:
    - `document_type`: `[$this->isMethod('POST') ? 'required' : 'sometimes', Rule::in(PrintTemplate::DOCUMENT_TYPES)]`
    - `code`: `['sometimes', 'nullable', 'string', 'regex:/^[a-z0-9][a-z0-9_-]{0,79}$/']`
    - `name`: `['required', 'string', 'max:160']`
    - `description`: `['nullable', 'string', 'max:2000']`
    - `language`: `['nullable', Rule::in(['it', 'de', 'fr', 'en'])]`
    - `brand`: `['nullable', 'string', 'max:120']`
    - `product_line`: `['nullable', 'string', 'max:120']`
    - `page_format`: `['sometimes', Rule::in(['A4', 'A5', 'Letter', 'Legal'])]`
    - `orientation`: `['sometimes', Rule::in(['portrait', 'landscape'])]`
    - `margins`: `['nullable', 'array']`
    - `margins.top`: `['nullable', 'numeric', 'between:0,80']`
    - `margins.right`: `['nullable', 'numeric', 'between:0,80']`
    - `margins.bottom`: `['nullable', 'numeric', 'between:0,80']`
    - `margins.left`: `['nullable', 'numeric', 'between:0,80']`
    - `fonts`: `['nullable', 'array']`
    - `fonts.body`: `['nullable', 'string', 'regex:/^[A-Za-z0-9 \-]{1,60}$/']`
    - `fonts.heading`: `['nullable', 'string', 'regex:/^[A-Za-z0-9 \-]{1,60}$/']`
    - `fonts.source`: `['nullable', Rule::in(['system', 'google'])]`
    - `fonts.size`: `['nullable', 'numeric', 'between:6,24']`
    - `palette`: `['nullable', 'array']`
    - `palette.primary`: `['nullable', 'regex:/^#[0-9a-fA-F]{6}$/']`
    - `palette.secondary`: `['nullable', 'regex:/^#[0-9a-fA-F]{6}$/']`
    - `palette.accent`: `['nullable', 'regex:/^#[0-9a-fA-F]{6}$/']`
    - `blocks`: `['required', 'array', 'max:60']`
    - `blocks.*.id`: `['required', 'string', 'max:64']`
    - `blocks.*.type`: `['required', 'string', Rule::in(BlockRegistry::types())]`
    - `blocks.*.props`: `['nullable', 'array']`
    - `blocks.*.style`: `['nullable', 'array']`
    - `blocks.*.visibility`: `['nullable', 'array']`
    - `custom_css`: `['nullable', 'string', 'max:20000']`
    - `is_default`: `['sometimes', 'boolean']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\CustomFields\Http\Resources\PrintTemplateResource`
  - `id`: `$this->id`
  - `document_type`: `$this->document_type`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `language`: `$this->language`
  - `brand`: `$this->brand`
  - `product_line`: `$this->product_line`
  - `page_format`: `$this->page_format`
  - `orientation`: `$this->orientation`
  - `is_default`: `$this->is_default`
  - `is_system`: `$this->is_system`
  - `is_active`: `$this->is_active`
  - `version`: `$this->version`
  - `margins`: `(object) ($this->margins ?? [])`
  - `fonts`: `(object) ($this->fonts ?? [])`
  - `palette`: `(object) ($this->palette ?? [])`
  - `blocks`: `$full ? $this->blocks : null`
  - `custom_css`: `$full ? $this->custom_css : null`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/custom-fields/print-templates/import`

- **Route Name**: `custom-fields.print-templates.import`
- **Action**: `Modules\CustomFields\Http\Controllers\PrintTemplateController@import`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:custom_fields`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CustomFields\Http\Requests\ImportPrintTemplateRequest`
  - **Regole**:
    - `envelope`: `['required', 'array']`
    - `strategy`: `['sometimes', Rule::in(['skip', 'rename', 'replace'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\CustomFields\Http\Resources\PrintTemplateResource`
  - `id`: `$this->id`
  - `document_type`: `$this->document_type`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `language`: `$this->language`
  - `brand`: `$this->brand`
  - `product_line`: `$this->product_line`
  - `page_format`: `$this->page_format`
  - `orientation`: `$this->orientation`
  - `is_default`: `$this->is_default`
  - `is_system`: `$this->is_system`
  - `is_active`: `$this->is_active`
  - `version`: `$this->version`
  - `margins`: `(object) ($this->margins ?? [])`
  - `fonts`: `(object) ($this->fonts ?? [])`
  - `palette`: `(object) ($this->palette ?? [])`
  - `blocks`: `$full ? $this->blocks : null`
  - `custom_css`: `$full ? $this->custom_css : null`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/custom-fields/print-templates/preview`

- **Route Name**: `custom-fields.print-templates.preview`
- **Action**: `Modules\CustomFields\Http\Controllers\PrintTemplateController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:custom_fields`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CustomFields\Http\Requests\PreviewPrintTemplateRequest`
  - **Regole**:
    - `document_type`: `['required', Rule::in(PrintTemplate::DOCUMENT_TYPES)]`
    - `template`: `['required_without:template_id', 'array']`
    - `template_id`: `['required_without:template', 'nullable', 'uuid']`
    - `document_id`: `['nullable', 'uuid']`
    - `locale`: `['nullable', Rule::in(['it', 'de', 'fr', 'en'])]`
    - `format`: `['sometimes', Rule::in(['pdf', 'html'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->validated('document_id') !== null)`
  - Branch: `else (ramo negativo di `$request->validated('document_id') !== null`)`
  - Branch: `if ($request->validated('format') === 'html')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/custom-fields/print-templates/{id}`

- **Route Name**: `custom-fields.print-templates.show`
- **Action**: `Modules\CustomFields\Http\Controllers\PrintTemplateController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:custom_fields`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CustomFields\Http\Resources\PrintTemplateResource`
  - `id`: `$this->id`
  - `document_type`: `$this->document_type`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `language`: `$this->language`
  - `brand`: `$this->brand`
  - `product_line`: `$this->product_line`
  - `page_format`: `$this->page_format`
  - `orientation`: `$this->orientation`
  - `is_default`: `$this->is_default`
  - `is_system`: `$this->is_system`
  - `is_active`: `$this->is_active`
  - `version`: `$this->version`
  - `margins`: `(object) ($this->margins ?? [])`
  - `fonts`: `(object) ($this->fonts ?? [])`
  - `palette`: `(object) ($this->palette ?? [])`
  - `blocks`: `$full ? $this->blocks : null`
  - `custom_css`: `$full ? $this->custom_css : null`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/custom-fields/print-templates/{id}`

- **Route Name**: `custom-fields.print-templates.update`
- **Action**: `Modules\CustomFields\Http\Controllers\PrintTemplateController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:custom_fields`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CustomFields\Http\Requests\SavePrintTemplateRequest`
  - **Regole**:
    - `document_type`: `[$this->isMethod('POST') ? 'required' : 'sometimes', Rule::in(PrintTemplate::DOCUMENT_TYPES)]`
    - `code`: `['sometimes', 'nullable', 'string', 'regex:/^[a-z0-9][a-z0-9_-]{0,79}$/']`
    - `name`: `['required', 'string', 'max:160']`
    - `description`: `['nullable', 'string', 'max:2000']`
    - `language`: `['nullable', Rule::in(['it', 'de', 'fr', 'en'])]`
    - `brand`: `['nullable', 'string', 'max:120']`
    - `product_line`: `['nullable', 'string', 'max:120']`
    - `page_format`: `['sometimes', Rule::in(['A4', 'A5', 'Letter', 'Legal'])]`
    - `orientation`: `['sometimes', Rule::in(['portrait', 'landscape'])]`
    - `margins`: `['nullable', 'array']`
    - `margins.top`: `['nullable', 'numeric', 'between:0,80']`
    - `margins.right`: `['nullable', 'numeric', 'between:0,80']`
    - `margins.bottom`: `['nullable', 'numeric', 'between:0,80']`
    - `margins.left`: `['nullable', 'numeric', 'between:0,80']`
    - `fonts`: `['nullable', 'array']`
    - `fonts.body`: `['nullable', 'string', 'regex:/^[A-Za-z0-9 \-]{1,60}$/']`
    - `fonts.heading`: `['nullable', 'string', 'regex:/^[A-Za-z0-9 \-]{1,60}$/']`
    - `fonts.source`: `['nullable', Rule::in(['system', 'google'])]`
    - `fonts.size`: `['nullable', 'numeric', 'between:6,24']`
    - `palette`: `['nullable', 'array']`
    - `palette.primary`: `['nullable', 'regex:/^#[0-9a-fA-F]{6}$/']`
    - `palette.secondary`: `['nullable', 'regex:/^#[0-9a-fA-F]{6}$/']`
    - `palette.accent`: `['nullable', 'regex:/^#[0-9a-fA-F]{6}$/']`
    - `blocks`: `['required', 'array', 'max:60']`
    - `blocks.*.id`: `['required', 'string', 'max:64']`
    - `blocks.*.type`: `['required', 'string', Rule::in(BlockRegistry::types())]`
    - `blocks.*.props`: `['nullable', 'array']`
    - `blocks.*.style`: `['nullable', 'array']`
    - `blocks.*.visibility`: `['nullable', 'array']`
    - `custom_css`: `['nullable', 'string', 'max:20000']`
    - `is_default`: `['sometimes', 'boolean']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CustomFields\Http\Resources\PrintTemplateResource`
  - `id`: `$this->id`
  - `document_type`: `$this->document_type`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `language`: `$this->language`
  - `brand`: `$this->brand`
  - `product_line`: `$this->product_line`
  - `page_format`: `$this->page_format`
  - `orientation`: `$this->orientation`
  - `is_default`: `$this->is_default`
  - `is_system`: `$this->is_system`
  - `is_active`: `$this->is_active`
  - `version`: `$this->version`
  - `margins`: `(object) ($this->margins ?? [])`
  - `fonts`: `(object) ($this->fonts ?? [])`
  - `palette`: `(object) ($this->palette ?? [])`
  - `blocks`: `$full ? $this->blocks : null`
  - `custom_css`: `$full ? $this->custom_css : null`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/custom-fields/print-templates/{id}`

- **Route Name**: `custom-fields.print-templates.destroy`
- **Action**: `Modules\CustomFields\Http\Controllers\PrintTemplateController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:custom_fields`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('template_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/custom-fields/print-templates/{id}/default`

- **Route Name**: `custom-fields.print-templates.default`
- **Action**: `Modules\CustomFields\Http\Controllers\PrintTemplateController@setDefault`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:custom_fields`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CustomFields\Http\Resources\PrintTemplateResource`
  - `id`: `$this->id`
  - `document_type`: `$this->document_type`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `language`: `$this->language`
  - `brand`: `$this->brand`
  - `product_line`: `$this->product_line`
  - `page_format`: `$this->page_format`
  - `orientation`: `$this->orientation`
  - `is_default`: `$this->is_default`
  - `is_system`: `$this->is_system`
  - `is_active`: `$this->is_active`
  - `version`: `$this->version`
  - `margins`: `(object) ($this->margins ?? [])`
  - `fonts`: `(object) ($this->fonts ?? [])`
  - `palette`: `(object) ($this->palette ?? [])`
  - `blocks`: `$full ? $this->blocks : null`
  - `custom_css`: `$full ? $this->custom_css : null`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/custom-fields/print-templates/{id}/duplicate`

- **Route Name**: `custom-fields.print-templates.duplicate`
- **Action**: `Modules\CustomFields\Http\Controllers\PrintTemplateController@duplicate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:custom_fields`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 201, 401, 403, 404)
- **JsonResource**: `Modules\CustomFields\Http\Resources\PrintTemplateResource`
  - `id`: `$this->id`
  - `document_type`: `$this->document_type`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `language`: `$this->language`
  - `brand`: `$this->brand`
  - `product_line`: `$this->product_line`
  - `page_format`: `$this->page_format`
  - `orientation`: `$this->orientation`
  - `is_default`: `$this->is_default`
  - `is_system`: `$this->is_system`
  - `is_active`: `$this->is_active`
  - `version`: `$this->version`
  - `margins`: `(object) ($this->margins ?? [])`
  - `fonts`: `(object) ($this->fonts ?? [])`
  - `palette`: `(object) ($this->palette ?? [])`
  - `blocks`: `$full ? $this->blocks : null`
  - `custom_css`: `$full ? $this->custom_css : null`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/custom-fields/print-templates/{id}/export`

- **Route Name**: `custom-fields.print-templates.export`
- **Action**: `Modules\CustomFields\Http\Controllers\PrintTemplateController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:custom_fields`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `download`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($envelope, $this->message('template_exported'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->boolean('download'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/custom-fields/records/customer/{id}`

- **Route Name**: `custom-fields.records.customer.show`
- **Action**: `Modules\CustomFields\Http\Controllers\RecordController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($presenter->present($target, $record), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/custom-fields/records/customer/{id}`

- **Route Name**: `custom-fields.records.customer.update`
- **Action**: `Modules\CustomFields\Http\Controllers\RecordController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CustomFields\Http\Requests\SaveRecordCustomFieldsRequest`
  - **Regole**:
    - `custom_fields`: `['required', 'array']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($presenter->present($target, $record->refresh()), $this->message('record_saved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/custom-fields/records/delivery_note/{id}`

- **Route Name**: `custom-fields.records.delivery_note.show`
- **Action**: `Modules\CustomFields\Http\Controllers\RecordController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($presenter->present($target, $record), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/custom-fields/records/delivery_note/{id}`

- **Route Name**: `custom-fields.records.delivery_note.update`
- **Action**: `Modules\CustomFields\Http\Controllers\RecordController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CustomFields\Http\Requests\SaveRecordCustomFieldsRequest`
  - **Regole**:
    - `custom_fields`: `['required', 'array']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($presenter->present($target, $record->refresh()), $this->message('record_saved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/custom-fields/records/invoice/{id}`

- **Route Name**: `custom-fields.records.invoice.show`
- **Action**: `Modules\CustomFields\Http\Controllers\RecordController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($presenter->present($target, $record), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/custom-fields/records/invoice/{id}`

- **Route Name**: `custom-fields.records.invoice.update`
- **Action**: `Modules\CustomFields\Http\Controllers\RecordController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CustomFields\Http\Requests\SaveRecordCustomFieldsRequest`
  - **Regole**:
    - `custom_fields`: `['required', 'array']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($presenter->present($target, $record->refresh()), $this->message('record_saved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/custom-fields/records/product/{id}`

- **Route Name**: `custom-fields.records.product.show`
- **Action**: `Modules\CustomFields\Http\Controllers\RecordController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($presenter->present($target, $record), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/custom-fields/records/product/{id}`

- **Route Name**: `custom-fields.records.product.update`
- **Action**: `Modules\CustomFields\Http\Controllers\RecordController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CustomFields\Http\Requests\SaveRecordCustomFieldsRequest`
  - **Regole**:
    - `custom_fields`: `['required', 'array']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($presenter->present($target, $record->refresh()), $this->message('record_saved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/custom-fields/records/quote/{id}`

- **Route Name**: `custom-fields.records.quote.show`
- **Action**: `Modules\CustomFields\Http\Controllers\RecordController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($presenter->present($target, $record), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/custom-fields/records/quote/{id}`

- **Route Name**: `custom-fields.records.quote.update`
- **Action**: `Modules\CustomFields\Http\Controllers\RecordController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CustomFields\Http\Requests\SaveRecordCustomFieldsRequest`
  - **Regole**:
    - `custom_fields`: `['required', 'array']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($presenter->present($target, $record->refresh()), $this->message('record_saved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/custom-fields/references/{target}`

- **Route Name**: `custom-fields.references`
- **Action**: `Modules\CustomFields\Http\Controllers\DictionaryController@references`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:custom_fields`

#### Parametri di Route e Query String
- **Route Params**: `target`
- **Query/Input Estratti**:
  - `q` (default: `''`)
  - `limit` (default: `20`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($references->search($target, $term, (int) $request->query('limit', 20)), $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

