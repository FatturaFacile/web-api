<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\DockScheduling\Models\LoadingDock;

/**
 * @mixin LoadingDock
 */
final class LoadingDockResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'warehouse_id' => $this->warehouse_id,
            'warehouse_name' => $this->warehouse?->name,
            'code' => $this->code,
            'name' => $this->name,
            'dock_type' => $this->dock_type,
            'hourly_capacity_pallets' => (int) $this->hourly_capacity_pallets,
            'max_vehicle_length_m' => $this->max_vehicle_length_m,
            'required_equipment' => array_values((array) ($this->required_equipment ?? [])),
            'operating_hours' => $this->operating_hours ?? config('dock_scheduling.default_operating_hours'),
            'slot_calculation_rules' => array_replace((array) config('dock_scheduling.default_slot_rules'), (array) ($this->slot_calculation_rules ?? [])),
            'is_active' => (bool) $this->is_active,
        ];
    }
}
