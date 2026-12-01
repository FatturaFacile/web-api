<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Traits\BelongsToTenant;
use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Database\Eloquent\SoftDeletes;
use Modules\ProjectPortfolio\Enums\KanbanStatus;
use Modules\ProjectPortfolio\Enums\WbsNodeType;

final class WbsNode extends BaseEnterpriseModel
{
    use BelongsToTenant;
    use HasFactory;
    use HasUuids;
    use SoftDeletes;

    protected $table = 'wbs_nodes';

    /** @var list<string> */
    protected $fillable = [
        'tenant_id',
        'project_id',
        'parent_node_id',
        'wbs_code',
        'sort_order',
        'title',
        'description',
        'assigned_role',
        'assignee_id',
        'node_type',
        'duration_days',
        'planned_hours',
        'actual_hours',
        'planned_cost',
        'actual_cost',
        'planned_revenue',
        'start_date',
        'end_date',
        'percent_complete',
        'kanban_status',
        'early_start',
        'early_finish',
        'late_start',
        'late_finish',
        'total_float_days',
        'free_float_days',
        'is_critical',
    ];

    /** @return array<string, string> */
    protected function casts(): array
    {
        return [
            'node_type' => WbsNodeType::class,
            'kanban_status' => KanbanStatus::class,
            'sort_order' => 'integer',
            'duration_days' => 'integer',
            'planned_hours' => 'decimal:2',
            'actual_hours' => 'decimal:2',
            'planned_cost' => 'decimal:2',
            'actual_cost' => 'decimal:2',
            'planned_revenue' => 'decimal:2',
            'start_date' => 'date',
            'end_date' => 'date',
            'percent_complete' => 'decimal:2',
            'early_start' => 'integer',
            'early_finish' => 'integer',
            'late_start' => 'integer',
            'late_finish' => 'integer',
            'total_float_days' => 'integer',
            'free_float_days' => 'integer',
            'is_critical' => 'boolean',
        ];
    }

    /** @return BelongsTo<Project, $this> */
    public function project(): BelongsTo
    {
        return $this->belongsTo(Project::class, 'project_id');
    }

    /** @return BelongsTo<WbsNode, $this> */
    public function parent(): BelongsTo
    {
        return $this->belongsTo(self::class, 'parent_node_id');
    }

    /** @return HasMany<WbsNode, $this> */
    public function children(): HasMany
    {
        return $this->hasMany(self::class, 'parent_node_id')->orderBy('sort_order');
    }
}
