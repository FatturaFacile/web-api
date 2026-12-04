<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;

require_once __DIR__.'/QualityMaintenanceSupport.php';

uses(RefreshDatabase::class);

beforeEach(fn () => qmcSetUp($this));

/**
 * Starts and completes a work order of the API with the given completion data.
 *
 * @param  array<string, mixed>  $completion
 * @return array<string, mixed>
 */
function qmcFinishWorkOrder(object $test, string $assetId, string $kind, array $completion, array $creation = []): array
{
    $workOrder = qmcWorkOrder($test, $assetId, $kind, $creation);
    $test->postJson(QMC_API.'/work-orders/'.$workOrder['id'].'/start', ['stops_asset' => false])->assertOk();

    return $test->postJson(QMC_API.'/work-orders/'.$workOrder['id'].'/complete', $completion)->assertOk()->json('data');
}

test('the quality indicators are computed from the completed inspections, the open non-conformities and the instruments', function (): void {
    $plan = qmcPlan($this);

    // Four completed inspections: two passed, one approved with a reserve (minor failure), one rejected (major failure, opens a non-conformity).
    foreach ([1, 2] as $ignored) {
        $inspection = qmcInspection($this, $plan['id']);
        qmcRecord($this, $inspection['id'], qmcGoodResults())->assertOk();
        $this->postJson(QMC_API.'/inspections/'.$inspection['id'].'/complete')->assertOk()->assertJsonPath('data.status', 'passed');
    }

    $reserve = qmcInspection($this, $plan['id']);
    qmcRecord($this, $reserve['id'], [['characteristic_code' => 'DIAM', 'measured_value' => 20.0], ['characteristic_code' => 'SURF', 'qualitative_result' => 'fail'], ['characteristic_code' => 'CRACK', 'defect_count' => 0]])->assertOk();
    $this->postJson(QMC_API.'/inspections/'.$reserve['id'].'/complete')->assertOk()->assertJsonPath('data.status', 'conditionally_approved');

    $rejected = qmcInspection($this, $plan['id']);
    qmcRecord($this, $rejected['id'], [['characteristic_code' => 'DIAM', 'measured_value' => 20.5], ['characteristic_code' => 'SURF', 'qualitative_result' => 'pass'], ['characteristic_code' => 'CRACK', 'defect_count' => 0]])->assertOk();
    $this->postJson(QMC_API.'/inspections/'.$rejected['id'].'/complete')->assertOk()->assertJsonPath('data.status', 'rejected');

    // An inspection that is not completed does not count.
    qmcInspection($this, $plan['id']);

    // Two more open non-conformities with costs (the one of the rejection has none).
    qmcNcr($this, ['title' => 'Costly one', 'actual_cost' => 100, 'estimated_cost' => 50]);
    qmcNcr($this, ['title' => 'Costlier one', 'actual_cost' => 200, 'estimated_cost' => 80]);

    // Instruments: one calibrated, one due soon, one overdue, one quarantined, one retired.
    qmcInstrument($this, 'valid');
    qmcInstrument($this, 'due_soon');
    qmcInstrument($this, 'overdue');
    qmcInstrument($this, 'quarantined');
    qmcInstrument($this, 'retired');

    // An 8D report past its target date.
    qmcEightD($this, ['target_date' => now()->subDay()->toDateString()]);

    $kpis = $this->getJson(QMC_API.'/kpis/qms')->assertOk()
        ->assertJsonPath('data.inspections_completed', 4)
        ->assertJsonPath('data.fpy_pct', 50.0)
        ->assertJsonPath('data.pass_rate_pct', 75.0)
        ->assertJsonPath('data.fail_rate_pct', 25.0)
        ->assertJsonPath('data.open_ncr_by_severity.minor', 2)
        ->assertJsonPath('data.open_ncr_by_severity.major', 1)
        ->assertJsonPath('data.open_ncr_by_severity.critical', 0)
        ->assertJsonPath('data.copq.actual_cost', 300.0)
        ->assertJsonPath('data.copq.estimated_open_cost', 130.0)
        ->assertJsonPath('data.copq.total', 430.0)
        ->assertJsonPath('data.instruments_due_soon', 1)
        ->assertJsonPath('data.instruments_overdue', 1)
        ->assertJsonPath('data.instruments_out_of_service', 2)
        ->assertJsonPath('data.overdue_capa_8d', 1)
        ->assertJsonPath('data.overdue_capa_8d_breakdown.eight_d_reports', 1)
        ->assertJsonPath('data.overdue_capa_8d_breakdown.capa_actions', 0)
        ->json('data');

    expect($kpis['period']['to'])->toBe(now()->toDateString())->and($kpis['period']['from'])->toBe(now()->subDays(89)->toDateString());

    // The same period given explicitly, and one that contains no inspection.
    $this->getJson(QMC_API.'/kpis/qms?from='.now()->subDays(10)->toDateString().'&to='.now()->toDateString())->assertOk()->assertJsonPath('data.inspections_completed', 4)->assertJsonPath('data.fpy_pct', 50.0);
    $this->getJson(QMC_API.'/kpis/qms?from='.now()->subDays(60)->toDateString().'&to='.now()->subDays(30)->toDateString())->assertOk()
        ->assertJsonPath('data.inspections_completed', 0)->assertJsonPath('data.fpy_pct', null)->assertJsonPath('data.pass_rate_pct', null)->assertJsonPath('data.fail_rate_pct', null)->assertJsonPath('data.copq.total', 0.0);
});

test('a first pass yield counts only the inspections that passed without any failed characteristic', function (): void {
    $plan = qmcPlan($this);

    $clean = qmcInspection($this, $plan['id']);
    qmcRecord($this, $clean['id'], qmcGoodResults())->assertOk();
    $this->postJson(QMC_API.'/inspections/'.$clean['id'].'/complete')->assertOk();

    // A failure overridden to passed by an approver is passed, but not at the first pass.
    $overridden = qmcInspection($this, $plan['id']);
    qmcRecord($this, $overridden['id'], [['characteristic_code' => 'DIAM', 'measured_value' => 20.5], ['characteristic_code' => 'SURF', 'qualitative_result' => 'pass'], ['characteristic_code' => 'CRACK', 'defect_count' => 0]])->assertOk();
    $this->postJson(QMC_API.'/inspections/'.$overridden['id'].'/complete', ['override_status' => 'passed', 'disposition_notes' => 'Re-measured'])->assertOk()->assertJsonPath('data.status', 'passed');

    $this->getJson(QMC_API.'/kpis/qms')->assertOk()->assertJsonPath('data.inspections_completed', 2)->assertJsonPath('data.fpy_pct', 50.0)->assertJsonPath('data.pass_rate_pct', 100.0)->assertJsonPath('data.fail_rate_pct', 0.0);
});

test('the maintenance indicators are computed from the completed work orders of the plant', function (): void {
    $press = (string) $this->asset->id;
    $lathe = (string) qmcAsset($this, ['name' => 'Lathe'])->id;
    $retired = (string) qmcAsset($this, ['name' => 'Retired line'])->id;

    qmcProfile($this, $press);
    qmcProfile($this, $lathe);
    qmcProfile($this, $retired, ['operational_status' => 'decommissioned']);

    // Two failures: a breakdown of 4 hours and a corrective job of 2 hours.
    qmcFinishWorkOrder($this, $press, 'breakdown', ['downtime_hours' => 4, 'labor_cost' => 100, 'parts_cost' => 50]);
    qmcFinishWorkOrder($this, $lathe, 'corrective', ['downtime_hours' => 2, 'labor_cost' => 40, 'external_service_cost' => 60]);

    // An open breakdown does not count as a failure yet but is reported.
    qmcWorkOrder($this, $lathe, 'breakdown');

    // Preventive work: one late (3 days after its date), one on time, one still open and past due, one cancelled.
    qmcFinishWorkOrder($this, $press, 'preventive', ['downtime_hours' => 0], ['scheduled_date' => now()->subDays(3)->toDateString()]);
    qmcFinishWorkOrder($this, $press, 'preventive', ['downtime_hours' => 0], ['scheduled_date' => now()->toDateString()]);
    qmcWorkOrder($this, $press, 'preventive', ['scheduled_date' => now()->subDay()->toDateString()]);
    $cancelled = qmcWorkOrder($this, $press, 'preventive', ['scheduled_date' => now()->subDays(2)->toDateString()]);
    $this->postJson(QMC_API.'/work-orders/'.$cancelled['id'].'/cancel')->assertOk();

    // 10 days = 240 hours; 2 assets in the fleet (the decommissioned one does not count) = 480 asset hours.
    $kpis = $this->getJson(QMC_API.'/kpis/cmms?from='.now()->subDays(9)->toDateString().'&to='.now()->toDateString())->assertOk()
        ->assertJsonPath('data.asset_count', 2)
        ->assertJsonPath('data.failures', 2)
        ->assertJsonPath('data.mtbf_hours', 237.0)
        ->assertJsonPath('data.mttr_hours', 3.0)
        ->assertJsonPath('data.availability_pct', 98.75)
        ->assertJsonPath('data.pm_compliance_pct', 33.33)
        ->assertJsonPath('data.open_breakdown_wo', 1)
        ->assertJsonPath('data.total_downtime_hours', 6.0)
        ->assertJsonPath('data.total_maintenance_cost', 250.0)
        ->json('data');

    expect($kpis['period'])->toBe(['from' => now()->subDays(9)->toDateString(), 'to' => now()->toDateString()]);
});

test('the indicators that cannot be computed are null and never zero', function (): void {
    $this->getJson(QMC_API.'/kpis/cmms')->assertOk()
        ->assertJsonPath('data.asset_count', 0)
        ->assertJsonPath('data.failures', 0)
        ->assertJsonPath('data.mtbf_hours', null)
        ->assertJsonPath('data.mttr_hours', null)
        ->assertJsonPath('data.availability_pct', null)
        ->assertJsonPath('data.pm_compliance_pct', null)
        ->assertJsonPath('data.open_breakdown_wo', 0)
        ->assertJsonPath('data.total_downtime_hours', 0.0)
        ->assertJsonPath('data.total_maintenance_cost', 0.0);

    $this->getJson(QMC_API.'/kpis/qms')->assertOk()
        ->assertJsonPath('data.inspections_completed', 0)
        ->assertJsonPath('data.fpy_pct', null)
        ->assertJsonPath('data.copq.total', 0.0)
        ->assertJsonPath('data.overdue_capa_8d', 0);

    // A fleet without failures has an availability but no MTBF and no MTTR.
    qmcProfile($this, (string) $this->asset->id);
    $this->getJson(QMC_API.'/kpis/cmms')->assertOk()->assertJsonPath('data.availability_pct', 100.0)->assertJsonPath('data.mtbf_hours', null)->assertJsonPath('data.mttr_hours', null);
});

test('the period of the indicators is validated', function (): void {
    qmcAssertInvalid($this->getJson(QMC_API.'/kpis/qms?from=2026-02-10&to=2026-02-01'), 'to');
    qmcAssertInvalid($this->getJson(QMC_API.'/kpis/cmms?from=yesterday-ish'), 'from');
    qmcAssertInvalid($this->getJson(QMC_API.'/kpis/overview?to=not-a-date'), 'to');
});

test('the overview gathers both groups of indicators with the alerts that need attention', function (): void {
    $press = (string) $this->asset->id;
    $instrument = qmcInstrument($this, 'overdue', ['code' => 'GAUGE-OLD']);
    $breakdown = qmcWorkOrder($this, $press, 'breakdown');
    $report = qmcEightD($this, ['target_date' => now()->subDays(3)->toDateString()]);

    $rule = qmcRule($this, $press, ['auto_work_order' => false]);
    $this->postJson(QMC_API.'/readings', ['rule_id' => $rule['id'], 'value' => 9.0, 'read_at' => now()->toDateTimeString()])->assertCreated();

    $overview = $this->getJson(QMC_API.'/kpis/overview')->assertOk()->assertJsonStructure(['data' => ['qms' => ['fpy_pct', 'copq'], 'cmms' => ['mtbf_hours', 'availability_pct'], 'alerts']])->json('data');

    $alerts = collect($overview['alerts'])->keyBy('type');

    expect($alerts->keys()->sort()->values()->all())->toBe(['breakdown_open', 'calibration_overdue', 'condition_critical', 'eight_d_overdue']);
    expect($alerts['calibration_overdue']['reference_label'])->toBe('GAUGE-OLD')->and($alerts['calibration_overdue']['reference_id'])->toBe((string) $instrument->id)->and($alerts['calibration_overdue']['label_key'])->toBe('QMC.ALERT.calibration_overdue')
        ->and($alerts['breakdown_open']['reference_id'])->toBe($breakdown['id'])->and($alerts['breakdown_open']['severity'])->toBe('critical')->and($alerts['breakdown_open']['reference_label'])->toBe($breakdown['work_order_number'])
        ->and($alerts['eight_d_overdue']['reference_id'])->toBe($report['id'])->and($alerts['eight_d_overdue']['due_date'])->toBe(now()->subDays(3)->toDateString())
        ->and($alerts['condition_critical']['severity'])->toBe('critical')->and($alerts['condition_critical']['reference_label'])->toBe('Spindle vibration');

    // A completed breakdown, a recalibrated instrument and a normal reading clear their alerts.
    $this->postJson(QMC_API.'/work-orders/'.$breakdown['id'].'/start')->assertOk();
    $this->postJson(QMC_API.'/work-orders/'.$breakdown['id'].'/complete', ['downtime_hours' => 1])->assertOk();
    $this->postJson(QMC_API.'/readings', ['rule_id' => $rule['id'], 'value' => 1.0, 'read_at' => now()->addMinute()->toDateTimeString()])->assertCreated();
    app(TenantContext::class)->setTenant($this->tenant);
    $instrument->update(['next_due_on' => now()->addDays(100)->toDateString()]);

    $types = array_column($this->getJson(QMC_API.'/kpis/overview')->assertOk()->json('data.alerts'), 'type');
    expect($types)->toBe(['eight_d_overdue']);
});

test('the calibration status lists the instruments with their days to due', function (): void {
    $valid = qmcInstrument($this, 'valid', ['code' => 'A-VALID']);
    $soon = qmcInstrument($this, 'due_soon', ['code' => 'B-SOON']);
    $late = qmcInstrument($this, 'overdue', ['code' => 'C-LATE']);
    $never = qmcInstrument($this, 'valid', ['code' => 'D-NEVER', 'last_calibrated_on' => null, 'next_due_on' => null]);
    $quarantined = qmcInstrument($this, 'quarantined', ['code' => 'E-QUAR']);

    $rows = collect($this->getJson(QMC_API.'/instruments/calibration-status')->assertOk()->assertJsonCount(5, 'data')->json('data'))->keyBy('code');

    expect($rows['A-VALID']['calibration_status'])->toBe('calibrated')->and($rows['A-VALID']['days_to_due'])->toBe(200)
        ->and($rows['B-SOON']['calibration_status'])->toBe('due_soon')->and($rows['B-SOON']['days_to_due'])->toBe(10)
        ->and($rows['C-LATE']['calibration_status'])->toBe('overdue')->and($rows['C-LATE']['days_to_due'])->toBe(-5)
        ->and($rows['D-NEVER']['calibration_status'])->toBe('overdue')->and($rows['D-NEVER']['days_to_due'])->toBeNull()
        ->and($rows['E-QUAR']['calibration_status'])->toBe('out_of_service')->and($rows['E-QUAR']['instrument_status'])->toBe('quarantined');

    $this->getJson(QMC_API.'/instruments/calibration-status?status=overdue')->assertOk()->assertJsonCount(2, 'data');
    $this->getJson(QMC_API.'/instruments/calibration-status?status=due_soon')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.id', (string) $soon->id);
    $this->getJson(QMC_API.'/instruments/calibration-status?status=calibrated')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.id', (string) $valid->id);
    $this->getJson(QMC_API.'/instruments/calibration-status?status=out_of_service')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.id', (string) $quarantined->id);
    $this->getJson(QMC_API.'/instruments/calibration-status?q=c-late')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.id', (string) $late->id);
    expect($never->id)->not->toBeNull();
});
