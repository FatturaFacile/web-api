<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Commands;

use Illuminate\Support\Facades\DB;
use Modules\ProjectPortfolio\Enums\DependencyType;
use Modules\ProjectPortfolio\Models\Project;
use Modules\ProjectPortfolio\Models\TaskDependency;
use Modules\ProjectPortfolio\Services\CriticalPathEngine;

final readonly class UpdateTaskDependencyCommand
{
    public function __construct(
        private CriticalPathEngine $cpm,
    ) {}

    public function handle(
        Project $project,
        TaskDependency $dependency,
        DependencyType $dependencyType,
        int $lagDays,
    ): TaskDependency {
        return DB::transaction(function () use ($project, $dependency, $dependencyType, $lagDays): TaskDependency {
            $dependency->update([
                'dependency_type' => $dependencyType,
                'lag_days' => $lagDays,
            ]);

            $this->cpm->recalculate($project);

            return $dependency->fresh() ?? $dependency;
        });
    }
}
