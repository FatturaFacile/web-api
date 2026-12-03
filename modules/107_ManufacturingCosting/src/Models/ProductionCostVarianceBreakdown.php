<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Support\Carbon;

/**
 * Variance decomposition of a settled production order (scope order) or of one of its component / operation lines; a positive amount is unfavorable (actual above standard).
 *
 * @property string $cost_ledger_id
 * @property string $production_order_id
 * @property string|null $mfg_item_id
 * @property string|null $work_center_id
 * @property string $scope
 * @property string|null $line_reference
 * @property string|null $label
 * @property string|null $department_code
 * @property Carbon $settled_on
 * @property string $standard_cost_for_output
 * @property string $actual_cost
 * @property string $material_usage_variance
 * @property string $material_price_variance
 * @property string $scrap_yield_variance
 * @property string $labor_efficiency_variance
 * @property string $labor_rate_variance
 * @property string $machine_efficiency_variance
 * @property string $machine_rate_variance
 * @property string $subcontracting_variance
 * @property string $overhead_absorption_variance
 * @property string $total_variance
 */
final class ProductionCostVarianceBreakdown extends BaseEnterpriseModel
{
    protected $table = 'production_cost_variance_breakdowns';

    protected function casts(): array
    {
        return [
            'standard_cost_for_output' => 'decimal:4',
            'actual_cost' => 'decimal:4',
            'material_usage_variance' => 'decimal:4',
            'material_price_variance' => 'decimal:4',
            'scrap_yield_variance' => 'decimal:4',
            'labor_efficiency_variance' => 'decimal:4',
            'labor_rate_variance' => 'decimal:4',
            'machine_efficiency_variance' => 'decimal:4',
            'machine_rate_variance' => 'decimal:4',
            'subcontracting_variance' => 'decimal:4',
            'overhead_absorption_variance' => 'decimal:4',
            'total_variance' => 'decimal:4',
            'settled_on' => 'date',
        ];
    }
}
