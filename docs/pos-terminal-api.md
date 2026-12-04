# Omnichannel POS terminal API (Mod 085 / Issue #205, incorporates #204)

Base path: `/api/v1/pos-terminal` · auth `Bearer` + `X-Tenant-Id` header · permission key `pos_terminal`
(read: finance readers, operations_manager, sales; write: finance, operations_manager, sales).
Every response uses the envelope `{ success, message, data, meta }`; errors are RFC 7807-style 422/404/409 with `errors`.
All enum values are **snake_case strings**. Money is a decimal **string** with 2 decimals (`"12.50"`), quantities strings with up to 4.
Timestamps are ISO-8601. UI texts never come from the API payloads: they come from the translation seeder (group `POSTERMINAL`,
keys `POSTERMINAL.UI.*`, `POSTERMINAL.V.*` enum labels); API `message` values are localized by `lang/*/pos_terminal.php`.

## Enums

| Enum | Values |
|---|---|
| session `status` | `open`, `closing_control`, `closed`, `posted_to_gl` |
| order `status` | `draft`, `parked`, `paid`, `invoiced`, `refunded` |
| `document_type` | `receipt`, `fattura_pa`, `swiss_qr_bill`, `documento_commerciale` |
| `tender_type` | `cash`, `card_eft`, `twint`, `gift_card`, `loyalty_points`, `customer_account` |
| cash movement `type` | `cash_in`, `cash_out`, `safe_drop` |
| sync `status` | `synced`, `already_synced`, `conflict`, `failed` |
| terminal `jurisdiction` | `IT`, `CH` (CH: 0.05 CHF cash rounding, QR-Bill, MWST receipt) |

## Terminals

* `GET /terminals` → list of terminal objects (`?active=1` filter).
* `POST /terminals`, `PUT /terminals/{id}`, `DELETE /terminals/{id}`:
  `{ terminal_code, name, warehouse_id, legal_entity_id?, default_price_list_id?, fiscal_device_id?, allow_offline_mode: bool, jurisdiction: "IT"|"CH", settings?: {...}, is_active }`
* Terminal object: `{ id, terminal_code, name, warehouse_id, legal_entity_id, default_price_list_id, fiscal_device_id, allow_offline_mode, jurisdiction, settings, is_active, open_session_id }`
* `settings` (all optional): `{ shortcuts: { search:"F2", customer:"F4", park:"F8", split_payment:"F9", quick_cash:"F12", cancel:"Escape" }, receipt_layout: { show_vat_breakdown, footer }, rounding: { mode: "none"|"chf_005" }, loyalty_point_value: "0.0100", cash_denominations: ["200.00","100.00",...,"0.05"] }`

## Sessions and cash

* `GET /sessions?pos_terminal_id=&status=` paginated list. `GET /sessions/current?pos_terminal_id=` → open (or `closing_control`) session or `data: null`. `GET /sessions/{id}`.
* `POST /sessions` — **OpenPosSessionCommand**: `{ pos_terminal_id, opening_cash_float, client_offline_uuid? }` → 201 session. 422 when the terminal already has an `open`/`closing_control` session.
* Session object: `{ id, pos_terminal_id, cashier_user_id, opened_at, closed_at, opening_cash_float, status, notes, orders_count, total_sales }` plus, **only after closing** (never while `open`/`closing_control`): `expected_closing_cash, counted_closing_cash, cash_difference_amount`.
* `POST /sessions/{id}/cash-movements` — **RecordCashInOutDropCommand**: `{ client_offline_uuid (uuid, idempotent), type, amount, reason?, reference?, occurred_at? }` → movement `{ id, pos_session_id, user_id, type, amount, reason, reference, occurred_at }`. `GET /sessions/{id}/cash-movements`.
* `GET /sessions/{id}/x-report` — **GetPosSessionXReportQuery** (works while the session stays open, hides nothing for managers but the response never carries the expected cash when `?blind=1`):
  `{ session, generated_at, orders_count, parked_orders_count, gross_total, net_total, vat_total, rounding_total, by_tender: [{ tender_type, amount, count }], vat_breakdown: [{ rate, net, vat, gross }], cash: { opening_cash_float, cash_sales, cash_in, cash_out, safe_drops, expected_closing_cash } }`
* `POST /sessions/{id}/begin-closing` → status `closing_control` (blocks new orders; no expected cash in the response).
* `POST /sessions/{id}/close` — **ClosePosSessionAndPostGlCommand**: `{ counted_closing_cash, denominations?: [{ value, count }], notes? }` (blind: client never needs the expected cash). Goes `closing_control` → `closed` → `posted_to_gl` in one transaction and returns
  `{ session, cash_difference_amount, expected_closing_cash, counted_closing_cash, z_report: ZReport, journal_entry_id }`.
* ZReport: `{ id, report_number, pos_session_id, generated_at, payload: { terminal, cashier, opened_at, closed_at, orders_count, gross_total, net_total, vat_total, rounding_total, by_tender, vat_breakdown, cash: {...incl. counted & difference}, cash_movements: [...], invoiced_orders_count } , journal_entry_id }`. `GET /z-reports?pos_terminal_id=` , `GET /z-reports/{id}`.

## Catalog snapshot (offline cache)

`GET /catalog-snapshot?pos_terminal_id=...&since=ISO?` → `data`:
```
{ generated_at, terminal, warehouse: {id, code, name},
  categories: [{ id, name, parent_id }],
  products: [{ id, sku, name, barcode, barcodes: [string], category_id, unit_price_net, vat_rate, vat_rate_id,
               track_inventory, tracking_type: "none"|"lot"|"serial", stock_quantity, uom, image_url:null,
               variants?: [] }],
  price_lists: [{ id, name, currency, is_default, items: [{ product_id, price, min_quantity }] }],
  vat_rules: [{ id, code, rate, country, nature }],
  customers: [{ id, display_name, vat_number, fiscal_code, sdi_code, pec, uid_number, country, email, price_list_id }],
  lots: [{ id, product_id, lot_number, expiration_date, quantity }],
  serials: [{ id, product_id, serial_number }],
  loyalty: { point_value } }
```

## Orders (checkout, parking, offline sync)

Order input (same shape in `complete`, `park` and each element of `sync`):
```
{ client_offline_uuid (uuid, required), pos_session_id, customer_id?, new_customer?: { company_name?, first_name?, last_name?, vat_number?, fiscal_code?, sdi_code?, pec?, uid_number?, email?, country, address? },
  price_list_id?, document_type, issued_at (ISO), note?, table_label?,
  lines: [{ product_id, variant_id?, lot_or_serial_id?, description?, barcode_scanned?, quantity, unit_price_net?, discount_percent?, vat_rate_id? }],
  payments: [{ tender_type, amount, cash_tendered?, terminal_transaction_ref?, gift_card_code?, loyalty_points_redeemed? }] }
```
`amount` is the value **applied to the order** by that tender (for cash: tendered minus change). For cash, `cash_tendered` is the banknotes handed over; the server derives `change_given`. The server recomputes all totals; client totals are only previews.
CH rounding: when `terminal.jurisdiction = CH` the cash part is rounded to 0.05 (`cash_rounding_adjustment`, can be negative); the payable total is `total_gross + cash_rounding_adjustment`.

* `POST /orders/complete` — **CompletePosOrderCommand** (idempotent). 201 first time, 200 with the existing order when the uuid was already completed. Invoice documents require a customer (`customer_id` or `new_customer`): `fattura_pa` (IT, TD01) needs P.IVA or Codice Fiscale and SDI code/PEC; `swiss_qr_bill` (CH) issues an invoice with Swiss QR-Bill; `documento_commerciale` issues the "parlante" commercial document (Mod 086).
* `POST /orders/sync` — **SyncOfflinePosOrdersBatchCommand**: `{ orders: [OrderInput + payments + optional cash_movements: []], cash_movements?: [CashMovementInput + pos_session_id] }` →
  `{ results: [{ client_offline_uuid, status: "synced"|"already_synced"|"conflict"|"failed", order_id?, order_number?, conflicts?: [{ code: "insufficient_stock"|"serial_unavailable"|"gift_card_balance"|..., product_id?, message }], message? }], cash_movement_results: [{ client_offline_uuid, status, id? }] }`.
  Never fails as a whole: `conflict` orders are still stored and flagged (`sync_conflict`), e.g. stock sold beyond the on-hand quantity.
* `POST /orders/park` — upsert (by `client_offline_uuid`) a `parked` order (no payments) with optional `note`/`table_label` → order. `GET /sessions/{id}/parked-orders` → list. `DELETE /orders/{id}` discards a parked/draft order. Resuming = `GET /orders/{id}`, then `complete` with the same uuid.
* `GET /orders?pos_session_id=&status=` · `GET /orders/{id}` · `GET /orders/{id}/receipt`.
* Order object: `{ id, order_number, client_offline_uuid, pos_session_id, customer_id, price_list_id, subtotal_net, total_vat, total_gross, cash_rounding_adjustment, payable_total, change_given, status, document_type, linked_invoice_id, issued_at, note, table_label, sync_conflict, lines: [{ id, product_id, variant_id, lot_or_serial_id, description, barcode_scanned, quantity, unit_price_net, discount_percent, vat_rate_id, vat_rate, vat_amount, line_total_gross }], payments: [{ id, tender_type, amount, cash_tendered, change_given, terminal_transaction_ref, gift_card_code, loyalty_points_redeemed }], invoice?: { id, invoice_number, qr_bill_url? } , commercial_document?: { id, document_number } }`.
* Receipt: `{ order_number, issued_at, terminal, cashier, customer, lines, vat_breakdown, totals, payments, rounding, document: { type, number }, qr_bill_url? }` ready for a thermal/A4 print layout.

## Lookups

* `POST /customers/quick` (online quick create): same fields as `new_customer` → customer snapshot row (as in `customers[]` of the snapshot).
* `POST /gift-cards/lookup` `{ code }` → `{ code, balance, currency, status, expires_at }` (404 if unknown).
* `POST /loyalty/lookup` `{ customer_id }` → `{ card_number, points, point_value, currency_value }`.

## Integration notes

* Terminal columns: `warehouse_id`, `default_price_list_id` (column `price_list_id`) and `allow_offline_mode` (column `offline_enabled`) are the till configuration columns of the omnichannel POS migration; the API keeps the contract names.
* Gift cards, vouchers and store credit are the retail gift cards of the fiscal retail module (`retail_gift_cards`, redeemed through `GiftCardService` with its ledger); loyalty points are the balance of the loyalty card (`loyalty_cards`, type `loyalty`) of the customer.
* The catalog snapshot always returns the full document (the `since` filter is not implemented).
