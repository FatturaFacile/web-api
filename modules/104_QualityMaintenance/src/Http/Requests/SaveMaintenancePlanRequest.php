<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Requests;

use Illuminate\Validation\Rule;
use Modules\QualityMaintenance\Models\PlanExtension;

/**
 * Creates or changes a maintenance plan with its extension (recurrence, safety, skills, strategy) and checklist.
 */
final class SaveMaintenancePlanRequest extends QmcRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $required = $this->requiredWhenCreating();

        return [
            'plan_code' => $this->isCreating()
                ? ['sometimes', 'nullable', 'string', 'max:60', 'regex:/^[A-Za-z0-9_.-]+$/', Rule::unique('eam_maintenance_plans', 'plan_code')->where('tenant_id', $this->tenantId())->whereNull('deleted_at')]
                : ['sometimes', 'nullable', 'string'],
            'asset_id' => $this->isCreating() ? ['required', 'uuid', $this->ownRecord('eam_fixed_assets')] : ['sometimes', 'uuid'],
            'name' => [$required, 'string', 'max:200'],
            'maintenance_type' => ['sometimes', Rule::in(['preventive', 'predictive', 'condition_based', 'calibration'])],
            'strategy' => ['sometimes', Rule::in(PlanExtension::Strategies)],
            'trigger_type' => ['sometimes', Rule::in(['time', 'meter', 'time_or_meter'])],
            'meter_code' => ['nullable', 'string', 'max:40', 'regex:/^[A-Za-z0-9_.-]+$/', 'required_if:trigger_type,meter,time_or_meter'],
            'meter_interval_units' => ['nullable', 'numeric', 'gt:0', 'max:999999999999', 'required_if:trigger_type,meter,time_or_meter'],
            'recurrence_unit' => ['sometimes', Rule::in(PlanExtension::RecurrenceUnits)],
            'recurrence_interval' => ['sometimes', 'integer', 'min:1', 'max:3650'],
            'lead_time_days' => ['sometimes', 'integer', 'min:0', 'max:365'],
            'estimated_duration_hours' => ['sometimes', 'nullable', 'numeric', 'min:0', 'max:99999'],
            'estimated_cost' => ['sometimes', 'nullable', 'numeric', 'min:0', 'max:999999999999'],
            'next_due_date' => ['sometimes', 'nullable', 'date'],
            'is_active' => ['sometimes', 'boolean'],
            'safety_instructions' => ['sometimes', 'nullable', 'string', 'max:10000'],
            'loto_required' => ['sometimes', 'boolean'],
            'required_skills' => ['sometimes', 'nullable', 'array', 'max:50'],
            'required_skills.*' => ['string', 'max:120'],
            'checklist' => ['sometimes', 'nullable', 'array', 'max:200'],
            'checklist.*.title' => ['required', 'string', 'max:250'],
            'checklist.*.required' => ['nullable', 'boolean'],
            'checklist.*.sort' => ['nullable', 'integer', 'min:0'],
        ];
    }
}
