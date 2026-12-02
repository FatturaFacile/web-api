<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;
use Modules\IndustrialCostAccounting\Domain\Enums\DriverSource;
use Modules\IndustrialCostAccounting\Domain\Enums\DriverType;

/**
 * Allocation driver (square meters, kWh, machine hours, set-ups...) with the module that feeds its quantities.
 *
 * @property string $code
 * @property string $name
 * @property string $unit_of_measure
 * @property string|null $created_by
 * @property DriverSource $source_module
 * @property DriverType $driver_type
 * @property string|null $tenant_id
 */
final class CostAllocationDriver extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'cost_allocation_drivers';

    protected function casts(): array
    {
        return [
            'source_module' => DriverSource::class,
            'driver_type' => DriverType::class,
        ];
    }
}
