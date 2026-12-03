<?php

declare(strict_types=1);

namespace Modules\Projects\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\Projects\Enums\ProjectCostCategory;

/**
 * @property string $id
 * @property string $tenant_id
 * @property string $baseline_budget_id
 * @property string $wbs_node_id
 * @property ProjectCostCategory $cost_category
 * @property string $budgeted_qty
 * @property string $budgeted_unit_cost
 * @property string $total_baseline_cost
 * @property string $approved_variations
 * @property string $revised_budget
 * @property string|null $manual_etc_override
 */
final class ProjectBaselineWbsCostLine extends BaseEnterpriseModel
{
    protected $table = 'project_baseline_wbs_cost_lines';

    protected $fillable = [
        'tenant_id',
        'baseline_budget_id',
        'wbs_node_id',
        'cost_category',
        'budgeted_qty',
        'budgeted_unit_cost',
        'total_baseline_cost',
        'approved_variations',
        'revised_budget',
        'manual_etc_override',
    ];

    protected function casts(): array
    {
        return [
            'cost_category' => ProjectCostCategory::class,
            'budgeted_qty' => 'decimal:4',
            'budgeted_unit_cost' => 'decimal:4',
            'total_baseline_cost' => 'decimal:4',
            'approved_variations' => 'decimal:4',
            'revised_budget' => 'decimal:4',
            'manual_etc_override' => 'decimal:4',
        ];
    }

    public function baselineBudget(): BelongsTo
    {
        return $this->belongsTo(ProjectBaselineBudgetAndRevision::class, 'baseline_budget_id');
    }

    public function wbsNode(): BelongsTo
    {
        return $this->belongsTo(ProjectWbsNode::class, 'wbs_node_id');
    }
}
