<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Resources\Picking;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Wms\Models\PickingWave;

/**
 * A picking wave in a list: status, strategy, totals, route figures and picking progress.
 *
 * @mixin PickingWave
 */
final class PickingWaveResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'warehouse_id' => $this->warehouse_id,
            'wave_number' => $this->wave_number,
            'rule_id' => $this->rule_id,
            'strategy' => $this->strategy,
            'status' => $this->status,
            'carrier_id' => $this->carrier_id,
            'cart_id' => $this->cart_id,
            'staging_bin_id' => $this->staging_bin_id,
            'cutoff_at' => $this->cutoff_at?->toIso8601String(),
            'planned_start_at' => $this->planned_start_at?->toIso8601String(),
            'released_at' => $this->released_at?->toIso8601String(),
            'started_at' => $this->started_at?->toIso8601String(),
            'completed_at' => $this->completed_at?->toIso8601String(),
            'total_orders' => $this->total_orders,
            'total_lines' => $this->total_lines,
            'total_units' => $this->total_units,
            'total_weight_kg' => $this->total_weight_kg,
            'units_picked' => $this->when(isset($this->resource->units_picked), fn (): string => number_format((float) $this->resource->units_picked, 4, '.', '')),
            'estimated_walk_distance_meters' => $this->estimated_walk_distance_meters,
            'baseline_walk_distance_meters' => $this->baseline_walk_distance_meters,
            'distance_saved_percent' => $this->distance_saved_percent,
            'assigned_user_id' => $this->assigned_user_id,
            'notes' => $this->notes,
            'warehouse' => $this->whenLoaded('warehouse', fn (): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null),
            'cart' => $this->whenLoaded('cart', fn (): ?array => $this->cart !== null ? ['id' => $this->cart->id, 'code' => $this->cart->code, 'barcode' => $this->cart->barcode] : null),
            'created_at' => $this->created_at?->toIso8601String(),
            'updated_at' => $this->updated_at?->toIso8601String(),
        ];
    }
}
