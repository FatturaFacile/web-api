<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Queries;

use Illuminate\Database\Eloquent\Collection;
use Modules\ProjectPortfolio\Models\Project;
use Modules\ProjectPortfolio\Models\ProjectBaseline;
use Modules\ProjectPortfolio\Models\TaskDependency;
use Modules\ProjectPortfolio\Models\WbsNode;

final readonly class GetProjectGanttTreeQuery
{
    /**
     * @return array{
     *     project: Project,
     *     nodes: Collection<int, WbsNode>,
     *     dependencies: Collection<int, TaskDependency>,
     *     baselines: Collection<int, ProjectBaseline>
     * }
     */
    public function handle(Project $project): array
    {
        $nodes = WbsNode::query()
            ->where('project_id', $project->id)
            ->orderBy('sort_order')
            ->orderBy('wbs_code')
            ->get();

        $dependencies = TaskDependency::query()
            ->where('project_id', $project->id)
            ->get();

        $baselines = ProjectBaseline::query()
            ->where('project_id', $project->id)
            ->orderByDesc('baseline_number')
            ->get();

        return [
            'project' => $project,
            'nodes' => $nodes,
            'dependencies' => $dependencies,
            'baselines' => $baselines,
        ];
    }
}
