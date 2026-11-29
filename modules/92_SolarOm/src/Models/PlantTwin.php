<?php

declare(strict_types=1);

namespace Modules\SolarOm\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;

/**
 * A solar PV / BESS plant: the root of its digital twin and the contract parameters of the O&M service.
 *
 * @property Carbon|null $commissioning_date
 */
final class PlantTwin extends BaseEnterpriseModel
{
    protected $table = 'solar_plant_twins';

    protected function casts(): array
    {
        return [
            'nominal_power_kwp' => 'float',
            'nominal_power_kw' => 'float',
            'bess_capacity_kwh' => 'float',
            'bess_power_kw' => 'float',
            'latitude' => 'float',
            'longitude' => 'float',
            'tilt_deg' => 'float',
            'azimuth_deg' => 'float',
            'commissioning_date' => 'date',
            'design_pr_percent' => 'float',
            'guaranteed_availability_percent' => 'float',
            'irradiance_threshold_wm2' => 'integer',
            'energy_tariff' => 'float',
            'sla_penalty_multiplier' => 'float',
            'sla_bonus_multiplier' => 'float',
            'sla_bonus_threshold_percent' => 'float',
            'washing_cost_per_kwp' => 'float',
            'om_monthly_fee' => 'float',
            'adm_officina_elettrica' => 'boolean',
            'is_active' => 'boolean',
        ];
    }

    /**
     * @return HasMany<PlantNode, $this>
     */
    public function nodes(): HasMany
    {
        return $this->hasMany(PlantNode::class, 'plant_id');
    }

    /**
     * @return HasMany<PlantElement, $this>
     */
    public function elements(): HasMany
    {
        return $this->hasMany(PlantElement::class, 'plant_id');
    }

    /**
     * @return HasMany<DailyMetric, $this>
     */
    public function metrics(): HasMany
    {
        return $this->hasMany(DailyMetric::class, 'plant_id');
    }

    /**
     * @return HasMany<Campaign, $this>
     */
    public function campaigns(): HasMany
    {
        return $this->hasMany(Campaign::class, 'plant_id');
    }

    /**
     * @return HasMany<ComplianceSchedule, $this>
     */
    public function schedules(): HasMany
    {
        return $this->hasMany(ComplianceSchedule::class, 'plant_id');
    }
}
