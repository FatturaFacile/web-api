<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Providers;

use Illuminate\Support\Facades\Event;
use Illuminate\Support\ServiceProvider;
use Modules\CollaborationWorkspace\Application\Contracts\CopilotGateway;
use Modules\CollaborationWorkspace\Application\Services\CollaborationDictionary;
use Modules\CollaborationWorkspace\Console\ExpireApprovalCardsCommand;
use Modules\CollaborationWorkspace\Console\SyncCalendarsCommand;
use Modules\CollaborationWorkspace\Infrastructure\Copilot\ModuleCopilotGateway;
use Modules\CollaborationWorkspace\Listeners\CloseApprovalCardsListener;
use Modules\CollaborationWorkspace\Listeners\SendApprovalCardOnStepAssigned;
use Modules\Workflow\Events\WorkflowDecisionRecordedEvent;
use Modules\Workflow\Events\WorkflowInstanceCompletedEvent;
use Modules\Workflow\Events\WorkflowInstanceExpiredEvent;
use Modules\Workflow\Events\WorkflowInstanceRejectedEvent;
use Modules\Workflow\Events\WorkflowInstanceWithdrawnEvent;
use Modules\Workflow\Events\WorkflowStepAssignedEvent;

/**
 * Mod 120 — Microsoft Teams, Slack and Google Workspace integration (Issue #366): interactive approval cards (Adaptive Cards 1.5, Block Kit) that decide
 * the approvals of Mod 006 from the chat, link previews with the permissions of the ERP, the ERP Copilot (Mod 095) in the chat and the bidirectional
 * Outlook 365 / Google Calendar delta sync with GDPR / nLPD masked absences.
 */
final class CollaborationWorkspaceServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->singleton(CollaborationDictionary::class);
        $this->app->bind(CopilotGateway::class, ModuleCopilotGateway::class);
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        Event::listen(WorkflowStepAssignedEvent::class, SendApprovalCardOnStepAssigned::class);
        Event::listen(WorkflowDecisionRecordedEvent::class, [CloseApprovalCardsListener::class, 'handleDecision']);
        Event::listen(WorkflowInstanceCompletedEvent::class, [CloseApprovalCardsListener::class, 'handleCompleted']);
        Event::listen(WorkflowInstanceRejectedEvent::class, [CloseApprovalCardsListener::class, 'handleRejected']);
        Event::listen(WorkflowInstanceExpiredEvent::class, [CloseApprovalCardsListener::class, 'handleExpired']);
        Event::listen(WorkflowInstanceWithdrawnEvent::class, [CloseApprovalCardsListener::class, 'handleWithdrawn']);

        if ($this->app->runningInConsole()) {
            $this->commands([SyncCalendarsCommand::class, ExpireApprovalCardsCommand::class]);
        }
    }
}
