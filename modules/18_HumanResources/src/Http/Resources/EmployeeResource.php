<?php

declare(strict_types=1);

namespace Modules\HumanResources\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\HumanResources\Contracts\EmployeeSwissPermitReaderInterface;
use Modules\HumanResources\Models\Employee;
use Modules\Platform\Identity\Http\Concerns\MasksSensitiveFields;

/** Salary and cost rate follow the field policies of the caller (resource `hr.employee`). */
final class EmployeeResource extends JsonResource
{
    use MasksSensitiveFields;

    public function toArray(Request $request): array
    {
        /** @var Employee $employee */
        $employee = $this->resource;

        return $this->maskFields($request, 'hr.employee', [
            'id' => $this->id,
            'tenant_id' => $this->tenant_id,
            'user_id' => $this->user_id,
            'employee_number' => $this->employee_number,
            'first_name' => $this->first_name,
            'last_name' => $this->last_name,
            'full_name' => $this->full_name,
            'work_email' => $this->work_email,
            'department_id' => $this->department_id,
            'team_id' => $this->team_id,
            'business_unit_id' => $this->business_unit_id,
            'cost_center_id' => $this->cost_center_id,
            'position_id' => $this->position_id,
            'job_grade_id' => $this->job_grade_id,
            'manager_id' => $this->manager_id,
            'employment_status' => $this->employment_status,
            'employment_type' => $this->employment_type,
            'hire_date' => $this->hire_date?->format('Y-m-d'),
            'probation_end_date' => $this->probation_end_date?->format('Y-m-d'),
            'termination_date' => $this->termination_date?->format('Y-m-d'),
            'base_annual_salary' => (float) $this->base_annual_salary,
            'hourly_cost_rate' => (float) $this->hourly_cost_rate,
            'currency' => $this->currency,
            'fte_ratio' => (float) $this->fte_ratio,
            'approval_status' => $this->approval_status,
            'is_locked' => (bool) $this->is_locked,
            'equipment_assigned' => $this->equipment_assigned ?? [],
            'created_at' => $this->created_at?->toIso8601String(),
            'is_eu_eea_ch_citizen' => $employee->is_eu_eea_ch_citizen,
            'status_period' => [
                'started_on' => $employee->status_started_on?->format('Y-m-d'),
                'ends_on' => $employee->status_ends_on?->format('Y-m-d'),
                'reason' => $employee->status_reason,
                'previous_status' => $employee->status_previous,
            ],
            'emergency_contacts' => EmergencyContactResource::collection($this->whenLoaded('emergencyContacts')),
            'residence_permits' => ResidencePermitResource::collection($this->whenLoaded('residencePermits')),
            'swiss_permit' => $this->when($employee->relationLoaded('residencePermits') && app()->bound(EmployeeSwissPermitReaderInterface::class), fn () => app(EmployeeSwissPermitReaderInterface::class)->forEmployee((string) $employee->id)),
        ]);
    }
}
