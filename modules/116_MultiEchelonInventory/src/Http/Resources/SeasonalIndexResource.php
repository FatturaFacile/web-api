<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\MultiEchelonInventory\Models\SeasonalIndex;

/**
 * @mixin SeasonalIndex
 */
final class SeasonalIndexResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'stock_item_id' => $this->stock_item_id,
            'warehouse_id' => $this->warehouse_id,
            'month' => $this->month,
            'seasonality_index' => $this->seasonality_index,
            'historical_avg_demand' => $this->historical_avg_demand,
            'de_seasonalized_demand' => $this->de_seasonalized_demand,
            'is_default' => $this->is_default,
            'calculated_at' => $this->calculated_at?->toIso8601String(),
        ];
    }
}
