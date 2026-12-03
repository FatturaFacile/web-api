<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Commands;

use Illuminate\Support\Facades\DB;
use Modules\ProjectPortfolio\Models\Project;
use Modules\ProjectPortfolio\Models\TaskDependency;
use Modules\ProjectPortfolio\Models\WbsNode;
use Modules\ProjectPortfolio\Services\CriticalPathEngine;
use Modules\ProjectPortfolio\Services\WbsRollupCalculator;

final readonly class DeleteWbsNodeCommand
{
    public function __construct(
        private WbsRollupCalculator $rollup,
        private CriticalPathEngine $cpm,
    ) {}

    public function handle(Project $project, WbsNode $node): void
    {
        DB::transaction(function () use ($project, $node): void {
            $idsToDelete = $this->collectDescendantIds((string) $node->id);
            $idsToDelete[] = (string) $node->id;

            TaskDependency::query()
                ->where('project_id', $project->id)
                ->where(function ($q) use ($idsToDelete): void {
                    $q->whereIn('predecessor_node_id', $idsToDelete)
                        ->orWhereIn('successor_node_id', $idsToDelete);
                })
                ->delete();

            WbsNode::query()
                ->whereIn('id', $idsToDelete)
                ->delete();

            $this->rollup->recalculate($project);
            $this->cpm->recalculate($project);
        });
    }

    /**
     * @return list<string>
     */
    private function collectDescendantIds(string $parentId): array
    {
        $children = WbsNode::query()
            ->where('parent_node_id', $parentId)
            ->pluck('id')
            ->map(static fn (mixed $id): string => (string) $id)
            ->all();

        $all = $children;
        foreach ($children as $childId) {
            $all = array_merge($all, $this->collectDescendantIds($childId));
        }

        return $all;
    }
}
