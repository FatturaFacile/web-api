# Print Engine & Visual Document Designer — API contract (Mod 142 / Issue #388)

Module `modules/111_PrintDesigner` (`Modules\PrintDesigner`). Base path `/api/v1/print-templates`, middleware
`api, auth:sanctum, tenant, locale, module.access:print_designer`. Responses use the `{success, message, data, meta}` envelope; errors are
RFC 7807 problems. A layout that breaks a compliance rule answers **422** with a problem that carries `code: "layout_not_compliant"` and
`violations: Violation[]`.

Languages: `it`, `de`, `fr`, `en`. Every UI text comes from the seeded dictionary (`PRINTD.*` keys, `Database\Seeders\Translations`).

## Enumerations (string values)

| Enum | Values |
| --- | --- |
| `document_type` | `invoice`, `quote`, `delivery_note_ddt`, `dunning_letter`, `payslip`, `zpl_label`, `funeral_poster` |
| `page_size` | `a4` (210×297 mm), `a5` (148×210), `thermal_80mm` (80 mm wide, `custom_height_mm` or 297), `custom_label` (`custom_width_mm` × `custom_height_mm`) |
| `orientation` | `portrait`, `landscape` |
| `zone_type` | `swiss_qr_bill_bottom_105mm`, `italian_fattura_pa_courtesy_footer` |
| `data_type` | `string`, `currency`, `date`, `number`, `qr_code`, `barcode`, `image`, `html_rich_text`, `boolean` |
| `output_format` | `pdf`, `zpl`, `escpos` |

Dictionary keys of enumeration values: `PRINTD.DOCTYPE.<value>`, `PRINTD.PAGESIZE.<value>`, `PRINTD.ORIENTATION.<value>`, `PRINTD.ZONE.<value>`,
`PRINTD.DATATYPE.<value>`, `PRINTD.FORMAT.<value>`, binding categories `PRINTD.CAT.<category>` (`header`, `customer`, `company`, `lines`, `vat`, `totals`,
`transport`, `payment`, `legal`, `page`, `label`, `payslip`, `captions`, `calculated`), binding fields `PRINTD.FIELD.<Path with dots replaced by underscores>` (see `translation_key` of each
binding field), violations `PRINTD.VIOLATION.<code>` (params in `{name}` form), API errors `PRINTD.ERR.<code>`, table column captions `PRINTD.COL.<name>`, element types `PRINTD.ELEMENT.<type>`.

`{{Caption.*}}` bindings (category `captions`) print a caption in the language of the **recipient** (`{{Caption.Total}}`, `{{Caption.Invoice}}`, ...): the system templates use them instead of fixed
texts. System templates (`is_system`, no tenant) are read-only: `PUT`/`DELETE`/`set-default` answer 403 `system_template_read_only`; duplicate them to change them. Their `name` and
`description` are translated in the language of the operator.

## Layout schema (`layout_schema_json`)

```jsonc
{
  "schema_version": 1,
  "elements": [
    {
      "id": "e-1",                       // unique string
      "type": "text|rich_text|field|table|image|barcode|qr_code|container|divider|page_number|swiss_qr_bill|signature_box|legal_footer",
      "x": 12.0, "y": 20.0, "width": 80.0, "height": 8.0,   // millimetres, origin top-left of the page
      "z_index": 1,
      "region": "header|body|footer",    // default body; header/footer repeat on every page
      "repeat": "first|all|last",        // default first (header/footer: all)
      "flow": "fixed|after_table",       // after_table: keeps its offset below the table bottom and follows the table across pages
      "visible_if": "Document.Currency == 'EUR'",  // optional expression
      "content": "Invoice {{Document.Number}}",    // text / rich_text (HTML subset) with {{bindings}}
      "binding": "Document.Customer.VatNumber",    // field: a binding path
      "format": { "type": "currency|date|number|text", "decimals": 2, "rule": { } },
      "style": { "font_family": "Arial", "font_size_pt": 10, "font_weight": "normal|bold", "font_style": "normal|italic", "text_align": "left|center|right|justify", "line_height": 1.2, "color": "#000000", "background": null, "border_width_mm": 0, "border_color": "#000000" },
      "image": { "source": "letterhead_logo|letterhead_secondary_logo|url", "url": null, "fit": "contain|cover" },
      "barcode": { "symbology": "code128|ean13|qr", "value": "{{Document.Number}}" },
      "table": {
        "source": "Lines|VatRows",
        "columns": [ { "key": "Line.Description", "label_key": "PRINTD.COL.description", "width": 90, "align": "left", "format": { "type": "text" } } ],
        "repeat_header": true, "carry_forward": true, "row_height": 6, "header_height": 7, "carry_forward_height": 6
      },
      "children": [ /* container: elements, coordinates relative to the container */ ],
      "divider": { "orientation": "horizontal|vertical" },
      "role": "carrier|driver|recipient",           // signature_box
      "qr_bill": {                                  // swiss_qr_bill
        "perforation_scissors_line": true,
        "font_family": "Liberation Sans",
        "title_pt": 11, "receipt_heading_pt": 6, "receipt_value_pt": 8, "payment_heading_pt": 8, "payment_value_pt": 10,
        "receipt": { "width": 62, "height": 105 }, "payment": { "width": 148, "height": 105 },
        "qr": { "size": 46, "cross": 7 },
        "reference_type": "QRR|SCOR|NON",
        "fields": ["account", "reference", "additional_information", "payable_by", "currency", "amount"]
      }
    }
  ]
}
```

## Endpoints

| Method + path | Body / query | `data` |
| --- | --- | --- |
| `GET /` | `document_type`, `page_size`, `search`, `page`, `per_page` | `TemplateSummary[]` + `meta {current_page, per_page, total, last_page}` |
| `POST /` | `TemplateWrite` | `TemplateDetail` (201) |
| `GET /{id}` | – | `TemplateDetail` |
| `PUT /{id}` | `TemplateWrite` | `TemplateDetail` (new `version_number`) |
| `DELETE /{id}` | – | `null` |
| `POST /{id}/set-default` | – | `TemplateDetail` (atomic: one default per tenant + document type) |
| `POST /{id}/duplicate` | – | `TemplateDetail` (201; copies a tenant or system template into the tenant, never the default) |
| `POST /validate` | `TemplateWrite` (nothing is stored) | `{ valid, violations, warnings, compliance }` |
| `GET /binding-fields` | `document_type?` | `BindingCategory[]` (tree) |
| `GET /{id}/versions` | – | `VersionSummary[]` |
| `GET /{id}/versions/{versionNumber}` | – | `VersionDetail` (with `layout_schema_json`) |
| `POST /{id}/versions/{versionNumber}/rollback` | `{ change_summary? }` | `TemplateDetail` (restored content as a **new** version) |
| `POST /{id}/preview` | `PreviewRequest` | `PreviewResult` |
| `GET /documents/lookup` | `document_type`, `search?` | `{ id, number, label, language }[]` (invoice and delivery note only) |
| `GET /letterhead-profiles` | – | `LetterheadProfile[]` |
| `POST /letterhead-profiles` | `LetterheadProfileWrite` | `LetterheadProfile` (201) |
| `PUT /letterhead-profiles/{id}` | `LetterheadProfileWrite` | `LetterheadProfile` |
| `DELETE /letterhead-profiles/{id}` | – | `null` |

### Shapes

`TemplateWrite`: `name` (≤160), `description?`, `document_type`, `page_size`, `custom_width_mm?`, `custom_height_mm?` (required for `custom_label`),
`orientation`, `letterhead_profile_id?`, `layout_schema_json` (object), `css_print_styles?` (string), `is_default_for_tenant?`, `is_active?`,
`change_summary?`, `protected_zones?: { zone_type, perforation_scissors_line_enabled?, enforced_font_family?, is_locked? }[]`.

`TemplateSummary`: `id, name, description, document_type, page_size, custom_width_mm, custom_height_mm, orientation, letterhead_profile_id,
is_default_for_tenant, is_active, is_system, version_number, updated_at`.

`TemplateDetail`: summary fields + `layout_schema_json, css_print_styles, created_by, updated_by, created_at, compliance { six_certified, fattura_pa_compliant },
protected_zones: ProtectedZone[], versions: VersionSummary[]`.

`ProtectedZone`: `id, zone_type, locked_dimensions_mm { width, height, anchor }, enforced_font_family, perforation_scissors_line_enabled, is_locked`
(`swiss_qr_bill_bottom_105mm` → `{210, 105, "bottom_last_page"}`; `italian_fattura_pa_courtesy_footer` → `{210, 20, "bottom_every_page"}`).

`VersionSummary`: `id, version_number, change_summary, created_by, created_at, diff { added, removed, changed }` (element counts against the previous version).

`Violation`: `code, severity ("error"|"warning"), message_key ("PRINTD.VIOLATION.<code>"), message (localised for the operator), params {}, element_id?, zone?,
x?, y?, width?, height?, bottom?, limit?` (all millimetres).

`PreviewRequest`: `document_id?` (real invoice / delivery note id; sample data when omitted), `language?` (`it|de|fr|en`, overrides the recipient language),
`format?` (`pdf|zpl|escpos`, default pdf, `zpl` for `zpl_label`), `draft?: TemplateWrite subset` (unsaved layout rendered instead of the stored one).

`PreviewResult`: `format, mime_type, filename, language, encoding ("base64"|"text"), content, page_count, formats { currency, date, number }`.

`LetterheadProfile(Write)`: `brand_name, logo_asset_path?, secondary_logo_path?, header_html_json?, footer_html_json?, primary_color_hex?, accent_color_hex?,
iban_chf?, iban_eur?, qr_iban?, is_default?`.

`BindingCategory`: `{ key, translation_key, children: BindingField[] }`; `BindingField`: `{ id, field_path ("{{Document.Number}}"), path ("Document.Number"),
category, translation_key, data_type, is_system, calculation_formula, conditional_visibility_expression, localized_format_rule }`.
