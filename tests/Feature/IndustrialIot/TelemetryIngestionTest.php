<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\IndustrialIot\Models\IoTGateway;
use Modules\IndustrialIot\Models\MachineStopEvent;
use Modules\IndustrialIot\Models\MachineTelemetrySample;
use Modules\IndustrialIot\Models\RealtimeOeeSnapshot;

require_once __DIR__.'/IotSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    iotSetUp($this);
    $this->gateway = iotGateway($this);
});

test('counters become deltas, the order progress is declared and the energy cost is allocated to it', function (): void {
    $before = iotOrder($this->order['id']);
    $overheadBefore = (float) $before->actual_overhead_cost;
    $totalBefore = (float) $before->actual_cost_total;
    expect($before->status)->toBe('released');

    $response = iotIngest($this, $this->gateway['id'], [
        iotSample(0, 'RUNNING_PRODUCTION', ['good_parts_counter' => 100, 'scrap_parts_counter' => 2, 'cumulative_energy_kwh' => 500.0, 'work_order_number' => $this->order['number'], 'part_program_code' => 'PRG-7']),
        iotSample(60, 'RUNNING_PRODUCTION', ['good_parts_counter' => 110, 'scrap_parts_counter' => 3, 'cumulative_energy_kwh' => 500.5]),
        iotSample(120, 'RUNNING_PRODUCTION', ['good_parts_counter' => 120, 'scrap_parts_counter' => 3, 'cumulative_energy_kwh' => 501.0]),
    ])->assertStatus(202);

    expect($response->json('data.accepted'))->toBe(3)->and($response->json('data.duplicates'))->toBe(0)->and($response->json('data.out_of_order'))->toBe(0);

    $samples = MachineTelemetrySample::query()->orderBy('recorded_at')->get();
    expect($samples)->toHaveCount(3)
        ->and(array_map('floatval', $samples->pluck('good_parts_delta')->all()))->toBe([0.0, 10.0, 10.0])
        ->and(array_map('floatval', $samples->pluck('scrap_parts_delta')->all()))->toBe([0.0, 1.0, 0.0])
        ->and(array_map('floatval', $samples->pluck('energy_delta_kwh')->all()))->toBe([0.0, 0.5, 0.5])
        ->and($samples[0]->work_order_id)->toBe($this->order['id'])
        ->and($samples[2]->work_order_id)->toBe($this->order['id']);

    $order = iotOrder($this->order['id']);
    expect((float) $order->completed_quantity)->toBe(20.0)
        ->and((float) $order->scrapped_quantity)->toBe(1.0)
        ->and($order->status)->toBe('in_progress')
        ->and((float) $order->actual_overhead_cost - $overheadBefore)->toEqualWithDelta(0.2, 0.0001)
        ->and((float) $order->actual_cost_total - $totalBefore)->toEqualWithDelta(0.2, 0.0001);

    $gateway = IoTGateway::query()->findOrFail($this->gateway['id']);
    expect($gateway->heartbeat_status->value)->toBe('ONLINE')
        ->and($gateway->last_heartbeat_at)->not->toBeNull()
        ->and($gateway->current_work_order_id)->toBe($this->order['id'])
        ->and($gateway->current_part_program_code)->toBe('PRG-7')
        ->and((float) $gateway->last_good_counter)->toBe(120.0);
});

test('a replayed batch is idempotent and an older sample is rejected as out of order', function (): void {
    $batch = [
        iotSample(0, 'RUNNING_PRODUCTION', ['good_parts_counter' => 0, 'work_order_number' => $this->order['number']]),
        iotSample(60, 'RUNNING_PRODUCTION', ['good_parts_counter' => 5]),
    ];

    iotIngest($this, $this->gateway['id'], $batch)->assertStatus(202)->assertJsonPath('data.accepted', 2);

    $replay = iotIngest($this, $this->gateway['id'], $batch)->assertStatus(202);
    expect($replay->json('data.accepted'))->toBe(0)->and($replay->json('data.duplicates'))->toBe(2);

    $late = iotIngest($this, $this->gateway['id'], [iotSample(30, 'RUNNING_PRODUCTION', ['good_parts_counter' => 3])])->assertStatus(202);
    expect($late->json('data.accepted'))->toBe(0)->and($late->json('data.out_of_order'))->toBe(1);

    expect(MachineTelemetrySample::query()->count())->toBe(2)->and((float) iotOrder($this->order['id'])->completed_quantity)->toBe(5.0);
});

test('an explicit sample key makes a resent sample a duplicate even when the values changed', function (): void {
    iotIngest($this, $this->gateway['id'], [iotSample(0, 'RUNNING_PRODUCTION', ['sample_key' => 'edge-1', 'good_parts_counter' => 1])])->assertStatus(202);

    $again = iotIngest($this, $this->gateway['id'], [iotSample(0, 'RUNNING_PRODUCTION', ['sample_key' => 'edge-1', 'good_parts_counter' => 99])])->assertStatus(202);

    expect($again->json('data.duplicates'))->toBe(1)->and(MachineTelemetrySample::query()->count())->toBe(1);
});

test('a counter that went down was reset and counts from zero again', function (): void {
    iotIngest($this, $this->gateway['id'], [
        iotSample(0, 'RUNNING_PRODUCTION', ['good_parts_counter' => 500, 'work_order_number' => $this->order['number']]),
        iotSample(60, 'RUNNING_PRODUCTION', ['good_parts_counter' => 504]),
        iotSample(120, 'RUNNING_PRODUCTION', ['good_parts_counter' => 6]),
    ])->assertStatus(202);

    $deltas = array_map('floatval', MachineTelemetrySample::query()->orderBy('recorded_at')->pluck('good_parts_delta')->all());
    expect($deltas)->toBe([0.0, 4.0, 6.0])->and((float) iotOrder($this->order['id'])->completed_quantity)->toBe(10.0);
});

test('collectors that compute deltas locally send them directly', function (): void {
    iotIngest($this, $this->gateway['id'], [
        iotSample(0, 'RUNNING_PRODUCTION', ['good_parts_delta' => 7, 'scrap_parts_delta' => 1, 'work_order_number' => $this->order['number']]),
    ])->assertStatus(202);

    $order = iotOrder($this->order['id']);
    expect((float) $order->completed_quantity)->toBe(7.0)->and((float) $order->scrapped_quantity)->toBe(1.0);
});

test('without an energy counter the instantaneous power is integrated over the interval', function (): void {
    iotIngest($this, $this->gateway['id'], [
        iotSample(0, 'RUNNING_PRODUCTION', ['instant_power_kw' => 36]),
        iotSample(100, 'RUNNING_PRODUCTION', ['instant_power_kw' => 36]),
    ])->assertStatus(202);

    $deltas = array_map('floatval', MachineTelemetrySample::query()->orderBy('recorded_at')->pluck('energy_delta_kwh')->all());
    expect($deltas)->toBe([0.0, 1.0]);
});

test('a single sample can be posted by gateway code and an unknown gateway is refused', function (): void {
    $this->postJson(IOT_API.'/telemetry/ingest', ['gateway_code' => 'CNC-01'] + iotSample(0, 'RUN', ['good_parts_counter' => 1]))->assertStatus(202)->assertJsonPath('data.accepted', 1);
    expect(MachineTelemetrySample::query()->value('machine_status')->value)->toBe('RUNNING_PRODUCTION');

    $this->postJson(IOT_API.'/telemetry/ingest', ['gateway_code' => 'NOPE'] + iotSample(60))->assertNotFound()->assertJsonPath('code', 'gateway_not_found');
    $this->postJson(IOT_API.'/telemetry/ingest', iotSample(60))->assertUnprocessable()->assertJsonValidationErrors(['gateway_id', 'gateway_code']);
    $this->postJson(IOT_API.'/telemetry/ingest-batch', ['gateway_id' => $this->gateway['id'], 'samples' => []])->assertUnprocessable()->assertJsonValidationErrors(['samples']);
});

test('the state machine opens and closes stops, flags micro-stops and asks for a reason on a prolonged one', function (): void {
    iotIngest($this, $this->gateway['id'], [
        iotSample(0, 'RUNNING_PRODUCTION'),
        iotSample(60, 'IDLE_STARVED'),
        iotSample(120, 'RUNNING_PRODUCTION'),
        iotSample(300, 'UNPLANNED_BREAKDOWN'),
        iotSample(600, 'UNPLANNED_BREAKDOWN', ['alarm_code' => 'E-4021']),
    ])->assertStatus(202);

    $stops = MachineStopEvent::query()->orderBy('started_at')->get();
    expect($stops)->toHaveCount(2);

    [$micro, $breakdown] = $stops;
    expect($micro->stop_category->value)->toBe('IDLE_STARVED')
        ->and($micro->duration_seconds)->toBe(60)
        ->and($micro->is_micro_stop)->toBeTrue()
        ->and($micro->requires_operator_reason)->toBeFalse()
        ->and($micro->ended_at)->not->toBeNull();

    // Still open after five minutes: past the threshold, so the operator is asked.
    expect($breakdown->stop_category->value)->toBe('UNPLANNED_BREAKDOWN')
        ->and($breakdown->ended_at)->toBeNull()
        ->and($breakdown->duration_seconds)->toBe(300)
        ->and($breakdown->requires_operator_reason)->toBeTrue();

    iotIngest($this, $this->gateway['id'], [iotSample(900, 'RUNNING_PRODUCTION')])->assertStatus(202);

    $closed = MachineStopEvent::query()->findOrFail($breakdown->id);
    expect($closed->ended_at)->not->toBeNull()->and($closed->duration_seconds)->toBe(600)->and($closed->is_micro_stop)->toBeFalse()->and($closed->requires_operator_reason)->toBeTrue();
});

test('a stop that is open when the first sample after a restart arrives is closed', function (): void {
    iotIngest($this, $this->gateway['id'], [iotSample(0, 'RUNNING_PRODUCTION'), iotSample(60, 'SETUP')])->assertStatus(202);

    // The machine state memory is lost (collector restart on a fresh gateway row): the open stop in the database still decides.
    IoTGateway::query()->whereKey($this->gateway['id'])->update(['last_machine_status' => null]);
    iotIngest($this, $this->gateway['id'], [iotSample(400, 'RUNNING_PRODUCTION')])->assertStatus(202);

    $stop = MachineStopEvent::query()->firstOrFail();
    expect($stop->ended_at)->not->toBeNull()->and($stop->duration_seconds)->toBe(340)->and($stop->stop_category->value)->toBe('SETUP');
});

test('a stop of one kind followed by a stop of another kind is two stop events', function (): void {
    iotIngest($this, $this->gateway['id'], [
        iotSample(0, 'RUNNING_PRODUCTION'), iotSample(60, 'SETUP'), iotSample(200, 'UNPLANNED_BREAKDOWN'), iotSample(260, 'RUNNING_PRODUCTION'),
    ])->assertStatus(202);

    $stops = MachineStopEvent::query()->orderBy('started_at')->get();
    expect($stops->pluck('stop_category')->map(static fn ($c) => $c->value)->all())->toBe(['SETUP', 'UNPLANNED_BREAKDOWN'])
        ->and($stops->pluck('duration_seconds')->all())->toBe([140, 60])
        ->and($stops->pluck('ended_at')->filter()->count())->toBe(2);
});

test('the operator assigns the reason of a prolonged stop with one call', function (): void {
    iotIngest($this, $this->gateway['id'], [iotSample(0, 'RUNNING_PRODUCTION'), iotSample(60, 'UNPLANNED_BREAKDOWN'), iotSample(400, 'UNPLANNED_BREAKDOWN')])->assertStatus(202);

    $waiting = $this->getJson(IOT_API.'/stop-events?requires_reason=1&open=1')->assertOk();
    expect($waiting->json('meta.total'))->toBe(1)->and($waiting->json('data.0.requires_operator_reason'))->toBeTrue();
    $id = (string) $waiting->json('data.0.id');

    $this->patchJson(IOT_API."/stop-events/{$id}/reason", ['operator_reason_code' => 'NOT_A_CODE'])->assertUnprocessable()->assertJsonValidationErrors(['operator_reason_code']);

    $this->patchJson(IOT_API."/stop-events/{$id}/reason", ['operator_reason_code' => 'MECHANICAL_FAILURE', 'operator_notes' => 'Spindle bearing'])
        ->assertOk()->assertJsonPath('data.operator_reason_code', 'MECHANICAL_FAILURE')->assertJsonPath('data.operator_notes', 'Spindle bearing')->assertJsonPath('data.requires_operator_reason', false);

    $this->getJson(IOT_API.'/stop-events?requires_reason=1')->assertOk()->assertJsonPath('meta.total', 0);

    // The reason given while the stop is open survives its closing.
    iotIngest($this, $this->gateway['id'], [iotSample(900, 'RUNNING_PRODUCTION')])->assertStatus(202);
    expect(MachineStopEvent::query()->findOrFail($id)->requires_operator_reason)->toBeFalse();
});

test('a planned maintenance stop needs no reason and refuses one', function (): void {
    iotIngest($this, $this->gateway['id'], [iotSample(0, 'RUNNING_PRODUCTION'), iotSample(60, 'PLANNED_MAINTENANCE'), iotSample(900, 'PLANNED_MAINTENANCE')])->assertStatus(202);

    $stop = MachineStopEvent::query()->firstOrFail();
    expect($stop->requires_operator_reason)->toBeFalse();

    $this->patchJson(IOT_API."/stop-events/{$stop->id}/reason", ['operator_reason_code' => 'CLEANING'])->assertUnprocessable()->assertJsonPath('code', 'stop_reason_not_allowed');
    $this->patchJson(IOT_API.'/stop-events/'.Str::uuid().'/reason', ['operator_reason_code' => 'CLEANING'])->assertNotFound();
});

test('the OEE snapshot integrates the time between samples and multiplies availability, performance and quality', function (): void {
    $samples = [];

    for ($i = 0; $i <= 10; $i++) {
        $good = min($i, 7) * 2;
        $scrap = ($i >= 3 ? 1 : 0) + ($i >= 5 ? 1 : 0);
        $samples[] = iotSample($i * 60, $i <= 7 ? 'RUNNING_PRODUCTION' : 'IDLE_STARVED', [
            'good_parts_counter' => $good, 'scrap_parts_counter' => $scrap, 'cumulative_energy_kwh' => round($i * 0.1, 4), 'instant_power_kw' => 6.0,
            'work_order_number' => $this->order['number'],
        ]);
    }

    iotIngest($this, $this->gateway['id'], $samples)->assertStatus(202)->assertJsonPath('data.accepted', 11);

    $snapshot = RealtimeOeeSnapshot::query()->where('gateway_id', $this->gateway['id'])->firstOrFail();
    expect($snapshot->planned_production_seconds)->toBe(600)
        ->and($snapshot->actual_run_seconds)->toBe(480)
        ->and($snapshot->downtime_seconds)->toBe(120)
        ->and($snapshot->good_parts_count)->toBe(14)
        ->and($snapshot->scrap_parts_count)->toBe(2)
        ->and((float) $snapshot->availability_pct)->toBe(80.0)
        ->and((float) $snapshot->performance_pct)->toBe(100.0)
        ->and((float) $snapshot->quality_pct)->toBe(87.5)
        ->and((float) $snapshot->total_oee_pct)->toBe(70.0)
        ->and((float) $snapshot->total_energy_kwh)->toBe(1.0)
        ->and((float) $snapshot->energy_kwh_per_produced_unit)->toBe(0.071429)
        ->and((float) $snapshot->allocated_energy_cost)->toBe(0.2)
        ->and($snapshot->work_order_id)->toBe($this->order['id']);

    // The snapshot of the day is refreshed in place, never duplicated.
    iotIngest($this, $this->gateway['id'], [iotSample(660, 'RUNNING_PRODUCTION', ['good_parts_counter' => 16, 'scrap_parts_counter' => 2, 'cumulative_energy_kwh' => 1.1])])->assertStatus(202);
    expect(RealtimeOeeSnapshot::query()->where('gateway_id', $this->gateway['id'])->count())->toBe(1);
});

test('a gap longer than the cap counts neither as run nor as downtime', function (): void {
    iotIngest($this, $this->gateway['id'], [
        iotSample(0, 'RUNNING_PRODUCTION'), iotSample(300, 'RUNNING_PRODUCTION'), iotSample(300 + 3600, 'RUNNING_PRODUCTION'), iotSample(300 + 3900, 'RUNNING_PRODUCTION'),
    ])->assertStatus(202);

    $snapshot = RealtimeOeeSnapshot::query()->firstOrFail();
    expect($snapshot->actual_run_seconds)->toBe(600)->and($snapshot->planned_production_seconds)->toBe(600)->and((float) $snapshot->availability_pct)->toBe(100.0);
});

test('an order that is not open receives no progress but the sample is still stored', function (): void {
    DB::table('mfg_production_orders')->where('id', $this->order['id'])->update(['status' => 'closed']);

    iotIngest($this, $this->gateway['id'], [
        iotSample(0, 'RUNNING_PRODUCTION', ['good_parts_counter' => 0, 'work_order_number' => $this->order['number']]),
        iotSample(60, 'RUNNING_PRODUCTION', ['good_parts_counter' => 5]),
    ])->assertStatus(202)->assertJsonPath('data.accepted', 2);

    expect((float) iotOrder($this->order['id'])->completed_quantity)->toBe(0.0)->and(MachineTelemetrySample::query()->count())->toBe(2);
});

test('the heartbeat marks the gateway online without telemetry', function (): void {
    $this->postJson(IOT_API.'/collector/heartbeat', ['gateway_code' => 'CNC-01'])->assertOk()->assertJsonPath('data.heartbeat_status', 'ONLINE')->assertJsonPath('data.gateway_id', $this->gateway['id']);
    $this->postJson(IOT_API.'/collector/heartbeat', [])->assertNotFound();

    expect(IoTGateway::query()->findOrFail($this->gateway['id'])->last_heartbeat_at)->not->toBeNull();
});

test('telemetry of another company gateway is refused', function (): void {
    mfgActAs($this, mfgUser($this, 'owner', $this->otherTenant), $this->otherTenant);

    iotIngest($this, $this->gateway['id'], [iotSample(0)])->assertNotFound();
    expect(MachineTelemetrySample::query()->withoutGlobalScopes()->count())->toBe(0);
});
