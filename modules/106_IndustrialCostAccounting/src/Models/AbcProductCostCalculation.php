<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\IndustrialCostAccounting\Domain\Enums\AccountingStandard;

/**
 * Activity based cost of a product, lot or production order with the three contribution margin levels and the low-volume erosion flag.
 *
 * @property string|null $run_id
 * @property string|null $product_id
 * @property string|null $production_order_id
 * @property string|null $lot_number
 * @property string|null $product_family
 * @property string|null $customer_id
 * @property string|null $created_by
 * @property AccountingStandard $valuation_strategy
 * @property string $batch_quantity
 * @property string $direct_material_cost
 * @property string $direct_labor_cost
 * @property string $direct_machine_cost
 * @property array<mixed>|null $abc_indirect_activities_json
 * @property string $total_industrial_cost
 * @property string $commercial_admin_overhead_cost
 * @property string $full_commercial_cost
 * @property string $unit_industrial_cost
 * @property string $unit_full_cost
 * @property string $traditional_unit_cost
 * @property string $selling_price
 * @property string $contribution_margin_1
 * @property string $contribution_margin_2
 * @property string $contribution_margin_3
 * @property bool $is_low_volume_margin_erosion
 */
final class AbcProductCostCalculation extends BaseEnterpriseModel
{
    protected $table = 'abc_product_cost_calculations';

    protected function casts(): array
    {
        return [
            'valuation_strategy' => AccountingStandard::class,
            'batch_quantity' => 'decimal:6',
            'direct_material_cost' => 'decimal:4',
            'direct_labor_cost' => 'decimal:4',
            'direct_machine_cost' => 'decimal:4',
            'abc_indirect_activities_json' => 'array',
            'total_industrial_cost' => 'decimal:4',
            'commercial_admin_overhead_cost' => 'decimal:4',
            'full_commercial_cost' => 'decimal:4',
            'unit_industrial_cost' => 'decimal:6',
            'unit_full_cost' => 'decimal:6',
            'traditional_unit_cost' => 'decimal:6',
            'selling_price' => 'decimal:6',
            'contribution_margin_1' => 'decimal:4',
            'contribution_margin_2' => 'decimal:4',
            'contribution_margin_3' => 'decimal:4',
            'is_low_volume_margin_erosion' => 'boolean',
        ];
    }
}
