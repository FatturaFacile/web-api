<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\IndustrialCostAccounting\Domain\Enums\AccountingStandard;
use Modules\IndustrialCostAccounting\Domain\Enums\WipItemType;

/**
 * Year-end valuation line of WIP or finished goods (OIC 13 Italy, CO / Swiss GAAP FER Switzerland) with the explicitly excluded costs.
 *
 * @property string|null $warehouse_id
 * @property string|null $product_id
 * @property string|null $product_label
 * @property string|null $created_by
 * @property AccountingStandard $accounting_standard
 * @property WipItemType $item_type
 * @property int $fiscal_year
 * @property int $period_month
 * @property string $quantity
 * @property string $completion_percentage
 * @property string $direct_cost_component
 * @property string $indirect_industrial_overhead_component
 * @property string $excluded_sub_activity_cost
 * @property string $excluded_admin_commercial_cost
 * @property string $unit_valuation
 * @property string $total_valuation
 * @property CarbonInterface|null $exported_at
 */
final class WipInventoryValuation extends BaseEnterpriseModel
{
    protected $table = 'wip_inventory_valuations';

    protected function casts(): array
    {
        return [
            'accounting_standard' => AccountingStandard::class,
            'item_type' => WipItemType::class,
            'fiscal_year' => 'integer',
            'period_month' => 'integer',
            'quantity' => 'decimal:6',
            'completion_percentage' => 'decimal:4',
            'direct_cost_component' => 'decimal:4',
            'indirect_industrial_overhead_component' => 'decimal:4',
            'excluded_sub_activity_cost' => 'decimal:4',
            'excluded_admin_commercial_cost' => 'decimal:4',
            'unit_valuation' => 'decimal:6',
            'total_valuation' => 'decimal:4',
            'exported_at' => 'datetime',
        ];
    }
}
