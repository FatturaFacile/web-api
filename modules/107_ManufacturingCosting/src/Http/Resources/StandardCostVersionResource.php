<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ManufacturingCosting\Models\StandardCostRollupVersion;

/**
 * @mixin StandardCostRollupVersion
 */
final class StandardCostVersionResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'code' => $this->code,
            'name' => $this->name,
            'fiscal_year' => (int) $this->fiscal_year,
            'effective_from' => $this->effective_from->toDateString(),
            'effective_to' => $this->effective_to?->toDateString(),
            'status' => $this->status->value,
            'valuation_standard' => $this->valuation_standard->value,
            'currency_code' => $this->currency_code,
            'notes' => $this->notes,
            'root_item_ids' => $this->root_item_ids ?? [],
            'items_count' => (int) $this->items_count,
            'nodes_count' => (int) $this->nodes_count,
            'total_standard_value' => (float) $this->total_standard_value,
            'calculated_at' => $this->calculated_at?->toIso8601String(),
            'frozen_at' => $this->frozen_at?->toIso8601String(),
            'frozen_by' => $this->frozen_by,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
