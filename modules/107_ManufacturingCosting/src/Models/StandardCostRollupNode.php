<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Node of the exploded cost tree of a rollup version: an item with its BOM quantity and scrap, or one routing operation (work center, cost center, subcontracting phase).
 *
 * @property string $rollup_version_id
 * @property string $root_item_id
 * @property string|null $parent_node_id
 * @property string $node_type
 * @property int $level
 * @property int $sequence
 * @property string|null $item_id
 * @property string|null $bom_id
 * @property string|null $routing_id
 * @property string|null $subcontracting_phase_id
 * @property string|null $cost_center_id
 * @property string|null $label
 * @property string $quantity_per_parent
 * @property string $scrap_factor
 * @property string $component_material_cost
 * @property string $direct_labor_cost
 * @property string $machine_run_and_setup_cost
 * @property string $subcontracting_cost
 * @property string $manufacturing_overhead_surcharge
 * @property string $co_product_by_product_credit
 * @property string $total_standard_unit_cost
 * @property string $extended_cost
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
