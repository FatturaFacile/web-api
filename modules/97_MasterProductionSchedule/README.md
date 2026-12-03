# Master Production Schedule and demand forecasting (Mod 062)

Master production schedule (MPS) in front of MRP I & II (Mod 063): statistical forecast and confirmed customer orders are
netted per time bucket, the plan respects the frozen / slushy / liquid time fences, a rough-cut capacity check (RCCP) runs
against the critical work centres and the confirmed receipts are released to MRP as independent demand.
Namespace `Modules\MasterProductionSchedule`, tables `mps_*`, routes `api/v1/mps`, permission modules `mps_planning`
(read: every member; write: production planners and admins) and `mps_release` (release to MRP and the management override
inside the frozen zone). Frontend: `web-frontend/src/app/features/manufacturing/mps` (`/manufacturing/mps`), texts in
`database/seeders/Translations/MpsFrontendTranslations.php`.

## Layers

| Layer | Content |
| :--- | :--- |
| `Domain` | enums, value objects, the pure engine (`ForecastNettingEngine`, `LotSizingEngine`, `MpsProjectionCalculator`, `TimeFenceClassifier`, `TimeFenceGovernance`, `BucketPlanner`, `RccpCalculator`) and the ports towards the upstream modules. No database access. |
| `Application` | CQRS: commands `SaveMpsPlanningHorizon`, `SaveMpsItemSchedule`, `DeleteMpsItemSchedule`, `ImportDemandForecastIntoMps`, `RecalculateMpsNettingAndPab`, `UpdateMpsBucketCell`, `FreezeAndReleaseMpsToMrp`; queries `GetMpsHorizonList`, `GetMpsMatrixGrid`, `GetMpsRccpCapacitySummary`, `GetMpsReleaseValidation`; one handler each, plus the services `MpsBucketBuilder`, `MpsDemandImporter`, `MpsRecalculator`, `MpsReleaseValidator`, `MpsLineWriter`. |
| `Infrastructure` | Eloquent models and the adapters that implement the ports. |
| `Presentation` | thin controller, FormRequests, JsonResources. |

## Data model

* `mps_planning_horizons`: window, anchor date, bucket granularity (`Daily` / `Weekly` / `Monthly`), the three fences in days, default consumption rule and its backward / forward windows, factory calendar.
* `mps_item_schedules`: an item (manufacturing item, its catalog product) in a warehouse with the lot sizing policy (`LotForLot`, `FixedOrderQty`, `EconomicOrderQty_EOQ`, `PeriodOrderQty`), minimum order quantity, multiple, lead time, safety stock, opening stock, optional own consumption rule and the share of the sales quota.
* `mps_time_buckets`: per period the working days, zone, lock, forecast, firm orders, consumed forecast, net demand, suggested and confirmed receipt, PAB, ATP.
* `mps_override_logs`: audit trail of every manual edit (old / new value, zone, management override, note, user).
* `mps_rccp_loads`: the RCCP series, rebuilt by every recalculation.
* `mps_lines`: the released receipts. This is the table `MasterScheduleGateway` of Mod 063 reads (`mfg_item_id`, `due_date`, `quantity`).

## Rules

* **Time fences** are consecutive zones from the anchor date: the first `frozen` days are Frozen, the next `slushy` days Slushy, then Liquid; a bucket belongs to the zone its first day falls into. A bucket is also frozen when locked by hand or released.
* **Forecast consumption**: `MaxOfForecastOrActual` net = max(forecast, firm); `ForecastPlusActual` net = forecast + firm; `BackwardForwardForecastConsumption` firm orders consume their own bucket, then the nearest earlier (up to the backward window) and later (forward window) forecast, net = forecast left + firm. Inside the Frozen zone only firm orders count (a forecast typed by hand is kept).
* **Projection**: `PAB(t) = PAB(t-1) + receipt(t) - net demand(t)` from the opening stock. When the balance after the demand would fall below the safety stock the shortfall (widened over N buckets for `PeriodOrderQty`) is sized by the lot sizing policy, then the minimum order quantity and the multiple. A frozen bucket keeps its confirmed receipt (none = 0); any other bucket keeps a quantity the planner edited and takes the suggestion otherwise.
* **Discrete ATP**: a bucket carrying a receipt (and the first bucket, which also owns the stock) promises its receipt minus the firm orders up to the next receipt, floored at zero; other buckets show none.
* **Governance of an edit**: Liquid free; Slushy accepted with the warning `slushy_zone_capacity_check`; Frozen, locked or released only through `PATCH buckets/{id}/override` (role of `mps_release`) with `management_override` semantics and a mandatory audit note. A released bucket whose receipt is overridden keeps its `mps_lines` row in step.
* **RCCP**: per work centre and bucket, required hours = quantity x run hours + one setup per receipt over the in-house operations of the default active routing; available hours = shift hours (daily capacity on weekdays when no shifts) x efficiency x availability x parallel units on the working days of the calendar, a dated capacity exception replacing the weekly hours. Above 100 % is an overload.
* **Release**: all or nothing. It recalculates, then validates: blocking when the plan was never calculated or no bucket has a confirmed receipt; a negative PAB or an RCCP overload in a released bucket needs `acknowledge_warnings`. Buckets with a confirmed receipt are frozen and written to `mps_lines` (due on the first day of the bucket).

## Upstream modules

| Module | Use |
| :--- | :--- |
| Mod 094 forecasting | `sku_demand_forecasts` (product, warehouse, period); a forecast period is spread over the buckets by calendar days |
| Mod 035 CRM sales quotas | `crm_sales_quotas` are values per salesperson; they become units of an item as quota value x the item's share (`sales_quota_share_pct`) / unit value (export price, else standard cost). Only used where the AI forecast has no data (`Auto`) or when asked (`SalesQuota`) |
| Mod 037 sales orders | open quantity of `confirmed` and `in_production` orders by due date (past due counts in the first bucket) |
| Mod 051 inventory | free stock (on hand minus reserved) of the warehouse for the opening stock |
| Mod 061 / 074 calendars and work centres | `WorkingCalendarResolver` (Swiss cantonal holidays, Italian national and patron saint days, shutdowns), `MfgWorkCenter`, shifts, routings |
| Mod 063 MRP | reads `mps_lines` through `MasterScheduleGatewayInterface` |

## Assumptions to confirm

* The sales quota conversion to units (share of value divided by unit value) is a modelling choice: CRM quotas carry no product.
* The lead time of an item is stored and shown; the due date handed to MRP is the first day of the bucket, MRP subtracts its own lead times.
* The liquid fence only sizes the default horizon end; everything after the slushy zone is Liquid.
