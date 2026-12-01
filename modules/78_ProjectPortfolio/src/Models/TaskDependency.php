<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Traits\BelongsToTenant;
use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\ProjectPortfolio\Enums\DependencyType;

final class TaskDependency extends BaseEnterpriseModel
{
    use BelongsToTenant;
    use HasFactory;
    use HasUuids;

    protected $table = 'task_dependencies';

    /** @var list<string> */
    protected $fillable = [
        'tenant_id',
        'project_id',
        'predecessor_node_id',
        'successor_node_id',
        'dependency_type',
        'lag_days',
    ];

    /** @return array<string, string> */
    protected function casts(): array
    {
        return [
            'dependency_type' => DependencyType::class,
            'lag_days' => 'integer',
        ];
    }

    /** @return BelongsTo<Project, $this> */
    public function project(): BelongsTo
    {
        return $this->belongsTo(Project::class, 'project_id');
    }

    /** @return BelongsTo<WbsNode, $this> */
    public function predecessor(): BelongsTo
    {
        return $this->belongsTo(WbsNode::class, 'predecessor_node_id');
    }

    /** @return BelongsTo<WbsNode, $this> */
    public function successor(): BelongsTo
    {
        return $this->belongsTo(WbsNode::class, 'successor_node_id');
    }
}
