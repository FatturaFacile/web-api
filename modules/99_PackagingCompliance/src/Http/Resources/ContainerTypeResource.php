<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PackagingCompliance\Models\ReturnableContainerType;

/**
 * @mixin ReturnableContainerType
 */
final class ContainerTypeResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'code' => $this->code,
            'container_type' => $this->container_type,
            'name' => $this->name,
            'product_id' => $this->product_id,
            'product_name' => $this->relationLoaded('product') ? $this->product?->name : null,
            'deposit_unit_value' => (float) $this->deposit_unit_value,
            'currency' => $this->currency,
            'max_return_days' => $this->max_return_days,
            'is_active' => $this->is_active,
        ];
    }
}
