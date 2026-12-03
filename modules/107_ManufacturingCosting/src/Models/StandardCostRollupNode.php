<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Node of the exploded cost tree of a rollup version: an item with its BOM quantity and scrap, or one routing operation (work center, cost center, subcontracting phase).
 */
final class StandardCostRollupNode extends BaseEnterpriseModel
{
    protected $table = 'standard_cost_rollup_nodes';

    protected function casts(): array
    {
        return [
            'quantity_per_parent' => 'decimal:6',
            'scrap_factor' => 'decimal:6',
            'component_material_cost' => 'decimal:6',
            'direct_labor_cost' => 'decimal:6',
            'machine_run_and_setup_cost' => 'decimal:6',
            'subcontracting_cost' => 'decimal:6',
            'manufacturing_overhead_surcharge' => 'decimal:6',
            'co_product_by_product_credit' => 'decimal:6',
            'total_standard_unit_cost' => 'decimal:6',
            'extended_cost' => 'decimal:6',
            'level' => 'integer',
            'sequence' => 'integer',
        ];
    }
}
