<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\PoolWellness\Domain\Enums\ComplianceStatus;
use Modules\PoolWellness\Domain\Enums\ReadingParameter;
use Modules\PoolWellness\Domain\Enums\ReadingSource;
use Modules\PoolWellness\Domain\Enums\StandardProfile;
use Modules\PoolWellness\Domain\Enums\WaterBalanceState;

/**
 * Water sample: the measured parameters (manual, photometer or controller telemetry), the Langelier index and the normative evaluation.
 *
 * @property string $installation_id
 * @property string|null $visit_id
 * @property Carbon $logged_at
 * @property ReadingSource $source
 * @property string|null $device_id
 * @property string|null $ph
 * @property string|null $free_chlorine_mg_l
 * @property string|null $total_chlorine_mg_l
 * @property string|null $combined_chlorine_mg_l
 * @property string|null $cyanuric_acid_mg_l
 * @property string|null $total_alkalinity_tac_mg_l
 * @property string|null $calcium_hardness_th_mg_l
 * @property string|null $redox_potential_mv
 * @property string|null $salinity_g_l
 * @property string|null $tds_mg_l
 * @property bool $tds_estimated
 * @property string|null $water_temperature_celsius
 * @property string|null $ambient_temperature_celsius
 * @property string|null $lsi_value
 * @property string|null $ph_saturation
 * @property WaterBalanceState|null $lsi_state
 * @property ComplianceStatus|null $compliance_status
 * @property StandardProfile|null $standard_profile
 * @property array<string, mixed>|null $evaluation
 * @property string|null $operator_id
 * @property string|null $notes
 */
final class WaterChemistryLog extends BaseEnterpriseModel
{
    protected $table = 'pool_water_chemistry_logs';

    protected function casts(): array
    {
        return [
            'logged_at' => 'datetime',
            'source' => ReadingSource::class,
            'lsi_state' => WaterBalanceState::class,
            'compliance_status' => ComplianceStatus::class,
            'standard_profile' => StandardProfile::class,
            'evaluation' => 'array',
            'tds_estimated' => 'boolean',
            'ph' => 'decimal:2',
            'free_chlorine_mg_l' => 'decimal:2',
            'total_chlorine_mg_l' => 'decimal:2',
            'combined_chlorine_mg_l' => 'decimal:2',
            'cyanuric_acid_mg_l' => 'decimal:2',
            'total_alkalinity_tac_mg_l' => 'decimal:2',
            'calcium_hardness_th_mg_l' => 'decimal:2',
            'redox_potential_mv' => 'decimal:1',
            'salinity_g_l' => 'decimal:2',
            'tds_mg_l' => 'decimal:1',
            'water_temperature_celsius' => 'decimal:1',
            'ambient_temperature_celsius' => 'decimal:1',
            'lsi_value' => 'decimal:2',
            'ph_saturation' => 'decimal:2',
        ];
    }

    /**
     * The measured parameters as floats keyed like the API readings.
     *
     * @return array<string, float|null>
     */
    public function readings(): array
    {
        $readings = [];

        foreach (ReadingParameter::cases() as $parameter) {
            $value = $this->getAttribute($parameter->value);
            $readings[$parameter->value] = $value === null ? null : (float) $value;
        }

        return $readings;
    }

    /**
     * @return BelongsTo<Installation, $this>
     */
    public function installation(): BelongsTo
    {
        return $this->belongsTo(Installation::class, 'installation_id');
    }

    /**
     * @return BelongsTo<ServiceVisit, $this>
     */
    public function visit(): BelongsTo
    {
        return $this->belongsTo(ServiceVisit::class, 'visit_id');
    }
}
