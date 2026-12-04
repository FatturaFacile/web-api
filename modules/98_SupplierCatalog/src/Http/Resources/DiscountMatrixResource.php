<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SupplierCatalog\Models\DiscountMatrix;

/**
 * @mixin DiscountMatrix
 */
final class DiscountMatrixResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'supplier_id' => $this->supplier_id,
            'rule_type' => $this->rule_type->value,
            'code' => $this->code,
            'description' => $this->description,
            'discount_1' => $this->discount_1,
            'discount_2' => $this->discount_2,
            'discount_3' => $this->discount_3,
            'net_override_price' => $this->net_override_price,
            'multiplier_override' => $this->multiplier_override,
            'valid_from' => $this->valid_from?->toDateString(),
            'valid_until' => $this->valid_until?->toDateString(),
            'source' => $this->source,
            'is_active' => $this->is_active,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
