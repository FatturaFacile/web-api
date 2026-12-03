<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Infrastructure\Adapters;

use Illuminate\Support\Facades\DB;
use Modules\MasterProductionSchedule\Domain\Contracts\StockPositionPort;

/**
 * Free stock (on hand minus reserved) of the stock item behind a manufacturing item, summed over the bins of one warehouse
 * (bin, rack, aisle and zone lead to the warehouse) or over every warehouse.
 */
final class InventoryStockAdapter implements StockPositionPort
{
    public function onHand(string $tenantId, string $mfgItemId, ?string $warehouseId): float
    {
        $stockItemId = DB::table('mfg_items')->where('tenant_id', $tenantId)->where('id', $mfgItemId)->value('stock_item_id');
        if ($stockItemId === null) {
            return 0.0;
        }

        $query = DB::table('stock_quants as q')->where('q.tenant_id', $tenantId)->where('q.stock_item_id', $stockItemId);
        if ($warehouseId !== null) {
            $query->join('warehouse_bins as b', 'b.id', '=', 'q.warehouse_bin_id')
                ->join('warehouse_racks as r', 'r.id', '=', 'b.warehouse_rack_id')
                ->join('warehouse_aisles as a', 'a.id', '=', 'r.warehouse_aisle_id')
                ->join('warehouse_zones as z', 'z.id', '=', 'a.warehouse_zone_id')
                ->where('z.warehouse_id', $warehouseId);
        }

        $totals = $query->selectRaw('COALESCE(SUM(q.quantity_on_hand), 0) AS on_hand, COALESCE(SUM(q.quantity_reserved), 0) AS reserved')->first();

        return $totals === null ? 0.0 : round(max(0.0, (float) $totals->on_hand - (float) $totals->reserved), 4);
    }
}
