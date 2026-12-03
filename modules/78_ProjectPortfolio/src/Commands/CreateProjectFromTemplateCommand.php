<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Commands;

use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Modules\ProjectPortfolio\Enums\ProjectStatus;
use Modules\ProjectPortfolio\Models\Project;
use Modules\ProjectPortfolio\Models\TaskDependency;
use Modules\ProjectPortfolio\Models\WbsNode;
use Modules\ProjectPortfolio\Services\CriticalPathEngine;
use Modules\ProjectPortfolio\Services\WbsRollupCalculator;

final readonly class CreateProjectFromTemplateCommand
{
    public function __construct(
        private WbsRollupCalculator $rollup,
        private CriticalPathEngine $cpm,
    ) {}

    /**
     * @param  array<string, mixed>  $overrides
     */
    public function handle(Project $template, array $overrides): Project
    {
        return DB::transaction(function () use ($template, $overrides): Project {
            $newStartDate = isset($overrides['start_date'])
                ? CarbonImmutable::parse((string) $overrides['start_date'])
                : CarbonImmutable::today();

            $templateStart = $template->start_date !== null
                ? CarbonImmutable::parse($template->start_date->format('Y-m-d'))
                : $newStartDate;

            $offsetDays = (int) $templateStart->diffInDays($newStartDate, false);

            /** @var Project $project */
            $project = Project::query()->create([
                'tenant_id' => $template->tenant_id,
                'legal_entity_id' => $overrides['legal_entity_id'] ?? $template->legal_entity_id,
                'project_code' => $overrides['project_code'],
                'name' => $overrides['name'] ?? $template->name,
                'description' => $overrides['description'] ?? $template->description,
                'customer_id' => $overrides['customer_id'] ?? $template->customer_id,
                'project_manager_id' => $overrides['project_manager_id'] ?? $template->project_manager_id,
                'project_type' => $overrides['project_type'] ?? $template->project_type,
                'billing_model' => $overrides['billing_model'] ?? $template->billing_model,
                'cost_center_id' => $overrides['cost_center_id'] ?? $template->cost_center_id,
                'start_date' => $newStartDate->format('Y-m-d'),
                'target_end_date' => $template->target_end_date !== null
                    ? CarbonImmutable::parse($template->target_end_date->format('Y-m-d'))->addDays($offsetDays)->format('Y-m-d')
                    : null,
                'status' => $overrides['status'] ?? ProjectStatus::Planning,
                'cup_code' => $overrides['cup_code'] ?? $template->cup_code,
                'cig_code' => $overrides['cig_code'] ?? $template->cig_code,
                'contract_number' => $overrides['contract_number'] ?? $template->contract_number,
                'convention_code' => $overrides['convention_code'] ?? $template->convention_code,
                'pa_document_type' => $overrides['pa_document_type'] ?? $template->pa_document_type,
                'is_template' => false,
            ]);

            $templateNodes = WbsNode::query()
                ->where('project_id', $template->id)
                ->orderBy('sort_order')
                ->get();

            /** @var array<string, string> $nodeIdMap */
            $nodeIdMap = [];
            foreach ($templateNodes as $tNode) {
                $newNode = WbsNode::query()->create([
                    'tenant_id' => $project->tenant_id,
                    'project_id' => $project->id,
                    'parent_node_id' => null,
                    'wbs_code' => $tNode->wbs_code,
                    'sort_order' => $tNode->sort_order,
                    'title' => $tNode->title,
                    'description' => $tNode->description,
                    'assigned_role' => $tNode->assigned_role,
                    'node_type' => $tNode->node_type,
                    'duration_days' => $tNode->duration_days,
                    'planned_hours' => $tNode->planned_hours,
                    'planned_cost' => $tNode->planned_cost,
                    'planned_revenue' => $tNode->planned_revenue,
                    'start_date' => $tNode->start_date !== null
                        ? CarbonImmutable::parse($tNode->start_date->format('Y-m-d'))->addDays($offsetDays)->format('Y-m-d')
                        : null,
                    'end_date' => $tNode->end_date !== null
                        ? CarbonImmutable::parse($tNode->end_date->format('Y-m-d'))->addDays($offsetDays)->format('Y-m-d')
                        : null,
                    'percent_complete' => 0,
                    'kanban_status' => 'todo',
                ]);
                $nodeIdMap[(string) $tNode->id] = (string) $newNode->id;
            }

            foreach ($templateNodes as $tNode) {
                if ($tNode->parent_node_id !== null && isset($nodeIdMap[(string) $tNode->parent_node_id])) {
                    WbsNode::query()
                        ->where('id', $nodeIdMap[(string) $tNode->id])
                        ->update(['parent_node_id' => $nodeIdMap[(string) $tNode->parent_node_id]]);
                }
            }

            $templateDeps = TaskDependency::query()
                ->where('project_id', $template->id)
                ->get();

            foreach ($templateDeps as $tDep) {
                $predId = $nodeIdMap[(string) $tDep->predecessor_node_id] ?? null;
                $succId = $nodeIdMap[(string) $tDep->successor_node_id] ?? null;
                if ($predId !== null && $succId !== null) {
                    TaskDependency::query()->create([
                        'tenant_id' => $project->tenant_id,
                        'project_id' => $project->id,
                        'predecessor_node_id' => $predId,
                        'successor_node_id' => $succId,
                        'dependency_type' => $tDep->dependency_type,
                        'lag_days' => $tDep->lag_days,
                    ]);
                }
            }

            $this->rollup->recalculate($project);
            $this->cpm->recalculate($project);

            return $project->fresh() ?? $project;
        });
    }
}
