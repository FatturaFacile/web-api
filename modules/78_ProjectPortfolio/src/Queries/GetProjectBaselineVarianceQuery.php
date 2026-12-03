<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Queries;

use Carbon\CarbonImmutable;
use Modules\ProjectPortfolio\Models\Project;
use Modules\ProjectPortfolio\Models\ProjectBaseline;
use Modules\ProjectPortfolio\Models\WbsNode;

final readonly class GetProjectBaselineVarianceQuery
{
    /**
     * @return array{
     *     baseline: ProjectBaseline,
     *     summary: array<string, float|int>,
     *     rows: list<array<string, mixed>>
     * }
     */
    public function handle(Project $project, ProjectBaseline $baseline): array
    {
        $snapshot = $baseline->snapshot_json;
        /** @var list<array<string, mixed>> $baselineNodes */
        $baselineNodes = $snapshot['nodes'] ?? [];
        $baselineById = [];
        foreach ($baselineNodes as $bNode) {
            $baselineById[(string) $bNode['id']] = $bNode;
        }

        $currentNodes = WbsNode::query()
            ->where('project_id', $project->id)
            ->orderBy('sort_order')
            ->get();

        $rows = [];
        $totalHoursVariance = 0.0;
        $totalCostVariance = 0.0;

        foreach ($currentNodes as $node) {
            $b = $baselineById[(string) $node->id] ?? null;
            $bHours = $b !== null ? (float) ($b['planned_hours'] ?? 0) : 0.0;
            $bCost = $b !== null ? (float) ($b['planned_cost'] ?? 0) : 0.0;
            $bEnd = $b['end_date'] ?? null;

            $hoursVar = round((float) $node->planned_hours - $bHours, 2);
            $costVar = round((float) $node->planned_cost - $bCost, 2);
            $scheduleVarDays = 0;

            if ($bEnd !== null && $node->end_date !== null) {
                $scheduleVarDays = (int) CarbonImmutable::parse((string) $bEnd)
                    ->diffInDays(CarbonImmutable::parse($node->end_date->format('Y-m-d')), false);
            }

            $totalHoursVariance += $hoursVar;
            $totalCostVariance += $costVar;

            $rows[] = [
                'node_id' => (string) $node->id,
                'wbs_code' => $node->wbs_code,
                'title' => $node->title,
                'baseline_start_date' => $b['start_date'] ?? null,
                'baseline_end_date' => $bEnd,
                'current_start_date' => $node->start_date?->format('Y-m-d'),
                'current_end_date' => $node->end_date?->format('Y-m-d'),
                'schedule_variance_days' => $scheduleVarDays,
                'baseline_planned_hours' => $bHours,
                'current_planned_hours' => (float) $node->planned_hours,
                'hours_variance' => $hoursVar,
                'baseline_planned_cost' => $bCost,
                'current_planned_cost' => (float) $node->planned_cost,
                'cost_variance' => $costVar,
            ];
        }

        return [
            'baseline' => $baseline,
            'summary' => [
                'total_hours_variance' => round($totalHoursVariance, 2),
                'total_cost_variance' => round($totalCostVariance, 2),
                'nodes_compared' => count($rows),
            ],
            'rows' => $rows,
        ];
    }
}
