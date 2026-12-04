<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\MultiEchelonInventory\Domain\Services\AbcXyzClassifier;
use Modules\MultiEchelonInventory\Models\InventoryOptimizationPolicy;

/**
 * @mixin InventoryOptimizationPolicy
 */
final class PolicyResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $levels = [];
        foreach (AbcXyzClassifier::quadrants() as $quadrant) {
            $levels[$quadrant] = $this->serviceLevel($quadrant);
        }

        return [
            'id' => $this->id,
            'warehouse_id' => $this->warehouse_id,
            'abc_criterion' => $this->abc_criterion,
            'abc_a_pct' => $this->abc_a_pct,
            'abc_b_pct' => $this->abc_b_pct,
            'abc_c_pct' => $this->abc_c_pct,
            'lookback_months' => $this->lookback_months,
            'xyz_x_max_cv' => $this->xyz_x_max_cv,
            'xyz_y_max_cv' => $this->xyz_y_max_cv,
            'intermittent_zero_ratio' => $this->intermittent_zero_ratio,
            'croston_alpha' => $this->croston_alpha,
            'service_levels' => $levels,
            'excess_stock_days' => $this->excess_stock_days,
            'ordering_cost' => $this->ordering_cost,
            'holding_cost_rate_pct' => $this->holding_cost_rate_pct,
            'review_period_days' => $this->review_period_days,
            'default_lead_time_days' => $this->default_lead_time_days,
            'is_active' => $this->is_active,
        ];
    }
}
