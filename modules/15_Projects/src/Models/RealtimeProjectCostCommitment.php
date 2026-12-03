<?php

declare(strict_types=1);

namespace Modules\Projects\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\Projects\Enums\ProjectCostCategory;

/**
 * Tracks real-time project cost commitments without double-counting across PO -> DDT -> Invoice transitions.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $project_id
 * @property string $wbs_node_id
 * @property ProjectCostCategory $cost_category
 * @property string $committed_uninvoiced_amount
 * @property string $received_uninvoiced_accrual_amount
 * @property string $actual_invoiced_or_labor_amount
 */
final class RealtimeProjectCostCommitment extends BaseEnterpriseModel
{
    protected $table = 'realtime_project_cost_commitments';

    protected $fillable = [
        'tenant_id',
        'project_id',
        'wbs_node_id',
        'cost_category',
        'committed_uninvoiced_amount',
        'received_uninvoiced_accrual_amount',
        'actual_invoiced_or_labor_amount',
    ];

    protected function casts(): array
    {
        return [
            'cost_category' => ProjectCostCategory::class,
            'committed_uninvoiced_amount' => 'decimal:4',
            'received_uninvoiced_accrual_amount' => 'decimal:4',
            'actual_invoiced_or_labor_amount' => 'decimal:4',
        ];
    }

    public function project(): BelongsTo
    {
        return $this->belongsTo(Project::class, 'project_id');
    }

    public function wbsNode(): BelongsTo
    {
        return $this->belongsTo(ProjectWbsNode::class, 'wbs_node_id');
    }

    public function totalExposure(): float
    {
        return (float) $this->committed_uninvoiced_amount
            + (float) $this->received_uninvoiced_accrual_amount
            + (float) $this->actual_invoiced_or_labor_amount;
    }
}
