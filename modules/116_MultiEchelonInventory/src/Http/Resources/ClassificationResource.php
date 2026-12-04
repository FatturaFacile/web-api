<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\MultiEchelonInventory\Models\AbcXyzClassification;

/**
 * @mixin AbcXyzClassification
 */
final class ClassificationResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'stock_item_id' => $this->stock_item_id,
            'sku' => $this->item?->sku,
            'name' => $this->item?->name,
            'warehouse_id' => $this->warehouse_id,
            'warehouse_name' => $this->warehouse?->name,
            'abc_class' => $this->abc_class,
            'xyz_class' => $this->xyz_class,
            'combined_quadrant' => $this->combined_quadrant,
            'metric_value' => $this->metric_value,
            'cumulative_share_pct' => $this->cumulative_share_pct,
            'mean_demand' => $this->mean_demand,
            'std_dev_demand' => $this->std_dev_demand,
            'coefficient_of_variation' => $this->coefficient_of_variation,
            'is_intermittent_croston' => $this->is_intermittent_croston,
            'croston_demand_rate' => $this->croston_demand_rate,
            'target_service_level_pct' => $this->target_service_level_pct,
            'z_score' => $this->z_score,
            'stock_value' => $this->stock_value,
        ];
    }
}
