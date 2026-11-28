<?php

declare(strict_types=1);

namespace Modules\SolarOm\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;

/**
 * An inverter, MPPT tracker or PV string of a plant.
 *
 * @property Carbon|null $last_reading_at
 */
final class PlantElement extends BaseEnterpriseModel
{
    protected $table = 'solar_inverters_and_strings';

    protected function casts(): array
    {
        return [
            'rated_power_kw' => 'float',
            'modules_count' => 'integer',
            'string_kwp' => 'float',
            'expected_isc_a' => 'float',
            'expected_impp_a' => 'float',
            'last_current_a' => 'float',
            'last_reading_at' => 'datetime',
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
     * @return HasMany<ModuleSerial, $this>
     */
    public function modules(): HasMany
    {
        return $this->hasMany(ModuleSerial::class, 'string_id');
    }
}
