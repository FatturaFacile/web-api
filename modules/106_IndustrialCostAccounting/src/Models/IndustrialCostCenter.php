<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\IndustrialCostAccounting\Domain\Enums\CostCenterCategory;
use Modules\IndustrialCostAccounting\Domain\Enums\CostCenterSubCategory;

/**
 * Cost center of the BAB (Betriebsabrechnungsbogen): production, auxiliary service or structure overhead, with capacity and imputed-cost parameters.
 *
 * @property string|null $parent_id
 * @property string $code
 * @property string $name
 * @property string|null $description
 * @property string|null $mes_machine_center_id
 * @property string|null $gl_account_prefix
 * @property string|null $created_by
 * @property CostCenterCategory $category
 * @property CostCenterSubCategory|null $sub_category
 * @property int $allocation_order
 * @property string $capacity_normal_hours
 * @property string $capacity_practical_hours
 * @property string $fixed_cost_pool
 * @property string $variable_cost_pool
 * @property string $kalkulatorische_depreciation_delta
 * @property string $kalkulatorische_interest_rate
 * @property string $invested_capital_base
 * @property string $standard_hourly_rate
 * @property bool $is_active
 */
final class IndustrialCostCenter extends BaseEnterpriseModel
{
    protected $table = 'industrial_cost_centers';

    protected function casts(): array
    {
        return [
            'category' => CostCenterCategory::class,
            'sub_category' => CostCenterSubCategory::class,
            'allocation_order' => 'integer',
            'capacity_normal_hours' => 'decimal:6',
            'capacity_practical_hours' => 'decimal:6',
            'fixed_cost_pool' => 'decimal:4',
            'variable_cost_pool' => 'decimal:4',
            'kalkulatorische_depreciation_delta' => 'decimal:4',
            'kalkulatorische_interest_rate' => 'decimal:6',
            'invested_capital_base' => 'decimal:4',
            'standard_hourly_rate' => 'decimal:6',
            'is_active' => 'boolean',
        ];
    }

    /** @return BelongsTo<IndustrialCostCenter, $this> */
    public function parent(): BelongsTo
    {
        return $this->belongsTo(IndustrialCostCenter::class, 'parent_id');
    }

    /** @return HasMany<IndustrialCostCenter, $this> */
    public function children(): HasMany
    {
        return $this->hasMany(IndustrialCostCenter::class, 'parent_id');
    }
}
