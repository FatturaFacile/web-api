# Modulo: PRINT DESIGNER

Totale endpoint: **18**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/print-templates` | `print-templates.index` | `Modules\PrintDesigner\Http\Controllers\PrintTemplateController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:print_designer` |
| `POST` | `/api/v1/print-templates` | `print-templates.store` | `Modules\PrintDesigner\Http\Controllers\PrintTemplateController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:print_designer` |
| `GET|HEAD` | `/api/v1/print-templates/binding-fields` | `print-templates.binding-fields` | `Modules\PrintDesigner\Http\Controllers\PrintTemplateController@bindingFields` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:print_designer` |
| `GET|HEAD` | `/api/v1/print-templates/documents/lookup` | `print-templates.documents.lookup` | `Modules\PrintDesigner\Http\Controllers\TemplatePreviewController@lookup` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:print_designer` |
| `GET|HEAD` | `/api/v1/print-templates/letterhead-profiles` | `print-templates.letterheads.index` | `Modules\PrintDesigner\Http\Controllers\LetterheadProfileController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:print_designer` |
| `POST` | `/api/v1/print-templates/letterhead-profiles` | `print-templates.letterheads.store` | `Modules\PrintDesigner\Http\Controllers\LetterheadProfileController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:print_designer` |
| `PUT` | `/api/v1/print-templates/letterhead-profiles/{id}` | `print-templates.letterheads.update` | `Modules\PrintDesigner\Http\Controllers\LetterheadProfileController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:print_designer` |
| `DELETE` | `/api/v1/print-templates/letterhead-profiles/{id}` | `print-templates.letterheads.destroy` | `Modules\PrintDesigner\Http\Controllers\LetterheadProfileController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:print_designer` |
| `POST` | `/api/v1/print-templates/validate` | `print-templates.validate` | `Modules\PrintDesigner\Http\Controllers\PrintTemplateController@validateDraft` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:print_designer` |
| `GET|HEAD` | `/api/v1/print-templates/{id}` | `print-templates.show` | `Modules\PrintDesigner\Http\Controllers\PrintTemplateController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:print_designer` |
| `PUT` | `/api/v1/print-templates/{id}` | `print-templates.update` | `Modules\PrintDesigner\Http\Controllers\PrintTemplateController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:print_designer` |
| `DELETE` | `/api/v1/print-templates/{id}` | `print-templates.destroy` | `Modules\PrintDesigner\Http\Controllers\PrintTemplateController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:print_designer` |
| `POST` | `/api/v1/print-templates/{id}/duplicate` | `print-templates.duplicate` | `Modules\PrintDesigner\Http\Controllers\PrintTemplateController@duplicate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:print_designer` |
| `POST` | `/api/v1/print-templates/{id}/preview` | `print-templates.preview` | `Modules\PrintDesigner\Http\Controllers\TemplatePreviewController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:print_designer` |
| `POST` | `/api/v1/print-templates/{id}/set-default` | `print-templates.set-default` | `Modules\PrintDesigner\Http\Controllers\PrintTemplateController@setDefault` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:print_designer` |
| `GET|HEAD` | `/api/v1/print-templates/{id}/versions` | `print-templates.versions.index` | `Modules\PrintDesigner\Http\Controllers\TemplateVersionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:print_designer` |
| `GET|HEAD` | `/api/v1/print-templates/{id}/versions/{versionNumber}` | `print-templates.versions.show` | `Modules\PrintDesigner\Http\Controllers\TemplateVersionController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:print_designer` |
| `POST` | `/api/v1/print-templates/{id}/versions/{versionNumber}/rollback` | `print-templates.versions.rollback` | `Modules\PrintDesigner\Http\Controllers\TemplateVersionController@rollback` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:print_designer` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/print-templates`

- **Route Name**: `print-templates.index`
- **Action**: `Modules\PrintDesigner\Http\Controllers\PrintTemplateController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:print_designer`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PrintDesigner\Http\Requests\TemplateFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `document_type`: `['nullable', Rule::enum(DocumentType::class)]`
    - `page_size`: `['nullable', Rule::enum(PageSize::class)]`
    - `search`: `['nullable', 'string', 'max:100']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\PrintDesigner\Http\Resources\TemplateSummaryResource`
  - `id`: `$this->id`
  - `name`: `$this->displayName()`
  - `description`: `$this->displayDescription()`
  - `document_type`: `$this->document_type->value`
  - `page_size`: `$this->page_size->value`
  - `custom_width_mm`: `$this->custom_width_mm === null ? null : (float) $this->custom_width_mm`
  - `custom_height_mm`: `$this->custom_height_mm === null ? null : (float) $this->custom_height_mm`
  - `orientation`: `$this->orientation->value`
  - `letterhead_profile_id`: `$this->letterhead_profile_id`
  - `is_default_for_tenant`: `$this->is_default_for_tenant`
  - `is_active`: `$this->is_active`
  - `is_system`: `$this->is_system || $this->tenant_id === null`
  - `version_number`: `$this->version_number`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/print-templates`

- **Route Name**: `print-templates.store`
- **Action**: `Modules\PrintDesigner\Http\Controllers\PrintTemplateController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:print_designer`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PrintDesigner\Http\Requests\SaveTemplateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:160']`
    - `description`: `['nullable', 'string', 'max:2000']`
    - `document_type`: `['required', Rule::enum(DocumentType::class)]`
    - `page_size`: `['required', Rule::enum(PageSize::class)]`
    - `custom_width_mm`: `['nullable', 'numeric', 'min:20', 'max:500', Rule::requiredIf(fn(): bool => $this->input('page_size') === PageSize::CUSTOM_LABEL->value)]`
    - `custom_height_mm`: `['nullable', 'numeric', 'min:20', 'max:1000', Rule::requiredIf(fn(): bool => $this->input('page_size') === PageSize::CUSTOM_LABEL->value)]`
    - `orientation`: `['sometimes', Rule::enum(Orientation::class)]`
    - `letterhead_profile_id`: `['nullable', 'uuid']`
    - `layout_schema_json`: `['required', 'array']`
    - `layout_schema_json.elements`: `['required', 'array', 'max:400']`
    - `css_print_styles`: `['nullable', 'string', 'max:20000']`
    - `is_default_for_tenant`: `['sometimes', 'boolean']`
    - `is_active`: `['sometimes', 'boolean']`
    - `change_summary`: `['nullable', 'string', 'max:255']`
    - `protected_zones`: `['sometimes', 'array', 'max:2']`
    - `protected_zones.*.zone_type`: `['required', Rule::enum(ZoneType::class)]`
    - `protected_zones.*.perforation_scissors_line_enabled`: `['sometimes', 'boolean']`
    - `protected_zones.*.enforced_font_family`: `['sometimes', Rule::in(['Liberation Sans', 'Arial', 'Helvetica'])]`
    - `protected_zones.*.is_locked`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **Inline Response**: `createdResponse($this->detail($template, $validation), $this->message('template_saved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/print-templates/binding-fields`

- **Route Name**: `print-templates.binding-fields`
- **Action**: `Modules\PrintDesigner\Http\Controllers\PrintTemplateController@bindingFields`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:print_designer`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PrintDesigner\Http\Requests\TemplateFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `document_type`: `['nullable', Rule::enum(DocumentType::class)]`
    - `page_size`: `['nullable', Rule::enum(PageSize::class)]`
    - `search`: `['nullable', 'string', 'max:100']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\PrintDesigner\Http\Resources\BindingFieldResource`
  - `id`: `$this->id`
  - `field_path`: `$this->field_path`
  - `path`: `$this->path()`
  - `category`: `$this->category`
  - `translation_key`: `$this->translation_key`
  - `data_type`: `$this->data_type->value`
  - `is_system`: `$this->is_system`
  - `calculation_formula`: `$this->calculation_formula`
  - `conditional_visibility_expression`: `$this->conditional_visibility_expression`
  - `localized_format_rule`: `$this->localized_format_rule`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/print-templates/documents/lookup`

- **Route Name**: `print-templates.documents.lookup`
- **Action**: `Modules\PrintDesigner\Http\Controllers\TemplatePreviewController@lookup`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:print_designer`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PrintDesigner\Http\Requests\TemplateFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `document_type`: `['nullable', Rule::enum(DocumentType::class)]`
    - `page_size`: `['nullable', Rule::enum(PageSize::class)]`
    - `search`: `['nullable', 'string', 'max:100']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($type === null ? [] : $lookup->lookup($type, $request->validated('search')), $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/print-templates/letterhead-profiles`

- **Route Name**: `print-templates.letterheads.index`
- **Action**: `Modules\PrintDesigner\Http\Controllers\LetterheadProfileController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:print_designer`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\PrintDesigner\Http\Resources\LetterheadProfileResource`
  - `id`: `$this->id`
  - `brand_name`: `$this->brand_name`
  - `logo_asset_path`: `$this->logo_asset_path`
  - `secondary_logo_path`: `$this->secondary_logo_path`
  - `header_html_json`: `$this->header_html_json`
  - `footer_html_json`: `$this->footer_html_json`
  - `primary_color_hex`: `$this->primary_color_hex`
  - `accent_color_hex`: `$this->accent_color_hex`
  - `iban_chf`: `$this->iban_chf`
  - `iban_eur`: `$this->iban_eur`
  - `qr_iban`: `$this->qr_iban`
  - `is_default`: `$this->is_default`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/print-templates/letterhead-profiles`

- **Route Name**: `print-templates.letterheads.store`
- **Action**: `Modules\PrintDesigner\Http\Controllers\LetterheadProfileController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:print_designer`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PrintDesigner\Http\Requests\LetterheadProfileRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `$normalised = [];
foreach (['iban_chf', 'iban_eur', 'qr_iban'] as $key) {
    if (is_string($this->input($key))) {
        $normalised[$key] = strtoupper((string) preg_replace('/\s+/', '', $this->input($key))) ?: null;
    }
}
$this->merge($normalised);`
  - **Regole**:
    - `brand_name`: `['required', 'string', 'max:120']`
    - `logo_asset_path`: `['nullable', 'string', 'max:255', 'regex:/^[A-Za-z0-9_\-\/.]+\.(png|jpe?g|gif|svg)$/i', 'not_regex:/\.\./']`
    - `secondary_logo_path`: `['nullable', 'string', 'max:255', 'regex:/^[A-Za-z0-9_\-\/.]+\.(png|jpe?g|gif|svg)$/i', 'not_regex:/\.\./']`
    - `header_html_json`: `['nullable', 'array']`
    - `footer_html_json`: `['nullable', 'array']`
    - `primary_color_hex`: `['nullable', 'regex:' . self::COLOR]`
    - `accent_color_hex`: `['nullable', 'regex:' . self::COLOR]`
    - `iban_chf`: `['nullable', 'string', 'regex:' . self::IBAN]`
    - `iban_eur`: `['nullable', 'string', 'regex:' . self::IBAN]`
    - `qr_iban`: `['nullable', 'string', 'regex:' . self::IBAN]`
    - `is_default`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\PrintDesigner\Http\Resources\LetterheadProfileResource`
  - `id`: `$this->id`
  - `brand_name`: `$this->brand_name`
  - `logo_asset_path`: `$this->logo_asset_path`
  - `secondary_logo_path`: `$this->secondary_logo_path`
  - `header_html_json`: `$this->header_html_json`
  - `footer_html_json`: `$this->footer_html_json`
  - `primary_color_hex`: `$this->primary_color_hex`
  - `accent_color_hex`: `$this->accent_color_hex`
  - `iban_chf`: `$this->iban_chf`
  - `iban_eur`: `$this->iban_eur`
  - `qr_iban`: `$this->qr_iban`
  - `is_default`: `$this->is_default`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/print-templates/letterhead-profiles/{id}`

- **Route Name**: `print-templates.letterheads.update`
- **Action**: `Modules\PrintDesigner\Http\Controllers\LetterheadProfileController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:print_designer`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PrintDesigner\Http\Requests\LetterheadProfileRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `$normalised = [];
foreach (['iban_chf', 'iban_eur', 'qr_iban'] as $key) {
    if (is_string($this->input($key))) {
        $normalised[$key] = strtoupper((string) preg_replace('/\s+/', '', $this->input($key))) ?: null;
    }
}
$this->merge($normalised);`
  - **Regole**:
    - `brand_name`: `['required', 'string', 'max:120']`
    - `logo_asset_path`: `['nullable', 'string', 'max:255', 'regex:/^[A-Za-z0-9_\-\/.]+\.(png|jpe?g|gif|svg)$/i', 'not_regex:/\.\./']`
    - `secondary_logo_path`: `['nullable', 'string', 'max:255', 'regex:/^[A-Za-z0-9_\-\/.]+\.(png|jpe?g|gif|svg)$/i', 'not_regex:/\.\./']`
    - `header_html_json`: `['nullable', 'array']`
    - `footer_html_json`: `['nullable', 'array']`
    - `primary_color_hex`: `['nullable', 'regex:' . self::COLOR]`
    - `accent_color_hex`: `['nullable', 'regex:' . self::COLOR]`
    - `iban_chf`: `['nullable', 'string', 'regex:' . self::IBAN]`
    - `iban_eur`: `['nullable', 'string', 'regex:' . self::IBAN]`
    - `qr_iban`: `['nullable', 'string', 'regex:' . self::IBAN]`
    - `is_default`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PrintDesigner\Http\Resources\LetterheadProfileResource`
  - `id`: `$this->id`
  - `brand_name`: `$this->brand_name`
  - `logo_asset_path`: `$this->logo_asset_path`
  - `secondary_logo_path`: `$this->secondary_logo_path`
  - `header_html_json`: `$this->header_html_json`
  - `footer_html_json`: `$this->footer_html_json`
  - `primary_color_hex`: `$this->primary_color_hex`
  - `accent_color_hex`: `$this->accent_color_hex`
  - `iban_chf`: `$this->iban_chf`
  - `iban_eur`: `$this->iban_eur`
  - `qr_iban`: `$this->qr_iban`
  - `is_default`: `$this->is_default`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/print-templates/letterhead-profiles/{id}`

- **Route Name**: `print-templates.letterheads.destroy`
- **Action**: `Modules\PrintDesigner\Http\Controllers\LetterheadProfileController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:print_designer`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('letterhead_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/print-templates/validate`

- **Route Name**: `print-templates.validate`
- **Action**: `Modules\PrintDesigner\Http\Controllers\PrintTemplateController@validateDraft`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:print_designer`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PrintDesigner\Http\Requests\SaveTemplateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:160']`
    - `description`: `['nullable', 'string', 'max:2000']`
    - `document_type`: `['required', Rule::enum(DocumentType::class)]`
    - `page_size`: `['required', Rule::enum(PageSize::class)]`
    - `custom_width_mm`: `['nullable', 'numeric', 'min:20', 'max:500', Rule::requiredIf(fn(): bool => $this->input('page_size') === PageSize::CUSTOM_LABEL->value)]`
    - `custom_height_mm`: `['nullable', 'numeric', 'min:20', 'max:1000', Rule::requiredIf(fn(): bool => $this->input('page_size') === PageSize::CUSTOM_LABEL->value)]`
    - `orientation`: `['sometimes', Rule::enum(Orientation::class)]`
    - `letterhead_profile_id`: `['nullable', 'uuid']`
    - `layout_schema_json`: `['required', 'array']`
    - `layout_schema_json.elements`: `['required', 'array', 'max:400']`
    - `css_print_styles`: `['nullable', 'string', 'max:20000']`
    - `is_default_for_tenant`: `['sometimes', 'boolean']`
    - `is_active`: `['sometimes', 'boolean']`
    - `change_summary`: `['nullable', 'string', 'max:255']`
    - `protected_zones`: `['sometimes', 'array', 'max:2']`
    - `protected_zones.*.zone_type`: `['required', Rule::enum(ZoneType::class)]`
    - `protected_zones.*.perforation_scissors_line_enabled`: `['sometimes', 'boolean']`
    - `protected_zones.*.enforced_font_family`: `['sometimes', Rule::in(['Liberation Sans', 'Arial', 'Helvetica'])]`
    - `protected_zones.*.is_locked`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['valid' => $result['valid'], 'violations' => array_map($localise, $result['violations']), 'warnings' => array_map($localise, $result['warnings']), 'compliance' => $result['compliance']], $this->message($result['valid'] ? 'layout_valid' : 'layout_invalid'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/print-templates/{id}`

- **Route Name**: `print-templates.show`
- **Action**: `Modules\PrintDesigner\Http\Controllers\PrintTemplateController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:print_designer`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->detail($result['template'], $validation, $result['binding_fields']), $this->message('shown'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/print-templates/{id}`

- **Route Name**: `print-templates.update`
- **Action**: `Modules\PrintDesigner\Http\Controllers\PrintTemplateController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:print_designer`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PrintDesigner\Http\Requests\SaveTemplateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:160']`
    - `description`: `['nullable', 'string', 'max:2000']`
    - `document_type`: `['required', Rule::enum(DocumentType::class)]`
    - `page_size`: `['required', Rule::enum(PageSize::class)]`
    - `custom_width_mm`: `['nullable', 'numeric', 'min:20', 'max:500', Rule::requiredIf(fn(): bool => $this->input('page_size') === PageSize::CUSTOM_LABEL->value)]`
    - `custom_height_mm`: `['nullable', 'numeric', 'min:20', 'max:1000', Rule::requiredIf(fn(): bool => $this->input('page_size') === PageSize::CUSTOM_LABEL->value)]`
    - `orientation`: `['sometimes', Rule::enum(Orientation::class)]`
    - `letterhead_profile_id`: `['nullable', 'uuid']`
    - `layout_schema_json`: `['required', 'array']`
    - `layout_schema_json.elements`: `['required', 'array', 'max:400']`
    - `css_print_styles`: `['nullable', 'string', 'max:20000']`
    - `is_default_for_tenant`: `['sometimes', 'boolean']`
    - `is_active`: `['sometimes', 'boolean']`
    - `change_summary`: `['nullable', 'string', 'max:255']`
    - `protected_zones`: `['sometimes', 'array', 'max:2']`
    - `protected_zones.*.zone_type`: `['required', Rule::enum(ZoneType::class)]`
    - `protected_zones.*.perforation_scissors_line_enabled`: `['sometimes', 'boolean']`
    - `protected_zones.*.enforced_font_family`: `['sometimes', Rule::in(['Liberation Sans', 'Arial', 'Helvetica'])]`
    - `protected_zones.*.is_locked`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->detail($template, $validation), $this->message('template_saved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/print-templates/{id}`

- **Route Name**: `print-templates.destroy`
- **Action**: `Modules\PrintDesigner\Http\Controllers\PrintTemplateController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:print_designer`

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

### `POST /api/v1/print-templates/{id}/duplicate`

- **Route Name**: `print-templates.duplicate`
- **Action**: `Modules\PrintDesigner\Http\Controllers\PrintTemplateController@duplicate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:print_designer`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 201, 401, 403, 404)
- **Inline Response**: `createdResponse($this->detail($copy, $validation), $this->message('template_saved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/print-templates/{id}/preview`

- **Route Name**: `print-templates.preview`
- **Action**: `Modules\PrintDesigner\Http\Controllers\TemplatePreviewController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:print_designer`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PrintDesigner\Http\Requests\PreviewTemplateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `document_id`: `['nullable', 'uuid']`
    - `language`: `['nullable', Rule::in(['it', 'de', 'fr', 'en'])]`
    - `format`: `['nullable', Rule::enum(OutputFormat::class)]`
    - `draft`: `['nullable', 'array']`
    - `draft.layout_schema_json`: `['sometimes', 'array']`
    - `draft.layout_schema_json.elements`: `['required_with:draft.layout_schema_json', 'array', 'max:400']`
    - `draft.css_print_styles`: `['sometimes', 'nullable', 'string', 'max:20000']`
    - `draft.page_size`: `['sometimes', Rule::enum(PageSize::class)]`
    - `draft.orientation`: `['sometimes', Rule::enum(Orientation::class)]`
    - `draft.custom_width_mm`: `['sometimes', 'nullable', 'numeric', 'min:20', 'max:500']`
    - `draft.custom_height_mm`: `['sometimes', 'nullable', 'numeric', 'min:20', 'max:1000']`
    - `draft.protected_zones`: `['sometimes', 'array', 'max:2']`
    - `draft.protected_zones.*.zone_type`: `['required', Rule::enum(ZoneType::class)]`
    - `draft.protected_zones.*.perforation_scissors_line_enabled`: `['sometimes', 'boolean']`
    - `draft.protected_zones.*.enforced_font_family`: `['sometimes', Rule::in(['Liberation Sans', 'Arial', 'Helvetica'])]`
    - `draft.protected_zones.*.is_locked`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(['format' => $output->format->value, 'mime_type' => $output->format->mimeType(), 'filename' => $output->filename, 'language' => $output->language, 'encoding' => $output->format->isBinary() ? 'base64' : 'text', 'content' => $output->format->isBinary() ? base64_encode($output->content) : $output->content, 'page_count' => $output->pageCount, 'xml_embedded' => $output->xmlEmbedded, 'formats' => $output->formats], $this->message('previewed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/print-templates/{id}/set-default`

- **Route Name**: `print-templates.set-default`
- **Action**: `Modules\PrintDesigner\Http\Controllers\PrintTemplateController@setDefault`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:print_designer`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->detail($lifecycle->setDefault($template), $validation), $this->message('default_set'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/print-templates/{id}/versions`

- **Route Name**: `print-templates.versions.index`
- **Action**: `Modules\PrintDesigner\Http\Controllers\TemplateVersionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:print_designer`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PrintDesigner\Http\Resources\VersionResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/print-templates/{id}/versions/{versionNumber}`

- **Route Name**: `print-templates.versions.show`
- **Action**: `Modules\PrintDesigner\Http\Controllers\TemplateVersionController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:print_designer`

#### Parametri di Route e Query String
- **Route Params**: `id`, `versionNumber`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PrintDesigner\Http\Resources\VersionResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/print-templates/{id}/versions/{versionNumber}/rollback`

- **Route Name**: `print-templates.versions.rollback`
- **Action**: `Modules\PrintDesigner\Http\Controllers\TemplateVersionController@rollback`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:print_designer`

#### Parametri di Route e Query String
- **Route Params**: `id`, `versionNumber`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PrintDesigner\Http\Requests\RollbackTemplateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `change_summary`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PrintDesigner\Http\Resources\TemplateDetailResource`
  - `__raw__`: `$detail`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

