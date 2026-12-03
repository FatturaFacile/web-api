<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Commands;

use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Modules\ProjectPortfolio\Models\Project;
use Modules\ProjectPortfolio\Models\ProjectBaseline;
use Modules\ProjectPortfolio\Models\WbsNode;

final readonly class CaptureProjectBaselineCommand
{
    public function handle(Project $project, string $name, ?string $capturedBy = null): ProjectBaseline
    {
        return DB::transaction(static function () use ($project, $name, $capturedBy): ProjectBaseline {
            $nextNumber = (int) ProjectBaseline::query()
                ->where('project_id', $project->id)
                ->max('baseline_number') + 1;

            $nodes = WbsNode::query()
                ->where('project_id', $project->id)
                ->orderBy('sort_order')
                ->get()
                ->map(static fn (WbsNode $n): array => [
                    'id' => (string) $n->id,
                    'wbs_code' => $n->wbs_code,
                    'title' => $n->title,
                    'node_type' => $n->node_type->value,
                    'start_date' => $n->start_date?->format('Y-m-d'),
                    'end_date' => $n->end_date?->format('Y-m-d'),
                    'duration_days' => $n->duration_days,
                    'planned_hours' => (float) $n->planned_hours,
                    'planned_cost' => (float) $n->planned_cost,
                    'planned_revenue' => (float) $n->planned_revenue,
                ])
                ->values()
                ->all();

            /** @var ProjectBaseline $baseline */
            $baseline = ProjectBaseline::query()->create([
                'tenant_id' => $project->tenant_id,
                'project_id' => $project->id,
                'baseline_number' => $nextNumber,
                'name' => $name,
                'captured_at' => CarbonImmutable::now(),
                'captured_by' => $capturedBy,
                'snapshot_json' => [
                    'project' => [
                        'start_date' => $project->start_date?->format('Y-m-d'),
                        'target_end_date' => $project->target_end_date?->format('Y-m-d'),
                        'planned_hours' => (float) $project->planned_hours,
                        'planned_cost' => (float) $project->planned_cost,
                        'planned_revenue' => (float) $project->planned_revenue,
                    ],
                    'nodes' => $nodes,
                ],
            ]);

            return $baseline;
        });
    }
}
