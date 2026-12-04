<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;

require_once __DIR__.'/IotSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    iotSetUp($this);
    $this->gateway = iotGateway($this);
});

/**
 * Sample of the previous day to build the ex-ante baseline.
 *
 * @param  array<string, mixed>  $fields
 * @return array<string, mixed>
 */
function iotEarlierSample(int $seconds, array $fields = []): array
{
    return [
        'recorded_at' => CarbonImmutable::parse('2026-11-30 10:00:00+00:00')->addSeconds($seconds)->toIso8601String(),
        'machine_status' => 'RUNNING_PRODUCTION',
    ] + $fields;
}

const IOT_RANGE = 'from=2026-12-01&to=2026-12-02';

test('the Andon board shows the live status, the OEE, the work order and the stop that waits for a reason', function (): void {
    $press = iotGateway($this, [
        'code' => 'PRESS-02', 'name' => 'Press 02', 'protocol_type' => 'MQTT_SPARKPLUG_B', 'endpoint_url_or_topic' => 'mqtts://broker:8883/spBv1.0/Plant1/NDATA/Press02',
        'node_mappings' => ['machine_state_node' => 'Press/State', 'good_parts_counter_node' => 'Press/Good'],
    ]);
    iotGateway($this, ['code' => 'IDLE-05', 'name' => 'Never connected']);

    $samples = [];

    for ($i = 0; $i <= 10; $i++) {
        $samples[] = iotSample($i * 60, $i <= 7 ? 'RUNNING_PRODUCTION' : 'UNPLANNED_BREAKDOWN', [
            'good_parts_counter' => min($i, 7) * 2, 'scrap_parts_counter' => ($i >= 3 ? 1 : 0) + ($i >= 5 ? 1 : 0), 'cumulative_energy_kwh' => round($i * 0.1, 4),
            'instant_power_kw' => 12.5, 'work_order_number' => $this->order['number'], 'part_program_code' => 'PRG-7', 'alarm_code' => $i >= 8 ? 'E-4021' : null,
        ]);
    }

    iotIngest($this, $this->gateway['id'], $samples)->assertStatus(202);
    iotIngest($this, $press['id'], [iotSample(0, 'SETUP')])->assertStatus(202);

    $board = $this->getJson(IOT_API.'/andon-board')->assertOk()->json('data');
    $machines = collect($board['machines'])->keyBy('gateway_code');

    expect($board['summary']['total'])->toBe(3)
        ->and($board['summary']['UNPLANNED_BREAKDOWN'])->toBe(1)
        ->and($board['summary']['SETUP'])->toBe(1)
        ->and($board['summary']['OFFLINE'])->toBe(1)
        ->and($board['summary']['RUNNING_PRODUCTION'])->toBe(0)
        ->and(array_keys($machines->all()))->toEqualCanonicalizing(['CNC-01', 'PRESS-02', 'IDLE-05']);

    $cnc = $machines['CNC-01'];
    expect($cnc['display_status'])->toBe('UNPLANNED_BREAKDOWN')
        ->and($cnc['work_order']['order_number'])->toBe($this->order['number'])
        ->and($cnc['part_program_code'])->toBe('PRG-7')
        ->and($cnc['good_parts'])->toBe(14)
        ->and($cnc['scrap_parts'])->toBe(2)
        ->and((float) $cnc['instant_power_kw'])->toBe(12.5)
        ->and($cnc['alarm_code'])->toBe('E-4021')
        ->and((float) $cnc['oee']['availability'])->toBe(80.0)
        ->and((float) $cnc['oee']['performance'])->toBe(100.0)
        ->and((float) $cnc['oee']['quality'])->toBe(87.5)
        ->and((float) $cnc['oee']['total'])->toBe(70.0)
        ->and($cnc['open_stop']['stop_category'])->toBe('UNPLANNED_BREAKDOWN')
        ->and($cnc['open_stop']['requires_operator_reason'])->toBeFalse();

    // The breakdown has lasted 3 minutes at the last sample, so the operator is asked from the next one on.
    iotIngest($this, $this->gateway['id'], [iotSample(11 * 60, 'UNPLANNED_BREAKDOWN', ['alarm_code' => 'E-4021'])])->assertStatus(202);
    $again = $this->getJson(IOT_API.'/andon-board')->assertOk()->json('data');
    expect($again['summary']['awaiting_reason'])->toBe(1);

    $offline = $machines['IDLE-05'];
    expect($offline['display_status'])->toBe('OFFLINE')->and($offline['open_stop'])->toBeNull()->and($offline['oee']['total'])->toBe(0.0)->and($offline['work_order'])->toBeNull();
});

test('the downtime Pareto ranks the causes and separates micro-stops from prolonged stops', function (): void {
    iotIngest($this, $this->gateway['id'], [
        iotSample(0), iotSample(60, 'IDLE_STARVED'), iotSample(120), iotSample(300, 'UNPLANNED_BREAKDOWN'), iotSample(900), iotSample(1000, 'SETUP'), iotSample(1500),
        iotSample(1600, 'PLANNED_MAINTENANCE'), iotSample(2000), iotSample(2100),
    ])->assertStatus(202);

    $pareto = $this->getJson(IOT_API.'/analytics/downtime-pareto?'.IOT_RANGE)->assertOk()->json('data');

    // Breakdown 600 s, setup 500 s, idle 60 s (micro); planned maintenance is not downtime.
    expect($pareto['total_seconds'])->toBe(1160)
        ->and(array_column($pareto['items'], 'category'))->toBe(['UNPLANNED_BREAKDOWN', 'SETUP', 'IDLE_STARVED'])
        ->and(array_column($pareto['items'], 'seconds'))->toBe([600, 500, 60])
        ->and(array_column($pareto['items'], 'count'))->toBe([1, 1, 1])
        ->and($pareto['items'][0]['pct'])->toBe(51.72)
        ->and($pareto['items'][2]['cumulative_pct'])->toBe(100.0)
        ->and($pareto['micro_stop'])->toBe(['count' => 1, 'seconds' => 60])
        ->and($pareto['prolonged'])->toBe(['count' => 2, 'seconds' => 1100]);

    $empty = $this->getJson(IOT_API.'/analytics/downtime-pareto?from=2026-01-01&to=2026-01-02')->assertOk()->json('data');
    expect($empty['total_seconds'])->toBe(0)->and($empty['items'])->toBe([]);

    $this->getJson(IOT_API.'/analytics/downtime-pareto?from=2026-12-05&to=2026-12-01')->assertUnprocessable()->assertJsonValidationErrors(['to']);
});

test('the Pareto can be filtered by work centre', function (): void {
    iotIngest($this, $this->gateway['id'], [iotSample(0), iotSample(60, 'SETUP'), iotSample(400)])->assertStatus(202);

    $this->getJson(IOT_API.'/analytics/downtime-pareto?'.IOT_RANGE.'&work_center_id='.$this->order['work_center_id'])->assertOk()->assertJsonPath('data.total_seconds', 340);
    $this->getJson(IOT_API.'/analytics/downtime-pareto?'.IOT_RANGE.'&work_center_id='.Str::uuid())->assertOk()->assertJsonPath('data.total_seconds', 0);
});

test('the energy dashboard allocates consumption and cost per work order and compares ex-ante with ex-post', function (): void {
    // Previous day: 100 parts for 50 kWh (0.5 kWh per unit). Reporting days: 100 parts for 40 kWh (0.4 kWh per unit).
    iotIngest($this, $this->gateway['id'], [
        iotEarlierSample(0, ['good_parts_counter' => 0, 'cumulative_energy_kwh' => 0, 'instant_power_kw' => 10]),
        iotEarlierSample(3600, ['good_parts_counter' => 100, 'cumulative_energy_kwh' => 50, 'instant_power_kw' => 10]),
    ])->assertStatus(202);
    iotIngest($this, $this->gateway['id'], [
        iotSample(0, 'RUNNING_PRODUCTION', ['good_parts_counter' => 100, 'cumulative_energy_kwh' => 50, 'instant_power_kw' => 20, 'work_order_number' => $this->order['number']]),
        iotSample(1800, 'RUNNING_PRODUCTION', ['good_parts_counter' => 200, 'cumulative_energy_kwh' => 90, 'instant_power_kw' => 30]),
    ])->assertStatus(202);

    $energy = $this->getJson(IOT_API.'/analytics/energy-consumption?'.IOT_RANGE)->assertOk()->json('data');

    expect($energy['totals']['kwh'])->toBe(40.0)
        ->and($energy['totals']['energy_cost'])->toBe(8.0)
        ->and($energy['totals']['good_parts'])->toBe(100)
        ->and($energy['totals']['kwh_per_unit'])->toBe(0.4)
        ->and($energy['totals']['avg_kw'])->toBe(25.0)
        ->and($energy['totals']['peak_kw'])->toBe(30.0)
        ->and($energy['work_orders'])->toHaveCount(1)
        ->and($energy['work_orders'][0]['order_number'])->toBe($this->order['number'])
        ->and($energy['work_orders'][0]['kwh'])->toBe(40.0)
        ->and($energy['work_orders'][0]['energy_cost'])->toBe(8.0)
        ->and($energy['work_orders'][0]['kwh_per_unit'])->toBe(0.4)
        ->and($energy['load_trend'])->not->toBeEmpty()
        ->and($energy['baseline']['ex_ante_kwh_per_unit'])->toBe(0.5)
        ->and($energy['baseline']['ex_post_kwh_per_unit'])->toBe(0.4)
        ->and($energy['baseline']['reduction_pct'])->toBe(20.0);

    $filtered = $this->getJson(IOT_API.'/analytics/energy-consumption?'.IOT_RANGE.'&work_order_id='.$this->order['id'])->assertOk()->json('data');
    expect($filtered['totals']['kwh'])->toBe(40.0);

    $none = $this->getJson(IOT_API.'/analytics/energy-consumption?'.IOT_RANGE.'&work_order_id='.Str::uuid())->assertOk()->json('data');
    expect($none['totals']['kwh'])->toBe(0.0)->and($none['work_orders'])->toBe([])->and($none['load_trend'])->toBe([]);
});

test('the Italian report proves the bidirectional interconnection and the energy reduction for Transizione 5.0', function (): void {
    $this->postJson(IOT_API."/gateways/{$this->gateway['id']}/dispatch-recipe", iotRecipe($this))->assertCreated();

    iotIngest($this, $this->gateway['id'], [
        ['recorded_at' => now()->addMinute()->toIso8601String(), 'machine_status' => 'RUNNING_PRODUCTION', 'good_parts_counter' => 0, 'cumulative_energy_kwh' => 0, 'work_order_number' => $this->order['number']],
        ['recorded_at' => now()->addMinutes(10)->toIso8601String(), 'machine_status' => 'RUNNING_PRODUCTION', 'good_parts_counter' => 100, 'cumulative_energy_kwh' => 40],
    ])->assertStatus(202);

    $report = $this->getJson(IOT_API.'/compliance/report?from='.now()->subDay()->toDateString().'&to='.now()->addDay()->toDateString())->assertOk()->json('data');

    expect($report['profile'])->toBe('IT')
        ->and($report['country'])->toBe('IT')
        ->and(array_keys($report['summary']))->toBe([
            'interconnection_pairs_count', 'baseline_kwh_per_unit', 'current_kwh_per_unit', 'energy_reduction_pct', 'tax_credit_bracket_pct', 'total_kwh', 'downlink_count', 'uplink_count',
        ])
        ->and($report['summary']['interconnection_pairs_count'])->toBe(1)
        ->and($report['summary']['downlink_count'])->toBe(1)
        ->and($report['summary']['uplink_count'])->toBe(2)
        ->and($report['summary']['total_kwh'])->toBe(40.0)
        ->and($report['sections']['interconnection_proof'])->toHaveCount(1)
        ->and($report['sections']['interconnection_proof'][0]['part_program_code'])->toBe('PRG-7')
        ->and($report['sections']['interconnection_proof'][0]['protocol'])->toBe('OPC_UA')
        ->and($report['sections']['interconnection_proof'][0]['latency_seconds'])->toBeGreaterThanOrEqual(0)
        ->and($report['sections']['legal_basis']['allegato_a'])->toContain('232/2016')
        ->and($report['sections']['gateways'][0]['code'])->toBe('CNC-01')
        ->and($report['sections']['energy_baseline'])->toHaveKeys(['ex_ante_kwh_per_unit', 'ex_post_kwh_per_unit', 'reduction_pct']);
});

test('the report is exported as CSV and PDF', function (): void {
    iotIngest($this, $this->gateway['id'], [iotSample(0, 'RUNNING_PRODUCTION', ['good_parts_counter' => 0]), iotSample(60, 'RUNNING_PRODUCTION', ['good_parts_counter' => 10])])->assertStatus(202);

    $csv = $this->get(IOT_API.'/compliance/report?'.IOT_RANGE.'&format=csv', ['Accept' => 'text/csv'])->assertOk();
    expect($csv->headers->get('Content-Type'))->toContain('text/csv')
        ->and($csv->headers->get('Content-Disposition'))->toContain('attachment')->toContain('.csv')
        ->and($csv->getContent())->toContain('section,key,value')->toContain('meta,profile,IT')->toContain('summary,uplink_count,2');

    $pdf = $this->get(IOT_API.'/compliance/report?'.IOT_RANGE.'&format=pdf', ['Accept' => 'application/pdf'])->assertOk();
    expect($pdf->headers->get('Content-Type'))->toContain('application/pdf')->and(substr((string) $pdf->getContent(), 0, 4))->toBe('%PDF');

    $this->getJson(IOT_API.'/compliance/report?'.IOT_RANGE.'&format=xml')->assertUnprocessable()->assertJsonValidationErrors(['format']);
});

test('a Swiss company gets the EnAW efficiency and IEC 62443 security report', function (): void {
    $this->tenant->update(['country' => 'CH']);
    iotGateway($this, [
        'code' => 'CLEARTEXT', 'protocol_type' => 'MTCONNECT', 'endpoint_url_or_topic' => 'http://agent.local:5000',
        'node_mappings' => ['machine_state_node' => 'execution', 'good_parts_counter_node' => 'part_count'], 'auth_config' => null,
    ]);

    $this->postJson(IOT_API."/gateways/{$this->gateway['id']}/dispatch-recipe", iotRecipe($this))->assertCreated();
    iotIngest($this, $this->gateway['id'], [
        iotSample(0, 'RUNNING_PRODUCTION', ['good_parts_counter' => 0, 'cumulative_energy_kwh' => 0]),
        iotSample(3600, 'RUNNING_PRODUCTION', ['good_parts_counter' => 100, 'cumulative_energy_kwh' => 40]),
    ])->assertStatus(202);

    expect($this->getJson(IOT_API.'/dictionary')->assertOk()->json('data.compliance_profile'))->toBe('CH');

    $report = $this->getJson(IOT_API.'/compliance/report?from=2026-12-01&to='.CarbonImmutable::now()->addDay()->toDateString())->assertOk()->json('data');

    expect($report['profile'])->toBe('CH')
        ->and($report['country'])->toBe('CH')
        ->and(array_keys($report['summary']))->toBe(['kwh_per_unit', 'kwh_per_shift_avg', 'target_kwh_per_unit', 'target_attained', 'iec62443_gateways_total', 'iec62443_gateways_encrypted', 'command_audit_entries'])
        ->and($report['summary']['kwh_per_unit'])->toBe(0.4)
        ->and($report['summary']['kwh_per_shift_avg'])->toBe(40.0)
        ->and($report['summary']['iec62443_gateways_total'])->toBe(2)
        ->and($report['summary']['iec62443_gateways_encrypted'])->toBe(1)
        ->and($report['summary']['command_audit_entries'])->toBe(1)
        ->and($report['summary']['target_attained'])->toBeBool()
        ->and($report['sections']['iec62443_gateways'])->toHaveCount(2)
        ->and($report['sections']['command_audit'][0]['dispatched_by_user_id'])->toBe((string) $this->owner->id);
});

test('the Swiss target is attained when the energy per unit is below the agreed reduction of the baseline', function (): void {
    $this->tenant->update(['country' => 'CH']);

    iotIngest($this, $this->gateway['id'], [
        iotEarlierSample(0, ['good_parts_counter' => 0, 'cumulative_energy_kwh' => 0]),
        iotEarlierSample(3600, ['good_parts_counter' => 100, 'cumulative_energy_kwh' => 50]),
    ])->assertStatus(202);
    iotIngest($this, $this->gateway['id'], [
        iotSample(0, 'RUNNING_PRODUCTION', ['good_parts_counter' => 100, 'cumulative_energy_kwh' => 50]),
        iotSample(1800, 'RUNNING_PRODUCTION', ['good_parts_counter' => 200, 'cumulative_energy_kwh' => 90]),
    ])->assertStatus(202);

    $summary = $this->getJson(IOT_API.'/compliance/report?'.IOT_RANGE)->assertOk()->json('data.summary');

    // Baseline 0.5 kWh per unit, default agreement 2 %: target 0.49; measured 0.4.
    expect($summary['target_kwh_per_unit'])->toBe(0.49)->and($summary['kwh_per_unit'])->toBe(0.4)->and($summary['target_attained'])->toBeTrue();
});

test('the transition 5.0 bracket of the Italian report follows the measured reduction', function (): void {
    iotIngest($this, $this->gateway['id'], [
        iotEarlierSample(0, ['good_parts_counter' => 0, 'cumulative_energy_kwh' => 0]),
        iotEarlierSample(3600, ['good_parts_counter' => 100, 'cumulative_energy_kwh' => 50]),
    ])->assertStatus(202);
    iotIngest($this, $this->gateway['id'], [
        iotSample(0, 'RUNNING_PRODUCTION', ['good_parts_counter' => 100, 'cumulative_energy_kwh' => 50]),
        iotSample(1800, 'RUNNING_PRODUCTION', ['good_parts_counter' => 200, 'cumulative_energy_kwh' => 90]),
    ])->assertStatus(202);

    $summary = $this->getJson(IOT_API.'/compliance/report?'.IOT_RANGE)->assertOk()->json('data.summary');

    expect($summary['energy_reduction_pct'])->toBe(20.0)->and($summary['tax_credit_bracket_pct'])->toBe(45);
});
