<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Illuminate\Testing\TestResponse;
use Modules\Manufacturing\Models\MfgProductionOrder;

require_once __DIR__.'/../Manufacturing/ManufacturingSupport.php';

const IOT_API = '/api/v1/iot';

/** Fixed day of the telemetry samples (the OEE of a machine is computed per calendar day). */
const IOT_DAY = '2026-12-01';

/**
 * Two companies with the manufacturing fixtures (owner, production manager, member and accountant), a pump product with BOM and routing and one
 * released production order of 10 pumps (`$test->order`).
 */
function iotSetUp(object $test): void
{
    mfgSetUp($test);
    $test->product = mfgProductSetUp($test);
    $test->order = iotReleasedOrder($test);
}

/**
 * A released production order of the pump product.
 *
 * @return array{id: string, number: string, op10: string, work_center_id: string}
 */
function iotReleasedOrder(object $test, string $quantity = '10'): array
{
    $orderId = (string) $test->postJson('/api/v1/manufacturing/production-orders', [
        'mfg_item_id' => $test->product['fg']->id,
        'target_quantity' => $quantity,
        'planned_start_date' => now()->toDateString(),
        'planned_end_date' => now()->addDays(5)->toDateString(),
    ])->assertCreated()->json('data.id');

    $released = $test->postJson("/api/v1/manufacturing/production-orders/{$orderId}/release")->assertOk();
    $operations = collect($released->json('data.operations'))->keyBy('sequence');

    return [
        'id' => $orderId,
        'number' => (string) $released->json('data.order_number'),
        'op10' => (string) $operations[10]['id'],
        'work_center_id' => (string) $test->product['wc']->id,
    ];
}

/**
 * Body of a gateway; OPC-UA by default, with credentials and a full node mapping.
 *
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function iotGatewayPayload(object $test, array $overrides = []): array
{
    return array_merge([
        'name' => 'Machining centre CNC-01',
        'code' => 'CNC-01',
        'work_center_id' => $test->order['work_center_id'],
        'protocol_type' => 'OPC_UA',
        'endpoint_url_or_topic' => 'opc.tcp://10.20.0.11:4840/cnc01?securityMode=Sign',
        'node_mappings' => [
            'machine_state_node' => 'ns=2;s=Machine.State', 'good_parts_counter_node' => 'ns=2;s=Counters.Good', 'scrap_counter_node' => 'ns=2;s=Counters.Scrap',
            'part_program_recipe_node' => 'ns=2;s=Program.Name', 'target_quantity_node' => 'ns=2;s=Program.Target', 'work_order_number_node' => 'ns=2;s=Order.Number',
            'active_power_kw_node' => 'ns=2;s=Power.Active', 'cumulative_energy_kwh_node' => 'ns=2;s=Energy.Total', 'alarm_code_node' => 'ns=2;s=Alarm.Code',
        ],
        'micro_stop_threshold_seconds' => 180,
        'nominal_cycle_time_seconds' => '30',
        'kwh_unit_cost_rate' => '0.20',
        'is_active' => true,
        'auth_config' => ['username' => 'edge-collector', 'secret' => 'plain-secret-value'],
    ], $overrides);
}

/**
 * Creates a gateway through the API and returns its resource.
 *
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function iotGateway(object $test, array $overrides = []): array
{
    return $test->postJson(IOT_API.'/gateways', iotGatewayPayload($test, $overrides))->assertCreated()->json('data');
}

/**
 * A telemetry sample `$seconds` after the start of the fixed test day.
 *
 * @param  array<string, mixed>  $fields
 * @return array<string, mixed>
 */
function iotSample(int $seconds, string $status = 'RUNNING_PRODUCTION', array $fields = []): array
{
    return array_merge([
        'recorded_at' => CarbonImmutable::parse(IOT_DAY.' 08:00:00+00:00')->addSeconds($seconds)->toIso8601String(),
        'machine_status' => $status,
    ], $fields);
}

/**
 * Posts a batch of samples of a gateway.
 *
 * @param  list<array<string, mixed>>  $samples
 */
function iotIngest(object $test, string $gatewayId, array $samples): TestResponse
{
    return $test->postJson(IOT_API.'/telemetry/ingest-batch', ['gateway_id' => $gatewayId, 'samples' => $samples]);
}

/**
 * Body of a recipe dispatch to the order of the test and its first phase.
 *
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function iotRecipe(object $test, array $overrides = []): array
{
    return array_merge([
        'work_order_id' => $test->order['id'], 'work_order_phase_id' => $test->order['op10'], 'part_program_code' => 'PRG-7', 'target_quantity' => 250,
        'recipe_parameters' => ['ns=2;s=Recipe.Feed' => 1200, 'coolant' => 'on'],
    ], $overrides);
}

function iotOrder(string $id): MfgProductionOrder
{
    return MfgProductionOrder::query()->findOrFail($id);
}
