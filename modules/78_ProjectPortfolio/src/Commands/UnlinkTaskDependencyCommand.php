<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Commands;

use Illuminate\Support\Facades\DB;
use Modules\ProjectPortfolio\Models\Project;
use Modules\ProjectPortfolio\Models\TaskDependency;
use Modules\ProjectPortfolio\Services\CriticalPathEngine;

final readonly class UnlinkTaskDependencyCommand
{
    public function __construct(
        private CriticalPathEngine $cpm,
    ) {}

    public function handle(Project $project, TaskDependency $dependency): void
    {
        DB::transaction(function () use ($project, $dependency): void {
            $dependency->delete();
            $this->cpm->recalculate($project);
        });
    }
}
