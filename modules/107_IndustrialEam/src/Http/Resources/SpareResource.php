<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;

/**
 * A critical spare part row (configuration plus stock status), built by SpareService.
 *
 * @property array<string, mixed> $resource
 */
final class SpareResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $row = (array) $this->resource;

        return [
            'id' => $row['id'],
            'asset_id' => $row['asset_id'],
            'asset_code' => $row['asset_code'],
            'asset_name' => $row['asset_name'],
            'warehouse_item_id' => $row['warehouse_item_id'],
            'item_name' => $row['item_name'],
            'sku' => $row['sku'],
            'min_stock_threshold' => $row['min_stock_threshold'],
            'reorder_qty' => $row['reorder_qty'],
            'lead_time_days' => $row['lead_time_days'],
            'is_critical_spare' => $row['is_critical_spare'],
            'on_hand' => $row['on_hand'],
            'reserved_qty' => $row['reserved_qty'],
            'available_qty' => $row['available_qty'],
            'health' => $row['health'],
            'reorder_status' => $row['reorder_status'],
        ];
    }
}
