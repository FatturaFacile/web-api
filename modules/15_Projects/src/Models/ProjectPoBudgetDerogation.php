<?php

declare(strict_types=1);

namespace Modules\Projects\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\Projects\Enums\PoDerogationStatus;
use Modules\Projects\Enums\ProjectCostCategory;

/**
 * @property string $id
 * @property string $tenant_id
 * @property string $project_id
 * @property string $wbs_node_id
 * @property string $purchase_order_id
 * @property ProjectCostCategory $cost_category
 * @property string $requested_amount
 * @property string $authorized_budget
 * @property string $current_exposure
 * @property string $overrun_amount
 * @property PoDerogationStatus $status
 * @property string|null $decided_by
 * @property CarbonInterface|null $decided_at
 * @property string|null $decision_notes
 * @property string|null $change_order_id
 */
final class ProjectPoBudgetDerogation extends BaseEnterpriseModel
{
    protected $table = 'project_po_budget_derogations';

    protected $fillable = [
        'tenant_id',
        'project_id',
        'wbs_node_id',
        'purchase_order_id',
        'cost_category',
        'requested_amount',
        'authorized_budget',
        'current_exposure',
        'overrun_amount',
        'status',
        'decided_by',
        'decided_at',
        'decision_notes',
        'change_order_id',
    ];

    protected function casts(): array
    {
        return [
            'cost_category' => ProjectCostCategory::class,
            'requested_amount' => 'decimal:4',
            'authorized_budget' => 'decimal:4',
            'current_exposure' => 'decimal:4',
            'overrun_amount' => 'decimal:4',
            'status' => PoDerogationStatus::class,
            'decided_at' => 'datetime',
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
}
