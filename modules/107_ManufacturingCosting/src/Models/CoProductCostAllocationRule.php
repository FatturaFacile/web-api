<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\ManufacturingCosting\Domain\Enums\AllocationMethod;
use Modules\ManufacturingCosting\Domain\Enums\ProductType;

/**
 * Rule that allocates the joint cost of a BOM to a co-product (a share of the joint cost) or a by-product (net realizable value credited to the main product).
 *
 * @property string $bom_id
 * @property string $product_item_id
 * @property ProductType $product_type
 * @property AllocationMethod $allocation_method
 * @property string $output_ratio_qty
 * @property string $unit_sales_price
 * @property string $further_processing_cost_unit
 * @property string $selling_cost_unit
 * @property string $physical_basis_unit
 * @property string|null $fixed_percentage
 * @property bool $is_active
 * @property string|null $created_by
 */
final class CoProductCostAllocationRule extends BaseEnterpriseModel
{
    protected $table = 'co_product_cost_allocation_rules';

    protected function casts(): array
    {
        return [
            'product_type' => ProductType::class,
            'allocation_method' => AllocationMethod::class,
            'output_ratio_qty' => 'decimal:4',
            'fixed_percentage' => 'decimal:4',
            'unit_sales_price' => 'decimal:6',
            'further_processing_cost_unit' => 'decimal:6',
            'selling_cost_unit' => 'decimal:6',
            'physical_basis_unit' => 'decimal:6',
            'is_active' => 'boolean',
        ];
    }
}
