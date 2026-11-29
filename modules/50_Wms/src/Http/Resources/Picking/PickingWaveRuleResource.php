<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Resources\Picking;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Wms\Models\PickingWaveRule;

/**
 * A picking wave rule.
 *
 * @mixin PickingWaveRule
 */
final class PickingWaveRuleResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'warehouse_id' => $this->warehouse_id,
            'name' => $this->name,
            'code' => $this->code,
            'is_active' => $this->is_active,
            'priority' => $this->priority,
            'carrier_ids' => $this->carrier_ids ?? [],
            'cutoff_time' => $this->cutoff_time !== null ? substr((string) $this->cutoff_time, 0, 5) : null,
            'delivery_priority' => $this->delivery_priority,
            'shipping_zone' => $this->shipping_zone,
            'country_codes' => $this->country_codes ?? [],
            'postal_code_prefixes' => $this->postal_code_prefixes ?? [],
            'single_line_only' => $this->single_line_only,
            'max_orders_per_wave' => $this->max_orders_per_wave,
            'max_lines_per_wave' => $this->max_lines_per_wave,
            'max_total_weight_kg' => $this->max_total_weight_kg,
            'default_picking_strategy' => $this->default_picking_strategy,
            'auto_release' => $this->auto_release,
            'notes' => $this->notes,
            'warehouse' => $this->whenLoaded('warehouse', fn (): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null),
            'created_at' => $this->created_at?->toIso8601String(),
            'updated_at' => $this->updated_at?->toIso8601String(),
        ];
    }
}
