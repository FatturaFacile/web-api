<?php

declare(strict_types=1);

use App\Models\SalesOrder;

require_once __DIR__.'/../Inventory/Wms/wms_fixtures.php';

/**
 * A wave over the given orders, generated and returned as the API answers.
 *
 * @param  list<SalesOrder>  $orders
 * @param  array<string, mixed>  $extra
 * @return array<string, mixed>
 */
function pkWave(array $orders, string $strategy = 'wave', array $extra = []): array
{
    return test()->postJson('/api/v1/wms/picking/waves', [
        'warehouse_id' => test()->warehouse->id,
        'strategy' => $strategy,
        'staging_bin_id' => test()->staging->id,
        'sales_order_ids' => array_map(static fn (SalesOrder $order): string => (string) $order->id, $orders),
        ...$extra,
    ])->assertCreated()->json('data');
}

/**
 * @param  array<string, mixed>  $wave
 * @return list<array<string, mixed>>
 */
function pkLines(array $wave): array
{
    return collect($wave['tasks'])->flatMap(static fn (array $task): array => $task['lines'])->values()->all();
}
