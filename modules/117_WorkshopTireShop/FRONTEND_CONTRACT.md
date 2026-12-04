# Mod 124 Workshop and tire shop: frontend contract

Backend module `modules/117_WorkshopTireShop` (namespace `Modules\WorkshopTireShop`, table prefix `wts_`, feature flag and module access key `workshop_tire_shop`, permission keys `workshop_tire_shop.read` / `workshop_tire_shop.write`). Issue #370.

All endpoints sit under `/api/v1/workshop-tire-shop/` and need `Authorization: Bearer`, `X-Tenant-Id` and `Accept-Language` (`it`, `de`, `fr`, `en`). Texts are NEVER hardcoded in the client: every label comes from the translation store (keys below, served by the existing translations endpoint with group `workshopTireShop`, `NAV`, `PAGE_TITLE`) or from `GET dictionary`.

Envelope of every success: `{ "success": true, "message": "...", "data": ..., "meta": {...} }` (paged lists carry `meta` with page, per_page, total). Errors: RFC 7807 `application/problem+json` with `type, title, status, detail, code` and an optional `context` object; `detail` is already translated, show it as is, branch on `code`. Validation errors are the usual 422 with `errors.<field>[]`.

IMPORTANT figures and rules shown by the UI are REFERENCE values: PFU brackets and vRG fees are flagged `is_indicative: true` in the tariff rows; show the flag and the `reference_note`.

## Endpoints

| Method | Path | Purpose |
|---|---|---|
| GET | `dictionary` | `{locale, texts, catalogs}`: texts of the vertical and the catalogues (enums, inspection rules, tire sizes defaults) |
| GET | `dashboard` | counters `{vehicles, inspections_due_30_days, inspections_overdue, deposits_in_warehouse, picking_queue, open_work_orders, appointments_today, to_invoice}` |
| POST | `setup/provision` | creates the three default bays (MECH, ALIGN, TIRE) and a sample tire rack zone `TIRE` in the default warehouse (idempotent: `{bays_created, bins_created}`) |
| GET | `regulatory/preview` | query `country_code` (CH/IT), `vehicle_class`, `first_registration_date` (Y-m-d), `type_approval`: `{country_code, rule_code, rule_label_key, next_inspection_due_date, type_approval}` |
| GET | `vehicles` | paged; query `search`, `customer_id`, `per_page` |
| POST | `vehicles` | create |
| GET | `vehicles/lookup` | query `query` (plate, VIN or Typenschein), optional `type` (`plate`/`vin`/`type_approval`), `refresh`; result `{found, key, from_cache, source, vehicle, existing_vehicle_id, type_approval}` |
| GET / PUT / DELETE | `vehicles/{id}` | read / update / soft delete |
| GET | `vehicles/{id}/overview` | Vehicle 360: vehicle, active deposit, open orders, service history, tread alerts, next inspection |
| GET / POST | `vehicles/{id}/service-history` | digital service book |
| GET | `tire-deposits` | paged; query `status`, `season_type`, `vehicle_id`, `search` |
| POST | `tire-deposits` | check-in (see payload) |
| GET | `tire-deposits/picking-queue` | query `status`; rows ordered by appointment time |
| GET | `tire-deposits/warehouse-map` | zones, aisles, racks, shelves, bins with occupancy |
| GET | `tire-deposits/{id}` | one deposit |
| GET | `tire-deposits/{id}/labels` | `{labels: [{position, position_code, zpl}]}` four ZPL II labels |
| GET | `tire-deposits/{id}/receipt` | `{receipt_html}` |
| POST | `tire-deposits/{id}/request-picking` | body `{work_order_id?, due_at?}` |
| POST | `tire-deposits/{id}/prepare` | mark prepared for the bay |
| POST | `tire-deposits/{id}/check-out` | body `{notes?}` |
| POST | `tire-deposits/{id}/return-to-rack` | cancel a picking |
| POST | `tire-deposits/{id}/dispose` | dispose of the set |
| GET / POST / PUT | `storage-tariffs`, `storage-tariffs/{id}` | tenant storage tariffs (global reference rows are read only: `tariff_read_only`) |
| GET | `tariffs/pfu` | IT PFU brackets (read only reference) |
| GET | `tariffs/ch-disposal` | CH vRG fees (read only reference) |
| GET / POST | `work-orders` | paged list / create |
| GET / PUT | `work-orders/{id}` | read / update (not when invoiced or cancelled: `work_order_locked`) |
| POST | `work-orders/{id}/transition` | body `{status}` |
| POST | `work-orders/{id}/invoice-preview` | lines and totals, nothing saved |
| POST | `work-orders/{id}/invoice` | body `{invoice_date?}`; creates the invoice (idempotent: second call returns `already_invoiced: true`) |
| GET | `planner` | query `from`, `to` (dates, `to` after `from`), optional `bay_type`: bays with their orders and capacity |
| GET / POST / PUT | `bays`, `bays/{id}` | bay catalogue (`code` is immutable) |
| GET | `booking/slots` | query `date`, `bay_type`, `duration_minutes`, `vehicle_id` or `plate`: `{date, bay_type, duration_minutes, slots, tire_readiness}` |
| POST | `booking` | create a booking: a work order that is `booked` straight away on a free bay |
| GET / PUT | `campaigns/settings` | windows, season switch, channels, templates, base URL |
| GET | `campaigns/runs` | paged runs |
| POST | `campaigns/run` | body `{dry_run?, date?}`: `{run, candidates, counts}` |
| GET | `campaigns/runs/{id}/dispatches` | the reminders of a run |

The booking endpoints are authenticated like the others; `link_token` only prefills and verifies the plate of a campaign link (`booking_link_invalid`, 403 when forged or expired).

## Payloads

Vehicle (create/update): `license_plate` (required on create, normalised upper case without spaces), `customer_id`, `vin_number` (17), `swiss_type_approval_code` (Typenschein, tolerant validation, the response carries `type_approval` with `valid`, `kind`, `issues[]`), `country_code` (`CH`/`IT`), `vehicle_class` (`passenger`/`commercial`/`special`), `make`, `model`, `version`, `engine_code`, `fuel_type`, `kw_power`, `first_registration_date`, `current_mileage_km`, `next_inspection_due_date` (computed from the country rule when omitted; the response also has `next_inspection_rule`), `approved_tire_sizes[]`, `digital_service_book_notes`.

Check-in `POST tire-deposits`: `vehicle_id` (required), `customer_id`, `season_type` (required: `winter`/`summer`/`all_season`), `tire_size` (required), `tire_brand`, `tire_model`, `dot_code`, `tread_depth_fl_mm`, `tread_depth_fr_mm`, `tread_depth_rl_mm`, `tread_depth_rr_mm` (FL=AS front left, FR=AD, RL=PS, RR=PD), `with_rims`, `rim_type` (`alloy`/`steel`/`none`), `rim_condition_notes`, `storage_fee_tariff_id`, `warehouse_location_bin_id` (optional; else the first free bin is assigned), `notes`.
Response `data`: `{deposit, warnings, labels, receipt_html}`. `deposit`: id, deposit_code (`HG-<year>-<5 digits>`), vehicle_id, license_plate, season_type, tire_*, tread_depth_*_mm, with_rims, rim_type, bin_barcode, status, `allowed_transitions[]`, checked_in_at, picking_requested_at, picking_due_at, prepared_at, checked_out_at, warnings. A warning: `{code, severity (danger|warning), position_code (AS|AD|PS|PD), depth_mm, threshold_mm, message}`; codes `tread.below_legal_minimum`, `tread.below_winter_recommended`, `storage.no_bin_available`.

Deposit status machine: `checked_in -> picking_requested -> prepared_for_bay -> checked_out`; back: `picking_requested|prepared_for_bay -> checked_in` (return-to-rack); `checked_in -> disposed`. Any other jump: 409 `deposit_invalid_transition`. Use `allowed_transitions` to enable buttons.

Work order `POST/PUT work-orders`: `vehicle_id`, `customer_id`, `bay_id`, `service_kind` (`mechanic`/`alignment`/`tire_change`), `scheduled_start`, `scheduled_end`, `intake_mileage_km`, `fuel_level_percentage`, `walkaround_damage[] {zone, x, y (0-100), type, photo_urls[]}`, `courtesy_car_vehicle_id`, `technician_time_logs[] {technician_user_id, started_at, ended_at}`, `linked_tire_deposit_id`, `notes`, `labor_lines[] {labor_guide_code, description, hours, hourly_rate, vat_rate, technician_user_id}`, `part_lines[] {product_id, sku, description, quantity, unit_price, vat_rate, is_tire, is_new_tire, tire_weight_kg, tire_category (passenger|light_truck|truck|motorcycle), batch_lot}` (`tire_weight_kg` and `tire_category` are required for tire lines: they drive PFU / vRG).
A work order created with a bay and a start is `booked` straight away (otherwise `draft`; `draft -> booked` needs bay and schedule). Create response `data`: `{order, tire_readiness, warnings}`; update response `{order, warnings}`. `tire_readiness`: `{has_deposit, deposit_id, deposit_code, season_type, status, ready, picking_requested, picking_triggered, bin, picking_due_at}`; booking an order of a vehicle with a stored set triggers the picking by itself (`picking_triggered: true`); `warnings` may contain `tire_readiness.not_prepared` when the order starts and the set is not prepared.
Work order status machine: `draft -> booked -> checked_in -> in_progress -> completed -> invoiced`; `draft|booked|checked_in|in_progress -> cancelled`; `booked -> draft`. 409 `work_order_invalid_transition` otherwise. Overlap errors: 409 `bay_overlap`, `courtesy_car_unavailable`; 422 `courtesy_car_is_vehicle`; 409 `no_bay_available` on booking.

Invoice preview / invoice `data`: `{preview, already_invoiced, order, invoice {id, number}|null, currency, jurisdiction (CH|IT), lines[], totals {net, vat, gross}}`; a line: `{kind (labor|part|regulatory), code, description, quantity, unit_price, vat_rate, net, vat, gross}`. Regulatory lines: `VRG` (CH, per tire category, fee in CHF) and `PFU` (IT, per weight bracket, EUR); the jurisdiction follows the customer country, then the company country. Amounts are decimal strings.

Campaign run `data`: `{run, candidates[], counts {candidates, dispatched, skipped, failed}}`; a candidate `{kind (inspection|season), window_days, period, vehicle_id, license_plate, customer_id, deposit_id, status}`; a dry run has `run: null` and status `would_send`. Settings `data`: `{enabled, inspection_windows[], season_windows[], season_switch {summer_from, winter_from} (MM-DD), channels[] (email|sms|whatsapp), template_codes, booking_base_url}`.

## Error codes (`code` of the problem, text in `workshopTireShop.error.<code>`)

See the `workshopTireShop.error.*` rows of the catalogue table below.

## Translation keys

All keys exist in `it`, `de`, `fr`, `en` (zero overlap with the other seeders). Placeholders are written `{name}`. The tables give the English text as the one-line meaning.

### UI keys (`workshopTireShop.*`, `NAV.*`, `PAGE_TITLE.*`)

| Key | Meaning (en) |
|---|---|
| `NAV.WORKSHOP_TIRE_SHOP` | Workshop and tire shop |
| `PAGE_TITLE.WORKSHOP_TIRE_SHOP` | Workshop and tire shop |
| `NAV.WTS_DASHBOARD` | Workshop dashboard |
| `PAGE_TITLE.WTS_DASHBOARD` | Workshop dashboard |
| `NAV.WTS_VEHICLES` | Vehicle registry |
| `PAGE_TITLE.WTS_VEHICLES` | Vehicle registry |
| `NAV.WTS_VEHICLE` | Vehicle 360 |
| `PAGE_TITLE.WTS_VEHICLE` | Vehicle 360 |
| `NAV.WTS_TIRE_HOTEL` | Tire hotel |
| `PAGE_TITLE.WTS_TIRE_HOTEL` | Tire hotel |
| `NAV.WTS_WAREHOUSE_MAP` | Tire warehouse map |
| `PAGE_TITLE.WTS_WAREHOUSE_MAP` | Tire warehouse map |
| `NAV.WTS_PICKING` | Picking queue |
| `PAGE_TITLE.WTS_PICKING` | Picking queue |
| `NAV.WTS_PLANNER` | Bay planner |
| `PAGE_TITLE.WTS_PLANNER` | Bay planner |
| `NAV.WTS_WORK_ORDERS` | Work orders |
| `PAGE_TITLE.WTS_WORK_ORDERS` | Work orders |
| `NAV.WTS_WORK_ORDER` | Work order |
| `PAGE_TITLE.WTS_WORK_ORDER` | Work order |
| `NAV.WTS_CAMPAIGNS` | Seasonal campaigns |
| `PAGE_TITLE.WTS_CAMPAIGNS` | Seasonal campaigns |
| `NAV.WTS_BOOKING` | Book an appointment |
| `PAGE_TITLE.WTS_BOOKING` | Book an appointment |
| `NAV.WTS_TARIFFS` | Tariffs and contributions |
| `PAGE_TITLE.WTS_TARIFFS` | Tariffs and contributions |
| `workshopTireShop.btn.add` | Add |
| `workshopTireShop.btn.addLine` | Add line |
| `workshopTireShop.btn.back` | Back |
| `workshopTireShop.btn.book` | Book |
| `workshopTireShop.btn.cancel` | Cancel |
| `workshopTireShop.btn.checkIn` | Check into the hotel |
| `workshopTireShop.btn.checkOut` | Check out |
| `workshopTireShop.btn.close` | Close |
| `workshopTireShop.btn.confirm` | Confirm |
| `workshopTireShop.btn.convert` | Convert to invoice |
| `workshopTireShop.btn.create` | Create |
| `workshopTireShop.btn.delete` | Delete |
| `workshopTireShop.btn.dispose` | Dispose |
| `workshopTireShop.btn.dryRun` | Dry run |
| `workshopTireShop.btn.edit` | Edit |
| `workshopTireShop.btn.lookup` | Look up in the registry |
| `workshopTireShop.btn.markPrepared` | Mark as prepared for the bay |
| `workshopTireShop.btn.newDeposit` | New deposit |
| `workshopTireShop.btn.newVehicle` | New vehicle |
| `workshopTireShop.btn.newWorkOrder` | New work order |
| `workshopTireShop.btn.previewInvoice` | Invoice preview |
| `workshopTireShop.btn.print` | Print |
| `workshopTireShop.btn.printLabels` | Print the 4 labels |
| `workshopTireShop.btn.printReceipt` | Print the receipt |
| `workshopTireShop.btn.provision` | Set up the workshop |
| `workshopTireShop.btn.refresh` | Refresh |
| `workshopTireShop.btn.requestPicking` | Request picking |
| `workshopTireShop.btn.returnToRack` | Return to the rack |
| `workshopTireShop.btn.run` | Run now |
| `workshopTireShop.btn.save` | Save |
| `workshopTireShop.btn.search` | Search |
| `workshopTireShop.btn.transition` | Change status |
| `workshopTireShop.general.loading` | Loading… |
| `workshopTireShop.general.empty` | Nothing here yet |
| `workshopTireShop.general.noResults` | No results |
| `workshopTireShop.general.total` | Total |
| `workshopTireShop.general.net` | Net |
| `workshopTireShop.general.vat` | VAT |
| `workshopTireShop.general.gross` | Gross |
| `workshopTireShop.general.status` | Status |
| `workshopTireShop.general.actions` | Actions |
| `workshopTireShop.general.date` | Date |
| `workshopTireShop.general.notes` | Notes |
| `workshopTireShop.general.yes` | Yes |
| `workshopTireShop.general.no` | No |
| `workshopTireShop.general.all` | All |
| `workshopTireShop.general.from` | From |
| `workshopTireShop.general.to` | To |
| `workshopTireShop.general.customer` | Customer |
| `workshopTireShop.general.indicative` | Indicative values: verify them with the official tariff in force before invoicing. |
| `workshopTireShop.general.mockData` | Demo data of the built-in connector, not real registry data. |
| `workshopTireShop.general.source` | Source |
| `workshopTireShop.general.fromCache` | From the local cache |
| `workshopTireShop.general.page` | Page {page} of {pages} |
| `workshopTireShop.general.previous` | Previous |
| `workshopTireShop.general.next` | Next |
| `workshopTireShop.general.today` | Today |
| `workshopTireShop.general.error` | The operation failed. Try again. |
| `workshopTireShop.dashboard.title` | Workshop and tire shop dashboard |
| `workshopTireShop.dashboard.vehicles` | Vehicles in the registry |
| `workshopTireShop.dashboard.inspectionsDue` | Inspections in the next 30 days |
| `workshopTireShop.dashboard.inspectionsOverdue` | Overdue inspections |
| `workshopTireShop.dashboard.deposits` | Tire sets in the warehouse |
| `workshopTireShop.dashboard.pickingQueue` | In the picking queue |
| `workshopTireShop.dashboard.openOrders` | Open work orders |
| `workshopTireShop.dashboard.appointmentsToday` | Today's appointments |
| `workshopTireShop.dashboard.toInvoice` | To invoice |
| `workshopTireShop.dashboard.lastRun` | Last campaign: {sent} sent, {failed} failed |
| `workshopTireShop.vehicle.title` | Vehicles |
| `workshopTireShop.vehicle.plate` | License plate |
| `workshopTireShop.vehicle.vin` | Chassis (VIN) |
| `workshopTireShop.vehicle.typeApproval` | Typenschein (pos. 24) / type approval |
| `workshopTireShop.vehicle.typeApprovalHint` | Type approval code of the registration certificate, for example 1234 or e1*2007/46*0123*05 |
| `workshopTireShop.vehicle.country` | Country |
| `workshopTireShop.vehicle.class` | Vehicle class |
| `workshopTireShop.vehicle.make` | Make |
| `workshopTireShop.vehicle.model` | Model |
| `workshopTireShop.vehicle.version` | Version |
| `workshopTireShop.vehicle.engineCode` | Engine code |
| `workshopTireShop.vehicle.fuel` | Fuel |
| `workshopTireShop.vehicle.power` | Power (kW) |
| `workshopTireShop.vehicle.firstRegistration` | First registration |
| `workshopTireShop.vehicle.mileage` | Mileage |
| `workshopTireShop.vehicle.nextInspection` | Next inspection |
| `workshopTireShop.vehicle.inspectionRule` | Rule |
| `workshopTireShop.vehicle.tireSizes` | Homologated tire sizes |
| `workshopTireShop.vehicle.serviceBook` | Digital service book |
| `workshopTireShop.vehicle.customer` | Owner |
| `workshopTireShop.vehicle.lookupPlaceholder` | Plate, VIN or Typenschein |
| `workshopTireShop.vehicle.lookupFound` | Vehicle found: {make} {model} |
| `workshopTireShop.vehicle.lookupNotFound` | No vehicle found for this key. |
| `workshopTireShop.vehicle.alreadyRegistered` | The vehicle is already in the registry. |
| `workshopTireShop.vehicle.inspectionIn` | in {days} days |
| `workshopTireShop.vehicle.inspectionOverdue` | overdue by {days} days |
| `workshopTireShop.vehicle.sectionSpecs` | Specifications |
| `workshopTireShop.vehicle.sectionInspection` | Inspection |
| `workshopTireShop.vehicle.sectionDeposits` | Stored tires |
| `workshopTireShop.vehicle.sectionOrders` | Open work orders |
| `workshopTireShop.vehicle.sectionHistory` | Service history |
| `workshopTireShop.history.entryDate` | Date |
| `workshopTireShop.history.entryType` | Type of work |
| `workshopTireShop.history.mileage` | Mileage |
| `workshopTireShop.history.parts` | Installed parts |
| `workshopTireShop.history.batchLots` | Batch and lot numbers |
| `workshopTireShop.history.batchLot` | Lot |
| `workshopTireShop.history.technicianNotes` | Technician notes |
| `workshopTireShop.history.nextDeadlines` | Next deadlines |
| `workshopTireShop.history.deadlineLabel` | Deadline description |
| `workshopTireShop.history.dueDate` | Due on |
| `workshopTireShop.history.dueMileage` | Due at km |
| `workshopTireShop.history.newEntry` | New entry |
| `workshopTireShop.history.empty` | No work recorded yet. |
| `workshopTireShop.deposit.title` | Tire hotel |
| `workshopTireShop.deposit.code` | Deposit code |
| `workshopTireShop.deposit.season` | Season |
| `workshopTireShop.deposit.brand` | Brand |
| `workshopTireShop.deposit.model` | Model |
| `workshopTireShop.deposit.size` | Size |
| `workshopTireShop.deposit.dot` | DOT code |
| `workshopTireShop.deposit.tread` | Tread depth (mm) |
| `workshopTireShop.deposit.withRims` | With rims |
| `workshopTireShop.deposit.rimType` | Rim type |
| `workshopTireShop.deposit.rimNotes` | Rim condition |
| `workshopTireShop.deposit.bin` | Location |
| `workshopTireShop.deposit.binAuto` | Assign automatically |
| `workshopTireShop.deposit.tariff` | Storage tariff |
| `workshopTireShop.deposit.checkedInAt` | Checked in on |
| `workshopTireShop.deposit.pickingRequestedAt` | Picking requested on |
| `workshopTireShop.deposit.preparedAt` | Prepared at |
| `workshopTireShop.deposit.checkedOutAt` | Checked out on |
| `workshopTireShop.deposit.warnings` | Tire condition warnings |
| `workshopTireShop.deposit.drawerTitle` | Tire set check-in |
| `workshopTireShop.deposit.labels` | Storage labels |
| `workshopTireShop.deposit.labelPosition` | Label {code} |
| `workshopTireShop.deposit.receipt` | Deposit receipt |
| `workshopTireShop.deposit.checkedInDone` | Set checked in: {code} |
| `workshopTireShop.deposit.noBin` | No free location: assign by hand. |
| `workshopTireShop.deposit.confirmDispose` | Dispose of the tire set that was not collected? |
| `workshopTireShop.deposit.tireOnly` | Tires only |
| `workshopTireShop.map.title` | Tire warehouse map |
| `workshopTireShop.map.zone` | Zone |
| `workshopTireShop.map.aisle` | Aisle |
| `workshopTireShop.map.rack` | Rack |
| `workshopTireShop.map.shelf` | Shelf |
| `workshopTireShop.map.bin` | Bin |
| `workshopTireShop.map.free` | Free |
| `workshopTireShop.map.partial` | Partly occupied |
| `workshopTireShop.map.full` | Full |
| `workshopTireShop.map.locked` | Locked |
| `workshopTireShop.map.capacity` | Capacity (sets) |
| `workshopTireShop.map.occupied` | Occupied |
| `workshopTireShop.map.utilisation` | Utilisation |
| `workshopTireShop.map.filterSearch` | Plate, code or customer |
| `workshopTireShop.map.filterSeason` | Season |
| `workshopTireShop.map.filterCustomer` | Customer |
| `workshopTireShop.map.unassigned` | Sets without a location |
| `workshopTireShop.map.matches` | {count} sets found |
| `workshopTireShop.picking.title` | Picking queue |
| `workshopTireShop.picking.appointment` | Appointment |
| `workshopTireShop.picking.noAppointment` | No appointment |
| `workshopTireShop.picking.minutesUntil` | in {minutes} minutes |
| `workshopTireShop.picking.late` | {minutes} minutes late |
| `workshopTireShop.picking.workOrder` | Work order |
| `workshopTireShop.picking.bay` | Bay |
| `workshopTireShop.picking.empty` | Nothing to pick. |
| `workshopTireShop.planner.title` | Bay planner |
| `workshopTireShop.planner.bays` | Bays |
| `workshopTireShop.planner.bookings` | Bookings |
| `workshopTireShop.planner.unscheduled` | To be scheduled |
| `workshopTireShop.planner.day` | Day |
| `workshopTireShop.planner.week` | Week |
| `workshopTireShop.planner.capacity` | Capacity |
| `workshopTireShop.planner.bayType` | Bay type |
| `workshopTireShop.planner.bayCode` | Code |
| `workshopTireShop.planner.bayName` | Name |
| `workshopTireShop.planner.bayActive` | Active |
| `workshopTireShop.planner.color` | Colour |
| `workshopTireShop.planner.newBay` | New bay |
| `workshopTireShop.planner.tireReady` | Tires ready |
| `workshopTireShop.planner.tireNotReady` | Tires not ready yet |
| `workshopTireShop.planner.conflict` | The bay is taken in that time window. |
| `workshopTireShop.order.title` | Work orders |
| `workshopTireShop.order.number` | Number |
| `workshopTireShop.order.vehicle` | Vehicle |
| `workshopTireShop.order.customer` | Customer |
| `workshopTireShop.order.bay` | Bay |
| `workshopTireShop.order.serviceKind` | Kind of work |
| `workshopTireShop.order.start` | Start |
| `workshopTireShop.order.end` | End |
| `workshopTireShop.order.intake` | Intake |
| `workshopTireShop.order.mileage` | Mileage at intake |
| `workshopTireShop.order.fuel` | Fuel level (%) |
| `workshopTireShop.order.courtesyCar` | Courtesy car |
| `workshopTireShop.order.timeLogs` | Technician time logs |
| `workshopTireShop.order.technician` | Technician |
| `workshopTireShop.order.startedAt` | From |
| `workshopTireShop.order.endedAt` | To |
| `workshopTireShop.order.linkedDeposit` | Linked stored tires |
| `workshopTireShop.order.notes` | Notes |
| `workshopTireShop.order.transitionDone` | Status updated. |
| `workshopTireShop.order.timerStart` | Start timer |
| `workshopTireShop.order.timerStop` | Stop timer |
| `workshopTireShop.order.warnNotPrepared` | The stored tires are not prepared for the bay yet. |
| `workshopTireShop.damage.title` | Walk-around damage check |
| `workshopTireShop.damage.hint` | Tap the outline to mark a damage. |
| `workshopTireShop.damage.add` | Add damage |
| `workshopTireShop.damage.zone` | Zone |
| `workshopTireShop.damage.type` | Type of damage |
| `workshopTireShop.damage.photos` | Photos |
| `workshopTireShop.damage.scratch` | Scratch |
| `workshopTireShop.damage.dent` | Dent |
| `workshopTireShop.damage.crack` | Crack |
| `workshopTireShop.damage.other` | Other |
| `workshopTireShop.damage.front` | Front |
| `workshopTireShop.damage.rear` | Rear |
| `workshopTireShop.damage.left` | Left |
| `workshopTireShop.damage.right` | Right |
| `workshopTireShop.damage.roof` | Roof |
| `workshopTireShop.labor.title` | Labour |
| `workshopTireShop.labor.code` | Labour guide code |
| `workshopTireShop.labor.description` | Description |
| `workshopTireShop.labor.hours` | Hours |
| `workshopTireShop.labor.rate` | Hourly rate |
| `workshopTireShop.labor.vat` | VAT % |
| `workshopTireShop.part.title` | Parts and tires |
| `workshopTireShop.part.product` | Article |
| `workshopTireShop.part.sku` | SKU |
| `workshopTireShop.part.description` | Description |
| `workshopTireShop.part.quantity` | Quantity |
| `workshopTireShop.part.price` | Unit price |
| `workshopTireShop.part.vat` | VAT % |
| `workshopTireShop.part.isTire` | Is a tire |
| `workshopTireShop.part.isNew` | New tire |
| `workshopTireShop.part.weight` | Tire weight (kg) |
| `workshopTireShop.part.category` | Category |
| `workshopTireShop.part.lot` | Lot |
| `workshopTireShop.part.reserved` | Reserved in stock |
| `workshopTireShop.part.issued` | Issued from stock |
| `workshopTireShop.readiness.title` | Stored tires |
| `workshopTireShop.readiness.ready` | Ready on the bay |
| `workshopTireShop.readiness.pickingRequested` | Picking requested |
| `workshopTireShop.readiness.pickingTriggered` | Picking requested automatically for the appointment. |
| `workshopTireShop.readiness.noDeposit` | No tire set stored for this vehicle. |
| `workshopTireShop.invoice.title` | Work order invoice |
| `workshopTireShop.invoice.preview` | Preview |
| `workshopTireShop.invoice.lines` | Lines |
| `workshopTireShop.invoice.regulatory` | Statutory contributions |
| `workshopTireShop.invoice.pfuNote` | The PFU contribution is shown on a separate line, subject to VAT like the tire. |
| `workshopTireShop.invoice.vrgNote` | The advance disposal fee (vRG) is shown by tire category. |
| `workshopTireShop.invoice.invoiced` | Invoiced: {number} |
| `workshopTireShop.invoice.alreadyInvoiced` | The work order was already invoiced. |
| `workshopTireShop.invoice.date` | Invoice date |
| `workshopTireShop.invoice.jurisdiction` | Regime |
| `workshopTireShop.booking.title` | Book an appointment |
| `workshopTireShop.booking.selectDate` | Choose the day |
| `workshopTireShop.booking.selectType` | What should we do? |
| `workshopTireShop.booking.duration` | Duration (minutes) |
| `workshopTireShop.booking.slots` | Available times |
| `workshopTireShop.booking.noSlots` | No free time on this day. |
| `workshopTireShop.booking.plate` | Vehicle plate |
| `workshopTireShop.booking.confirm` | Confirm the booking |
| `workshopTireShop.booking.success` | Booked for {date} |
| `workshopTireShop.booking.tireReady` | Your stored tires will be ready for the appointment. |
| `workshopTireShop.booking.linkInvalid` | The booking link is not valid or has expired. |
| `workshopTireShop.campaign.title` | Seasonal campaigns |
| `workshopTireShop.campaign.settings` | Settings |
| `workshopTireShop.campaign.enabled` | Campaign enabled |
| `workshopTireShop.campaign.inspectionWindows` | Inspection reminders (days before) |
| `workshopTireShop.campaign.seasonWindows` | Season change reminders (days before) |
| `workshopTireShop.campaign.seasonSwitch` | Start of the seasons |
| `workshopTireShop.campaign.summerFrom` | Summer from (month-day) |
| `workshopTireShop.campaign.winterFrom` | Winter from (month-day) |
| `workshopTireShop.campaign.channels` | Channels in order of preference |
| `workshopTireShop.campaign.templates` | Message templates |
| `workshopTireShop.campaign.templateInspection` | Inspection template |
| `workshopTireShop.campaign.templateSeason` | Season template |
| `workshopTireShop.campaign.baseUrl` | Booking base URL |
| `workshopTireShop.campaign.runNow` | Run now |
| `workshopTireShop.campaign.dryRun` | Dry run only |
| `workshopTireShop.campaign.runs` | Runs |
| `workshopTireShop.campaign.dispatches` | Reminders sent |
| `workshopTireShop.campaign.kind` | Kind |
| `workshopTireShop.campaign.window` | Window (days) |
| `workshopTireShop.campaign.period` | Reference date |
| `workshopTireShop.campaign.channel` | Channel |
| `workshopTireShop.campaign.sentAt` | Sent on |
| `workshopTireShop.campaign.link` | Booking link |
| `workshopTireShop.campaign.error` | Error |
| `workshopTireShop.campaign.candidates` | Customers to remind |
| `workshopTireShop.campaign.dispatched` | Sent |
| `workshopTireShop.campaign.skipped` | Skipped |
| `workshopTireShop.campaign.failed` | Failed |
| `workshopTireShop.campaign.summary` | {dispatched} sent out of {candidates} candidates |
| `workshopTireShop.tariff.title` | Tariffs and contributions |
| `workshopTireShop.tariff.storageTitle` | Storage tariffs |
| `workshopTireShop.tariff.pfuTitle` | PFU environmental contribution (Italy) |
| `workshopTireShop.tariff.vrgTitle` | Disposal fee vRG (Switzerland) |
| `workshopTireShop.tariff.code` | Code |
| `workshopTireShop.tariff.season` | Season |
| `workshopTireShop.tariff.fee` | Fee |
| `workshopTireShop.tariff.perMonths` | Per (months) |
| `workshopTireShop.tariff.currency` | Currency |
| `workshopTireShop.tariff.vatKey` | VAT regime |
| `workshopTireShop.tariff.active` | Active |
| `workshopTireShop.tariff.minWeight` | Minimum weight (kg) |
| `workshopTireShop.tariff.maxWeight` | Maximum weight (kg) |
| `workshopTireShop.tariff.contribution` | Contribution per tire |
| `workshopTireShop.tariff.amountPerUnit` | Amount per tire |
| `workshopTireShop.tariff.category` | Category |
| `workshopTireShop.tariff.validFrom` | Valid from |
| `workshopTireShop.tariff.validTo` | Valid until |
| `workshopTireShop.tariff.readOnly` | Reference tariff: read only. |
| `workshopTireShop.tariff.global` | Reference |

### Catalogue keys (enumerations, inspection rules, type approval issues, API messages, errors, warnings)

| Key | Meaning (en) |
|---|---|
| `workshopTireShop.enum.SEASON_TYPE.winter` | Winter |
| `workshopTireShop.enum.SEASON_TYPE.summer` | Summer |
| `workshopTireShop.enum.SEASON_TYPE.all_season` | All season |
| `workshopTireShop.enum.RIM_TYPE.alloy` | Alloy |
| `workshopTireShop.enum.RIM_TYPE.steel` | Steel |
| `workshopTireShop.enum.RIM_TYPE.none` | None |
| `workshopTireShop.enum.DEPOSIT_STATUS.checked_in` | Stored |
| `workshopTireShop.enum.DEPOSIT_STATUS.picking_requested` | Picking requested |
| `workshopTireShop.enum.DEPOSIT_STATUS.prepared_for_bay` | Prepared for the bay |
| `workshopTireShop.enum.DEPOSIT_STATUS.checked_out` | Checked out |
| `workshopTireShop.enum.DEPOSIT_STATUS.disposed` | Disposed |
| `workshopTireShop.enum.VEHICLE_CLASS.passenger` | Passenger car |
| `workshopTireShop.enum.VEHICLE_CLASS.commercial` | Commercial vehicle |
| `workshopTireShop.enum.VEHICLE_CLASS.special` | Special vehicle |
| `workshopTireShop.enum.COUNTRY_CODE.CH` | Switzerland |
| `workshopTireShop.enum.COUNTRY_CODE.IT` | Italy |
| `workshopTireShop.enum.BAY_TYPE.mechanic` | Mechanics |
| `workshopTireShop.enum.BAY_TYPE.alignment` | Alignment |
| `workshopTireShop.enum.BAY_TYPE.tire_change` | Tire change |
| `workshopTireShop.enum.WORK_ORDER_STATUS.draft` | Draft |
| `workshopTireShop.enum.WORK_ORDER_STATUS.booked` | Booked |
| `workshopTireShop.enum.WORK_ORDER_STATUS.checked_in` | Checked in |
| `workshopTireShop.enum.WORK_ORDER_STATUS.in_progress` | In progress |
| `workshopTireShop.enum.WORK_ORDER_STATUS.completed` | Completed |
| `workshopTireShop.enum.WORK_ORDER_STATUS.invoiced` | Invoiced |
| `workshopTireShop.enum.WORK_ORDER_STATUS.cancelled` | Cancelled |
| `workshopTireShop.enum.CAMPAIGN_KIND.season` | Season change |
| `workshopTireShop.enum.CAMPAIGN_KIND.inspection` | Inspection |
| `workshopTireShop.enum.CAMPAIGN_CHANNEL.email` | E-mail |
| `workshopTireShop.enum.CAMPAIGN_CHANNEL.sms` | SMS |
| `workshopTireShop.enum.CAMPAIGN_CHANNEL.whatsapp` | WhatsApp |
| `workshopTireShop.enum.DISPATCH_STATUS.pending` | Pending |
| `workshopTireShop.enum.DISPATCH_STATUS.sent` | Sent |
| `workshopTireShop.enum.DISPATCH_STATUS.failed` | Failed |
| `workshopTireShop.enum.DISPATCH_STATUS.skipped` | Skipped |
| `workshopTireShop.enum.SERVICE_ENTRY_TYPE.service` | Service |
| `workshopTireShop.enum.SERVICE_ENTRY_TYPE.tire_change` | Tire change |
| `workshopTireShop.enum.SERVICE_ENTRY_TYPE.inspection` | Inspection |
| `workshopTireShop.enum.SERVICE_ENTRY_TYPE.repair` | Repair |
| `workshopTireShop.enum.SERVICE_ENTRY_TYPE.recall` | Recall |
| `workshopTireShop.enum.SERVICE_ENTRY_TYPE.other` | Other |
| `workshopTireShop.enum.TIRE_CATEGORY.passenger` | Passenger |
| `workshopTireShop.enum.TIRE_CATEGORY.light_truck` | Light truck |
| `workshopTireShop.enum.TIRE_CATEGORY.truck` | Truck |
| `workshopTireShop.enum.TIRE_CATEGORY.motorcycle` | Motorcycle |
| `workshopTireShop.enum.ALERT_SEVERITY.danger` | Danger |
| `workshopTireShop.enum.ALERT_SEVERITY.warning` | Warning |
| `workshopTireShop.enum.ALERT_SEVERITY.info` | Information |
| `workshopTireShop.enum.VAT_REGIME.standard` | Standard rate |
| `workshopTireShop.enum.VAT_REGIME.reduced` | Reduced rate |
| `workshopTireShop.enum.VAT_REGIME.exempt` | Exempt |
| `workshopTireShop.position.fl` | Front left (AS) |
| `workshopTireShop.position.fr` | Front right (AD) |
| `workshopTireShop.position.rl` | Rear left (PS) |
| `workshopTireShop.position.rr` | Rear right (PD) |
| `workshopTireShop.inspection.status.ok` | On schedule |
| `workshopTireShop.inspection.status.warning` | Due soon |
| `workshopTireShop.inspection.status.critical` | Due very soon |
| `workshopTireShop.inspection.status.overdue` | Overdue |
| `workshopTireShop.inspection.status.unknown` | Unknown |
| `workshopTireShop.typeApproval.empty` | Code missing |
| `workshopTireShop.typeApproval.invalid_characters` | Characters not allowed |
| `workshopTireShop.typeApproval.too_short` | Code too short |
| `workshopTireShop.typeApproval.too_long` | Code too long |
| `workshopTireShop.typeApproval.no_digit` | The code must contain a digit |
| `workshopTireShop.rule.ch_mfk_5_3_2` | MFK 5-3-2: after 5 years, then after 3, then every 2 |
| `workshopTireShop.rule.ch_mfk_annual` | Yearly MFK |
| `workshopTireShop.rule.it_revisione_4_2` | Revisione 4-2: after 4 years, then every 2 |
| `workshopTireShop.rule.it_revisione_annual` | Yearly revisione |
| `workshopTireShop.message.listed` | List retrieved successfully. |
| `workshopTireShop.message.loaded` | Data retrieved successfully. |
| `workshopTireShop.message.vehicle_saved` | The vehicle was saved. |
| `workshopTireShop.message.vehicle_deleted` | The vehicle was removed. |
| `workshopTireShop.message.history_saved` | The service book entry was saved. |
| `workshopTireShop.message.deposit_checked_in` | The tire set was checked into the hotel. |
| `workshopTireShop.message.picking_requested` | The picking of the tire set was requested. |
| `workshopTireShop.message.deposit_prepared` | The tire set is prepared for the bay. |
| `workshopTireShop.message.deposit_checked_out` | The tire set was checked out of the hotel. |
| `workshopTireShop.message.deposit_returned` | The tire set went back to the rack. |
| `workshopTireShop.message.deposit_disposed` | The tire set was disposed of. |
| `workshopTireShop.message.work_order_saved` | The work order was saved. |
| `workshopTireShop.message.work_order_invoiced` | The work order was invoiced. |
| `workshopTireShop.message.bay_saved` | The bay was saved. |
| `workshopTireShop.message.booked` | The appointment was booked. |
| `workshopTireShop.message.settings_saved` | The campaign settings were saved. |
| `workshopTireShop.message.campaign_run` | The campaign was run. |
| `workshopTireShop.message.tariff_saved` | The tariff was saved. |
| `workshopTireShop.message.provisioned` | The workshop was set up. |
| `workshopTireShop.error.plate_taken` | A vehicle with the plate {plate} already exists. |
| `workshopTireShop.error.type_approval_invalid` | The type approval code is not valid ({issues}). |
| `workshopTireShop.error.bin_not_found` | The warehouse bin was not found. |
| `workshopTireShop.error.bin_full` | The bin {bin} has no room left. |
| `workshopTireShop.error.deposit_invalid_transition` | A tire set cannot go from {from} to {to}. |
| `workshopTireShop.error.work_order_locked` | An invoiced or cancelled work order cannot be changed. |
| `workshopTireShop.error.schedule_invalid` | The schedule needs a start and an end after it. |
| `workshopTireShop.error.bay_not_found` | The bay was not found. |
| `workshopTireShop.error.bay_inactive` | The bay {bay} is not active. |
| `workshopTireShop.error.bay_overlap` | The bay {bay} is already taken in that time window. |
| `workshopTireShop.error.courtesy_car_is_vehicle` | The courtesy car cannot be the vehicle of the work order. |
| `workshopTireShop.error.courtesy_car_needs_schedule` | A courtesy car needs a scheduled window. |
| `workshopTireShop.error.courtesy_car_unavailable` | The courtesy car {plate} is already assigned in that time window. |
| `workshopTireShop.error.work_order_invalid_transition` | A work order cannot go from {from} to {to}. |
| `workshopTireShop.error.use_invoice_conversion` | A work order becomes invoiced by converting it to an invoice. |
| `workshopTireShop.error.work_order_needs_schedule` | Booking a work order needs a bay and a schedule. |
| `workshopTireShop.error.work_order_not_invoiceable` | A work order in the status {status} cannot be invoiced. |
| `workshopTireShop.error.work_order_not_completed` | Only a completed work order is invoiced (status {status}). |
| `workshopTireShop.error.customer_required` | The work order has no customer to invoice. |
| `workshopTireShop.error.pfu_bracket_missing` | No PFU bracket covers a tire of {weight_kg} kg. |
| `workshopTireShop.error.vrg_tariff_missing` | No disposal fee (vRG) is defined for the category {category}. |
| `workshopTireShop.error.bay_code_taken` | A bay with the code {code} already exists. |
| `workshopTireShop.error.tariff_code_taken` | A tariff with the code {code} already exists. |
| `workshopTireShop.error.tariff_read_only` | The reference tariffs cannot be changed. |
| `workshopTireShop.error.bay_type_mismatch` | The bay is not of the requested type. |
| `workshopTireShop.error.no_bay_available` | No bay is free at that time. |
| `workshopTireShop.error.booking_link_invalid` | The booking link is not valid or has expired. |
| `workshopTireShop.error.vehicle_not_found` | The vehicle was not found. |
| `workshopTireShop.warning.tread.below_legal_minimum` | Wheel {position}: tread depth {depth} mm is below the legal minimum of {threshold} mm. |
| `workshopTireShop.warning.tread.below_winter_recommended` | Wheel {position}: tread depth {depth} mm is below the recommended {threshold} mm for winter use. |
| `workshopTireShop.warning.storage.no_bin_available` | No free warehouse bin was found: assign a location by hand. |
| `workshopTireShop.warning.tire_readiness.not_prepared` | The stored tire set of this vehicle is not prepared for the bay yet. |
