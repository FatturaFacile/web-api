<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * Cell of the driver matrix: how much of a driver a source center supplies to a target center in a period (volume or fixed percentage).
 *
 * @property string $source_cost_center_id
 * @property string $target_cost_center_id
 * @property string|null $driver_id
 * @property string|null $created_by
 * @property int $period_year
 * @property int $period_month
 * @property string $driver_quantity
 * @property string|null $allocation_percentage
 * @property bool $is_override
 */
final class CostCenterDriverMatrix extends BaseEnterpriseModel
{
    protected $table = 'cost_center_driver_matrices';

    protected function casts(): array
    {
        return [
            'period_year' => 'integer',
            'period_month' => 'integer',
            'driver_quantity' => 'decimal:6',
            'allocation_percentage' => 'decimal:4',
            'is_override' => 'boolean',
        ];
    }

    /** @return BelongsTo<IndustrialCostCenter, $this> */
    public function source(): BelongsTo
    {
        return $this->belongsTo(IndustrialCostCenter::class, 'source_cost_center_id');
    }

    /** @return BelongsTo<IndustrialCostCenter, $this> */
    public function target(): BelongsTo
    {
        return $this->belongsTo(IndustrialCostCenter::class, 'target_cost_center_id');
    }

    /** @return BelongsTo<CostAllocationDriver, $this> */
    public function driver(): BelongsTo
    {
        return $this->belongsTo(CostAllocationDriver::class, 'driver_id');
    }
}
