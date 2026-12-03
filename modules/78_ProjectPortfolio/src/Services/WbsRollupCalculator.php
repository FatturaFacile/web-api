<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Services;

use Illuminate\Support\Collection;
use Modules\ProjectPortfolio\Models\Project;
use Modules\ProjectPortfolio\Models\WbsNode;

final class WbsRollupCalculator
{
    /**
     * Recalculate hierarchical WBS codes (1, 1.1, 1.1.1) and bottom-up roll-up totals.
     */
    public function recalculate(Project $project): void
    {
        /** @var Collection<int, WbsNode> $nodes */
        $nodes = WbsNode::query()
            ->where('project_id', $project->id)
            ->orderBy('sort_order')
            ->orderBy('created_at')
            ->get();

        if ($nodes->isEmpty()) {
            $project->update([
                'planned_hours' => 0,
                'actual_hours' => 0,
                'planned_cost' => 0,
                'actual_cost' => 0,
                'planned_revenue' => 0,
                'percent_complete' => 0,
            ]);

            return;
        }

        /** @var array<string, list<WbsNode>> $childrenByParent */
        $childrenByParent = [];
        foreach ($nodes as $node) {
            $parentKey = $node->parent_node_id ?? '__root__';
            $childrenByParent[$parentKey][] = $node;
        }

        $this->assignWbsCodes($childrenByParent, '__root__', '');
        $this->rollupRecursive($childrenByParent, '__root__');

        $roots = $childrenByParent['__root__'] ?? [];
        $totalPlannedHours = 0.0;
        $totalActualHours = 0.0;
        $totalPlannedCost = 0.0;
        $totalActualCost = 0.0;
        $totalPlannedRevenue = 0.0;
        $weightedProgress = 0.0;
        $simpleProgress = 0.0;

        foreach ($roots as $root) {
            $ph = (float) $root->planned_hours;
            $totalPlannedHours += $ph;
            $totalActualHours += (float) $root->actual_hours;
            $totalPlannedCost += (float) $root->planned_cost;
            $totalActualCost += (float) $root->actual_cost;
            $totalPlannedRevenue += (float) $root->planned_revenue;
            $weightedProgress += $ph * (float) $root->percent_complete;
            $simpleProgress += (float) $root->percent_complete;
        }

        $rootCount = count($roots);
        $projectPercent = $totalPlannedHours > 0
            ? round($weightedProgress / $totalPlannedHours, 2)
            : ($rootCount > 0 ? round($simpleProgress / $rootCount, 2) : 0.0);

        $project->update([
            'planned_hours' => round($totalPlannedHours, 2),
            'actual_hours' => round($totalActualHours, 2),
            'planned_cost' => round($totalPlannedCost, 2),
            'actual_cost' => round($totalActualCost, 2),
            'planned_revenue' => round($totalPlannedRevenue, 2),
            'percent_complete' => $projectPercent,
        ]);
    }

    /**
     * @param  array<string, list<WbsNode>>  $childrenByParent
     */
    private function assignWbsCodes(array $childrenByParent, string $parentKey, string $prefix): void
    {
        $children = $childrenByParent[$parentKey] ?? [];
        foreach ($children as $index => $child) {
            $code = $prefix === '' ? (string) ($index + 1) : $prefix.'.'.($index + 1);
            if ($child->wbs_code !== $code) {
                $child->wbs_code = $code;
                $child->save();
            }
            $this->assignWbsCodes($childrenByParent, (string) $child->id, $code);
        }
    }

    /**
     * @param  array<string, list<WbsNode>>  $childrenByParent
     */
    private function rollupRecursive(array $childrenByParent, string $parentKey): void
    {
        $children = $childrenByParent[$parentKey] ?? [];
        foreach ($children as $node) {
            $nodeId = (string) $node->id;
            $subChildren = $childrenByParent[$nodeId] ?? [];
            if ($subChildren === []) {
                continue;
            }

            $this->rollupRecursive($childrenByParent, $nodeId);

            $plannedHours = 0.0;
            $actualHours = 0.0;
            $plannedCost = 0.0;
            $actualCost = 0.0;
            $plannedRevenue = 0.0;
            $weightedProgress = 0.0;
            $simpleProgress = 0.0;
            $minStart = null;
            $maxEnd = null;

            foreach ($subChildren as $child) {
                $ph = (float) $child->planned_hours;
                $plannedHours += $ph;
                $actualHours += (float) $child->actual_hours;
                $plannedCost += (float) $child->planned_cost;
                $actualCost += (float) $child->actual_cost;
                $plannedRevenue += (float) $child->planned_revenue;
                $weightedProgress += $ph * (float) $child->percent_complete;
                $simpleProgress += (float) $child->percent_complete;

                if ($child->start_date !== null) {
                    $startStr = $child->start_date->format('Y-m-d');
                    if ($minStart === null || $startStr < $minStart) {
                        $minStart = $startStr;
                    }
                }
                if ($child->end_date !== null) {
                    $endStr = $child->end_date->format('Y-m-d');
                    if ($maxEnd === null || $endStr > $maxEnd) {
                        $maxEnd = $endStr;
                    }
                }
            }

            // $subChildren is never empty here: nodes without children are skipped above.
            $percentComplete = $plannedHours > 0
                ? round($weightedProgress / $plannedHours, 2)
                : round($simpleProgress / count($subChildren), 2);

            $node->update([
                'planned_hours' => round($plannedHours, 2),
                'actual_hours' => round($actualHours, 2),
                'planned_cost' => round($plannedCost, 2),
                'actual_cost' => round($actualCost, 2),
                'planned_revenue' => round($plannedRevenue, 2),
                'percent_complete' => $percentComplete,
                'start_date' => $minStart ?? $node->start_date,
                'end_date' => $maxEnd ?? $node->end_date,
            ]);
        }
    }
}
