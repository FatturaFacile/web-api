<?php

declare(strict_types=1);

use Modules\Manufacturing\Models\MfgItem;
use Modules\Manufacturing\Models\MfgWorkCenter;

require_once __DIR__.'/../Manufacturing/ManufacturingSupport.php';

const MFC_API = '/api/v1/manufacturing/costing';

/**
 * Payload of a rollup version of the current year.
 *
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function mfcRollupPayload(array $overrides = []): array
{
    return array_merge([
        'code' => 'STD-'.now()->year,
        'name' => 'Standard '.now()->year,
        'fiscal_year' => (int) now()->year,
        'effective_from' => now()->startOfYear()->toDateString(),
        'effective_to' => now()->endOfYear()->toDateString(),
        'valuation_standard' => 'swiss_co_fer17',
    ], $overrides);
}

/**
 * Creates a simulated version through the API and returns its id.
 *
 * @param  array<string, mixed>  $overrides
 */
function mfcRollup(object $test, array $overrides = []): string
{
    return (string) $test->postJson(MFC_API.'/rollup-versions', mfcRollupPayload($overrides))->assertCreated()->json('data.id');
}

/**
 * A released production order of the finished good of the product fixture.
 *
 * @return array{id: string, steel_line: string, seal_line: string, op10: string, op20: string}
 */
function mfcReleasedOrder(object $test, string $quantity = '10'): array
{
    $orderId = (string) $test->postJson('/api/v1/manufacturing/production-orders', [
        'mfg_item_id' => $test->product['fg']->id,
        'target_quantity' => $quantity,
        'planned_start_date' => now()->toDateString(),
        'planned_end_date' => now()->addDays(5)->toDateString(),
    ])->assertCreated()->json('data.id');

    $released = $test->postJson("/api/v1/manufacturing/production-orders/{$orderId}/release")->assertOk();
    $lines = collect($released->json('data.lines'))->keyBy('mfg_item_id');
    $operations = collect($released->json('data.operations'))->keyBy('sequence');

    return [
        'id' => $orderId,
        'steel_line' => (string) $lines[$test->product['steel']->id]['id'],
        'seal_line' => (string) $lines[$test->product['seal']->id]['id'],
        'op10' => (string) $operations[10]['id'],
        'op20' => (string) $operations[20]['id'],
    ];
}

/**
 * Runs the order of the Mod 064 costing scenario: 21 steel issued (one over), both operations confirmed, the whole quantity received, the order
 * completed. Actual: material 230, labor 126, overhead 63 against the standard 220 / 120 / 60.
 *
 * @return array{id: string, steel_line: string, seal_line: string, op10: string, op20: string}
 */
function mfcCompletedOrder(object $test): array
{
    $order = mfcReleasedOrder($test);
    $id = $order['id'];

    $test->postJson("/api/v1/manufacturing/production-orders/{$id}/issues", ['allow_over_issue' => true, 'lines' => [['line_id' => $order['steel_line'], 'quantity' => '21']]])->assertCreated();
    $test->postJson("/api/v1/manufacturing/production-orders/{$id}/operations/{$order['op10']}/confirmations", ['setup_minutes' => '30', 'run_minutes' => '66', 'good_quantity' => '10', 'is_final' => true])->assertCreated();
    $test->postJson("/api/v1/manufacturing/production-orders/{$id}/operations/{$order['op20']}/confirmations", ['run_minutes' => '30', 'good_quantity' => '10', 'is_final' => true])->assertCreated();
    $test->postJson("/api/v1/manufacturing/production-orders/{$id}/receipts", ['quantity' => '10'])->assertCreated();
    $test->postJson("/api/v1/manufacturing/production-orders/{$id}/complete")->assertOk();

    return $order;
}

/**
 * Gives the work center machine hour rates (setup and run) so that confirmations carry machine cost.
 */
function mfcMachineRates(MfgWorkCenter $center, string $setupRate, string $runRate): void
{
    $center->forceFill(['hourly_setup_cost_rate' => $setupRate, 'hourly_machine_run_cost_rate' => $runRate])->save();
}

/**
 * A second manufactured item (a stocked sub-assembly) made of steel, for the multi-level tests.
 *
 * @return array{item: MfgItem, bom_id: string}
 */
function mfcSubassembly(object $test, string $code, string $steelPerUnit): array
{
    $sub = mfgItem($test, $code, 'subassembly');
    $bomId = (string) $test->postJson('/api/v1/manufacturing/boms', [
        'mfg_item_id' => $sub->id,
        'name' => $code.' BOM',
        'components' => [['component_item_id' => $test->product['steel']->id, 'quantity_per' => $steelPerUnit]],
    ])->assertCreated()->json('data.id');
    $test->postJson("/api/v1/manufacturing/boms/{$bomId}/activate")->assertOk();

    return ['item' => $sub, 'bom_id' => $bomId];
}
