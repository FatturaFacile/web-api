# Self-billing API (Supplier Portal, pillar D)

Fatturazione per conto del fornitore (Italy, FatturaPA TD01 / TD20 with `SoggettoEmittente = CC`) and Gutschriftsverfahren
(Switzerland, credit document). The company issues documents on behalf of contracted suppliers under a prior formal
agreement.

- Module: `modules/44_SupplierPortal`, namespace `Modules\SupplierPortal\SelfBilling`, tables `sp_self_billing_*`.
- Routes: `modules/44_SupplierPortal/routes/self_billing.php`.
- Translations for the frontend: `SELF_BILLING.*` (served by the translation API, no JSON i18n).
- Backend messages and document wording: `lang/{it,de,fr,en}/self_billing.php`.

## 1. Conventions

### 1.1 Authentication

| Side | Prefix | Auth |
|---|---|---|
| Internal (buyer staff) | `/api/v1/supplier-portal/self-billing` | Bearer token (Sanctum), `X-Tenant-Id` header. Middleware `module.access:supplier_portal`: `GET` needs read access, every other verb write access (roles owner, admin, accountant, purchasing, procurement_manager and read-only roles for GET). |
| Supplier (portal) | `/api/v1/supplier-self-service/self-billing` | Same authentication as the rest of the supplier portal (middleware `AuthenticateSupplierPortal`): `X-Supplier-Token` header (personal token of the invitation mail) or the bearer session of a passwordless portal login. Tenant and supplier come from the token/session, never from the request. Throttled 60/min. |

Missing/invalid supplier token: `401` problem details. Missing role: `403`. Record of another company or of another supplier: `404`.

### 1.2 Extra permissions (policy `SelfBillingPolicy`)

| Ability | Who | Used by |
|---|---|---|
| read / write | any module member (`module.access`) | list, show, create, update, delete (draft), submit, record acceptance, preview, create run, generate, regenerate, sources, history, downloads |
| approve | owner, admin, accountant, procurement_manager or member permission `supplier_portal.self_billing_approve` (`supplier_portal.*`, `*`). Never the user who created or submitted the agreement (maker-checker) | `approve`, `reject` an agreement |
| govern | same roles/permissions as approve, no maker-checker | `suspend`, `resume`, `terminate` |
| issue | owner, admin, accountant or `supplier_portal.self_billing_issue` | `issue`, `cancel`, `sdi-outcome` of a run |

The maker-checker rule is enforced twice: by the policy (`403`) and by the service (`422`, message `maker_checker`).

### 1.3 Envelope and errors

- Resources are returned as `{ "data": ... }`; lists are paginated Laravel resource collections (`data`, `links`, `meta`) honouring `per_page` (1-100, default 25), except the history, sources and portal lists (plain `data` array).
- Business rule violation: HTTP `422`, RFC 7807 `{ "title": "Business Rule Violation", "detail": "<localised message>", "status": 422 }`. The `detail` is already translated in the locale of the request (`lang/*/self_billing.php` `errors.*`); there is no separate error code field. The frontend keys `SELF_BILLING.ERROR.*` are for client-side fallbacks only.
- Validation: HTTP `422` Laravel validation body `{ "message": ..., "errors": { "field": ["..."] } }`.
- Amounts are exact decimal strings (`"123.45"`), quantities have 4 decimals, rates 2 decimals. Dates are `YYYY-MM-DD`, timestamps ISO 8601.

### 1.4 Enums

| Name | Values |
|---|---|
| `fiscal_regime` | `IT`, `CH` |
| `document_type` (IT only) | `TD01`, `TD20` (`null` for CH) |
| `source_type` | `RECEIPTS` (approved goods receipts), `SAL` (certified work progress statements) |
| `frequency` | `MANUAL`, `WEEKLY`, `MONTHLY`, `QUARTERLY` |
| agreement `status` | `DRAFT`, `PENDING_APPROVAL`, `ACTIVE`, `SUSPENDED`, `EXPIRED`, `TERMINATED` |
| run `status` | `DRAFT`, `GENERATED`, `ISSUED`, `CANCELLED` |
| run `trigger` | `MANUAL`, `SCHEDULED` |
| `sdi.status` | `SENT`, `DELIVERED`, `ACCEPTED`, `REJECTED`, `FAILED` (null for CH and before issue) |
| `acceptance.source` | `MANUAL` (signed document), `PORTAL` (electronic) |
| history `actor_type` | `USER`, `SUPPLIER`, `SYSTEM` |
| `document_language` | `it`, `de`, `fr`, `en` |
| source kind (`source_kind` on lines) | `RECEIPT_LINE`, `SAL_CERTIFICATION` |

### 1.5 State machines

Agreement: `DRAFT -> PENDING_APPROVAL -> ACTIVE <-> SUSPENDED`, `PENDING_APPROVAL -> DRAFT` (reject), `ACTIVE/SUSPENDED -> EXPIRED` (system, validity ended), `ACTIVE/SUSPENDED -> TERMINATED`. EXPIRED and TERMINATED are final. Only ACTIVE agreements inside their validity can bill. Approval needs the supplier acceptance on file.

Run: `DRAFT` (sources claimed, no number) `-> GENERATED` (numbered, files stored) `-> ISSUED`; `DRAFT/GENERATED/ISSUED -> CANCELLED` under the cancel rules. `regenerate` rebuilds a GENERATED run under the same number.

Cancel rules:
- DRAFT / GENERATED: always allowed. The sources are released. The number goes back to the series only if it was the last one handed out (then `document_number` becomes `null`); otherwise the cancelled run keeps it as a voided document.
- Italy, ISSUED with `sdi.status` in `SENT`, `DELIVERED`, `ACCEPTED`: **refused** (`422`, `cancel_after_sdi`): only a credit note can correct it (not issued by this procedure).
- Italy, ISSUED with `sdi.status = REJECTED`: allowed, number and sources are released.
- Switzerland, ISSUED: allowed (the supplier no longer sees the document); the number stays used (voided).

## 2. Internal endpoints

All paths below are relative to `/api/v1/supplier-portal/self-billing`.

### 2.1 Agreements

#### `GET /agreements`
Query: `status`, `supplier_id`, `fiscal_regime`, `per_page`. Response: paginated `AgreementResource`.

`AgreementResource`:
```json
{
  "id": "uuid", "agreement_number": "SBA-1A2B3C4D5E", "supplier_id": "uuid", "supplier_name": "Fornitore Bianchi Srl",
  "status": "ACTIVE", "fiscal_regime": "IT", "document_type": "TD01", "source_type": "RECEIPTS", "frequency": "MONTHLY",
  "effective_from": "2028-01-01", "effective_to": null,
  "series": { "prefix": "AF", "next_number": 3, "year": 2028, "yearly_reset": true, "padding": 4 },
  "currency": "EUR", "document_language": null, "supplier_fiscal_regime": null,
  "default_vat_rate": "22.00", "default_vat_nature": "N2.2", "vat_legal_reference": null,
  "payment_terms_days": 30, "payment_terms_code": null,
  "acceptance": { "is_accepted": true, "source": "MANUAL", "signed_on": "2028-02-20", "reference": "PEC-2028-02-20", "has_document": true,
                  "accepted_at": null, "accepted_ip": null, "accepted_by": null },
  "created_by": "uuid", "submitted_by": "uuid|null", "submitted_at": "iso|null", "decided_by": "uuid|null", "decided_at": "iso|null",
  "status_reason": "text|null", "last_period_to": "date|null", "next_run_on": "date|null", "last_run_at": "iso|null",
  "notes": "text|null", "created_at": "iso", "updated_at": "iso"
}
```
`supplier_name` is present when the supplier is loaded (always on show/store/update/actions and the list).

#### `POST /agreements` (201) / `PUT /agreements/{id}` (draft only, full replace)
Request (`SbAgreementRequest`):
```json
{
  "supplier_id": "uuid (supplier of the active company)",
  "agreement_number": "optional, unique per company, max 40; generated when omitted",
  "fiscal_regime": "IT|CH",
  "document_type": "TD01|TD20 (required for IT, forbidden for CH)",
  "source_type": "RECEIPTS|SAL",
  "frequency": "MANUAL|WEEKLY|MONTHLY|QUARTERLY",
  "effective_from": "YYYY-MM-DD", "effective_to": "YYYY-MM-DD|null (>= effective_from)",
  "series_prefix": "1-8 letters/digits, unique per company",
  "series_start_number": "optional integer 1..999999 (first number of the series)",
  "series_yearly_reset": "boolean, default true", "series_padding": "1..6, default 4",
  "currency": "3 letters (the currency of the sources billed)",
  "document_language": "it|de|fr|en|null (null: language of the supplier, else it for IT / de for CH)",
  "supplier_fiscal_regime": "FatturaPA RFxx of the supplier, default RF01",
  "default_vat_rate": "0..100, required for SAL", "default_vat_nature": "FatturaPA nature (N1..N7.x) used for zero-rate lines",
  "vat_legal_reference": "max 200, printed as RiferimentoNormativo of zero-rate lines (overrides the standard text)",
  "payment_terms_days": "0..365, default 30", "payment_terms_code": "max 30", "notes": "max 2000"
}
```
Rules: no two PENDING_APPROVAL/ACTIVE/SUSPENDED agreements of the same supplier and source type may overlap in time (`422`, `agreement_overlap`). Numbering format: `{prefix}{YYYY}/{NNNN}` with yearly reset, `{prefix}/{NNNN}` without; at most 20 characters.

#### `GET /agreements/{id}`, `DELETE /agreements/{id}` (204, draft without runs)

#### Workflow actions (all `POST`, response `{ "data": AgreementResource }`)
| Path | Body | From -> to | Notes |
|---|---|---|---|
| `/agreements/{id}/submit` | none | DRAFT -> PENDING_APPROVAL | stores `submitted_by` |
| `/agreements/{id}/approve` | none | PENDING_APPROVAL -> ACTIVE | maker-checker; `422 acceptance_required` without acceptance; sets `next_run_on` for recurring agreements |
| `/agreements/{id}/reject` | `{ "reason": "required" }` | PENDING_APPROVAL -> DRAFT | maker-checker; reason in `status_reason` |
| `/agreements/{id}/suspend` | `{ "reason": "required" }` | ACTIVE -> SUSPENDED | |
| `/agreements/{id}/resume` | none | SUSPENDED -> ACTIVE | refused outside validity |
| `/agreements/{id}/terminate` | `{ "reason": "required" }` | ACTIVE/SUSPENDED -> TERMINATED | |

#### `POST /agreements/{id}/acceptance` (multipart, DRAFT or PENDING_APPROVAL)
Fields: `signed_on` (date, not in the future, required), `reference` (max 100, required), `document` (pdf/jpg/png, optional, max 10 MB). Response: `AgreementResource` (`acceptance.source = MANUAL`).

#### `GET /agreements/{id}/acceptance-document`
Downloads the attached signed document. `404` when none.

#### `GET /agreements/{id}/history`
`{ "data": [EventResource] }`, oldest first.

`EventResource`: `{ "id", "event", "from_status", "to_status", "actor_id", "actor_type", "ip", "payload": {...}|null, "created_at" }`.
Agreement events: `agreement_created`, `agreement_updated`, `agreement_deleted`, `agreement_submitted`, `agreement_approved`, `agreement_rejected`, `agreement_suspended`, `agreement_resumed`, `agreement_terminated`, `agreement_expired`, `acceptance_recorded`, `acceptance_electronic`. Run events: `run_created`, `run_generated`, `run_regenerated`, `run_issued`, `run_cancelled`, `sdi_failed`, `sdi_delivered`, `sdi_accepted`, `sdi_rejected`. Label key: `SELF_BILLING.EVENT.<EVENT_UPPERCASE>`.

### 2.2 Unbilled sources

#### `GET /sources?agreement_id=...|supplier_id=...&from=YYYY-MM-DD&to=YYYY-MM-DD`
One of `agreement_id` / `supplier_id` is required; only ACTIVE agreements are listed.
```json
{ "data": [ {
  "agreement_id": "uuid", "agreement_number": "SBA-...", "supplier_id": "uuid", "source_type": "RECEIPTS", "currency": "EUR",
  "items": [ {
    "kind": "RECEIPT_LINE", "source_id": "uuid", "header_id": "uuid (receipt / subcontract)", "reference": "GRN-0001",
    "description": "Steel profile", "quantity": "10.0000", "uom": "PCS", "unit_price": "12.5000", "net_amount": "125.00",
    "vat_rate": "22.00", "vat_nature": null, "performance_date": "2028-03-10", "currency": "EUR" } ]
} ] }
```
Receipts count when the receipt needs no inspection or the inspection is `passed`/`conditional`, the order belongs to the supplier and has the agreement currency; billable quantity = released quantity (inspected) or accepted minus returned, at the order line price and VAT rate. SAL items are the certifications of the subcontractor whose contact is the supplier (active or completed subcontracts), quantity 1, VAT rate/nature of the agreement. `source_id` values are what `source_ids` of a run takes.

### 2.3 Runs

`RunResource`:
```json
{
  "id": "uuid", "agreement_id": "uuid", "agreement_number": "...", "supplier_id": "uuid", "supplier_name": "...",
  "status": "GENERATED", "trigger": "MANUAL", "fiscal_regime": "IT", "document_type": "TD01", "source_type": "RECEIPTS",
  "period_from": "2028-03-01", "period_to": "2028-03-31", "currency": "EUR", "document_language": "it",
  "document_number": "AF2028/0001", "document_date": "2028-03-15", "line_count": 4,
  "total_net": "290.00", "total_tax": "52.00", "total_gross": "342.00",
  "vat_breakdown": [ { "rate": "22.00", "nature": null, "legal_reference": null, "taxable": "225.00", "tax": "49.50" } ],
  "payment_reference": "string|null", "payment_due_date": "2028-04-14",
  "artifacts": { "has_xml": true, "has_pdf": true, "xml_sha256": "...", "pdf_sha256": "...", "generation_count": 1 },
  "sdi": { "file_name": "IT12345678903_00001.xml", "identifier": "string|null", "status": "SENT|null", "sent_at": "iso|null", "outcome_at": "iso|null", "error": "text|null" },
  "created_by": "uuid", "generated_at": "iso|null", "generated_by": "uuid|null", "issued_at": "iso|null", "issued_by": "uuid|null",
  "cancelled_at": "iso|null", "cancelled_by": "uuid|null", "cancel_reason": "text|null", "created_at": "iso",
  "lines": [ { "line_number": 1, "source_kind": "RECEIPT_LINE", "source_id": "uuid", "source_reference": "GRN-0001", "description": "...",
               "quantity": "10.0000", "uom": "PCS", "unit_price": "12.5000", "net_amount": "125.00", "vat_rate": "22.00", "vat_nature": null,
               "performance_date": "2028-03-10" } ]
}
```
`sdi` is `null` for Switzerland. `lines` only on show and on the run actions. `vat_breakdown` is sorted by rate; a zero-rate group carries its `nature` (and `legal_reference` when the agreement states one).

#### `GET /runs`
Query: `status`, `agreement_id`, `supplier_id`, `per_page`. Paginated, no `lines`.

#### `POST /runs/preview` (dry run, 200)
Request (`SbRunRequest`): `{ "agreement_id": "uuid", "period_from": "date", "period_to": "date (>= period_from)", "source_ids": ["uuid", ...]? }`.
Response: `{ "data": { "agreement_id", "supplier_id", "period_from", "period_to", "currency", "line_count", "items": [ source item as in 2.2 ], "total_net", "total_tax", "total_gross", "vat_breakdown": [...] } }`. Writes nothing, claims nothing. Errors: no billable sources, agreement not active / outside validity, VAT nature missing (IT), VAT rate not configured (CH), period longer than 400 days.

#### `POST /runs` (201)
Same body as preview plus `"generate": true|false`. Creates a DRAFT run: the sources are claimed (a source can be billed once; a unique link per source also stops concurrent runs, `422 source_already_billed`), lines and totals are fixed. With `generate: true` the run is numbered and its files stored in the same call (status `GENERATED`). Supplier country must match the regime (`supplier_country_mismatch`).

#### `GET /runs/{id}`, `GET /runs/{id}/history`

#### `POST /runs/{id}/generate` (DRAFT -> GENERATED), `POST /runs/{id}/regenerate` (GENERATED -> GENERATED)
No body. Numbering is race-safe (named lock + row lock on the agreement), progressive, yearly reset, one number per run (regenerating or generating after a failure never consumes another). The document date is the generation day; `payment_due_date = date + payment_terms_days`.
- IT: FatturaPA XML (schema v1.2.3 FPR12, validated against the official XSD before it is stored), SDI file name `IT<vat>_<progressive>.xml` reserved at first generation.
- CH: structured document (JSON + XML) and PDF with the statutory wording in the supplier language.
- Both: courtesy PDF and structured JSON.

#### `POST /runs/{id}/issue` (GENERATED -> ISSUED, role: issue)
- IT: the XML is handed to the SDI channel of the company (`SdiProvider`). If the channel refuses it, the run stays `GENERATED`, `sdi.status = FAILED`, `sdi.error` holds the reason and the call returns `422` (`sdi_transmission_failed`); call again to retry. On success `sdi.status = SENT`, `sdi.identifier` is the provider id.
- CH: nothing is sent; the document becomes visible and downloadable for the supplier.
- Requires the agreement to be ACTIVE (or EXPIRED, for a document generated while valid).
- Fires the `SelfBillingRunIssued` event. The Italian purchase invoice itself reaches accounts payable through the normal SDI inbound flow (the company is the CessionarioCommittente).

#### `POST /runs/{id}/cancel` body `{ "reason": "required" }` (role: issue). See cancel rules in 1.5.

#### `POST /runs/{id}/sdi-outcome` (role: issue, ISSUED Italian runs)
Body `{ "outcome": "DELIVERED|ACCEPTED|REJECTED", "message": "required for REJECTED" }`. Records the answer of SDI (RC / NS). A REJECTED run can then be cancelled and billed again.

#### `GET /runs/{id}/download/{format}` (`xml` | `pdf` | `json`)
`xml`: FatturaPA (IT) or structured credit document (CH, root `SelfBillingDocument`); `pdf`; `json`: structured document. Attachment, `X-Content-Type-Options: nosniff`.

Structured document (also stored as `json`):
```json
{
  "document_kind": "SELF_BILLING_INVOICE|SELF_BILLING_CREDIT_NOTE",
  "procedure": "FATTURAZIONE_PER_CONTO_DEL_FORNITORE|GUTSCHRIFTSVERFAHREN",
  "fiscal_regime": "IT|CH", "document_type": "TD01|TD20|null", "number": "AF2028/0001", "date": "2028-03-15",
  "currency": "CHF", "language": "de", "period": { "from": "...", "to": "..." }, "performance_date": "2028-03-10",
  "agreement": { "number": "SBA-...", "signed_on": "2027-12-15" },
  "legal": { "article": "27 (CH only)", "statement": "statutory sentence in the document language" },
  "supplier": { "name", "vat_number", "fiscal_code", "uid", "street", "postal_code", "city", "province", "country", "iban", "qr_iban", "email" },
  "issuer": { "same fields, the company" },
  "lines": [ { "line_number", "reference", "description", "performance_date", "quantity", "uom", "unit_price", "net_amount", "vat_rate", "vat_nature" } ],
  "vat_breakdown": [ { "rate", "nature", "legal_reference", "taxable", "tax" } ],
  "totals": { "net": "350.00", "tax": "15.20", "gross": "365.20" },
  "payment": { "reference_type": "QRR|SCOR|null", "reference": "string|null", "iban": "...", "qr_iban": "...", "due_date": "2028-04-14" }
}
```
Swiss payment reference: QR reference (27 digits, modulo 10) when the supplier has a QR-IBAN, ISO 11649 creditor reference (`RF..`) when it has an IBAN, none otherwise. Swiss VAT rates must be among the configured ones (statutory rates in force on the date from the Swiss VAT catalogue plus the active tax codes of the company); another rate is refused with `vat_rate_not_configured`. The article printed (`legal.article`) comes from `config('self_billing.ch.legal_article')` (default `27`), the sentence from `lang/*/self_billing.php` `document.ch_statement`.

## 3. Supplier endpoints (`/api/v1/supplier-self-service/self-billing`, header `X-Supplier-Token`)

| Method | Path | Response |
|---|---|---|
| GET | `/agreements` | `{ "data": [PortalAgreement] }` own agreements, never DRAFT |
| GET | `/agreements/{id}` | `{ "data": PortalAgreement }` |
| POST | `/agreements/{id}/accept` body `{ "accepted": true }` | `{ "data": PortalAgreement }`; stores timestamp, IP, user agent and the portal access id; once only (`422 already_accepted`); allowed in `PENDING_APPROVAL`, `ACTIVE`, `SUSPENDED` |
| GET | `/documents` | `{ "data": [PortalRun] }` own ISSUED documents, newest first (max 200) |
| GET | `/documents/{id}` | `{ "data": PortalRun }` with `lines` |
| GET | `/documents/{id}/download/{format}` (`xml` or `pdf`) | file |

`PortalAgreement`: `id, agreement_number, status, fiscal_regime, document_type, source_type, frequency, effective_from, effective_to, currency, document_language, payment_terms_days, numbering_prefix, is_accepted, accepted_at, acceptance_signed_on, acceptance_reference, can_accept`.

`PortalRun`: `id, agreement_id, agreement_number, fiscal_regime, document_type, document_number, document_date, period_from, period_to, currency, document_language, total_net, total_tax, total_gross, vat_breakdown, payment_reference, payment_due_date, issued_at, sdi_status, downloads { xml, pdf }, lines [ { line_number, source_reference, description, quantity, uom, unit_price, net_amount, vat_rate, performance_date } ]`.

Internal users, SDI errors, cancellation notes and notes are never exposed. A cancelled document disappears from the list.

## 4. Scheduler and console

`php artisan self-billing:generate-runs [--tenant=ID] [--agreement=ID] [--date=YYYY-MM-DD] [--dry-run]` runs daily at `config('self_billing.schedule_time')` (default 04:40, `withoutOverlapping`, `onOneServer`). For every company: expires ACTIVE agreements whose `effective_to` passed, then for each ACTIVE recurring agreement with `next_run_on <= today` generates one run with everything unbilled up to today (period = span of the performance dates), status `GENERATED`, trigger `SCHEDULED`, and moves `next_run_on` forward by the frequency. It never issues. `--dry-run` prints the totals and writes nothing.

## 5. Translations

### 5.1 Frontend keys (`SELF_BILLING.*`, all four locales)

`TITLE`, `NAV.{AGREEMENTS,RUNS,SOURCES}`, `PAGE_TITLE.{AGREEMENTS,AGREEMENT_DETAIL,RUNS,RUN_DETAIL,SOURCES,NEW_RUN,PORTAL_AGREEMENTS,PORTAL_DOCUMENTS}`, `AGREEMENT_STATUS.<STATUS>`, `RUN_STATUS.<STATUS>`, `SDI_STATUS.<STATUS>`, `REGIME.{IT,CH}`, `DOCUMENT_TYPE.{TD01,TD20}`, `SOURCE_TYPE.{RECEIPTS,SAL}`, `FREQUENCY.<VALUE>`, `TRIGGER.<VALUE>`, `ACCEPTANCE_SOURCE.<VALUE>`, `ACTOR_TYPE.<VALUE>`, `EVENT.<EVENT_UPPERCASE>`, `FIELD.<FIELD>` (field labels of agreements, runs, lines), `ACTION.<ACTION>` (create, edit, delete, submit, approve, reject, suspend, resume, terminate, record acceptance, accept online, preview, create run, generate, regenerate, issue, cancel run, record SDI outcome, downloads, history, confirm, back, next), `WIZARD.STEP_{AGREEMENT,SOURCES,PREVIEW,GENERATE,ISSUE}` (run wizard), `TOOLTIP.*` (series prefix, yearly reset, document type, VAT nature, maker-checker, acceptance, dry run, cancel after SDI, payment reference), `MESSAGE.*` (confirmations, empty states, acceptance text), `VALIDATION.*`, `ERROR.*` (generic fallbacks).

Source: `database/seeders/Translations/SelfBillingFrontendTranslations.php` (registered in `FrontendTranslationSeeder`).

### 5.2 Backend

`lang/{it,de,fr,en}/self_billing.php` with `errors.*` (messages of `422` responses), `validation.*` (messages of the agreement validation) and `document.*` (wording printed on the documents: titles, statutory statements, labels).

## 6. Suggested screens

1. Agreements list / detail with workflow buttons driven by `status` and the abilities above; acceptance panel (upload signed document or wait for the supplier to accept online).
2. Run wizard: agreement + period -> sources (`GET /sources`, optional selection) -> preview (`POST /runs/preview`, totals per VAT rate) -> create (`POST /runs`) -> generate (`/generate` or `generate: true`) -> download XML/PDF -> issue.
3. Runs list / detail with history, SDI state and cancel (hide the cancel button when `sdi.status` is SENT, DELIVERED or ACCEPTED).
4. Supplier portal: agreements (accept online) and issued documents with XML/PDF download.
