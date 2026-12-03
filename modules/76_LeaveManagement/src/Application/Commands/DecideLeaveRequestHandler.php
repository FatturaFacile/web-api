<?php

declare(strict_types=1);

namespace Modules\LeaveManagement\Application\Commands;

use App\Models\User;
use Modules\LeaveManagement\Exceptions\LeaveManagementException;
use Modules\LeaveManagement\Models\LeaveRequest;
use Modules\LeaveManagement\Services\LeaveApprovalChainService;
use Modules\LeaveManagement\Services\LeaveRequestWorkflowService;

/**
 * Applies a decision to a leave request. A request with a native approval chain is decided step by step (the actor must
 * be the approver of the current step or a substitute); a request without steps keeps the single-step flow.
 */
final readonly class DecideLeaveRequestHandler
{
    public function __construct(
        private LeaveRequestWorkflowService $workflowService,
        private LeaveApprovalChainService $chainService,
    ) {}

    public function handle(DecideLeaveRequestCommand $command): LeaveRequest
    {
        $request = LeaveRequest::query()
            ->where('tenant_id', $command->tenantId)
            ->findOrFail($command->leaveRequestId);

        $actor = $command->actorUserId === null ? null : User::query()->find($command->actorUserId);

        if ($actor !== null && in_array($command->decision, ['approve', 'reject'], true) && $this->chainService->hasSteps($request)) {
            return $this->chainService->decide($request, $actor, $command->decision, $command->reason);
        }

        return match ($command->decision) {
            'approve' => $this->workflowService->approve($request, $command->actorUserId),
            'reject' => $this->workflowService->reject($request, $command->reason ?? 'Rejected by manager', $command->actorUserId),
            'cancel' => $this->workflowService->cancel($request, $command->reason ?? 'Cancelled by requester', $command->actorUserId),
            default => throw LeaveManagementException::validation('invalid_decision', ['decision' => $command->decision]),
        };
    }
}
