<?php

declare(strict_types=1);

namespace Modules\LeaveManagement\Services;

use Modules\HumanResources\Models\Employee;
use Modules\LeaveManagement\Domain\Enums\ApproverKind;
use Modules\LeaveManagement\Models\LeaveApprovalChain;
use Modules\LeaveManagement\Models\LeaveRequest;
use Modules\LeaveManagement\Models\LeaveRequestApprovalStep;

/**
 * Copies the approval chain of the leave type into the step records of a new request. A request without a configured
 * chain keeps the single-step flow. The chain of the country of the request wins over the one without a country.
 */
final class LeaveApprovalChainResolver
{
    /**
     * @return bool whether the request got approval steps
     */
    public function initialise(LeaveRequest $request): bool
    {
        $chain = LeaveApprovalChain::query()
            ->where('tenant_id', $request->tenant_id)->where('is_active', true)->where('leave_type', $request->leave_type)
            ->where(fn ($q) => $q->whereNull('country')->orWhere('country', $request->country))
            ->with('steps')->get()
            ->sortBy(fn (LeaveApprovalChain $c): int => $c->country === null ? 1 : 0)->first();

        if ($chain === null || $chain->steps->isEmpty()) {
            return false;
        }

        $managerUserId = null;

        if ($chain->steps->contains(fn ($s): bool => $s->approver_kind === ApproverKind::LineManager)) {
            $employee = Employee::query()->where('tenant_id', $request->tenant_id)->find($request->employee_id);
            $managerUserId = $employee?->manager_id === null ? null : Employee::query()->where('tenant_id', $request->tenant_id)->whereKey($employee->manager_id)->value('user_id');
        }

        foreach ($chain->steps as $step) {
            LeaveRequestApprovalStep::create([
                'tenant_id' => $request->tenant_id, 'leave_request_id' => $request->id, 'step_order' => $step->step_order, 'label' => $step->label,
                'approver_kind' => $step->approver_kind,
                'approver_role' => $step->approver_kind === ApproverKind::Role ? $step->approver_role : null,
                'approver_user_id' => match ($step->approver_kind) {
                    ApproverKind::LineManager => $managerUserId,
                    ApproverKind::User => $step->approver_user_id,
                    ApproverKind::Role => null,
                },
            ]);
        }

        return true;
    }
}
