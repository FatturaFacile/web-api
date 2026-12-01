<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ProjectPortfolio\Models\WbsNode;

/** @mixin WbsNode */
final class WbsNodeResource extends JsonResource
{
    /** @return array<string, mixed> */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'tenant_id' => $this->tenant_id,
            'project_id' => $this->project_id,
            'parent_node_id' => $this->parent_node_id,
            'wbs_code' => $this->wbs_code,
            'sort_order' => $this->sort_order,
            'title' => $this->title,
            'description' => $this->description,
            'assigned_role' => $this->assigned_role,
            'assignee_id' => $this->assignee_id,
            'node_type' => $this->node_type->value,
            'duration_days' => $this->duration_days,
            'planned_hours' => (float) $this->planned_hours,
            'actual_hours' => (float) $this->actual_hours,
            'planned_cost' => (float) $this->planned_cost,
            'actual_cost' => (float) $this->actual_cost,
            'planned_revenue' => (float) $this->planned_revenue,
            'start_date' => $this->start_date?->format('Y-m-d'),
            'end_date' => $this->end_date?->format('Y-m-d'),
            'percent_complete' => (float) $this->percent_complete,
            'kanban_status' => $this->kanban_status->value,
            'early_start' => $this->early_start,
            'early_finish' => $this->early_finish,
            'late_start' => $this->late_start,
            'late_finish' => $this->late_finish,
            'total_float_days' => $this->total_float_days,
            'free_float_days' => $this->free_float_days,
            'is_critical' => $this->is_critical,
        ];
    }
}
