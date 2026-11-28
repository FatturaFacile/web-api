<?php

declare(strict_types=1);

namespace Modules\SolarOm\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;

/**
 * A single PV module with its serial number and factory flash-test data.
 *
 * @property Carbon|null $installation_date
 */
final class ModuleSerial extends BaseEnterpriseModel
{
    protected $table = 'solar_module_serial_flashtests';

    protected function casts(): array
    {
        return [
            'row_index' => 'integer',
            'col_index' => 'integer',
            'module_position_number' => 'integer',
            'flash_test_pmax_wp' => 'float',
            'flash_test_voc' => 'float',
            'flash_test_isc' => 'float',
            'flash_test_vmpp' => 'float',
            'flash_test_impp' => 'float',
            'temperature_coeff_pmax' => 'float',
            'installation_date' => 'date',
            'warranty_years' => 'integer',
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
     * @return BelongsTo<PlantElement, $this>
     */
    public function string(): BelongsTo
    {
        return $this->belongsTo(PlantElement::class, 'string_id');
    }
}
