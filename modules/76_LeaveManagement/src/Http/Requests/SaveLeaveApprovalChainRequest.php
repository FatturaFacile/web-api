<?php

declare(strict_types=1);

namespace Modules\LeaveManagement\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Support\Facades\Gate;
use Illuminate\Validation\Rule;
use Modules\LeaveManagement\Domain\Enums\ApproverKind;
use Modules\LeaveManagement\Domain\Enums\LeaveCountry;
use Modules\LeaveManagement\Domain\Enums\LeaveTypeCode;
use Modules\LeaveManagement\Models\LeaveRequest;

/**
 * An approval chain of a leave type: 1 to 3 ordered steps. Configuration is reserved to HR and administrators.
 */
final class SaveLeaveApprovalChainRequest extends FormRequest
{
    public function authorize(): bool
    {
        return Gate::allows('manageConfiguration', LeaveRequest::class);
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'name' => ['required', 'string', 'max:160'],
            'leave_type' => ['required', Rule::enum(LeaveTypeCode::class)],
            'country' => ['nullable', Rule::enum(LeaveCountry::class)],
            'is_active' => ['sometimes', 'boolean'],
            'steps' => ['required', 'array', 'min:1', 'max:3'],
            'steps.*.approver_kind' => ['required', Rule::enum(ApproverKind::class)],
            'steps.*.approver_role' => ['required_if:steps.*.approver_kind,role', 'nullable', Rule::in(['owner', 'admin', 'hr', 'payroll', 'department_manager'])],
            'steps.*.approver_user_id' => ['required_if:steps.*.approver_kind,user', 'nullable', 'uuid'],
            'steps.*.label' => ['nullable', 'string', 'max:120'],
        ];
    }
}
