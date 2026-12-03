<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\JobCostAllocation\Domain\Enums\CostTier;
use Modules\JobCostAllocation\Domain\Enums\DriverType;

/**
 * Overhead cost pool (aggregate root): the indirect costs read from the general ledger accounts and / or cost centers of the filters, spread over the active
 * job orders by an allocation key. The tier decides the margin level the pool lowers: industrial overhead the 2nd, general and administrative the 3rd.
 *
 * @property string $code
 * @property string $name
 * @property string|null $description
 * @property CostTier $cost_tier
 * @property DriverType $driver_type
 * @property DriverType|null $fallback_driver_type
 * @property list<string>|null $source_account_codes account codes, a trailing * is a prefix
 * @property list<string>|null $source_cost_center_ids
 * @property array{project_types?: list<string>, statuses?: list<string>, excluded_project_ids?: list<string>}|null $eligibility_filters
 * @property bool $is_active
 * @property string|null $created_by
 * @property CarbonInterface|null $deleted_at
 */
final class CostAllocationPool extends BaseEnterpriseModel
{
    protected $table = 'cost_allocation_pools';

    protected function casts(): array
    {
        return [
            'cost_tier' => CostTier::class,
            'driver_type' => DriverType::class,
            'fallback_driver_type' => DriverType::class,
            'source_account_codes' => 'array',
            'source_cost_center_ids' => 'array',
            'eligibility_filters' => 'array',
            'is_active' => 'boolean',
        ];
    }
}
