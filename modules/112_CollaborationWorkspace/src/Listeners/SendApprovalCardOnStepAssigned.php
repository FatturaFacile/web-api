<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Listeners;

use Illuminate\Contracts\Queue\ShouldQueue;
use Illuminate\Support\Facades\Log;
use Modules\CollaborationWorkspace\Application\Commands\SendTeamsOrSlackAdaptiveApprovalCardCommand;
use Modules\CollaborationWorkspace\Application\Handlers\SendTeamsOrSlackAdaptiveApprovalCardHandler;
use Modules\Workflow\Events\WorkflowStepAssignedEvent;
use Throwable;

/**
 * Whenever the approval engine (Mod 006) assigns a step (a purchase order, supplier invoice, leave request, expense report or below margin quote reaches an
 * approver, or the step advances), the approver receives the approval card in the chats they linked. Queued after the commit of the engine's transaction,
 * so no call to a chat platform ever runs inside it.
 */
final class SendApprovalCardOnStepAssigned implements ShouldQueue
{
    public bool $afterCommit = true;

    public function __construct(private readonly SendTeamsOrSlackAdaptiveApprovalCardHandler $handler) {}

    public function handle(WorkflowStepAssignedEvent $event): void
    {
        try {
            $this->handler->handle(new SendTeamsOrSlackAdaptiveApprovalCardCommand($event->tenantId, $event->stepId));
        } catch (Throwable $exception) {
            // The approval itself never depends on the chat: the approver still has the ERP inbox and the e-mail.
            Log::warning('Approval card dispatch failed.', ['step_id' => $event->stepId, 'error' => $exception->getMessage()]);
        }
    }
}
