<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Commands;

use Illuminate\Support\Facades\DB;
use Modules\ProjectPortfolio\Models\Project;
use Modules\ProjectPortfolio\Models\WbsNode;
use Modules\ProjectPortfolio\Services\CriticalPathEngine;
use Modules\ProjectPortfolio\Services\WbsRollupCalculator;

final readonly class CreateOrUpdateWbsNodeCommand
{
    public function __construct(
        private WbsRollupCalculator $rollup,
        private CriticalPathEngine $cpm,
    ) {}

    /**
     * @param  array<string, mixed>  $data
     */
    public function handle(Project $project, array $data, ?WbsNode $existingNode = null): WbsNode
    {
        return DB::transaction(function () use ($project, $data, $existingNode): WbsNode {
            if ($existingNode !== null) {
                $existingNode->update($data);
                $node = $existingNode->fresh() ?? $existingNode;
            } else {
                $maxOrder = (int) WbsNode::query()
                    ->where('project_id', $project->id)
                    ->where('parent_node_id', $data['parent_node_id'] ?? null)
                    ->max('sort_order');

                /** @var WbsNode $node */
                $node = WbsNode::query()->create(array_merge($data, [
                    'tenant_id' => $project->tenant_id,
                    'project_id' => $project->id,
                    'wbs_code' => $data['wbs_code'] ?? '1',
                    'sort_order' => $data['sort_order'] ?? ($maxOrder + 1),
                ]));
            }

            $this->rollup->recalculate($project);
            $this->cpm->recalculate($project);

            return $node->fresh() ?? $node;
        });
    }
}
