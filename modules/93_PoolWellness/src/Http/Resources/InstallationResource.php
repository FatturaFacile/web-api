<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PoolWellness\Models\Installation;

/**
 * @mixin Installation
 */
final class InstallationResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $log = $this->relationLoaded('latestLog') ? $this->latestLog : null;
        $float = static fn (?string $value): ?float => $value === null ? null : (float) $value;

        return [
            'id' => $this->id,
            'code' => $this->code,
            'name' => $this->name,
            'installation_type' => $this->installation_type->value,
            'customer_id' => $this->customer_id,
            'customer_name' => $this->relationLoaded('customer') ? ContactName::of($this->customer) : null,
            'address_line' => $this->address_line,
            'postal_code' => $this->postal_code,
            'municipality' => $this->municipality,
            'province_or_canton' => $this->province_or_canton,
            'country' => $this->country,
            'zone' => $this->zone,
            'latitude' => $float($this->latitude),
            'longitude' => $float($this->longitude),
            'default_technician_id' => $this->default_technician_id,
            'crew_label' => $this->crew_label,
            'volume_cubic_meters' => (float) $this->volume_cubic_meters,
            'surface_square_meters' => $float($this->surface_square_meters),
            'min_depth_m' => $float($this->min_depth_m),
            'max_depth_m' => $float($this->max_depth_m),
            'target_water_temperature_celsius' => $float($this->target_water_temperature_celsius),
            'lining_type' => $this->lining_type?->value,
            'circulation_type' => $this->circulation_type?->value,
            'spa_features' => $this->spa_features ?? [],
            'filter_diameter_mm' => $this->filter_diameter_mm,
            'filter_media' => $this->filter_media?->value,
            'filter_media_replacement_due' => $this->filter_media_replacement_due?->toDateString(),
            'pump_flow_rate_m3h' => $float($this->pump_flow_rate_m3h),
            'turnover_hours' => $this->turnoverHours(),
            'disinfection_system' => $this->disinfection_system?->value,
            'has_heat_pump' => $this->has_heat_pump,
            'has_winter_cover' => $this->has_winter_cover,
            'has_dosing_control_unit' => $this->has_dosing_control_unit,
            'dosing_controller_metadata' => $this->dosing_controller_metadata,
            'standard_profile' => $this->standard_profile->value,
            'is_active' => $this->is_active,
            'notes' => $this->notes,
            'assets_count' => (int) ($this->assets_count ?? 0),
            'last_log' => $log === null ? null : [
                'logged_at' => $log->logged_at->toIso8601String(),
                'compliance_status' => $log->compliance_status?->value,
                'lsi_state' => $log->lsi_state?->value,
            ],
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
