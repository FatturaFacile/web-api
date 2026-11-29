<?php

declare(strict_types=1);

namespace Modules\SolarOm\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;

/**
 * A recurring regulatory obligation of a plant (SPI, ADM, GSE, OIBT, Pronovo).
 *
 * @property Carbon $due_date
 * @property Carbon|null $last_completed_date
 * @property Carbon|null $completed_on
 * @property Carbon|null $submitted_at
 */
final class ComplianceSchedule extends BaseEnterpriseModel
{
    protected $table = 'solar_regulatory_spi_adm_schedules';

    protected function casts(): array
    {
        return [
            'due_date' => 'date',
            'last_completed_date' => 'date',
            'completed_on' => 'date',
            'submitted_at' => 'datetime',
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
