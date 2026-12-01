# Automated ISO 9001 vendor rating (Supplier Portal, stream S3)

Backend contract for the vendor rating engine of module 44 (`Modules\SupplierPortal`). Everything below is what a frontend
needs; no PHP has to be read. Tables are prefixed `sp_`, ids are UUIDs, scores and weights are **decimal strings** with two
decimals (never numbers), dates are `YYYY-MM-DD`, timestamps ISO 8601.

## 1. Concepts

### 1.1 The four KPIs (keys: `delivery`, `quality`, `price`, `compliance`)

| Key | Name | 0-100 value | Data comes from |
| --- | --- | --- | --- |
| `delivery` | Delivery punctuality (OTIF, on time in full) | Share of purchase order lines whose promised date has passed (inside the window) that received at least the promised quantity by the promised date. Promised date = confirmed date, promised date, line expected date, order expected date, order delivery due date (first available). Promised quantity = confirmed quantity, else ordered less cancelled. Draft/cancelled/rejected orders and lines not yet due are ignored. | Purchase orders and goods receipts (Procurement) |
| `quality` | Incoming goods quality | Accepted share of the received quantity (Procurement acceptance rate: accepted without inspection or released by the inspection, less returns) minus an NCR penalty: 2 points per minor, 5 per major, 15 per critical supplier non-conformity report detected in the window (source `supplier`, contact of the supplier), half once closed, cancelled ignored, penalty capped at 50. With NCRs but no receipts the base is 100. | Goods receipts, incoming inspection, `qms_nonconformities` (Quality) |
| `price` | Price competitiveness | Average of the sub-scores that have data: (a) order value at the supplier price list over the value at the ordered price, capped at 100 (the price list is the tenant benchmark); (b) 100 minus the invoiced overspend in percent (value of invoiced quantity above the ordered unit price over the value at the ordered price) from the current invoice matching runs, floor 0. | Purchase orders, invoice matching (Procurement) |
| `compliance` | Documents and compliance | `SupplierComplianceStatusInterface::completenessPercent` (valid approved non-expired required documents). `null` (nothing required) = no data. | Qualification dossier (stream S1) |

A KPI **without data is excluded** and the weights of the others are renormalised to 100. Each KPI therefore carries
`data_available`, `weight` (configured), `effective_weight` (renormalised, `null` without data) and a `sample` object with the counts behind the value.

Sample keys per KPI: `delivery`: `lines`, `on_time_lines`, `in_full_lines`, `otif_lines`, `late_or_short_lines`.
`quality`: `receipt_lines`, `inspected_lines`, `rejected_lines`, `rejected_lines_percent`, `acceptance_rate`, `ncr_count`, `ncr_open`, `ncr_penalty`.
`price`: `priced_order_lines`, `quoted_price_score`, `invoice_lines`, `invoiced_price_score`.
`compliance`: `completeness_percent`, `blocking_issues`.

### 1.2 Score and tiers

`total_score` = sum(value x weight) / sum(weights of KPIs with data), rounded to 2 decimals, 0-100. `null` when no KPI has data.

| Tier | Meaning | Rule (default thresholds, configurable) |
| --- | --- | --- |
| `A` | Preferred / strategic | score >= 85 |
| `B` | Qualified / standard | 70 <= score < 85 |
| `C` | Conditional / under observation | 50 <= score < 70 |
| `BLOCKED` | Blocked | score < 50 **or any blocking compliance issue** (`SupplierComplianceStatusInterface::blockingIssues` not empty), whatever the score |
| `null` | Unrated | no KPI data and no block |

Boundaries are on the rounded 2-decimal score (84.99 is B, 85.00 is A).

### 1.3 Profile (tenant level)

`weights` (`delivery`, `quality`, `price`, `compliance`; each 0-100, **sum exactly 100**), `thresholds` (`a` > `b` > `c` > 0, `a` <= 100),
`window_months` (1-60, default 12). Defaults: weights 40/30/15/15, thresholds 85/70/50, 12 months. Created on first read
(`ensureDefault`) or by the daily command. A snapshot stores the profile it was computed with (`profile`).

### 1.4 Snapshots

One row per computation: `trigger` `EVENT` | `SCHEDULED` | `MANUAL`, window (`period_from`..`period_to`), KPI breakdown, `total_score`, `tier`,
`previous_score`, `previous_tier`, `score_delta` (current minus previous snapshot, `null` for the first), `blocking_reasons`, `computed_at`.
The newest snapshot of a supplier has `is_latest: true` (indexed; this is the "current rating").

Idempotency: `SCHEDULED` is unique per (supplier, period end) so re-running the daily command the same day rewrites the same row;
`EVENT` is unique per (supplier, day) so a burst of receipts rewrites one row; `MANUAL` always creates a row. A supplier with no data
and no block gets **no row** from scheduled/event runs (a manual run stores an unrated row with `tier: null`).

### 1.5 Recalculation triggers

- Queued, de-duplicated job `RecalculateVendorRatingJob` (unique per tenant+supplier+trigger for 120 s, after commit) requested by:
  `GoodsReceivedEvent`, `InvoiceMatchClearedEvent`, `InvoiceMatchBlockedEvent` (supplier resolved from the purchase order),
  `Modules\SupplierPortal\Events\SupplierComplianceChanged`, an update of an inspection result on `PurchaseReceiptLine`
  (observer: inspection status or accepted/rejected/released/returned quantity changed) and any save/delete of a
  `QmsNonconformity` with source `supplier` (observer; supplier = supplier whose id or `contact_id` is the NCR contact).
  No Procurement/Quality file was edited: these two use model observers registered by `VendorRatingServiceProvider`.
- Scheduled: `php artisan vendor-rating:snapshot [--tenant=ID] [--supplier=ID (needs --tenant)]`, daily 04:20 (`withoutOverlapping`, `onOneServer`).
- Manual: endpoints below.

### 1.6 Where the tier is visible to other modules (no column on `suppliers`)

Least invasive option: nothing is written on the Procurement supplier. Readers call
`Modules\SupplierPortal\Services\VendorRating\VendorRatingReader::current($tenantId, $supplierId)` (latest snapshot) or
`currentFor($tenantId, [$supplierIds])` (map supplierId => `{tier, score, computed_at}`), or listen to
`Modules\SupplierPortal\Events\VendorRatingTierChanged` (`tenantId, supplierId, previousTier, tier, score, snapshotId`) to hold orders of a BLOCKED
supplier. The purchasing staff (roles owner, admin, purchasing, procurement_manager) get a database/mail notification
(`VendorRatingTierDowngradedNotification`) when a supplier falls to C or BLOCKED.

## 2. Authentication, permissions, envelope

Internal endpoints: `Authorization: Bearer <sanctum>` + `X-Tenant-Id`, middleware `module.access:supplier_portal`
(read: owner, admin, accountant, accountant_readonly, external_fiduciary, purchasing, procurement_manager; write: owner, admin, accountant, purchasing, procurement_manager).
Changing the profile additionally needs role owner, admin, procurement_manager or permission `supplier_portal.vendor_rating_manage` (`supplier_portal.*`): otherwise 403.
Supplier endpoint: header `X-Supplier-Token` (the personal portal token); tenant and supplier come from the token only.

Success: `{ "data": ... }` (lists add `links` and `meta` Laravel pagination: `current_page, per_page, total, last_page, from, to`).
Business errors (HTTP 422): RFC 7807 problem + translated message:

```json
{ "type": "https://httpstatuses.com/422", "title": "weights_must_sum_to_100", "status": 422, "detail": "<translated>", "instance": "/api/...",
  "code": "weights_must_sum_to_100", "codes": ["weights_must_sum_to_100"], "message": "<translated>" }
```

Error codes: `weights_must_sum_to_100`, `weight_out_of_range`, `thresholds_must_descend`, `window_out_of_range` (frontend keys `VENDOR_RATING.ERROR.<CODE UPPERCASE>`).
Field validation errors (missing/non numeric weights, > 100, window outside 1-60, invalid filters) use the standard Laravel 422 `{message, errors: {field: [..]}}` with translated messages.
401 unauthenticated, 403 forbidden, 404 supplier not in the active company.

## 3. Internal endpoints (`/api/v1/supplier-portal/vendor-rating`)

### GET `/dashboard`
Every supplier of the company with its latest rating. Query: `search` (name or code), `tier` (`A|B|C|BLOCKED|UNRATED`), `min_score`, `max_score`,
`sort` (`score` default | `name` | `tier` | `delta` | `computed_at`), `direction` (`desc` default | `asc`), `per_page` (1-100, default 25), `page`.
Never-rated suppliers always come last.

```json
{ "data": [ { "supplier_id": "uuid", "supplier_code": "F0001", "supplier_name": "Alfa Forniture", "supplier_status": "active",
              "qualification_status": "qualified", "rated": true, "snapshot_id": "uuid", "tier": "A", "total_score": "97.50",
              "score_delta": "-1.20", "previous_tier": "A", "blocking_issues": 0, "computed_at": "2028-06-15T10:00:00+00:00" } ],
  "distribution": { "A": 1, "B": 0, "C": 0, "BLOCKED": 1, "UNRATED": 1, "total": 3 },
  "links": {}, "meta": { "current_page": 1, "per_page": 25, "total": 3, "last_page": 1, "from": 1, "to": 3 } }
```
Unrated rows: `rated: false`, `tier`, `total_score`, `score_delta`, `previous_tier`, `snapshot_id`, `computed_at` = `null`.

### GET `/suppliers/{supplierId}` (scorecard)
```json
{ "data": { "supplier": { "id": "uuid", "code": "F0001", "name": "Alfa Forniture", "status": "active", "qualification_status": "qualified" },
            "current": { /* Snapshot, see below; null when never rated */ },
            "trend": [ { "snapshot_id": "uuid", "period_to": "2028-06-15", "computed_at": "ISO", "trigger": "SCHEDULED", "total_score": "97.50", "tier": "A" } ],
            "profile": { "weights": { "delivery": "40.00", "quality": "30.00", "price": "15.00", "compliance": "15.00" },
                         "thresholds": { "a": "85.00", "b": "70.00", "c": "50.00" }, "window_months": 12 } } }
```
`trend`: the last 24 snapshots, oldest first (draw the trend line from `computed_at`/`total_score`; colour by `tier`).

**Snapshot** (also returned by history and recalculate):
```json
{ "id": "uuid", "supplier_id": "uuid", "period_from": "2027-06-16", "period_to": "2028-06-15", "trigger": "SCHEDULED",
  "total_score": "97.50", "tier": "A", "previous_score": null, "previous_tier": null, "score_delta": null, "is_latest": true,
  "kpis": [ { "key": "delivery", "value": "100.00", "weight": "40.00", "effective_weight": "40.00", "data_available": true,
              "sample": { "lines": 1, "on_time_lines": 1, "in_full_lines": 1, "otif_lines": 1, "late_or_short_lines": 0 } },
            { "key": "price", "value": null, "weight": "15.00", "effective_weight": null, "data_available": false, "sample": { "priced_order_lines": 0, "quoted_price_score": null, "invoice_lines": 0, "invoiced_price_score": null } } ],
  "profile": { "weights": { }, "thresholds": { "a": "85.00", "b": "70.00", "c": "50.00" }, "window_months": 12 },
  "blocking_reasons": [ { "requirement_id": "uuid", "code": "DURC", "reason": "missing|rejected|expired" } ],
  "computed_at": "2028-06-15T10:00:00+00:00" }
```
`kpis` is always the 4 KPIs in the order delivery, quality, price, compliance. `supplier_name` is included in history rows only if the relation is loaded (it is not).

### GET `/suppliers/{supplierId}/snapshots` (history)
Newest first. Query: `trigger` (`EVENT|SCHEDULED|MANUAL`), `from`, `to` (`YYYY-MM-DD`, filter on `period_to`; `to` >= `from`), `per_page`, `page`. Returns `data: [Snapshot]` + `links`/`meta`.

### POST `/suppliers/{supplierId}/recalculate`
No body. Rates the supplier now (synchronously) and stores a `MANUAL` snapshot (an unrated one when there is no data). 200 `{ "data": Snapshot }`. Needs module write access.

### POST `/recalculate`
No body. Queues one `MANUAL` job per supplier of the company. 202 `{ "queued": 12 }`. Needs module write access.

### GET `/profile`
`{ "data": { "id": "uuid", "weights": {...}, "thresholds": {"a","b","c"}, "window_months": 12, "updated_by": "uuid|null", "updated_at": "ISO|null" } }`. Creates the default profile on first call.

### PUT `/profile`
Owner, admin, procurement_manager or `supplier_portal.vendor_rating_manage`.
```json
{ "weights": { "delivery": 40, "quality": 30, "price": 15, "compliance": 15 }, "thresholds": { "a": 85, "b": 70, "c": 50 }, "window_months": 12 }
```
`weights` and `thresholds` required, `window_months` optional. 200 returns the profile like GET. 422 business codes: `weights_must_sum_to_100`, `weight_out_of_range`,
`thresholds_must_descend`, `window_out_of_range` (several can be listed in `codes`). Existing snapshots keep their own profile; new ones use it.
Show the running weight total in the form and validate client side with the same rules (`VENDOR_RATING.VALIDATION.*`).

## 4. Supplier endpoint

### GET `/api/v1/supplier-self-service/vendor-rating` (header `X-Supplier-Token`)
Own rating only (a `supplier_id` query parameter is ignored). Never contains internal notes, other suppliers, the profile/benchmark, `quoted_price_score`,
`ncr_penalty`, ids of snapshots or the trigger.

```json
{ "data": { "rated": true, "tier": "A", "total_score": "97.50", "previous_tier": "B", "score_delta": "3.10",
            "period_from": "2027-06-16", "period_to": "2028-06-15", "computed_at": "ISO",
            "thresholds": { "a": "85.00", "b": "70.00", "c": "50.00" },
            "kpis": [ { "key": "price", "value": "83.33", "weight": "15.00", "effective_weight": "15.00", "data_available": true, "sample": { "invoice_lines": 0 } } ],
            "blocking_reasons": [ { "requirement_id": "uuid", "code": "DURC", "reason": "expired" } ],
            "hints": [ { "code": "WEAKEST_KPI", "kpi": "price", "severity": "high", "params": { "kpi": "Price competitiveness", "value": "83.33", "points_lost": "2.50" }, "message": "<translated>" } ] } }
```
Not rated yet: `{ "rated": false, "tier": null, "total_score": null, "hints": [] }`.
Visible `sample` keys: delivery `lines, on_time_lines, in_full_lines, otif_lines, late_or_short_lines`; quality `receipt_lines, inspected_lines, rejected_lines, rejected_lines_percent, ncr_count, ncr_open`; price `invoice_lines`; compliance `completeness_percent, blocking_issues`.

Hint codes (`severity`): `WEAKEST_KPI` (high; KPI losing most points; `params` kpi, value, points_lost), `TIP_DELIVERY|TIP_QUALITY|TIP_PRICE|TIP_COMPLIANCE`
(medium; a KPI below 85), `COMPLIANCE_BLOCKED` (critical; `params` document = requirement code, reason `missing|rejected|expired`),
`DOCUMENT_EXPIRING` (medium; accepted documents expiring within 60 days; `params` document, days, date), `KEEP_UP` (info; nothing to improve).
`message` is already translated in the language of the request (`Accept-Language`/locale middleware); the frontend may instead render `VENDOR_RATING.HINT.<code>` with `params`
(`{kpi} {value} {points_lost} {document} {reason} {days} {date}`; translate `reason` with `VENDOR_RATING.REASON.<REASON>`).

## 5. Translations

Frontend dictionary (served by the API, seeded by `VendorRatingFrontendTranslations`, 4 locales it/en/de/fr, placeholders `{name}`), prefix `VENDOR_RATING.`:
`PAGE.*`, `DASHBOARD.*`, `SCORECARD.*`, `TREND.*`, `HISTORY.*`, `COLUMN.*`, `FILTER.*`, `SORT.*`, `ACTION.*`, `TIER.<A|B|C|BLOCKED|UNRATED>.NAME|MEANING`,
`TRIGGER.<EVENT|SCHEDULED|MANUAL>`, `KPI.<DELIVERY|QUALITY|PRICE|COMPLIANCE>.NAME|DESCRIPTION|TOOLTIP`, `KPI.VALUE|WEIGHT|EFFECTIVE_WEIGHT|EFFECTIVE_WEIGHT_TOOLTIP|DATA_AVAILABLE|NO_DATA`,
`SAMPLE.<SAMPLE KEY UPPERCASE>` (e.g. `SAMPLE.OTIF_LINES`), `REASON.<MISSING|REJECTED|EXPIRED>`, `PROFILE.*`, `VALIDATION.*`, `ERROR.<CODE UPPERCASE>`,
`HINT.<CODE>`, `PORTAL.*`, `SEVERITY.<INFO|MEDIUM|HIGH|CRITICAL>`, `NOTIFICATION.DOWNGRADED.TITLE|BODY`.
Backend dictionary: `lang/{it,de,fr,en}/vendor_rating.php` (`errors.*`, `validation.*`, `tiers.*`, `kpis.*`, `hints.*`, `reasons.*`, `notification.*`).

## 6. Persistence and files

Tables `sp_vendor_rating_profiles` (one per tenant: `weight_delivery|quality|price|compliance`, `threshold_a|b|c`, `window_months`, `updated_by`) and
`sp_vendor_rating_snapshots` (`supplier_id, period_from, period_to, trigger, idempotency_key, kpis json, weights json (profile used), total_score, tier, previous_score,
previous_tier, score_delta, blocking_reasons json, is_latest, computed_at`; unique `(tenant_id, supplier_id, idempotency_key)`, indexes on `(tenant_id, supplier_id, is_latest)`,
`(tenant_id, is_latest, tier)`, `(tenant_id, supplier_id, computed_at)`). Migration `2028_02_03_000100_create_sp_vendor_rating_tables.php` (the SQLite schema dump has to be regenerated by the lead).
Routes: `modules/44_SupplierPortal/routes/vendor_rating.php`. Tests: `tests/Unit/SupplierPortal/VendorRating`, `tests/Feature/SupplierPortal/VendorRating`.
