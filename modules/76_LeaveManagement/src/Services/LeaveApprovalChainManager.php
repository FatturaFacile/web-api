<?php

declare(strict_types=1);

namespace Modules\LeaveManagement\Services;

use App\Models\User;
use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Modules\LeaveManagement\Domain\Enums\ApproverKind;
use Modules\LeaveManagement\Exceptions\LeaveManagementException;
use Modules\LeaveManagement\Models\LeaveApprovalChain;
use Modules\LeaveManagement\Models\LeaveApprovalChainStep;
use Modules\LeaveManagement\Models\LeaveApprovalDelegation;

/**
 * Configuration of the leave approval chains (1 to 3 ordered steps per leave type and optional country) and of the
 * delegations of an approver to a substitute. Chains change only the requests submitted afterwards: the steps of a
 * request are a copy taken at submission.
 */
final class LeaveApprovalChainManager
{
    /**
     * @param  array{name: string, leave_type: string, country?: string|null, is_active?: bool, steps: list<array{approver_kind: string, approver_role?: string|null, approver_user_id?: string|null, label?: string|null}>}  $data
     */
    public function save(string $tenantId, array $data, ?LeaveApprovalChain $chain, ?string $userId): LeaveApprovalChain
    {
        $steps = $data['steps'];

        if ($steps === [] || count($steps) > 3) {
            throw LeaveManagementException::approvalChainInvalid();
        }

        foreach ($steps as $step) {
            $kind = ApproverKind::from($step['approver_kind']);
            $valid = match ($kind) {
                ApproverKind::LineManager => true,
                ApproverKind::Role => ($step['approver_role'] ?? '') !== '',
                ApproverKind::User => ($step['approver_user_id'] ?? null) !== null && $this->isMember($step['approver_user_id'], $tenantId),
            };

            $valid || throw LeaveManagementException::approvalChainInvalid();
        }

        $active = $data['is_active'] ?? true;
        $country = $data['country'] ?? null;

        if ($active) {
            $clash = LeaveApprovalChain::query()->where('tenant_id', $tenantId)->where('is_active', true)->where('leave_type', $data['leave_type'])
                ->when($country === null, fn ($q) => $q->whereNull('country'), fn ($q) => $q->where('country', $country))
                ->when($chain !== null, fn ($q) => $q->where('id', '!=', $chain->id))->exists();

            ! $clash || throw LeaveManagementException::approvalChainExists();
        }

        return DB::transaction(function () use ($tenantId, $data, $chain, $userId, $steps, $active, $country): LeaveApprovalChain {
            $chain ??= new LeaveApprovalChain(['tenant_id' => $tenantId, 'created_by' => $userId]);
            $chain->fill(['name' => $data['name'], 'leave_type' => $data['leave_type'], 'country' => $country, 'is_active' => $active, 'updated_by' => $userId])->save();

            LeaveApprovalChainStep::query()->where('chain_id', $chain->id)->forceDelete();

            foreach ($steps as $index => $step) {
                $kind = ApproverKind::from($step['approver_kind']);
                LeaveApprovalChainStep::create([
                    'tenant_id' => $tenantId, 'chain_id' => $chain->id, 'step_order' => $index + 1, 'label' => $step['label'] ?? null, 'approver_kind' => $kind,
                    'approver_role' => $kind === ApproverKind::Role ? $step['approver_role'] : null,
                    'approver_user_id' => $kind === ApproverKind::User ? $step['approver_user_id'] : null,
                ]);
            }

            return $chain->load('steps');
        });
    }

    public function createDelegation(string $tenantId, string $delegatorId, string $delegateId, string $from, string $to, ?string $reason, ?string $createdBy): LeaveApprovalDelegation
    {
        if ($delegatorId === $delegateId || $to < $from || ! $this->isMember($delegatorId, $tenantId) || ! $this->isMember($delegateId, $tenantId)) {
            throw LeaveManagementException::delegationInvalid();
        }

        return LeaveApprovalDelegation::create([
            'tenant_id' => $tenantId, 'delegator_user_id' => $delegatorId, 'delegate_user_id' => $delegateId,
            'valid_from' => $from, 'valid_to' => $to, 'reason' => $reason, 'created_by' => $createdBy,
        ]);
    }

    public function revokeDelegation(LeaveApprovalDelegation $delegation): LeaveApprovalDelegation
    {
        if ($delegation->revoked_at === null) {
            $delegation->forceFill(['revoked_at' => CarbonImmutable::now()])->save();
        }

        return $delegation;
    }

    private function isMember(string $userId, string $tenantId): bool
    {
        return User::query()->find($userId)?->belongsToTenant($tenantId) === true;
    }
}
