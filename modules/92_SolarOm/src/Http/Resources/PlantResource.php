<?php

declare(strict_types=1);

namespace Modules\SolarOm\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SolarOm\Models\PlantTwin;

/**
 * @mixin PlantTwin
 */
final class PlantResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'code' => $this->code,
            'name' => $this->name,
            'country' => $this->country,
            'plant_type' => $this->plant_type,
            'municipality' => $this->municipality,
            'province_canton' => $this->province_canton,
            'nominal_power_kwp' => $this->nominal_power_kwp,
            'nominal_power_kw' => $this->nominal_power_kw,
            'bess_capacity_kwh' => $this->bess_capacity_kwh,
            'bess_power_kw' => $this->bess_power_kw,
            'latitude' => $this->latitude,
            'longitude' => $this->longitude,
            'polygon_geojson' => $this->polygon_geojson,
            'tilt_deg' => $this->tilt_deg,
            'azimuth_deg' => $this->azimuth_deg,
            'tracker_type' => $this->tracker_type,
            'commissioning_date' => $this->commissioning_date?->toDateString(),
            'design_pr_percent' => $this->design_pr_percent,
            'guaranteed_availability_percent' => $this->guaranteed_availability_percent,
            'irradiance_threshold_wm2' => $this->irradiance_threshold_wm2,
            'energy_tariff' => $this->energy_tariff,
            'currency' => $this->currency,
            'sla_penalty_multiplier' => $this->sla_penalty_multiplier,
            'sla_bonus_multiplier' => $this->sla_bonus_multiplier,
            'sla_bonus_threshold_percent' => $this->sla_bonus_threshold_percent,
            'liquidated_damages_formula' => $this->liquidated_damages_formula,
            'washing_cost_per_kwp' => $this->washing_cost_per_kwp,
            'om_monthly_fee' => $this->om_monthly_fee,
            'adm_officina_elettrica' => $this->adm_officina_elettrica,
            'customer_contact_id' => $this->customer_contact_id,
            'is_active' => $this->is_active,
        ];
    }
}
