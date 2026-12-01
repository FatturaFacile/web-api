<?php

declare(strict_types=1);

use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\StockLot;
use Modules\Inventory\Models\WarehouseBin;

require_once __DIR__.'/../../Logistics/fixtures.php';
require_once __DIR__.'/../../Inventory/Wms/wms_fixtures.php';

/** GTIN-14 of the test item, the way a GS1-128 label carries it. */
const SCAN_GTIN14 = '09506000134352';

/** The same GTIN as stored on the item (EAN-13). */
const SCAN_GTIN13 = '9506000134352';

/**
 * Signs in an admin of a fresh company with a warehouse (`$this->tenant`, `$this->user`, `$this->warehouse`).
 */
function scanningSetUp(): void
{
    test()->tenant = logisticsTenant();
    test()->user = logisticsUser(test()->tenant);
    test()->warehouse = logisticsWarehouse();
}

/**
 * An item with the test GTIN.
 *
 * @param  array<string, mixed>  $attributes
 */
function scanningItem(string $tracking = 'lot', array $attributes = []): StockItem
{
    return logisticsItem(['tracking_type' => $tracking, 'barcode_ean13' => SCAN_GTIN13, ...$attributes]);
}

/**
 * The GS1 element string a label of the item and lot would carry.
 */
function scanningLabel(string $lot, ?string $expiry = null, ?string $extra = null): string
{
    return '(01)'.SCAN_GTIN14.'(10)'.$lot.($expiry !== null ? '(17)'.$expiry : '').($extra ?? '');
}

/**
 * A pick list of one line for the item in the bin, created through the API; returns the line id.
 */
function scanningPickLine(WarehouseBin $bin, StockItem $item, string $quantity, ?StockLot $lot = null, bool $stock = true): string
{
    if ($stock) {
        logisticsQuant($bin, $item, $quantity, $lot);
    }

    return (string) test()->postJson('/api/v1/inventory/pick-lists', [
        'warehouse_id' => test()->warehouse->id,
        'items' => [['stock_item_id' => $item->id, 'quantity' => $quantity]],
    ])->assertSuccessful()->json('lines.0.id');
}

/**
 * A pick commit as a terminal sends it.
 *
 * @param  array<string, mixed>  $extra
 * @return array<string, mixed>
 */
function scanningPickCommit(string $lineId, WarehouseBin $bin, string $scan, string $quantity, string $eventId, array $extra = []): array
{
    return [
        'scan' => $scan,
        'quantity' => $quantity,
        'device_uid' => 'TERM-01',
        'client_event_uuid' => $eventId,
        'context' => ['pick_line_id' => $lineId, 'bin_code' => $bin->barcode, ...$extra],
    ];
}
