<?php

declare(strict_types=1);

namespace Modules\SolarOm\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;

/**
 * A CEI EN 62446-3 drone thermography campaign.
 *
 * @property Carbon $inspected_on
 */
final class Inspection extends BaseEnterpriseModel
{
    protected $table = 'solar_drone_thermography_inspections';

    protected function casts(): array
    {
        return [
            'inspected_on' => 'date',
            'defects_count' => 'integer',
            'mapped_count' => 'integer',
            'work_orders_count' => 'integer',
            'summary' => 'array',
        ];
    }

    /**
     * @return BelongsTo<PlantTwin, $this>
     */
    public function plant(): BelongsTo
    {
        return $this->belongsTo(PlantTwin::class, 'plant_id');
    }

    /**
     * @return HasMany<Defect, $this>
     */
    public function defects(): HasMany
    {
        return $this->hasMany(Defect::class, 'inspection_id');
    }
}
