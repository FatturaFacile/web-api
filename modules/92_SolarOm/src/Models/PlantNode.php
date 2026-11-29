<?php

declare(strict_types=1);

namespace Modules\SolarOm\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * A subfield or an MV/LV cabin of a plant.
 */
final class PlantNode extends BaseEnterpriseModel
{
    protected $table = 'solar_plant_subfields_and_substations';

    protected function casts(): array
    {
        return [
            'sort_order' => 'integer',
            'voltage_kv' => 'float',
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
