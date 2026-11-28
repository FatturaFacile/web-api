<?php

declare(strict_types=1);

namespace Modules\SolarOm\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;

/**
 * A module washing or vegetation mowing campaign.
 *
 * @property Carbon|null $scheduled_date
 * @property Carbon|null $executed_on
 * @property Carbon|null $certified_at
 */
final class Campaign extends BaseEnterpriseModel
{
    protected $table = 'solar_panel_washing_and_mowing_campaigns';

    protected function casts(): array
    {
        return [
            'scheduled_date' => 'date',
            'executed_on' => 'date',
            'water_conductivity_us_cm' => 'float',
            'water_quality_ok' => 'boolean',
            'cost' => 'float',
            'pr_7d_pre_cleaning' => 'float',
            'pr_7d_post_cleaning' => 'float',
            'pr_gain_percent' => 'float',
            'recovered_kwh' => 'float',
            'roi_payback_days' => 'float',
            'certification' => 'array',
            'certified_at' => 'datetime',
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
