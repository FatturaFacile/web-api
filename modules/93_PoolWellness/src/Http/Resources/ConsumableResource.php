<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PoolWellness\Models\ServiceVisitConsumable;

/**
 * @mixin ServiceVisitConsumable
 */
final class ConsumableResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'description' => $this->description,
            'chemical_code' => $this->chemical_code?->value,
            'product_id' => $this->product_id,
            'quantity' => (float) $this->quantity,
            'unit' => $this->unit,
            'unit_price' => (float) $this->unit_price,
            'total_net' => (float) $this->total_net,
            'from_van_stock' => $this->from_van_stock,
            'billing_status' => $this->billing_status->value,
        ];
    }
}
