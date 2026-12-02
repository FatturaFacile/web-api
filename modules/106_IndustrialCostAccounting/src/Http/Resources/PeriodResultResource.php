<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\IndustrialCostAccounting\Models\CostCenterPeriodResult;

/**
 * @mixin CostCenterPeriodResult
 */
final class PeriodResultResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'run_id' => $this->run_id,
            'cost_center_id' => $this->cost_center_id,
            'primary_fixed_costs' => (float) $this->primary_fixed_costs,
            'primary_variable_costs' => (float) $this->primary_variable_costs,
            'kalkulatorische_costs' => (float) $this->kalkulatorische_costs,
            'secondary_received_costs' => (float) $this->secondary_received_costs,
            'secondary_ceded_costs' => (float) $this->secondary_ceded_costs,
            'total_allocated_cost' => (float) $this->total_allocated_cost,
            'actual_hours' => (float) $this->actual_hours,
            'standard_hours_allowed' => (float) $this->standard_hours_allowed,
            'capacity_normal_hours' => (float) $this->capacity_normal_hours,
            'actual_hourly_rate' => (float) $this->actual_hourly_rate,
            'standard_hourly_rate' => (float) $this->standard_hourly_rate,
            'price_variance' => (float) $this->price_variance,
            'efficiency_variance' => (float) $this->efficiency_variance,
            'volume_absorption_variance' => (float) $this->volume_absorption_variance,
        ];
    }
}
