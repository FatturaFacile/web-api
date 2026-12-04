<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\GrantsInnovation\Models\RdInnosuisseTimesheet;

/**
 * @mixin RdInnosuisseTimesheet
 */
final class TimesheetResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->id,
            'project_id' => filled($this->project_id) ? (string) $this->project_id : null,
            'employee_id' => filled($this->employee_id) ? (string) $this->employee_id : null,
            'period_year' => $this->period_year,
            'period_month' => $this->period_month,
            'contribution_type' => $this->contribution_type->value,
            'role_category' => $this->role_category,
            'hours_logged' => is_numeric($this->hours_logged) ? (float) $this->hours_logged : null,
            'total_employee_worked_hours_month' => is_numeric($this->total_employee_worked_hours_month) ? (float) $this->total_employee_worked_hours_month : null,
            'actual_hourly_employer_cost' => is_numeric($this->actual_hourly_employer_cost) ? (float) $this->actual_hourly_employer_cost : null,
            'cost_breakdown' => $this->cost_breakdown,
            'innosuisse_max_hourly_cap' => is_numeric($this->innosuisse_max_hourly_cap) ? (float) $this->innosuisse_max_hourly_cap : null,
            'applied_hourly_rate' => is_numeric($this->applied_hourly_rate) ? (float) $this->applied_hourly_rate : null,
            'total_eligible_cost' => is_numeric($this->total_eligible_cost) ? (float) $this->total_eligible_cost : null,
            'double_dipping_verified' => $this->double_dipping_verified,
            'researcher_signed_at' => $this->researcher_signed_at?->toIso8601String(),
            'researcher_signature_hash' => $this->researcher_signature_hash,
            'pm_signed_at' => $this->pm_signed_at?->toIso8601String(),
            'pm_signature_hash' => $this->pm_signature_hash,
            'status' => $this->status->value,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
