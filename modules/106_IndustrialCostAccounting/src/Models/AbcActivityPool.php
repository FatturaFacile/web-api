<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\IndustrialCostAccounting\Domain\Enums\ActivityType;

/**
 * Activity pool of the activity based costing: total activity cost over total driver volume gives the rate per driver unit.
 *
 * @property string|null $cost_center_id
 * @property string $code
 * @property string $name
 * @property string|null $driver_id
 * @property string|null $created_by
 * @property ActivityType $activity_type
 * @property string $total_activity_cost
 * @property string $total_driver_volume
 * @property string $calculated_rate_per_driver_unit
 * @property string $standard_rate_per_driver_unit
 */
final class AbcActivityPool extends BaseEnterpriseModel
{
    protected $table = 'abc_activity_pools';

    protected function casts(): array
    {
        return [
            'activity_type' => ActivityType::class,
            'total_activity_cost' => 'decimal:4',
            'total_driver_volume' => 'decimal:6',
            'calculated_rate_per_driver_unit' => 'decimal:6',
            'standard_rate_per_driver_unit' => 'decimal:6',
        ];
    }

    /** @return BelongsTo<IndustrialCostCenter, $this> */
    public function costCenter(): BelongsTo
    {
        return $this->belongsTo(IndustrialCostCenter::class, 'cost_center_id');
    }

    /** @return BelongsTo<CostAllocationDriver, $this> */
    public function driver(): BelongsTo
    {
        return $this->belongsTo(CostAllocationDriver::class, 'driver_id');
    }
}
