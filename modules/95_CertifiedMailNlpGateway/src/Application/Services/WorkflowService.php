<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Application\Services;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Modules\CertifiedMailNlpGateway\Domain\Enums\LinkedEntityType;
use Modules\CertifiedMailNlpGateway\Domain\Enums\TriageStatus;
use Modules\CertifiedMailNlpGateway\Domain\Exceptions\CertifiedMailException;
use Modules\CertifiedMailNlpGateway\Models\CertifiedMessage;
use Modules\CertifiedMailNlpGateway\Models\ExtractedLegalDeadline;
use Modules\CRM\Models\Activity;

/**
 * Triage of a certified message: assign it to a person or a role, take charge of it (acknowledge: stops the 24 hour escalation), link it to the ERP record it
 * is about and move it through the triage states. The tasks opened for its deadlines follow the assignee.
 */
final class WorkflowService
{
    public function __construct(private readonly EntityDirectory $entities, private readonly TenantContext $tenantContext) {}

    public function find(string $id): CertifiedMessage
    {
        return CertifiedMessage::query()->find($id) ?? throw CertifiedMailException::notFound('message_not_found');
    }

    public function assign(string $id, ?string $userId, ?string $role): CertifiedMessage
    {
        $message = $this->find($id);

        if ($userId !== null && ! $this->isMember($userId)) {
            throw CertifiedMailException::invalid('assignee_not_member');
        }

        $message->forceFill([
            'assigned_user_id' => $userId,
            'assigned_role' => $role,
            'triage_status' => $this->statusAfterAssign($message, $userId, $role),
        ])->save();

        $this->followAssignee($message);

        return $message->refresh();
    }

    /**
     * Takes charge of the act: records who and when, assigns it to the person when nobody is, marks the deadlines acknowledged and stops the escalation.
     */
    public function acknowledge(string $id, string $userId): CertifiedMessage
    {
        $message = $this->find($id);

        if ($message->isAcknowledged()) {
            return $message;
        }

        $message->forceFill([
            'acknowledged_at' => now(), 'acknowledged_by' => $userId, 'taken_charge_at' => now(),
            'assigned_user_id' => $message->assigned_user_id ?? $userId,
            'triage_status' => $message->triage_status->isOpen() ? TriageStatus::InProgress : $message->triage_status,
        ])->save();

        ExtractedLegalDeadline::query()->where('certified_message_id', $message->getKey())->where('status', ExtractedLegalDeadline::OPEN)->whereNull('acknowledged_at')
            ->update(['acknowledged_at' => now(), 'acknowledged_by' => $userId]);

        $this->followAssignee($message);

        return $message->refresh();
    }

    public function linkEntity(string $id, LinkedEntityType $type, ?string $entityId): CertifiedMessage
    {
        $message = $this->find($id);

        if ($entityId !== null && ! $this->entities->exists($type, $entityId)) {
            throw CertifiedMailException::invalid('entity_not_found');
        }

        $message->forceFill([$type->column() => $entityId, 'link_method' => 'manual'])->save();

        return $message->refresh();
    }

    public function setTriage(string $id, TriageStatus $status): CertifiedMessage
    {
        $message = $this->find($id);

        if ($status === TriageStatus::Unassigned && $message->assigned_user_id !== null) {
            throw CertifiedMailException::invalid('triage_invalid');
        }

        $message->forceFill(['triage_status' => $status])->save();

        return $message->refresh();
    }

    private function statusAfterAssign(CertifiedMessage $message, ?string $userId, ?string $role): TriageStatus
    {
        if (! $message->triage_status->isOpen()) {
            return $message->triage_status;
        }

        if ($message->triage_status === TriageStatus::InProgress) {
            return TriageStatus::InProgress;
        }

        return $userId !== null || $role !== null ? TriageStatus::Assigned : TriageStatus::Unassigned;
    }

    private function isMember(string $userId): bool
    {
        $tenantId = $this->tenantContext->getTenantId();

        return $tenantId !== null && Tenant::query()->whereKey($tenantId)->whereHas('users', static fn ($query) => $query->where('users.id', $userId))->exists();
    }

    /**
     * The open tasks of the message belong to the current assignee.
     */
    private function followAssignee(CertifiedMessage $message): void
    {
        $taskIds = ExtractedLegalDeadline::query()->where('certified_message_id', $message->getKey())->whereNotNull('task_id')->pluck('task_id')->all();

        if ($taskIds !== []) {
            Activity::query()->whereIn('id', $taskIds)->where('status', '!=', 'completed')->update(['assigned_user_id' => $message->assigned_user_id]);
        }
    }
}
