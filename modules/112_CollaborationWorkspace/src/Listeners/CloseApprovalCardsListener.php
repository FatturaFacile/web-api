<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Listeners;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Contracts\Queue\ShouldQueue;
use Modules\CollaborationWorkspace\Application\Services\ApprovalCardUpdater;
use Modules\CollaborationWorkspace\Domain\Enums\CardState;
use Modules\CollaborationWorkspace\Models\InteractiveApprovalCardDelivery;
use Modules\Workflow\Events\WorkflowDecisionRecordedEvent;
use Modules\Workflow\Events\WorkflowInstanceCompletedEvent;
use Modules\Workflow\Events\WorkflowInstanceExpiredEvent;
use Modules\Workflow\Events\WorkflowInstanceRejectedEvent;
use Modules\Workflow\Events\WorkflowInstanceWithdrawnEvent;

/**
 * An approval decided in the ERP (or by another approver, or ended by withdrawal, rejection or timeout) leaves the cards of the other approvers
 * pointless: they become "expired" and are replaced in place by a line that says the approval was handled in FatturaFacile, so nobody clicks a dead card.
 * A card decided in the chat is already final when the engine publishes its event and is not touched.
 */
final class CloseApprovalCardsListener implements ShouldQueue
{
    public bool $afterCommit = true;

    public function __construct(
        private readonly TenantContext $tenants,
        private readonly ApprovalCardUpdater $updater,
    ) {}

    public function handleDecision(WorkflowDecisionRecordedEvent $event): void
    {
        $this->close($event->tenantId, $event->instanceId, $event->stepId, $event->decision);
    }

    public function handleCompleted(WorkflowInstanceCompletedEvent $event): void
    {
        $this->close($event->tenantId, $event->instanceId, null, $event->status);
    }

    public function handleRejected(WorkflowInstanceRejectedEvent $event): void
    {
        $this->close($event->tenantId, $event->instanceId, null, 'rejected');
    }

    public function handleExpired(WorkflowInstanceExpiredEvent $event): void
    {
        $this->close($event->tenantId, $event->instanceId, null, 'expired');
    }

    public function handleWithdrawn(WorkflowInstanceWithdrawnEvent $event): void
    {
        $this->close($event->tenantId, $event->aggregateId, null, 'cancelled');
    }

    private function close(string $tenantId, string $instanceId, ?string $stepId, string $outcome): void
    {
        $tenant = Tenant::query()->find($tenantId);

        if ($tenant === null) {
            return;
        }

        $this->tenants->runWithTenant($tenant, function () use ($instanceId, $stepId, $outcome): void {
            $query = InteractiveApprovalCardDelivery::query()->where('approval_instance_id', $instanceId)->where('card_state', CardState::PendingAction->value);

            if ($stepId !== null) {
                $query->where('approval_step_id', $stepId);
            }

            foreach ($query->get() as $delivery) {
                $delivery->forceFill(['card_state' => CardState::Expired])->save();
                $this->updater->push($delivery, $this->updater->handledElsewherePayload($delivery, $outcome, now()));
            }
        });
    }
}
