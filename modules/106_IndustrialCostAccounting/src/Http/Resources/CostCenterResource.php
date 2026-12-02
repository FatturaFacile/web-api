<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\IndustrialCostAccounting\Models\IndustrialCostCenter;

/**
 * @mixin IndustrialCostCenter
 */
final class CostCenterResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'parent_id' => $this->parent_id,
            'code' => $this->code,
            'name' => $this->name,
            'description' => $this->description,
            'category' => $this->category->value,
            'sub_category' => $this->sub_category?->value,
            'allocation_order' => (int) $this->allocation_order,
            'capacity_normal_hours' => (float) $this->capacity_normal_hours,
            'capacity_practical_hours' => (float) $this->capacity_practical_hours,
            'fixed_cost_pool' => (float) $this->fixed_cost_pool,
            'variable_cost_pool' => (float) $this->variable_cost_pool,
            'kalkulatorische_depreciation_delta' => (float) $this->kalkulatorische_depreciation_delta,
            'kalkulatorische_interest_rate' => (float) $this->kalkulatorische_interest_rate,
            'invested_capital_base' => (float) $this->invested_capital_base,
            'standard_hourly_rate' => (float) $this->standard_hourly_rate,
            'mes_machine_center_id' => $this->mes_machine_center_id,
            'gl_account_prefix' => $this->gl_account_prefix,
            'is_active' => $this->is_active,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
