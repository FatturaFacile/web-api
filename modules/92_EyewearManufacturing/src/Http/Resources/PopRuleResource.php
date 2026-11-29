<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\EyewearManufacturing\Models\PopDisplayRule;

/**
 * @mixin PopDisplayRule
 */
final class PopRuleResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'code' => $this->code,
            'display_type' => $this->display_type->value,
            'min_quantity' => $this->min_quantity,
            'min_amount' => $this->min_amount,
            'min_distinct_models' => $this->min_distinct_models,
            'free_units' => $this->free_units,
            'product_id' => $this->product_id,
            'is_active' => $this->is_active,
            'is_global' => $this->tenant_id === null,
        ];
    }
}
