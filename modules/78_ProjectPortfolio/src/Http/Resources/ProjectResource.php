<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ProjectPortfolio\Models\Project;

/** @mixin Project */
final class ProjectResource extends JsonResource
{
    /** @return array<string, mixed> */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'tenant_id' => $this->tenant_id,
            'legal_entity_id' => $this->legal_entity_id,
            'project_code' => $this->project_code,
            'name' => $this->name,
            'description' => $this->description,
            'customer_id' => $this->customer_id,
            'project_manager_id' => $this->project_manager_id,
            'project_type' => $this->project_type->value,
            'billing_model' => $this->billing_model->value,
            'cost_center_id' => $this->cost_center_id,
            'start_date' => $this->start_date?->format('Y-m-d'),
            'target_end_date' => $this->target_end_date?->format('Y-m-d'),
            'status' => $this->status->value,
            'cup_code' => $this->cup_code,
            'cig_code' => $this->cig_code,
            'contract_number' => $this->contract_number,
            'convention_code' => $this->convention_code,
            'pa_document_type' => $this->pa_document_type?->value,
            'is_template' => $this->is_template,
            'template_name' => $this->template_name,
            'planned_hours' => (float) $this->planned_hours,
            'actual_hours' => (float) $this->actual_hours,
            'planned_cost' => (float) $this->planned_cost,
            'actual_cost' => (float) $this->actual_cost,
            'planned_revenue' => (float) $this->planned_revenue,
            'percent_complete' => (float) $this->percent_complete,
            'created_at' => $this->created_at?->toIso8601String(),
            'updated_at' => $this->updated_at?->toIso8601String(),
        ];
    }
}
