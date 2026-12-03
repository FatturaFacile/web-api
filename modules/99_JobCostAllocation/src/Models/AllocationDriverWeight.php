<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\JobCostAllocation\Domain\Enums\DriverType;

/**
 * Driver base and normalised weight of one job order for one pool and period. A row without a run is a manual driver base (machine hours, workshop square
 * meters, custom percentage) typed by the controller; the rows of a run are the weights the run actually used.
 *
 * @property string|null $run_id
 * @property string $pool_id
 * @property string $project_id
 * @property int $period_year
 * @property int $period_month
 * @property DriverType $driver_type
 * @property string $raw_base_value
 * @property string $weight_percentage
 * @property bool $is_manual_override
 */
final class AllocationDriverWeight extends BaseEnterpriseModel
{
    protected $table = 'allocation_driver_weights';

    protected function casts(): array
    {
        return [
            'driver_type' => DriverType::class,
            'raw_base_value' => 'decimal:4',
            'weight_percentage' => 'decimal:6',
            'period_year' => 'integer',
            'period_month' => 'integer',
            'is_manual_override' => 'boolean',
        ];
    }
}
