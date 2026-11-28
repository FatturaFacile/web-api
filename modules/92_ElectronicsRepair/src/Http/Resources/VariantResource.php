<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ElectronicsRepair\Models\PartVariant;

/**
 * A spare part variant with its drawer stock and prices.
 *
 * @mixin PartVariant
 */
final class VariantResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'product_id' => $this->product_id,
            'sku' => $this->sku,
            'barcode' => $this->barcode,
            'part_name' => $this->part_name,
            'brand' => $this->brand,
            'device_model' => $this->device_model,
            'quality_tier' => $this->quality_tier->value,
            'drawer_bin' => $this->drawer_bin,
            'stock_quantity' => $this->stock_quantity,
            'reorder_level' => $this->reorder_level,
            'low_stock' => $this->isLowStock(),
            'retail_price' => $this->retail_price,
            'b2b_price' => $this->b2b_price,
            'unit_cost' => $this->unit_cost,
            'supplier_warranty_months' => $this->supplier_warranty_months,
            'supplier_name' => $this->supplier_name,
            'is_active' => $this->is_active,
        ];
    }
}
