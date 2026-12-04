<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Requests;

use Illuminate\Validation\Rule;
use Modules\QualityMaintenance\Models\WorkOrderDetail;

/**
 * Opens a maintenance work order (POST) or changes the details of an open one (PUT .../details).
 */
final class SaveWorkOrderRequest extends QmcRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $creating = $this->isCreating();

        return [
            'asset_id' => $creating ? ['required', 'uuid', $this->ownRecord('eam_fixed_assets')] : ['prohibited'],
            'kind' => $creating ? ['required', Rule::in(WorkOrderDetail::Kinds)] : ['prohibited'],
            'plan_id' => $creating ? ['sometimes', 'nullable', 'uuid', $this->ownRecord('eam_maintenance_plans')] : ['prohibited'],
            'draft' => $creating ? ['sometimes', 'boolean'] : ['prohibited'],
            'tasks' => $creating ? ['sometimes', 'array', 'max:200'] : ['prohibited'],
            'tasks.*.title' => ['required', 'string', 'max:250'],
            'tasks.*.is_required' => ['nullable', 'boolean'],
            'tasks.*.notes' => ['nullable', 'string', 'max:2000'],
            'title' => ['sometimes', 'nullable', 'string', 'max:200'],
            'priority' => ['sometimes', Rule::in(['low', 'medium', 'high', 'critical'])],
            'scheduled_date' => ['sometimes', 'nullable', 'date'],
            'assigned_technician_id' => ['sometimes', 'nullable', 'uuid', Rule::exists('users', 'id')],
            'technician_ids' => ['sometimes', 'array', 'max:20'],
            'technician_ids.*' => ['uuid', 'distinct', Rule::exists('users', 'id')],
            'problem_description' => ['sometimes', 'nullable', 'string', 'max:5000'],
            'symptom' => ['sometimes', 'nullable', 'string', 'max:5000'],
            'cause' => ['sometimes', 'nullable', 'string', 'max:5000'],
            'remedy' => ['sometimes', 'nullable', 'string', 'max:5000'],
            'failure_code' => ['sometimes', 'nullable', 'string', 'max:60'],
            'ncr_id' => ['sometimes', 'nullable', 'uuid', $this->ownRecord('qms_nonconformities')],
            'condition_rule_id' => ['sometimes', 'nullable', 'uuid', $this->ownRecord('qmc_condition_rules')],
            'estimated_cost' => ['sometimes', 'numeric', 'min:0', 'max:999999999999'],
            'stops_asset' => ['sometimes', 'boolean'],
        ];
    }
}
