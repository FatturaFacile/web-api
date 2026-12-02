<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\IndustrialCostAccounting\Models\CostCenterDriverMatrix;

/**
 * @mixin CostCenterDriverMatrix
 */
final class DriverMatrixResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'period_year' => (int) $this->period_year,
            'period_month' => (int) $this->period_month,
            'source_cost_center_id' => $this->source_cost_center_id,
            'target_cost_center_id' => $this->target_cost_center_id,
            'driver_id' => $this->driver_id,
            'driver_quantity' => (float) $this->driver_quantity,
            'allocation_percentage' => $this->allocation_percentage === null ? null : (float) $this->allocation_percentage,
            'is_override' => $this->is_override,
        ];
    }
}
