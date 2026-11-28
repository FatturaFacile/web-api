<?php

declare(strict_types=1);

namespace Modules\SolarOm\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;

/**
 * The daily IEC 61724-1 energy and availability record of a plant (or of one of its inverters).
 *
 * @property Carbon $metric_date
 */
final class DailyMetric extends BaseEnterpriseModel
{
    protected $table = 'solar_daily_iec61724_metrics';

    protected function casts(): array
    {
        return [
            'metric_date' => 'date',
            'h_poa_kwh_m2' => 'float',
            'g_poa_wm2' => 'float',
            'module_temp_c' => 'float',
            'ambient_temp_c' => 'float',
            'expected_energy_kwh' => 'float',
            'temperature_corrected_expected_energy_kwh' => 'float',
            'actual_ac_energy_kwh' => 'float',
            'self_consumed_kwh' => 'float',
            'grid_injected_kwh' => 'float',
            'bess_charged_kwh' => 'float',
            'bess_discharged_kwh' => 'float',
            'bess_soh_percent' => 'float',
            'performance_ratio_pr' => 'float',
            'temperature_corrected_pr' => 'float',
            'soiling_loss_index_percent' => 'float',
            'total_sunlight_hours' => 'float',
            'available_hours' => 'float',
            'forced_outage_hours' => 'float',
            'dso_curtailment_hours' => 'float',
            'force_majeure_hours' => 'float',
            'contractual_availability_percent' => 'float',
            'lost_production_kwh' => 'float',
            'lost_production_opportunity_cost' => 'float',
        ];
    }

    /**
     * @return BelongsTo<PlantTwin, $this>
     */
    public function plant(): BelongsTo
    {
        return $this->belongsTo(PlantTwin::class, 'plant_id');
    }
}
