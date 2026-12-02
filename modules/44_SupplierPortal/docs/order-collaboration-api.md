# Supplier portal: order collaboration and ASN (stream S2)

Backend contract for the Angular supplier portal and the internal buyer/warehouse screens. Everything here is in
`modules/44_SupplierPortal` (namespace `Modules\SupplierPortal`); routes are in `routes/order-collaboration.php`.

- Supplier side: `api/v1/supplier-self-service/...`, header `X-Supplier-Token` (the personal portal token). The tenant and
  the supplier come from the token, never from the payload. Rate limit 60/min. Every record is scoped to tenant AND supplier:
  another supplier's order, proposal, notice or file answers `404`.
- Internal side: `api/v1/supplier-portal/...`, `Authorization: Bearer <sanctum token>` and `X-Tenant-Id`. Access is decided by
  `module.access`: the proposal queue, ASN list/show and shared files use the `supplier_portal` module (read: GET; write: owner,
  admin, accountant, purchasing, procurement_manager...). The goods receiving endpoints (lookup, receiving data, start receiving,
  link receipt) use the `inventory` module (read: every member; write: owner, admin, warehouse, purchasing, technician, member).
- Envelope: single records come as `{"data": {...}}`, lists as `{"data": [...], "links": {...}, "meta": {...}}` (grid pagination,
  `per_page` max 100, default 25). Decimals (quantities, prices, weights, percents) are **strings**; dates `YYYY-MM-DD`;
  timestamps ISO 8601.
- Errors:
  - Validation (FormRequest): `422` `{"message": "...", "errors": {"lines.0.quantity": ["..."]}}`, messages already in the language
    of the request.
  - Business rule: `422` (or `404` where stated) RFC 7807 `application/problem+json`:
    `{"type","title","status","detail","instance","code":"ASN_QUANTITY_EXCEEDS_OPEN","params":{"line":2,"quantity":"120.0000","allowed":"100.0000"}}`.
    `detail` is translated; `code` is stable (upper case); `params` fills the `{{param}}` placeholders of
    `SUPPLIER_ORDERS.ERROR.<CODE>` when the client prefers its own translation.
  - `401` missing/invalid token, `403` role, `404` not found or not yours.
- Statuses are upper case for proposals and notices (`PENDING|APPROVED|REJECTED|WITHDRAWN`, `DRAFT|SUBMITTED|RECEIVING|RECEIVED|CANCELLED`);
  purchase order statuses stay the lower case ones of procurement (`sent`, `confirmed`, `partially_received`, ...).
- All UI text comes from the API dictionary, keys `SUPPLIER_ORDERS.*` (see the end of this file).

## 1. Supplier side

### 1.1 Order workspace

`GET /api/v1/supplier-self-service/purchase-orders/{id}/workspace`

The existing `GET .../purchase-orders` (list) and `GET .../purchase-orders/{id}` are unchanged. The workspace is the new detail
for collaboration. Orders in status draft / pending approval / approved are never visible (404).

```json
{"data": {
  "id": "uuid", "order_number": "PO-2027-0012", "status": "sent",
  "date": "2027-06-01", "expected_delivery_date": "2027-07-01", "promised_delivery_date": null,
  "currency": "EUR", "total_net": "750.00", "total_tax": "165.00", "total_gross": "915.00",
  "payment_terms_code": "30DFFM", "incoterms": "EXW",
  "lines": [{
    "id": "uuid (order line id: use it in proposals and shipping notices)", "line_number": 1,
    "description": "Component 1", "supplier_part_number": "AB-100", "uom": "PCS",
    "quantity_ordered": "100.0000", "quantity_cancelled": "0.0000", "quantity_received": "0.0000",
    "open_quantity": "100.0000", "quantity_on_shipping_notices": "0.0000", "shippable_quantity": "100.0000",
    "max_shippable_quantity": "100.0000",
    "unit_price": "2.5000", "tax_rate": "22.00", "line_net_amount": "250.00",
    "expected_delivery_date": "2027-07-01", "confirmed_quantity": null, "confirmed_delivery_date": null, "promised_delivery_date": null,
    "is_closed": false, "lot_required": false, "expiry_required": false
  }],
  "confirmation": null,
  "collaboration": {
    "confirmation_state": "not_confirmed",
    "open_proposal_id": null,
    "latest_proposal": null,
    "can_confirm": true, "can_propose_change": true, "can_create_asn": true,
    "attachments_count": 0
  }
}}
```

- `open_quantity` = ordered - cancelled - received; `quantity_on_shipping_notices` = shipped on SUBMITTED/RECEIVING notices and not
  yet received; `shippable_quantity` = open - on notices; `max_shippable_quantity` = what a new notice may announce, over-receipt
  tolerance (supplier, else company) included.
- `confirmation` (when present): `{"confirmation_number","confirmed_at","has_variance"}`.
- `collaboration.confirmation_state`: `not_confirmed | confirmed | change_pending` (`change_pending` while a proposal is open).
  `latest_proposal`: `{"id","status","decision_reason","decided_at"}` or null.
- `can_confirm`: order status `sent` and no open proposal. `can_propose_change`: status `sent|confirmed|partially_received` and no open
  proposal. `can_create_asn`: status `sent|confirmed|partially_received`.
- `lot_required`: the item is lot tracked; `expiry_required`: lot/serial tracked item with a shelf life.

### 1.2 Confirm as it is

`POST /api/v1/supplier-self-service/purchase-orders/{id}/confirm`

Body (optional): `{"confirmation_number": "OC-77", "notes": "..."}`; the number defaults to `CONF-<order number>`.
Writes the procurement confirmation (`SupplierConfirmationService`: variances, promised dates for MRP and the linked sales order,
order status `confirmed`). Response `200` with the refreshed workspace (same shape as 1.1).
Errors `422`: `ORDER_ALREADY_CONFIRMED`, `ORDER_NOT_CONFIRMABLE` (`status`), `CONFIRM_BLOCKED_BY_PROPOSAL`.

### 1.3 Change proposals

**Propose** `POST /api/v1/supplier-self-service/purchase-orders/{id}/change-proposals` -> `201` `{"data": <proposal>}`

```json
{"header_note": "Raw material price update",
 "lines": [
   {"purchase_order_line_id": "uuid", "quantity": "120", "unit_price": "2.75", "delivery_date": "2027-07-20", "note": "why"}
 ]}
```

Send only the fields that change (any of `quantity`, `unit_price`, `delivery_date`); a value equal to the current one counts as
unchanged. `note` per line and `header_note` are free text (max 1000 / 2000). Rules: at least one real change; `quantity` > 0, at most 4
decimals, not below the received quantity; `unit_price` >= 0, at most 4 decimals (it is the **net** unit price of the line, after
discounts); `delivery_date` today or later; lines distinct and part of the order; one open (PENDING) proposal per order; only on
orders `sent|confirmed|partially_received`. The order does not change until the buyer approves.
Errors: validation `422` on `lines.N.quantity|unit_price|delivery_date|purchase_order_line_id`; business `422`:
`ORDER_STATUS_NOT_ALLOWED` (`status`), `PROPOSAL_ALREADY_OPEN`, `PROPOSAL_NO_CHANGES`, `PROPOSAL_LINE_NOT_IN_ORDER` (`line`),
`PROPOSAL_LINE_DUPLICATE` (`line`), `PROPOSAL_INVALID_QUANTITY` (`line`), `PROPOSAL_QUANTITY_BELOW_RECEIVED` (`line`,`received`),
`PROPOSAL_DATE_IN_PAST` (`line`).

**List** `GET /api/v1/supplier-self-service/change-proposals?status=&purchase_order_id=&per_page=` (own proposals, newest first).
**Show** `GET /api/v1/supplier-self-service/change-proposals/{id}`.
**Withdraw** `POST /api/v1/supplier-self-service/change-proposals/{id}/withdraw` -> proposal with `status: WITHDRAWN`
(`PROPOSAL_NOT_PENDING` if already decided).

Proposal shape (portal and internal):

```json
{"id": "uuid", "status": "PENDING", "purchase_order_id": "uuid",
 "purchase_order": {"id": "uuid", "order_number": "PO-...", "status": "sent", "currency": "EUR"},
 "supplier_id": "uuid", "supplier_name": "ACME Srl (internal side only)",
 "header_note": "...", "submitted_at": "2027-06-10T08:00:00+00:00",
 "original_total_net": "750.00", "proposed_total_net": "830.00", "total_variance_percent": "10.6667",
 "decided_by": null, "decided_at": null, "decision_reason": null, "withdrawn_at": null, "confirmation_id": null,
 "can_withdraw": true,
 "lines": [{
   "id": "uuid", "purchase_order_line_id": "uuid", "line_number": 1, "description": "...", "uom": "PCS",
   "original": {"quantity": "100.0000", "unit_price": "2.5000", "delivery_date": "2027-07-01"},
   "proposed": {"quantity": "120.0000", "unit_price": "2.7500", "delivery_date": null},
   "variance": {"quantity_percent": "20.0000", "price_percent": "10.0000", "delivery_days": null},
   "note": "..."}],
 "created_at": "..."}
```

`proposed.*` is null where the supplier leaves the value unchanged. `original` is the snapshot at proposal time. `delivery_days` > 0 =
later. `purchase_order` is present on the single-record responses and on lists.

### 1.4 Technical files

`GET /api/v1/supplier-self-service/purchase-orders/{id}/attachments` -> `{"data": [{"id","purchase_order_id","purchase_order_line_id","kind","title","file_name","mime_type","size","shared_at"}]}`
(`kind`: `drawing|specification|certificate|other`; `purchase_order_line_id` null = whole order). Only files the buyer shared.

`GET /api/v1/supplier-self-service/purchase-orders/{id}/attachments/{shareId}/download` -> binary
(`Content-Disposition: attachment`, `X-Content-Type-Options: nosniff`). `{shareId}` is the `id` above. `404` for a share of another order
or supplier, `404 ATTACHMENT_FILE_MISSING` when the file is gone from the storage.

### 1.5 Advance shipping notices (ASN)

Number is assigned on creation (`ASN-<year>-<seq>`, company numbering series `asn`).

- `GET /api/v1/supplier-self-service/asns?status=&purchase_order_id=&per_page=` (own notices, drafts included)
- `GET /api/v1/supplier-self-service/asns/{id}`
- `POST /api/v1/supplier-self-service/asns` -> `201` draft
- `PUT /api/v1/supplier-self-service/asns/{id}` -> replaces the whole content of a DRAFT (same body without `purchase_order_id`, which is
  prohibited on update)
- `POST /api/v1/supplier-self-service/asns/{id}/submit` -> status `SUBMITTED` (re-validates against the order as it is now; notifies buyer
  and warehouse)
- `POST /api/v1/supplier-self-service/asns/{id}/cancel` body `{"reason": "..."}` (optional) -> `CANCELLED` (DRAFT or SUBMITTED only; the
  SSCC codes become reusable)

Body of create/update:

```json
{"purchase_order_id": "uuid (create only)",
 "supplier_ddt_number": "DDT-2027-15", "supplier_ddt_date": "2027-06-10",
 "ship_date": "2027-06-11", "expected_arrival_date": "2027-06-14",
 "carrier_name": "Trasporti Veloci", "tracking_number": "TRK123", "packages_count": 2, "gross_weight_kg": "120.500", "notes": "...",
 "lines": [{"purchase_order_line_id": "uuid", "quantity_shipped": "60", "supplier_lot_number": "LOT-77",
            "production_date": "2027-06-01", "lot_expiry_date": "2028-06-01", "notes": null}],
 "logistic_units": [{"sscc": "306141410000000014", "unit_type": "pallet", "gross_weight_kg": "100",
                     "lines": [{"line_number": 1, "quantity": "40"}]}]}
```

`lines[].line_number` of a logistic unit is the 1-based position of the line in `lines`. `unit_type`: `pallet|box`. The SSCC may be sent as
printed (`(00) 3 0614141 ...`) or scanned (`00` + 18 digits); it is stored as 18 digits.
A PO line may appear on several notice lines (different lots).

Response (`SpAsn`):

```json
{"data": {"id","asn_number","status","purchase_order_id","purchase_order":{"id","order_number"},"supplier_id",
 "supplier_ddt_number","supplier_ddt_date","ship_date","expected_arrival_date","carrier_name","tracking_number","packages_count","gross_weight_kg","notes",
 "submitted_at","receiving_started_at","received_at","cancelled_at","cancel_reason","last_purchase_receipt_id",
 "can_edit": true, "can_submit": true, "can_cancel": true,
 "lines": [{"id","line_number","purchase_order_line_id","item_sku","description","uom","quantity_shipped","quantity_received","supplier_lot_number","production_date","lot_expiry_date","notes"}],
 "logistic_units": [{"id","sscc","unit_type","gross_weight_kg","lines":[{"asn_line_id","line_number","quantity"}]}],
 "created_at"}}
```

Business rules and error codes (`422`):

| Code | Params | Rule |
| --- | --- | --- |
| `ORDER_NOT_RECEIVABLE` | `status` | order must be `sent`, `confirmed` or `partially_received` (checked on save and on submit) |
| `ASN_NO_LINES` | | at least one line |
| `ASN_LINE_NOT_IN_ORDER` | `line` | line of the notice (1-based) refers to an order line of another order |
| `ASN_INVALID_QUANTITY` | `line` | quantity must be > 0 |
| `ASN_QUANTITY_EXCEEDS_OPEN` | `line`,`quantity`,`allowed` | per order line: shipped (sum over the notice lines) <= ordered - cancelled - received - on other SUBMITTED/RECEIVING notices, plus over-receipt tolerance. `line` is the order line number. Drafts do not count |
| `ASN_LOT_REQUIRED` | `line` | lot tracked item needs `supplier_lot_number` |
| `ASN_EXPIRY_REQUIRED` | `line` | item with shelf life needs `lot_expiry_date` |
| `ASN_EXPIRY_BEFORE_PRODUCTION` | `line` | expiry before production date |
| `ASN_EXPIRY_IN_PAST` | `line` | expiry before today |
| `ASN_DDT_DUPLICATE` | `ddt` | the supplier already used this delivery note number on a non cancelled notice |
| `ASN_SSCC_INVALID` | `sscc` | not 18 digits with a correct GS1 mod-10 check digit |
| `ASN_SSCC_DUPLICATE` | `sscc` | repeated in the payload or already used in the company |
| `ASN_UNIT_LINE_UNKNOWN` | `sscc`,`line` | unit refers to a notice line that does not exist |
| `ASN_UNIT_QUANTITY_EXCEEDS_LINE` | `line` | packed in units more than shipped |
| `ASN_NOT_EDITABLE` | `status` | only DRAFT can be edited |
| `ASN_NOT_SUBMITTABLE` | `status` | only DRAFT can be submitted |
| `ASN_NOT_CANCELLABLE` | `status` | only DRAFT/SUBMITTED can be cancelled |

State machine: `DRAFT -> SUBMITTED -> RECEIVING -> RECEIVED`; `DRAFT|SUBMITTED -> CANCELLED`. `RECEIVING`/`RECEIVED` are driven by the
warehouse side (section 2.3).

## 2. Internal side

### 2.1 Change proposal queue

- `GET /api/v1/supplier-portal/change-proposals?status=&supplier_id=&purchase_order_id=&per_page=` (module `supplier_portal`, read)
- `GET /api/v1/supplier-portal/change-proposals/{id}` (side-by-side `original`/`proposed`/`variance` per line, `supplier_name`)
- `POST /api/v1/supplier-portal/change-proposals/{id}/approve` body `{"reason": null}` (optional)
- `POST /api/v1/supplier-portal/change-proposals/{id}/reject` body `{"reason": "Price not acceptable"}` (**required**)

Deciding needs role owner, admin, procurement_manager or purchasing, or the permission `supplier_portal.orders_decide` / `supplier_portal.*`
(otherwise `403`). Another company's proposal is `404`.

**Approve** runs in one transaction through the procurement services: records the supplier confirmation (`SupplierConfirmationService`,
number `<order number>/R<n>`, variances against the order as it was, order `confirmed`, promised/due dates for MRP and the linked sales
order); updates every changed line (quantity_ordered, quantity_base_ordered, unit_price, net/tax/total amounts, `expected_delivery_date`,
`is_closed`); recomputes the order totals and the promised/due date (latest line date); adjusts framework agreement consumption; when the
order total grows, the budget spend lock (`SpendControlInterface`, stage approve) is checked; when the order is budget encumbered the
commitment is released and re-encumbered at the new total; writes `PURCHASE_ORDER_AMENDED_FROM_SUPPLIER_PROPOSAL` on the audit ledger. The
response is the proposal with `status: APPROVED`, `decided_by`, `decided_at`, `confirmation_id` (null for an order already partially received,
which procurement no longer lets be confirmed; lines are still amended). The supplier is mailed in the language of its contact.
Errors `422`: `PROPOSAL_NOT_PENDING` (`status`), `PROPOSAL_STALE` (lines changed since the proposal: reject it), `PROPOSAL_QUANTITY_BELOW_RECEIVED`,
`ORDER_STATUS_NOT_ALLOWED`, `CONTRACT_EXCEEDED`, plus the budget spend lock violation (`422` validation shape from procurement).

**Reject** closes the proposal (`REJECTED`, `decision_reason`), the order is untouched, the supplier is mailed and may propose again.

Notifications: on a new proposal the buyer (creator of the order, else users with role owner/admin/purchasing/procurement_manager) gets a
database notification and a mail in their own language. Database payload (translate on the client with the keys):
`{"type":"supplier_order_change_proposed","title_key":"SUPPLIER_ORDERS.NOTIFICATION.PROPOSAL_SUBMITTED_TITLE","message_key":"SUPPLIER_ORDERS.NOTIFICATION.PROPOSAL_SUBMITTED_BODY","params":{"order","supplier","lines"},"proposal_id","purchase_order_id"}`.
The supplier gets a mail on approval/rejection (the supplier has no company user, so no database notification: it sees the decision in
`change-proposals`). ASN submit notifies the same buyer and the `warehouse` role users:
`{"type":"supplier_asn_submitted","title_key":"SUPPLIER_ORDERS.NOTIFICATION.ASN_SUBMITTED_TITLE","message_key":"...ASN_SUBMITTED_BODY","params":{"asn","order","supplier","ddt","date"},"asn_id"}`.

### 2.2 Incoming ASN inspection (module `supplier_portal`)

- `GET /api/v1/supplier-portal/asns?status=&supplier_id=&purchase_order_id=&ddt=&sscc=&per_page=` (drafts are never listed; `status` one of
  `SUBMITTED|RECEIVING|RECEIVED|CANCELLED`; `ddt` is a case-insensitive part of the delivery note number; `sscc` an exact SSCC)
- `GET /api/v1/supplier-portal/asns/{id}` (`SpAsn` with `supplier_name`; a draft is `404`)

### 2.3 Receiving bridge (module `inventory`)

- `GET /api/v1/supplier-portal/asns/lookup?code=<SSCC | ASN-... | supplier delivery note>`: SSCC accepted as printed, as 18 digits or
  as scanned `00`+18 digits. Several suppliers may reuse a delivery note number: the still receivable and latest notice wins. `404 ASN_NOT_FOUND`
  when nothing matches; drafts are invisible. When the code is an SSCC only the content of that pallet/box is returned.
- `GET /api/v1/supplier-portal/asns/{id}/receiving?sscc=` same payload for a known notice (`404 ASN_SSCC_NOT_ON_NOTICE` for an SSCC not on it).

```json
{"data": {
  "asn": {"id","asn_number","status","supplier_ddt_number","supplier_ddt_date","expected_arrival_date","carrier_name","tracking_number"},
  "purchase_order": {"id","order_number","status"}, "supplier_id": "uuid",
  "receivable": true,
  "logistic_unit": {"sscc","unit_type"},
  "logistic_units": [{"sscc","unit_type","gross_weight_kg","lines":[{"asn_line_id","quantity"}]}],
  "lines": [{"asn_line_id","line_number","purchase_order_line_id","stock_item_id","sku","description","uom","quantity_shipped","quantity_received","quantity_expected","lot_number","production_date","expiration_date"}],
  "receipt": {"purchase_order_id","supplier_delivery_note_ref","lines":[{"purchase_order_line_id","quantity_received","lot_number","expiration_date"}]}}}
```

`receipt` is ready for the goods receipt of the procurement module (`POST` goods receipt on `purchase_order_id`, with
`supplier_delivery_note_ref` set to the supplier delivery note number: that is the key that links the posted receipt back to the notice).

- `POST /api/v1/supplier-portal/asns/{id}/start-receiving` -> `SUBMITTED -> RECEIVING` (idempotent while receiving; `ASN_NOT_RECEIVABLE`)
- `POST /api/v1/supplier-portal/asns/{id}/receipts` body `{"purchase_receipt_id": "uuid"}` -> books the quantities of a posted goods receipt
  (same order) on the notice (explicit alternative to the automatic one); `ASN_RECEIPT_NOT_MATCHING`, `ASN_NOT_RECEIVABLE`.

Automatic follow-up: a listener on `Modules\Procurement\Events\GoodsReceivedEvent` matches `supplierDeliveryNoteRef` (case-insensitive)
with the delivery note number or the notice number of a SUBMITTED/RECEIVING notice of the same order, allocates the received quantity
to the notice lines (same lot first, then line order, never above the shipped quantity) and moves the notice to `RECEIVING` (something
missing) or `RECEIVED` (everything announced arrived, `received_at`). No match, no change (nothing is guessed). Errors in the listener are
reported, never block the goods receipt. No WMS file was changed: the existing scanning receiving workflow can be fed from `receipt`.

### 2.4 Technical files shared with the supplier (module `supplier_portal`)

The files are the platform attachments of the order (`attachments` table, `attachable_type` = `App\Models\PurchaseOrder`, private disk
`tenants/<tenant>/attachments/...`), so `GET /api/v1/attachments?attachable_type=purchase_order&attachable_id=` lists them too. A share
(`sp_order_attachment_shares`) is what makes one visible to the supplier.

- `GET /api/v1/supplier-portal/purchase-orders/{id}/attachments` -> shares (also `attachment_id`)
- `POST /api/v1/supplier-portal/purchase-orders/{id}/attachments` (multipart: `file` up to 20 MB, extensions
  pdf,png,jpg,jpeg,dxf,dwg,step,stp,iges,igs,zip,txt; `kind`; `title`; `purchase_order_line_id`) -> `201` upload + share
- `POST /api/v1/supplier-portal/purchase-orders/{id}/attachments/share` body `{"attachment_id","kind","title","purchase_order_line_id"}` ->
  `201` share a file already attached to the order (`ATTACHMENT_NOT_ON_ORDER`); sharing the same file/line again updates the share
- `DELETE /api/v1/supplier-portal/order-attachment-shares/{id}` -> `204`, the supplier stops seeing it (file kept)

`ATTACHMENT_LINE_NOT_IN_ORDER` when `purchase_order_line_id` is not a line of the order.

## 3. Translation keys

Dictionary served by the API (`FrontendTranslationSeeder`, class `SupplierOrderCollaborationFrontendTranslations`, locales it/en/de/fr; no
key is also the parent of another one). Placeholders are `{{name}}`.

| Prefix | Content |
| --- | --- |
| `SUPPLIER_ORDERS.NAV.*`, `SUPPLIER_ORDERS.PAGE_TITLE.*` | menu entries and page titles (ORDERS, PROPOSALS, ASNS, ATTACHMENTS; WORKSPACE, PROPOSAL, ASN, ASN_FORM, RECEIVING_LOOKUP) |
| `SUPPLIER_ORDERS.WORKSPACE.*` | labels of the order workspace and its lines |
| `SUPPLIER_ORDERS.ORDER_STATUS.<SENT|CONFIRMED|PARTIALLY_RECEIVED|RECEIVED|CLOSED|CANCELLED>` | purchase order statuses (upper-case the status) |
| `SUPPLIER_ORDERS.CONFIRMATION_STATE.<NOT_CONFIRMED|CONFIRMED|CHANGE_PENDING>` | `collaboration.confirmation_state` |
| `SUPPLIER_ORDERS.ACTION.*` | button labels (CONFIRM, PROPOSE_CHANGE, CREATE_ASN, WITHDRAW, APPROVE, REJECT, SAVE_DRAFT, SUBMIT, CANCEL, DOWNLOAD, UPLOAD, SHARE, UNSHARE, LOOKUP, START_RECEIVING, LINK_RECEIPT, USE_FOR_RECEIPT, ADD_LINE, ADD_UNIT) |
| `SUPPLIER_ORDERS.PROPOSAL.*` | proposal labels, `PROPOSAL.STATUS.<PENDING|APPROVED|REJECTED|WITHDRAWN>`, variance labels, success messages (`SENT_OK`, `WITHDRAWN_OK`, `APPROVED_OK`, `REJECTED_OK`) |
| `SUPPLIER_ORDERS.ASN.*` | notice form labels, `ASN.STATUS.<DRAFT|SUBMITTED|RECEIVING|RECEIVED|CANCELLED>`, `ASN.UNIT_TYPE_PALLET|BOX`, receiving lookup labels, success messages |
| `SUPPLIER_ORDERS.ATTACHMENT.*` | file labels, `ATTACHMENT.KIND.<DRAWING|SPECIFICATION|CERTIFICATE|OTHER>`, `KIND_LABEL` |
| `SUPPLIER_ORDERS.TOOLTIP.*` | LOT_REQUIRED, EXPIRY_REQUIRED, MAX_SHIPPABLE, SSCC_FORMAT, NET_PRICE, ONE_OPEN_PROPOSAL, DRAFT_ONLY_EDIT, CANCEL_BEFORE_RECEIVING, CONFIRM_BLOCKED, APPROVE_APPLIES |
| `SUPPLIER_ORDERS.VALIDATION.*` | client side validation texts, mirror of the server messages |
| `SUPPLIER_ORDERS.NOTIFICATION.*` | PROPOSAL_SUBMITTED_TITLE/BODY, ASN_SUBMITTED_TITLE/BODY (params in the notification payload) |
| `SUPPLIER_ORDERS.ERROR.<CODE>` | one per `code` of the error responses above, `{{params}}` from `params` |

Backend messages (mail, notifications, exception details, validation) are in `lang/{it,en,de,fr}/supplier_orders.php`
(`errors.*`, `validation.*`, `notification.*`).

## 4. Data model (for reference)

`sp_order_change_proposals` (+ `_lines`), `sp_order_attachment_shares`, `sp_asns`, `sp_asn_lines`, `sp_asn_logistic_units`,
`sp_asn_logistic_unit_lines`; migrations `2028_02_02_000100` and `2028_02_02_000200`. All tenant scoped, UUID keys, soft deletes,
statuses validated by the application. One open proposal per order is enforced by a unique index on
`(tenant_id, purchase_order_id, open_slot)` (`open_slot = 'open'` while PENDING, NULL afterwards). SSCC is unique per tenant
(`(tenant_id, sscc)`); the units of a cancelled notice are deleted so the code can be reused.
