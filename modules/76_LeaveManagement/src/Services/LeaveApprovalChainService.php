<?php

declare(strict_types=1);

namespace Modules\LeaveManagement\Services;

use App\Models\User;
use Carbon\CarbonImmutable;
use Enterprise\AuditLedger\Contracts\AuditLedgerInterface;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Modules\HumanResources\Models\Employee;
use Modules\LeaveManagement\Domain\Enums\ApprovalDecision;
use Modules\LeaveManagement\Domain\Enums\ApproverKind;
use Modules\LeaveManagement\Domain\Enums\LeaveRequestStatus;
use Modules\LeaveManagement\Exceptions\LeaveManagementException;
use Modules\LeaveManagement\Models\LeaveApprovalDelegation;
use Modules\LeaveManagement\Models\LeaveRequest;
use Modules\LeaveManagement\Models\LeaveRequestApprovalStep;

/**
 * Decides the steps of a multi-step leave approval. The step in order is the only one that can be decided, by its
 * approver or by an active substitute of the approver; a rejection at any step rejects the request and skips the rest;
 * the balance ledger moves only when the last step is approved (LeaveRequestWorkflowService::approve), and the request
 * waits in IN_APPROVAL between the first and the last approval.
 */
final class LeaveApprovalChainService
{
    /** Roles that may decide a line manager step whose manager has no user account. */
    private const array MANAGER_FALLBACK_ROLES = ['owner', 'admin', 'hr'];

    public function __construct(
        private readonly LeaveRequestWorkflowService $workflow,
        private readonly AuditLedgerInterface $auditLedger,
    ) {}

    public function hasSteps(LeaveRequest $request): bool
    {
        return LeaveRequestApprovalStep::query()->where('leave_request_id', $request->id)->exists();
    }

    /**
     * @param  string  $decision  approve or reject
     */
    public function decide(LeaveRequest $request, User $actor, string $decision, ?string $comment): LeaveRequest
    {
        return DB::transaction(function () use ($request, $actor, $decision, $comment): LeaveRequest {
            $locked = LeaveRequest::query()->whereKey($request->id)->lockForUpdate()->firstOrFail();

            if (! in_array($locked->status, LeaveRequestStatus::pendingValues(), true)) {
                throw LeaveManagementException::invalidStateTransition($locked->status, $decision);
            }

            if ($locked->isLockedByWorkflow()) {
                throw LeaveManagementException::conflict('locked_by_workflow');
            }

            $steps = LeaveRequestApprovalStep::query()->where('leave_request_id', $locked->id)->orderBy('step_order')->get();
            $step = $steps->first(fn (LeaveRequestApprovalStep $s): bool => $s->decision === ApprovalDecision::Pending) ?? throw LeaveManagementException::noOpenApprovalStep();

            $onBehalfOf = $this->authorise($step, $locked, $actor);
            $approved = $decision === 'approve';

            $step->fill([
                'decision' => $approved ? ApprovalDecision::Approved : ApprovalDecision::Rejected,
                'decided_by_user_id' => $actor->id, 'on_behalf_of_user_id' => $onBehalfOf, 'comment' => $comment, 'decided_at' => now(),
            ])->save();

            $this->auditLedger->record('LM_LEAVE_APPROVAL_STEP_DECIDED', $locked, null, [
                'step_order' => $step->step_order, 'decision' => $step->decision->value, 'decided_by_user_id' => (string) $actor->id, 'on_behalf_of_user_id' => $onBehalfOf,
            ], 'MODULE_76_LEAVE');

            if (! $approved) {
                $steps->filter(fn (LeaveRequestApprovalStep $s): bool => $s->decision === ApprovalDecision::Pending && $s->id !== $step->id)
                    ->each(fn (LeaveRequestApprovalStep $s) => $s->update(['decision' => ApprovalDecision::Skipped]));

                return $this->workflow->reject($locked, $comment ?? 'Rejected', (string) $actor->id);
            }

            $stillPending = $steps->contains(fn (LeaveRequestApprovalStep $s): bool => $s->decision === ApprovalDecision::Pending && $s->id !== $step->id);

            if ($stillPending) {
                $locked->update(['status' => LeaveRequestStatus::IN_APPROVAL->value]);

                return $locked->fresh() ?? $locked;
            }

            return $this->workflow->approve($locked, (string) $actor->id);
        });
    }

    /**
     * The pending steps the user can decide now: the first pending step of each open request, as approver or substitute.
     *
     * @return Collection<int, LeaveRequestApprovalStep>
     */
    public function pendingFor(User $actor, string $tenantId): Collection
    {
        $steps = LeaveRequestApprovalStep::query()->where('tenant_id', $tenantId)->where('decision', ApprovalDecision::Pending->value)
            ->whereIn('leave_request_id', LeaveRequest::query()->where('tenant_id', $tenantId)->whereIn('status', LeaveRequestStatus::pendingValues())->select('id'))
            ->orderBy('step_order')->get()->groupBy('leave_request_id')->map(fn (Collection $group) => $group->first())->values();

        return $steps->filter(function (LeaveRequestApprovalStep $step) use ($actor, $tenantId): bool {
            $request = LeaveRequest::query()->where('tenant_id', $tenantId)->find($step->leave_request_id);

            try {
                return $request !== null && ! $request->isLockedByWorkflow() && $this->authorise($step, $request, $actor, false) !== false;
            } catch (LeaveManagementException) {
                return false;
            }
        })->values();
    }

    /**
     * Whether the user may decide the step, directly or as a substitute.
     *
     * @return string|null|false the id of the user on whose behalf the actor decides, null for a direct approver, false (non throwing mode) when not allowed
     */
    private function authorise(LeaveRequestApprovalStep $step, LeaveRequest $request, User $actor, bool $throw = true): string|null|false
    {
        $tenantId = (string) $request->tenant_id;

        if (Employee::query()->where('tenant_id', $tenantId)->whereKey($request->employee_id)->where('user_id', $actor->id)->exists()) {
            return $throw ? throw LeaveManagementException::ownRequestApproval() : false;
        }

        $role = $actor->getRoleInTenant($tenantId);
        $designated = $step->approver_user_id;

        $direct = match ($step->approver_kind) {
            ApproverKind::Role => $role !== null && $role === $step->approver_role,
            ApproverKind::LineManager, ApproverKind::User => $designated !== null ? (string) $designated === (string) $actor->id : ($step->approver_kind === ApproverKind::LineManager && in_array($role, self::MANAGER_FALLBACK_ROLES, true)),
        };

        if ($direct) {
            return null;
        }

        $today = CarbonImmutable::today();
        $delegations = LeaveApprovalDelegation::query()->where('tenant_id', $tenantId)->where('delegate_user_id', $actor->id)->whereNull('revoked_at')->get()
            ->filter(fn (LeaveApprovalDelegation $d): bool => $d->isActiveAt($today));

        foreach ($delegations as $delegation) {
            $delegator = (string) $delegation->delegator_user_id;
            $covers = $step->approver_kind === ApproverKind::Role
                ? User::query()->find($delegator)?->getRoleInTenant($tenantId) === $step->approver_role
                : $designated !== null && (string) $designated === $delegator;

            if ($covers) {
                return $delegator;
            }
        }

        return $throw ? throw LeaveManagementException::notCurrentApprover() : false;
    }
}
