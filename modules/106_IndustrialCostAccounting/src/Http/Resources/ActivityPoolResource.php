<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\IndustrialCostAccounting\Models\AbcActivityPool;

/**
 * @mixin AbcActivityPool
 */
final class ActivityPoolResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'cost_center_id' => $this->cost_center_id,
            'code' => $this->code,
            'name' => $this->name,
            'activity_type' => $this->activity_type->value,
            'driver_id' => $this->driver_id,
            'total_activity_cost' => (float) $this->total_activity_cost,
            'total_driver_volume' => (float) $this->total_driver_volume,
            'calculated_rate_per_driver_unit' => (float) $this->calculated_rate_per_driver_unit,
            'standard_rate_per_driver_unit' => (float) $this->standard_rate_per_driver_unit,
        ];
    }
}
