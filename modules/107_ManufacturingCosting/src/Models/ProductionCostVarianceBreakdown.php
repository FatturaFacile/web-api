<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Variance decomposition of a settled production order (scope order) or of one of its component / operation lines; a positive amount is unfavorable (actual above standard).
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
