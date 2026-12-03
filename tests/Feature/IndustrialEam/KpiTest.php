<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\IndustrialEam\Models\EamAsset;

require_once __DIR__.'/EamSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    eamSetUp($this);
    eamFreeze('2027-09-01 08:00:00');
    // 1000 operating hours and a replacement value of 10 000: the reference numbers of the tests below.
    $this->assetId = eamAsset($this, 'KPI-1', 'machine', null, ['running_hours_counter' => 1000, 'replacement_value' => 10000, 'criticality_class' => 'A_CriticalBottleneck']);
});

afterEach(function (): void {
    eamThaw();
});

/**
 * @return list<array{warehouse_item_id: string, warehouse_id: string, consumed_qty: int}>
 */
function eamTwoBearings(object $test): array
{
    return [['warehouse_item_id' => (string) $test->product->id, 'warehouse_id' => (string) $test->warehouse->id, 'consumed_qty' => 2]];
}

it('reports 100 percent availability for an asset without breakdown', function (): void {
    $this->getJson(EAM_API."/assets/{$this->assetId}/kpis")->assertOk()
        ->assertJsonPath('data.asset_id', $this->assetId)
        ->assertJsonPath('data.breakdown_count', 0)
        ->assertJsonPath('data.availability_percentage', 100.0)
        ->assertJsonPath('data.mtbf_hours', 1000.0)
        ->assertJsonPath('data.mttr_minutes', 0.0)
        ->assertJsonPath('data.total_downtime_minutes', 0)
        ->assertJsonPath('data.annual_cost', 0.0)
        ->assertJsonPath('data.annual_cost_ratio_percentage', 0.0)
        ->assertJsonPath('data.replacement_value', 10000.0)
        ->assertJsonPath('data.recent_work_orders', []);
});

it('computes MTBF, MTTR, availability and the cost ratio after one closed breakdown', function (): void {
    eamClosedBreakdown($this, $this->assetId, 120, ['internal_labor_hours' => 2, 'external_vendor_cost' => 50], eamTwoBearings($this));

    // Uptime = 1000 h - 2 h of downtime; one failure; 120 minutes to repair.
    // Cost = 2 x 12.50 of parts + 2 h x 45 of labor + 50 of vendor = 165, that is 1.65 % of 10 000.
    $response = $this->getJson(EAM_API."/assets/{$this->assetId}/kpis")->assertOk()
        ->assertJsonPath('data.breakdown_count', 1)
        ->assertJsonPath('data.total_downtime_minutes', 120)
        ->assertJsonPath('data.mtbf_hours', 998.0)
        ->assertJsonPath('data.mttr_minutes', 120.0)
        ->assertJsonPath('data.availability_percentage', 99.8)
        ->assertJsonPath('data.annual_cost', 165.0)
        ->assertJsonPath('data.annual_cost_ratio_percentage', 1.65)
        ->assertJsonPath('data.cost_breakdown.parts', 25.0)
        ->assertJsonPath('data.cost_breakdown.labor', 90.0)
        ->assertJsonPath('data.cost_breakdown.vendor', 50.0)
        ->assertJsonCount(1, 'data.recent_work_orders');

    expect($response->json('data.recent_work_orders.0.maintenance_type'))->toBe('CorrectiveBreakdown');

    // The figures are stored on the asset when the order is completed.
    $asset = EamAsset::query()->withoutGlobalScopes()->findOrFail($this->assetId);
    expect($asset->mtbf_hours)->toBe(998.0)
        ->and($asset->mttr_minutes)->toBe(120.0)
        ->and($asset->availability_percentage)->toBe(99.8)
        ->and($asset->annual_cost_ratio_percentage)->toBe(1.65);

    $this->getJson(EAM_API."/assets/{$this->assetId}")->assertOk()
        ->assertJsonPath('data.availability_percentage', 99.8)
        ->assertJsonPath('data.mtbf_hours', 998.0)
        ->assertJsonPath('data.mttr_minutes', 120.0)
        ->assertJsonPath('data.annual_cost_ratio_percentage', 1.65);
});

it('averages several closed breakdowns', function (): void {
    eamClosedBreakdown($this, $this->assetId, 120, ['internal_labor_hours' => 2, 'external_vendor_cost' => 50], eamTwoBearings($this));
    eamFreeze('2027-09-03 08:00:00');
    eamClosedBreakdown($this, $this->assetId, 60, ['internal_labor_hours' => 1]);

    // Downtime 180 min = 3 h: uptime 997 h over 2 failures = 498.5 h MTBF; MTTR = 90 min = 1.5 h; availability = 498.5 / 500.
    // Cost = 165 + 45 = 210, that is 2.10 % of 10 000.
    $this->getJson(EAM_API."/assets/{$this->assetId}/kpis")->assertOk()
        ->assertJsonPath('data.breakdown_count', 2)
        ->assertJsonPath('data.total_downtime_minutes', 180)
        ->assertJsonPath('data.mtbf_hours', 498.5)
        ->assertJsonPath('data.mttr_minutes', 90.0)
        ->assertJsonPath('data.availability_percentage', 99.7)
        ->assertJsonPath('data.annual_cost', 210.0)
        ->assertJsonPath('data.annual_cost_ratio_percentage', 2.1)
        ->assertJsonCount(2, 'data.recent_work_orders');
});

it('leaves the costs older than twelve months out of the ratio but keeps the failures', function (): void {
    $old = eamClosedBreakdown($this, $this->assetId, 120, ['internal_labor_hours' => 2, 'external_vendor_cost' => 50], eamTwoBearings($this));
    eamFreeze('2027-09-03 08:00:00');
    eamClosedBreakdown($this, $this->assetId, 60, ['internal_labor_hours' => 1]);

    DB::table('ieam_work_orders')->where('id', $old)->update(['completed_at' => now()->subMonths(13)->toDateTimeString()]);

    $this->getJson(EAM_API."/assets/{$this->assetId}/kpis")->assertOk()
        ->assertJsonPath('data.breakdown_count', 2)
        ->assertJsonPath('data.mtbf_hours', 498.5)
        ->assertJsonPath('data.annual_cost', 45.0)
        ->assertJsonPath('data.annual_cost_ratio_percentage', 0.45)
        ->assertJsonPath('data.cost_breakdown.parts', 0.0)
        ->assertJsonPath('data.cost_breakdown.vendor', 0.0);

    // Eleven months ago is still inside the window.
    DB::table('ieam_work_orders')->where('id', $old)->update(['completed_at' => now()->subMonths(11)->toDateTimeString()]);
    $this->getJson(EAM_API."/assets/{$this->assetId}/kpis")->assertOk()->assertJsonPath('data.annual_cost', 210.0)->assertJsonPath('data.annual_cost_ratio_percentage', 2.1);
});

it('counts the preventive work in the cost but not in the reliability figures', function (): void {
    $id = eamManualOrder($this, $this->assetId);
    $this->postJson(EAM_API."/work-orders/{$id}/start")->assertOk();
    eamComplete($this, $id, ['internal_labor_hours' => 2])->assertOk();

    $this->getJson(EAM_API."/assets/{$this->assetId}/kpis")->assertOk()
        ->assertJsonPath('data.breakdown_count', 0)
        ->assertJsonPath('data.availability_percentage', 100.0)
        ->assertJsonPath('data.mtbf_hours', 1000.0)
        ->assertJsonPath('data.annual_cost', 90.0)
        ->assertJsonPath('data.annual_cost_ratio_percentage', 0.9);
});

it('has no cost ratio for an asset without replacement value', function (): void {
    $id = eamAsset($this, 'KPI-FREE', 'machine', null, ['running_hours_counter' => 500]);
    eamClosedBreakdown($this, $id, 60, ['internal_labor_hours' => 1]);

    $this->getJson(EAM_API."/assets/{$id}/kpis")->assertOk()
        ->assertJsonPath('data.annual_cost', 45.0)
        ->assertJsonPath('data.annual_cost_ratio_percentage', null)
        ->assertJsonPath('data.mtbf_hours', 499.0);
});

it('does not count an open breakdown as a failure yet', function (): void {
    eamBreakdown($this, $this->assetId);

    $this->getJson(EAM_API."/assets/{$this->assetId}/kpis")->assertOk()->assertJsonPath('data.breakdown_count', 0)->assertJsonPath('data.availability_percentage', 100.0);
});

it('reads the kpis of an unknown asset as not found', function (): void {
    $this->getJson(EAM_API.'/assets/'.Str::uuid().'/kpis')->assertNotFound();
});

it('builds the dashboard from the fleet', function (): void {
    // Asset A: the reference asset of the tests above (99.8 %, MTBF 998 h, MTTR 120 min, ratio 1.65 %).
    eamClosedBreakdown($this, $this->assetId, 120, ['internal_labor_hours' => 2, 'external_vendor_cost' => 50], eamTwoBearings($this));

    // Asset B: 200 operating hours, replacement value 250. Downtime 120 min: MTBF 198 h, availability 99.0 %; cost 90, a ratio of 36 %.
    $assetB = eamAsset($this, 'KPI-B', 'machine', null, ['running_hours_counter' => 200, 'replacement_value' => 250]);
    eamClosedBreakdown($this, $assetB, 120, ['internal_labor_hours' => 2]);

    // Asset C never failed: it has no KPI yet and stays out of the averages. A decommissioned asset does not count at all.
    $assetC = eamAsset($this, 'KPI-C');
    $retired = eamAsset($this, 'KPI-OLD');
    $this->putJson(EAM_API."/assets/{$retired}", ['status' => 'decommissioned'])->assertOk();

    // A critical spare under its minimum (18 on hand after the two bearings were used, minimum 25), a second one that is not critical.
    eamSpare($this, $this->assetId, ['min_stock_threshold' => 25]);
    eamSpare($this, $assetB, ['min_stock_threshold' => 100, 'is_critical_spare' => false]);

    // A statutory inspection that has no last date is due now.
    $this->postJson(EAM_API.'/safety-register/schedules', ['asset_id' => $this->assetId, 'inspection_type' => 'machine_register'])->assertCreated();

    // A plan of asset C comes due in a week.
    eamPlan($this, $assetC, ['calendar_interval_days' => 7]);

    // An open breakdown on asset C, 45 minutes old.
    eamBreakdown($this, $assetC);
    eamFreeze(now()->addMinutes(45));

    $this->getJson(EAM_API.'/dashboard')->assertOk()
        ->assertJsonPath('data.assets_total', 3)
        ->assertJsonPath('data.fleet_availability_percentage', 99.4)
        ->assertJsonPath('data.mean_mtbf_hours', 598.0)
        ->assertJsonPath('data.mean_mttr_minutes', 120.0)
        ->assertJsonPath('data.open_breakdowns', 1)
        ->assertJsonPath('data.overdue_preventive_plans', 0)
        ->assertJsonPath('data.critical_spares_below_min', 1)
        ->assertJsonPath('data.due_inspections_30d', 1)
        ->assertJsonPath('data.assets_by_status.operational', 2)
        ->assertJsonPath('data.assets_by_status.breakdown_stopped', 1)
        ->assertJsonPath('data.assets_by_status.decommissioned', 0)
        ->assertJsonPath('data.open_work_orders_by_status.Open', 1)
        ->assertJsonCount(3, 'data.recent_breakdowns')
        ->assertJsonPath('data.recent_breakdowns.0.asset_code', 'KPI-C')
        ->assertJsonPath('data.recent_breakdowns.0.status', 'Open')
        ->assertJsonPath('data.recent_breakdowns.0.running_downtime_minutes', 45)
        ->assertJsonCount(1, 'data.cost_ratio_alerts')
        ->assertJsonPath('data.cost_ratio_alerts.0.asset_code', 'KPI-B')
        ->assertJsonPath('data.cost_ratio_alerts.0.ratio_percentage', 36.0)
        ->assertJsonPath('data.cost_ratio_alerts.0.replacement_value', 250.0)
        ->assertJsonPath('data.cost_ratio_alerts.0.annual_cost', 90.0);

    // A week later the plan of asset C is overdue, and the inspection too.
    eamFreeze('2027-09-09 08:00:00');
    $this->getJson(EAM_API.'/dashboard')->assertOk()->assertJsonPath('data.overdue_preventive_plans', 1)->assertJsonPath('data.due_inspections_30d', 1);

    // A lower alert threshold adds the reference asset, the costliest relative to its value first.
    config(['eam.cost_ratio_alert_percentage' => 1.0]);
    $this->getJson(EAM_API.'/dashboard')->assertOk()
        ->assertJsonCount(2, 'data.cost_ratio_alerts')
        ->assertJsonPath('data.cost_ratio_alerts.0.asset_code', 'KPI-B')
        ->assertJsonPath('data.cost_ratio_alerts.1.asset_code', 'KPI-1')
        ->assertJsonPath('data.cost_ratio_alerts.1.ratio_percentage', 1.65);
});

it('shows an empty fleet as fully available', function (): void {
    EamAsset::query()->withoutGlobalScopes()->forceDelete();

    $this->getJson(EAM_API.'/dashboard')->assertOk()
        ->assertJsonPath('data.assets_total', 0)
        ->assertJsonPath('data.fleet_availability_percentage', 100.0)
        ->assertJsonPath('data.open_breakdowns', 0)
        ->assertJsonPath('data.overdue_preventive_plans', 0)
        ->assertJsonPath('data.critical_spares_below_min', 0)
        ->assertJsonPath('data.cost_ratio_alerts', [])
        ->assertJsonPath('data.recent_breakdowns', []);
});
