<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\GrantsInnovation\Models\InnovationProject;

/**
 * @mixin InnovationProject
 */
final class ProjectResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->id,
            'company_id' => filled($this->company_id) ? (string) $this->company_id : null,
            'code' => $this->code,
            'title' => $this->title,
            'project_type' => $this->project_type->value,
            'cup_code' => $this->cup_code,
            'granting_authority' => $this->granting_authority,
            'external_portal_ref' => $this->external_portal_ref,
            'statutory_clause_template' => $this->statutory_clause_template,
            'start_date' => $this->start_date?->toDateString(),
            'end_date' => $this->end_date?->toDateString(),
            'currency' => $this->currency,
            'total_approved_budget' => is_numeric($this->total_approved_budget) ? (float) $this->total_approved_budget : null,
            'approved_grant_amount' => is_numeric($this->approved_grant_amount) ? (float) $this->approved_grant_amount : null,
            'cash_contribution_budget' => is_numeric($this->cash_contribution_budget) ? (float) $this->cash_contribution_budget : null,
            'in_kind_contribution_budget' => is_numeric($this->in_kind_contribution_budget) ? (float) $this->in_kind_contribution_budget : null,
            'double_dipping_strict_lock' => $this->double_dipping_strict_lock,
            'project_manager_user_id' => $this->project_manager_user_id,
            'status' => $this->status->value,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
