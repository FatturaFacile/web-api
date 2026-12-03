<?php

declare(strict_types=1);

namespace Modules\Cmms\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Cmms\Models\CmmsSparePart;

/**
 * @mixin CmmsSparePart
 */
final class SparePartResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'asset_id' => $this->asset_id,
            'asset' => $this->whenLoaded('asset', fn (): ?array => $this->asset !== null ? ['id' => $this->asset->id, 'code' => $this->asset->code, 'name' => $this->asset->name] : null),
            'product_id' => $this->product_id,
            'product' => $this->whenLoaded('product', fn (): ?array => $this->product !== null ? ['id' => $this->product->id, 'sku' => $this->product->sku, 'name' => $this->product->name] : null),
            'warehouse_id' => $this->warehouse_id,
            'supplier_id' => $this->supplier_id,
            'is_critical' => $this->is_critical,
            'recommended_quantity' => $this->recommended_quantity,
            'lead_time_days' => $this->lead_time_days,
            'reorder_point' => $this->reorder_point,
            'min_stock' => $this->min_stock,
            'safety_stock' => $this->safety_stock,
            'reorder_quantity' => $this->reorder_quantity,
            'on_hand' => $this->getAttribute('on_hand'),
            'health' => $this->getAttribute('health'),
        ];
    }
}
