<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Notification;
use Illuminate\Support\Str;
use Modules\IndustrialEam\Models\EamCapacityBlock;
use Modules\IndustrialEam\Models\EamCriticalSpare;
use Modules\IndustrialEam\Models\EamPreventivePlan;
use Modules\IndustrialEam\Models\EamWorkOrder;
use Modules\IndustrialEam\Notifications\CriticalSpareLowStockNotification;

require_once __DIR__.'/EamSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    eamSetUp($this);
});

afterEach(function (): void {
    eamThaw();
});

/**
 * @return list<EamWorkOrder>
 */
function eamOrdersOfPlan(string $planId): array
{
    return EamWorkOrder::query()->withoutGlobalScopes()->where('plan_id', $planId)->orderBy('created_at')->get()->all();
}

// ---------------------------------------------------------------------------------------------------------------------------------------------------------
// Counter ingestion
// ---------------------------------------------------------------------------------------------------------------------------------------------------------

it('ingests absolute and incremental counters and logs every reading', function (): void {
    eamFreeze('2027-03-01 09:00:00');
    $id = eamAsset($this, 'CNT-1');

    $this->postJson(EAM_API."/assets/{$id}/counters", ['running_hours' => 120.5, 'cycles_stroke' => 1000, 'source' => 'manual'])->assertOk()
        ->assertJsonPath('data.running_hours_counter', 120.5)
        ->assertJsonPath('data.cycles_stroke_counter', 1000);

    $this->postJson(EAM_API."/assets/{$id}/counters", ['running_hours_delta' => 10, 'cycles_stroke_delta' => 24, 'source' => 'mes'])->assertOk()
        ->assertJsonPath('data.running_hours_counter', 130.5)
        ->assertJsonPath('data.cycles_stroke_counter', 1024);

    $this->postJson(EAM_API."/assets/{$id}/counters", ['running_hours' => 131, 'source' => 'api'])->assertOk()
        ->assertJsonPath('data.running_hours_counter', 131.0)
        ->assertJsonPath('data.cycles_stroke_counter', 1024)
        ->assertJsonPath('data.last_counter_at', now()->toIso8601String());

    $readings = DB::table('ieam_counter_readings')->where('asset_id', $id)->get(['source', 'running_hours', 'cycles_stroke']);
    expect($readings)->toHaveCount(3)
        ->and($readings->pluck('source')->sort()->values()->all())->toBe(['api', 'manual', 'mes'])
        ->and((float) $readings->max('running_hours'))->toBe(131.0)
        ->and((int) $readings->max('cycles_stroke'))->toBe(1024);
});

it('never lets a counter go back and logs nothing for a refused reading', function (): void {
    $id = eamAsset($this, 'CNT-2', 'machine', null, ['running_hours_counter' => 100, 'cycles_stroke_counter' => 500]);

    $response = $this->postJson(EAM_API."/assets/{$id}/counters", ['running_hours' => 99.5, 'source' => 'manual']);
    eamAssertProblem($response, 422, 'counter_decrease');
    expect($response->json('detail'))->toBe(eamText($this, 'EAM.ERR.counter_decrease', ['counter' => 'running_hours', 'current' => 100.0, 'given' => 99.5]));

    eamAssertProblem($this->postJson(EAM_API."/assets/{$id}/counters", ['cycles_stroke' => 499, 'source' => 'manual']), 422, 'counter_decrease');

    // A negative increment is a validation error, not a decrease.
    $this->postJson(EAM_API."/assets/{$id}/counters", ['running_hours_delta' => -5, 'source' => 'manual'])->assertStatus(422)->assertJsonValidationErrors(['running_hours_delta']);

    // An equal value is fine.
    $this->postJson(EAM_API."/assets/{$id}/counters", ['running_hours' => 100, 'source' => 'manual'])->assertOk();

    expect(DB::table('ieam_counter_readings')->where('asset_id', $id)->count())->toBe(1);
    $this->getJson(EAM_API."/assets/{$id}")->assertOk()->assertJsonPath('data.running_hours_counter', 100.0)->assertJsonPath('data.cycles_stroke_counter', 500);
});

it('validates the counter payload', function (): void {
    $id = eamAsset($this, 'CNT-3');

    $this->postJson(EAM_API."/assets/{$id}/counters", ['source' => 'manual'])->assertStatus(422)->assertJsonValidationErrors(['running_hours']);
    $this->postJson(EAM_API."/assets/{$id}/counters", ['running_hours' => 5])->assertStatus(422)->assertJsonValidationErrors(['source']);
    $this->postJson(EAM_API."/assets/{$id}/counters", ['running_hours' => 5, 'source' => 'telepathy'])->assertStatus(422)->assertJsonValidationErrors(['source']);
    $this->postJson(EAM_API."/assets/{$id}/counters", ['iot_metrics' => ['temperature' => 'hot'], 'source' => 'iot'])->assertStatus(422);
});

it('merges the IoT metrics reading after reading', function (): void {
    $id = eamAsset($this, 'CNT-4');

    $this->postJson(EAM_API."/assets/{$id}/counters", ['iot_metrics' => ['temperature' => 71.5, 'vibration_rms' => 3], 'source' => 'iot'])->assertOk()
        ->assertJsonPath('data.iot_metrics.temperature', 71.5)
        ->assertJsonPath('data.iot_metrics.vibration_rms', 3);

    $this->postJson(EAM_API."/assets/{$id}/counters", ['iot_metrics' => ['vibration_rms' => 4.2, 'pressure' => 6], 'source' => 'iot'])->assertOk()
        ->assertJsonPath('data.iot_metrics.temperature', 71.5)
        ->assertJsonPath('data.iot_metrics.vibration_rms', 4.2)
        ->assertJsonPath('data.iot_metrics.pressure', 6)
        ->assertJsonPath('data.running_hours_counter', 0.0);

    $logged = DB::table('ieam_counter_readings')->where('asset_id', $id)->pluck('iot_metrics_json')->map(static fn (mixed $json): array => (array) json_decode((string) $json, true))->all();
    expect($logged)->toHaveCount(2)->and(array_map('count', $logged))->toBe([2, 2]);
});

// ---------------------------------------------------------------------------------------------------------------------------------------------------------
// Plans
// ---------------------------------------------------------------------------------------------------------------------------------------------------------

it('computes the first due values of a plan from the counters of the asset', function (): void {
    eamFreeze('2027-03-01 09:00:00');
    $id = eamAsset($this, 'PLN-1', 'machine', null, ['running_hours_counter' => 100, 'cycles_stroke_counter' => 1000]);

    $calendar = eamPlan($this, $id, ['calendar_interval_days' => 30]);
    $hours = eamPlan($this, $id, ['trigger_type' => 'RunningHoursInterval', 'hours_interval' => 50, 'calendar_interval_days' => null]);
    $strokes = eamPlan($this, $id, ['trigger_type' => 'ProductionStrokesInterval', 'strokes_interval' => 500, 'calendar_interval_days' => null]);
    $iot = eamPlan($this, $id, ['trigger_type' => 'IoTThreshold_Mod163', 'iot_metric_key' => 'vibration_rms', 'iot_threshold_value' => 7.5, 'calendar_interval_days' => null]);

    $this->getJson(EAM_API."/preventive-plans/{$calendar}")->assertOk()->assertJsonPath('data.next_due_date', '2027-03-31')->assertJsonPath('data.next_due_hours', null);
    $this->getJson(EAM_API."/preventive-plans/{$hours}")->assertOk()->assertJsonPath('data.next_due_hours', 150.0)->assertJsonPath('data.next_due_date', null);
    $this->getJson(EAM_API."/preventive-plans/{$strokes}")->assertOk()->assertJsonPath('data.next_due_strokes', 1500);
    $this->getJson(EAM_API."/preventive-plans/{$iot}")->assertOk()->assertJsonPath('data.next_due_date', null)->assertJsonPath('data.is_overdue', false);
});

it('refuses a plan without the parameters of its trigger', function (): void {
    $id = eamAsset($this, 'PLN-2');

    foreach ([
        ['trigger_type' => 'CalendarDays'],
        ['trigger_type' => 'RunningHoursInterval'],
        ['trigger_type' => 'ProductionStrokesInterval'],
        ['trigger_type' => 'IoTThreshold_Mod163', 'iot_metric_key' => 'vibration_rms'],
        ['trigger_type' => 'IoTThreshold_Mod163', 'iot_threshold_value' => 5],
    ] as $index => $payload) {
        eamAssertProblem($this->postJson(EAM_API.'/preventive-plans', $payload + ['asset_id' => $id, 'plan_code' => 'BAD-'.$index, 'title' => 'Bad plan']), 422, 'trigger_parameters_missing');
    }

    $this->postJson(EAM_API.'/preventive-plans', ['asset_id' => $id, 'plan_code' => 'BAD-X', 'title' => 'Bad trigger', 'trigger_type' => 'Whenever'])->assertStatus(422)->assertJsonValidationErrors(['trigger_type']);
});

it('keeps plan codes unique and protects plans with open work orders', function (): void {
    eamFreeze('2027-03-01 09:00:00');
    $id = eamAsset($this, 'PLN-3');
    $planId = eamPlan($this, $id, ['plan_code' => 'PM-UNIQUE', 'calendar_interval_days' => 1]);

    $this->postJson(EAM_API.'/preventive-plans', ['asset_id' => $id, 'plan_code' => 'PM-UNIQUE', 'title' => 'Again', 'trigger_type' => 'CalendarDays', 'calendar_interval_days' => 5])
        ->assertStatus(422)->assertJsonValidationErrors(['plan_code']);

    eamFreeze('2027-03-02 09:00:00');
    $this->postJson(EAM_API.'/preventive-plans/evaluate')->assertOk()->assertJsonCount(1, 'data.generated');

    eamAssertProblem($this->deleteJson(EAM_API."/preventive-plans/{$planId}"), 422, 'plan_has_open_work_orders');

    $workOrderId = eamOrdersOfPlan($planId)[0]->id;
    $this->postJson(EAM_API."/work-orders/{$workOrderId}/cancel")->assertOk();
    $this->deleteJson(EAM_API."/preventive-plans/{$planId}")->assertOk();
    $this->getJson(EAM_API."/preventive-plans/{$planId}")->assertNotFound();
});

it('updates a plan and reschedules it when the trigger changes', function (): void {
    eamFreeze('2027-03-01 09:00:00');
    $id = eamAsset($this, 'PLN-4', 'machine', null, ['running_hours_counter' => 40]);
    $planId = eamPlan($this, $id, ['calendar_interval_days' => 30]);

    $this->putJson(EAM_API."/preventive-plans/{$planId}", ['title' => 'Renamed', 'estimated_downtime_minutes' => 45])->assertOk()
        ->assertJsonPath('data.title', 'Renamed')
        ->assertJsonPath('data.estimated_downtime_minutes', 45)
        ->assertJsonPath('data.next_due_date', '2027-03-31');

    $this->putJson(EAM_API."/preventive-plans/{$planId}", ['trigger_type' => 'RunningHoursInterval', 'hours_interval' => 25])->assertOk()
        ->assertJsonPath('data.next_due_hours', 65.0)
        ->assertJsonPath('data.next_due_date', null);

    eamAssertProblem($this->putJson(EAM_API."/preventive-plans/{$planId}", ['trigger_type' => 'ProductionStrokesInterval']), 422, 'trigger_parameters_missing');
});

it('lists the overdue plans', function (): void {
    eamFreeze('2027-03-01 09:00:00');
    $id = eamAsset($this, 'PLN-5');
    $soon = eamPlan($this, $id, ['calendar_interval_days' => 7]);
    eamPlan($this, $id, ['calendar_interval_days' => 60]);

    $this->getJson(EAM_API.'/preventive-plans?overdue=1')->assertOk()->assertJsonCount(0, 'data');

    eamFreeze('2027-03-09 09:00:00');

    $this->getJson(EAM_API.'/preventive-plans?overdue=1')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.id', $soon)->assertJsonPath('data.0.is_overdue', true);
    $this->getJson(EAM_API.'/preventive-plans')->assertOk()->assertJsonCount(2, 'data');
    $this->getJson(EAM_API."/preventive-plans?asset_id={$id}&trigger_type=CalendarDays&is_active=1")->assertOk()->assertJsonCount(2, 'data');
    $this->getJson(EAM_API.'/preventive-plans?trigger_type=RunningHoursInterval')->assertOk()->assertJsonCount(0, 'data');
});

// ---------------------------------------------------------------------------------------------------------------------------------------------------------
// Triggers: each one generates exactly one work order when due
// ---------------------------------------------------------------------------------------------------------------------------------------------------------

it('generates one preventive work order when the calendar plan is due and none before', function (): void {
    eamFreeze('2027-03-01 09:00:00');
    $id = eamAsset($this, 'TRG-CAL', 'machine', null, ['criticality_class' => 'A_CriticalBottleneck']);
    $planId = eamPlan($this, $id, ['calendar_interval_days' => 30]);

    eamFreeze('2027-03-30 23:00:00');
    $this->postJson(EAM_API.'/preventive-plans/evaluate')->assertOk()
        ->assertJsonPath('data.evaluated', 1)
        ->assertJsonCount(0, 'data.generated')
        ->assertJsonPath('data.skipped', 0);
    expect(eamOrdersOfPlan($planId))->toHaveCount(0);

    eamFreeze('2027-03-31 08:00:00');
    $response = $this->postJson(EAM_API.'/preventive-plans/evaluate')->assertOk()
        ->assertJsonCount(1, 'data.generated')
        ->assertJsonPath('data.generated.0.maintenance_type', 'Preventive')
        ->assertJsonPath('data.generated.0.status', 'Open')
        ->assertJsonPath('data.generated.0.priority', 'High')
        ->assertJsonPath('data.generated.0.plan_id', $planId)
        ->assertJsonPath('data.generated.0.asset_id', $id)
        ->assertJsonPath('data.generated.0.reported_via', 'plan');
    expect($response->json('data.generated.0.work_order_number'))->toBe('EAM-2027-000001')
        ->and(CarbonImmutable::parse($response->json('data.generated.0.scheduled_for'))->equalTo(CarbonImmutable::parse('2027-04-01 08:00:00')))->toBeTrue();

    // The plan moved to its next due date; the machine itself keeps running (a preventive order does not stop it).
    $this->getJson(EAM_API."/preventive-plans/{$planId}")->assertOk()->assertJsonPath('data.next_due_date', '2027-04-30')->assertJsonPath('data.last_triggered_at', now()->toIso8601String());
    $this->getJson(EAM_API."/assets/{$id}")->assertOk()->assertJsonPath('data.status', 'operational');

    // Evaluating again changes nothing.
    $this->postJson(EAM_API.'/preventive-plans/evaluate')->assertOk()->assertJsonCount(0, 'data.generated');
    expect(eamOrdersOfPlan($planId))->toHaveCount(1);
});

it('generates a medium priority order for an asset that is not class A', function (): void {
    eamFreeze('2027-03-01 09:00:00');
    $id = eamAsset($this, 'TRG-PRI');
    eamPlan($this, $id, ['calendar_interval_days' => 1]);

    eamFreeze('2027-03-02 09:00:00');
    $this->postJson(EAM_API.'/preventive-plans/evaluate')->assertOk()->assertJsonPath('data.generated.0.priority', 'Medium');
});

it('does not open a second order while the plan has an open one', function (): void {
    eamFreeze('2027-03-01 09:00:00');
    $id = eamAsset($this, 'TRG-OPEN');
    $planId = eamPlan($this, $id, ['calendar_interval_days' => 1]);

    // A work order opened by hand for the plan is still open when the plan comes due.
    eamManualOrder($this, $id, ['plan_id' => $planId]);

    eamFreeze('2027-03-02 09:00:00');
    $this->postJson(EAM_API.'/preventive-plans/evaluate')->assertOk()->assertJsonCount(0, 'data.generated')->assertJsonPath('data.skipped', 1);
    expect(eamOrdersOfPlan($planId))->toHaveCount(1);
});

it('skips inactive plans and plans of a decommissioned asset', function (): void {
    eamFreeze('2027-03-01 09:00:00');
    $stopped = eamAsset($this, 'TRG-OFF-A');
    $running = eamAsset($this, 'TRG-OFF-B');
    $stoppedPlan = eamPlan($this, $stopped, ['calendar_interval_days' => 1]);
    $inactivePlan = eamPlan($this, $running, ['calendar_interval_days' => 1, 'is_active' => false]);

    $this->putJson(EAM_API."/assets/{$stopped}", ['status' => 'decommissioned'])->assertOk();

    eamFreeze('2027-03-02 09:00:00');
    $this->postJson(EAM_API.'/preventive-plans/evaluate')->assertOk()->assertJsonCount(0, 'data.generated')->assertJsonPath('data.evaluated', 1)->assertJsonPath('data.skipped', 1);

    expect(eamOrdersOfPlan($stoppedPlan))->toHaveCount(0)->and(eamOrdersOfPlan($inactivePlan))->toHaveCount(0);
});

it('generates an order when the running hours reach the interval', function (): void {
    $id = eamAsset($this, 'TRG-HRS', 'machine', null, ['running_hours_counter' => 100]);
    $planId = eamPlan($this, $id, ['trigger_type' => 'RunningHoursInterval', 'hours_interval' => 50, 'calendar_interval_days' => null]);

    $this->postJson(EAM_API."/assets/{$id}/counters", ['running_hours' => 149, 'source' => 'mes'])->assertOk();
    expect(eamOrdersOfPlan($planId))->toHaveCount(0);

    $this->postJson(EAM_API."/assets/{$id}/counters", ['running_hours_delta' => 1, 'source' => 'mes'])->assertOk();
    $orders = eamOrdersOfPlan($planId);
    expect($orders)->toHaveCount(1)
        ->and($orders[0]->maintenance_type->value)->toBe('Preventive')
        ->and($orders[0]->status->value)->toBe('Open');

    // The next threshold is 50 hours after the reading that triggered the order, and another reading does not duplicate the order.
    $this->getJson(EAM_API."/preventive-plans/{$planId}")->assertOk()->assertJsonPath('data.next_due_hours', 200.0)->assertJsonPath('data.last_triggered_hours', 150.0);
    $this->postJson(EAM_API."/assets/{$id}/counters", ['running_hours' => 160, 'source' => 'mes'])->assertOk();
    expect(eamOrdersOfPlan($planId))->toHaveCount(1);
});

it('generates an order when the production strokes reach the interval', function (): void {
    $id = eamAsset($this, 'TRG-STR', 'machine', null, ['cycles_stroke_counter' => 1000]);
    $planId = eamPlan($this, $id, ['trigger_type' => 'ProductionStrokesInterval', 'strokes_interval' => 500, 'calendar_interval_days' => null]);

    $this->postJson(EAM_API."/assets/{$id}/counters", ['cycles_stroke_delta' => 499, 'source' => 'mes'])->assertOk();
    expect(eamOrdersOfPlan($planId))->toHaveCount(0);

    $this->postJson(EAM_API."/assets/{$id}/counters", ['cycles_stroke_delta' => 1, 'source' => 'mes'])->assertOk();
    expect(eamOrdersOfPlan($planId))->toHaveCount(1);

    $this->getJson(EAM_API."/preventive-plans/{$planId}")->assertOk()->assertJsonPath('data.next_due_strokes', 2000)->assertJsonPath('data.last_triggered_strokes', 1500);
});

it('generates a predictive order when an IoT metric crosses its threshold', function (): void {
    $id = eamAsset($this, 'TRG-IOT');
    $planId = eamPlan($this, $id, ['trigger_type' => 'IoTThreshold_Mod163', 'iot_metric_key' => 'vibration_rms', 'iot_threshold_value' => 7.5, 'calendar_interval_days' => null]);

    // Another metric, and a value under the threshold, do not trigger.
    $this->postJson(EAM_API."/assets/{$id}/counters", ['iot_metrics' => ['temperature' => 120], 'source' => 'iot'])->assertOk();
    $this->postJson(EAM_API."/assets/{$id}/counters", ['iot_metrics' => ['vibration_rms' => 7.4], 'source' => 'iot'])->assertOk();
    expect(eamOrdersOfPlan($planId))->toHaveCount(0);

    $this->postJson(EAM_API."/assets/{$id}/counters", ['iot_metrics' => ['vibration_rms' => 7.5], 'source' => 'iot'])->assertOk();
    $orders = eamOrdersOfPlan($planId);
    expect($orders)->toHaveCount(1)->and($orders[0]->maintenance_type->value)->toBe('Predictive');

    // The metric stays over the threshold while the order is open: still one order.
    $this->postJson(EAM_API."/assets/{$id}/counters", ['iot_metrics' => ['vibration_rms' => 9.1], 'source' => 'iot'])->assertOk();
    $this->postJson(EAM_API.'/preventive-plans/evaluate')->assertOk()->assertJsonCount(0, 'data.generated');
    expect(eamOrdersOfPlan($planId))->toHaveCount(1);
});

// ---------------------------------------------------------------------------------------------------------------------------------------------------------
// What a generated work order carries
// ---------------------------------------------------------------------------------------------------------------------------------------------------------

it('copies the LOTO requirement and the steps of the template onto the generated order', function (): void {
    eamFreeze('2027-03-01 09:00:00');
    $id = eamAsset($this, 'GEN-LOTO');
    eamPlan($this, $id, ['calendar_interval_days' => 1, 'requires_loto' => true]);
    $plain = eamAsset($this, 'GEN-PLAIN');
    eamPlan($this, $plain, ['calendar_interval_days' => 1]);

    eamFreeze('2027-03-02 09:00:00');
    $generated = $this->postJson(EAM_API.'/preventive-plans/evaluate')->assertOk()->assertJsonCount(2, 'data.generated')->json('data.generated');

    $byAsset = [];
    foreach ($generated as $order) {
        $byAsset[$order['asset_id']] = $order;
    }

    expect($byAsset[$id]['requires_loto'])->toBeTrue()
        ->and($byAsset[$id]['loto_template_code'])->toBe('LOTO_IT_DLGS81')
        ->and($byAsset[$id]['loto_steps'])->toHaveCount(8)
        ->and($byAsset[$id]['loto_steps'][0]['text'])->toBe(eamText($this, 'EAM.TPL.LOTO_IT_DLGS81.S1'))
        ->and($byAsset[$id]['safety_permit_signed'])->toBeFalse()
        ->and($byAsset[$plain]['requires_loto'])->toBeFalse()
        ->and($byAsset[$plain]['loto_steps'])->toBe([]);
});

it('takes the Swiss template for a Swiss asset and keeps explicit steps of the plan', function (): void {
    eamFreeze('2027-03-01 09:00:00');
    $swiss = eamAsset($this, 'GEN-CH', 'machine', null, ['jurisdiction' => 'CH_SUVA']);
    eamPlan($this, $swiss, ['calendar_interval_days' => 1, 'requires_loto' => true]);

    $custom = eamAsset($this, 'GEN-CUSTOM');
    $steps = [['step' => 1, 'text' => 'Open the main breaker'], ['step' => 2, 'text' => 'Lock the breaker and test for zero energy']];
    eamPlan($this, $custom, ['calendar_interval_days' => 1, 'requires_loto' => true, 'safety_lockout_procedure_loto' => ['steps' => $steps, 'notes' => 'Two people']]);

    eamFreeze('2027-03-02 09:00:00');
    $generated = $this->postJson(EAM_API.'/preventive-plans/evaluate')->assertOk()->assertJsonCount(2, 'data.generated')->json('data.generated');

    $byAsset = [];
    foreach ($generated as $order) {
        $byAsset[$order['asset_id']] = $order;
    }

    expect($byAsset[$swiss]['loto_template_code'])->toBe('LOTO_CH_SUVA')
        ->and($byAsset[$swiss]['loto_steps'])->toHaveCount(8)
        ->and($byAsset[$custom]['loto_template_code'])->toBeNull()
        ->and($byAsset[$custom]['loto_steps'])->toEqual($steps);
});

it('reserves the spare parts kit of the plan on the generated order', function (): void {
    eamFreeze('2027-03-01 09:00:00');
    $id = eamAsset($this, 'GEN-KIT');
    eamPlan($this, $id, ['calendar_interval_days' => 1, 'required_spare_parts_kit' => eamKit($this, 4)]);

    eamFreeze('2027-03-02 09:00:00');
    $order = $this->postJson(EAM_API.'/preventive-plans/evaluate')->assertOk()->assertJsonCount(1, 'data.generated')->json('data.generated.0');

    expect($order['spare_parts'])->toHaveCount(1)
        ->and($order['spare_parts'][0]['warehouse_item_id'])->toBe((string) $this->product->id)
        ->and($order['spare_parts'][0]['reserved_qty'])->toBe(4.0)
        ->and($order['spare_parts'][0]['consumed_qty'])->toBe(0.0)
        ->and($order['spare_parts'][0]['unit_cost'])->toBe(12.5)
        ->and($order['spare_parts'][0]['sku'])->toBe('EAM-BEARING');

    // Reserved is not consumed: the stock is still there.
    expect(eamOnHand($this))->toBe(20.0);
});

it('blocks the work center for the estimated downtime of the plan', function (): void {
    eamFreeze('2027-03-01 09:00:00');
    $workCenterId = (string) Str::uuid();
    $id = eamAsset($this, 'GEN-BLK', 'machine', null, ['work_center_id' => $workCenterId]);
    $withDowntime = eamPlan($this, $id, ['calendar_interval_days' => 1, 'estimated_downtime_minutes' => 90]);

    $quick = eamAsset($this, 'GEN-NOBLK', 'machine', null, ['work_center_id' => $workCenterId]);
    $withoutDowntime = eamPlan($this, $quick, ['calendar_interval_days' => 1]);

    eamFreeze('2027-03-02 09:00:00');
    $this->postJson(EAM_API.'/preventive-plans/evaluate')->assertOk()->assertJsonCount(2, 'data.generated');

    $order = eamOrdersOfPlan($withDowntime)[0];
    $block = EamCapacityBlock::query()->withoutGlobalScopes()->where('work_order_id', $order->id)->firstOrFail();

    expect($block->kind->value)->toBe('planned_maintenance')
        ->and($block->work_center_id)->toBe($workCenterId)
        ->and((string) $block->asset_id)->toBe($id)
        ->and($block->released_at)->toBeNull()
        ->and($block->starts_at->equalTo(CarbonImmutable::parse('2027-03-03 09:00:00')))->toBeTrue()
        ->and($block->ends_at?->equalTo(CarbonImmutable::parse('2027-03-03 10:30:00')))->toBeTrue();

    // No downtime estimate, no block.
    $other = eamOrdersOfPlan($withoutDowntime)[0];
    expect(EamCapacityBlock::query()->withoutGlobalScopes()->where('work_order_id', $other->id)->count())->toBe(0);
});

it('notifies the team when the reservation takes a critical spare under its minimum', function (): void {
    Notification::fake();
    eamFreeze('2027-03-01 09:00:00');

    $id = eamAsset($this, 'GEN-LOW');
    $spareId = eamSpare($this, $id, ['min_stock_threshold' => 18]);
    eamPlan($this, $id, ['calendar_interval_days' => 1, 'required_spare_parts_kit' => eamKit($this, 4)]);

    eamFreeze('2027-03-02 09:00:00');
    $this->postJson(EAM_API.'/preventive-plans/evaluate')->assertOk()->assertJsonCount(1, 'data.generated');

    // 20 on hand - 4 reserved = 16, under the minimum of 18.
    Notification::assertSentTo($this->actor, CriticalSpareLowStockNotification::class);
    expect(EamCriticalSpare::query()->withoutGlobalScopes()->findOrFail($spareId)->last_alert_at)->not->toBeNull();
    $this->getJson(EAM_API.'/mro-spares/alerts')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.available_qty', 16.0)->assertJsonPath('data.0.health', 'low');
});

it('stays quiet when the reservation leaves the critical spare above its minimum', function (): void {
    Notification::fake();
    eamFreeze('2027-03-01 09:00:00');

    $id = eamAsset($this, 'GEN-OK');
    $spareId = eamSpare($this, $id, ['min_stock_threshold' => 10]);
    $other = eamAsset($this, 'GEN-NOSPARE');
    eamPlan($this, $id, ['calendar_interval_days' => 1, 'required_spare_parts_kit' => eamKit($this, 4)]);
    eamPlan($this, $other, ['calendar_interval_days' => 1, 'required_spare_parts_kit' => eamKit($this, 1)]);

    eamFreeze('2027-03-02 09:00:00');
    $this->postJson(EAM_API.'/preventive-plans/evaluate')->assertOk()->assertJsonCount(2, 'data.generated');

    Notification::assertNotSentTo($this->actor, CriticalSpareLowStockNotification::class);
    expect(EamCriticalSpare::query()->withoutGlobalScopes()->findOrFail($spareId)->last_alert_at)->toBeNull();
});

it('does not repeat the low stock notification within the cooldown', function (): void {
    Notification::fake();
    eamFreeze('2027-03-01 09:00:00');

    $id = eamAsset($this, 'GEN-COOL');
    eamSpare($this, $id, ['min_stock_threshold' => 18]);
    $first = eamPlan($this, $id, ['calendar_interval_days' => 1, 'required_spare_parts_kit' => eamKit($this, 4)]);
    $second = eamPlan($this, $id, ['calendar_interval_days' => 1, 'required_spare_parts_kit' => eamKit($this, 1)]);

    eamFreeze('2027-03-02 09:00:00');
    $this->postJson(EAM_API.'/preventive-plans/evaluate')->assertOk()->assertJsonCount(2, 'data.generated');

    expect(eamOrdersOfPlan($first))->toHaveCount(1)->and(eamOrdersOfPlan($second))->toHaveCount(1);
    Notification::assertSentToTimes($this->actor, CriticalSpareLowStockNotification::class, 1);
});

// ---------------------------------------------------------------------------------------------------------------------------------------------------------
// Console command
// ---------------------------------------------------------------------------------------------------------------------------------------------------------

it('evaluates the plans of a company from the console', function (): void {
    eamFreeze('2027-03-01 09:00:00');
    $id = eamAsset($this, 'CLI-1');
    $planId = eamPlan($this, $id, ['calendar_interval_days' => 1]);

    eamFreeze('2027-03-01 23:30:00');
    $this->artisan('eam:evaluate-preventive-maintenance', ['--tenant' => (string) $this->tenant->id])
        ->expectsOutputToContain('Preventive work orders generated: 0')
        ->assertExitCode(0);
    expect(eamOrdersOfPlan($planId))->toHaveCount(0);

    eamFreeze('2027-03-02 00:30:00');
    $this->artisan('eam:evaluate-preventive-maintenance', ['--tenant' => (string) $this->tenant->id])
        ->expectsOutputToContain('Preventive work orders generated: 1')
        ->assertExitCode(0);
    expect(eamOrdersOfPlan($planId))->toHaveCount(1);

    // The order is open: a second run opens nothing.
    $this->artisan('eam:evaluate-preventive-maintenance')->expectsOutputToContain('Preventive work orders generated: 0')->assertExitCode(0);
    expect(eamOrdersOfPlan($planId))->toHaveCount(1);
});

it('keeps the plan of another company out of the console run of one company', function (): void {
    eamFreeze('2027-03-01 09:00:00');
    $id = eamAsset($this, 'CLI-2');
    $planId = eamPlan($this, $id, ['calendar_interval_days' => 1]);
    $other = eamOtherCompany('Altra Spa');

    eamFreeze('2027-03-02 09:00:00');
    $this->artisan('eam:evaluate-preventive-maintenance', ['--tenant' => (string) $other['tenant']->id])
        ->expectsOutputToContain('Preventive work orders generated: 0')
        ->assertExitCode(0);

    expect(EamPreventivePlan::query()->withoutGlobalScopes()->whereKey($planId)->exists())->toBeTrue()
        ->and(eamOrdersOfPlan($planId))->toHaveCount(0);
});
