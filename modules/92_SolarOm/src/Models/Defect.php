<?php

declare(strict_types=1);

namespace Modules\SolarOm\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;

/**
 * A georeferenced thermal anomaly mapped on the digital twin.
 *
 * @property Carbon|null $rma_generated_at
 */
final class Defect extends BaseEnterpriseModel
{
    protected $table = 'solar_drone_thermography_defects';

    protected function casts(): array
    {
        return [
            'module_position_number' => 'integer',
            'max_temp_c' => 'float',
            'delta_t_c' => 'float',
            'latitude' => 'float',
            'longitude' => 'float',
            'is_mapped' => 'boolean',
            'rma_dossier' => 'array',
            'rma_generated_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<Inspection, $this>
     */
    public function inspection(): BelongsTo
    {
        return $this->belongsTo(Inspection::class, 'inspection_id');
    }

    /**
     * @return BelongsTo<ModuleSerial, $this>
     */
    public function module(): BelongsTo
    {
        return $this->belongsTo(ModuleSerial::class, 'module_id');
    }

    /**
     * @return BelongsTo<WorkOrder, $this>
     */
    public function workOrder(): BelongsTo
    {
        return $this->belongsTo(WorkOrder::class, 'work_order_id');
    }
}
