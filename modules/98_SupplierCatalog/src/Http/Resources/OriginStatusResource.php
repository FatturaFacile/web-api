<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SupplierCatalog\Models\SupplierOriginStatus;

/**
 * @mixin SupplierOriginStatus
 */
final class OriginStatusResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'supplier_id' => $this->supplier_id,
            'item_id' => $this->item_id,
            'origin_country' => $this->origin_country,
            'preferential_status' => $this->preferential_status->value,
            'agreement_code' => $this->agreement_code,
            'hs_code' => $this->hs_code,
            'duty_rate_percent' => $this->duty_rate_percent,
            'preferential_duty_rate_percent' => $this->preferential_duty_rate_percent,
            'valid_from' => $this->valid_from?->toDateString(),
            'valid_until' => $this->valid_until?->toDateString(),
            'notes' => $this->notes,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
