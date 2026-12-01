<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Commands;

use Illuminate\Support\Facades\DB;
use Modules\ProjectPortfolio\Models\Project;
use Modules\ProjectPortfolio\Models\WbsNode;
use Modules\ProjectPortfolio\Services\WbsRollupCalculator;

final readonly class MoveOrReorderWbsNodeCommand
{
    public function __construct(
        private WbsRollupCalculator $rollup,
    ) {}

    public function handle(Project $project, WbsNode $node, ?string $newParentId, int $newSortOrder): WbsNode
    {
        return DB::transaction(function () use ($project, $node, $newParentId, $newSortOrder): WbsNode {
            $node->update([
                'parent_node_id' => $newParentId,
                'sort_order' => $newSortOrder,
            ]);

            $this->rollup->recalculate($project);

            return $node->fresh() ?? $node;
        });
    }
}
