<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Rolled-up standard cost of one item in a rollup version: the cost components per unit of output and the BOM / routing they come from.
 *
 * @property string $rollup_version_id
 * @property string $mfg_item_id
 * @property string|null $bom_id
 * @property string|null $routing_id
 * @property int $low_level
 * @property bool $is_manufactured
 * @property string $base_quantity
 * @property string $component_material_cost
 * @property string $direct_labor_cost
 * @property string $machine_run_and_setup_cost
 * @property string $subcontracting_cost
 * @property string $manufacturing_overhead_surcharge
 * @property string $co_product_by_product_credit
 * @property string $total_standard_unit_cost
 * @property string $excluded_non_production_cost
 */
final class StandardCostItemBreakdown extends BaseEnterpriseModel
{
    protected $table = 'standard_cost_item_breakdowns';

    protected function casts(): array
    {
        return [
            'base_quantity' => 'decimal:6',
            'component_material_cost' => 'decimal:6',
            'direct_labor_cost' => 'decimal:6',
            'machine_run_and_setup_cost' => 'decimal:6',
            'subcontracting_cost' => 'decimal:6',
            'manufacturing_overhead_surcharge' => 'decimal:6',
            'co_product_by_product_credit' => 'decimal:6',
            'total_standard_unit_cost' => 'decimal:6',
            'excluded_non_production_cost' => 'decimal:6',
            'is_manufactured' => 'boolean',
            'low_level' => 'integer',
        ];
    }
}
