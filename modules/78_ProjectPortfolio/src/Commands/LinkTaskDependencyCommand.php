<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Commands;

use DomainException;
use Illuminate\Support\Facades\DB;
use Modules\ProjectPortfolio\Enums\DependencyType;
use Modules\ProjectPortfolio\Models\Project;
use Modules\ProjectPortfolio\Models\TaskDependency;
use Modules\ProjectPortfolio\Services\CriticalPathEngine;

final readonly class LinkTaskDependencyCommand
{
    public function __construct(
        private CriticalPathEngine $cpm,
    ) {}

    public function handle(
        Project $project,
        string $predecessorNodeId,
        string $successorNodeId,
        DependencyType $dependencyType = DependencyType::FS,
        int $lagDays = 0,
    ): TaskDependency {
        if ($this->cpm->wouldCreateCycle((string) $project->id, $predecessorNodeId, $successorNodeId)) {
            throw new DomainException('Adding this dependency would create a cycle in the project schedule.');
        }

        return DB::transaction(function () use ($project, $predecessorNodeId, $successorNodeId, $dependencyType, $lagDays): TaskDependency {
            /** @var TaskDependency $dep */
            $dep = TaskDependency::query()->create([
                'tenant_id' => $project->tenant_id,
                'project_id' => $project->id,
                'predecessor_node_id' => $predecessorNodeId,
                'successor_node_id' => $successorNodeId,
                'dependency_type' => $dependencyType,
                'lag_days' => $lagDays,
            ]);

            $this->cpm->recalculate($project);

            return $dep;
        });
    }
}
