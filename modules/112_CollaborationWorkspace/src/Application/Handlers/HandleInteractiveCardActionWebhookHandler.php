<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Handlers;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Enterprise\MultiTenant\Scopes\TenantScope;
use Illuminate\Auth\Access\AuthorizationException;
use Illuminate\Support\Facades\DB;
use Illuminate\Validation\ValidationException;
use Modules\CollaborationWorkspace\Application\Commands\HandleInteractiveCardActionWebhookCommand;
use Modules\CollaborationWorkspace\Application\Dto\CardActionResult;
use Modules\CollaborationWorkspace\Application\Services\ApprovalCardUpdater;
use Modules\CollaborationWorkspace\Application\Services\ChatActorResolver;
use Modules\CollaborationWorkspace\Application\Services\CollaborationDictionary;
use Modules\CollaborationWorkspace\Domain\Enums\CardState;
use Modules\CollaborationWorkspace\Models\CollaborationWorkspaceIntegration;
use Modules\CollaborationWorkspace\Models\InteractiveApprovalCardDelivery;
use Modules\Workflow\Actions\RecordDecisionAction;
use Modules\Workflow\DTOs\RecordDecisionDTO;
use Modules\Workflow\Exceptions\StepAlreadyDecidedException;
use Modules\Workflow\Models\WorkflowInstance;
use Modules\Workflow\Models\WorkflowInstanceStep;
use Modules\Workflow\Services\WorkflowAuditLedgerService;

/**
 * Executes a click on an approval card. The caller already proved the request comes from the platform (signature or bearer token); here the rest of the
 * chain is enforced: the card must exist, the platform account must be a verified link of the very recipient of the card, who must still be an active
 * member of the company; a card that is not pending is never executed again (a double click or a race answers "already handled"); the decision goes through the
 * approval engine of Mod 006 with all its own controls (assignee, four eyes, signing limit); the audit trail of Mod 005 records the channel; and the
 * card is replaced in place by "Approved by Name on Date" without buttons.
 */
final class HandleInteractiveCardActionWebhookHandler
{
    public function __construct(
        private readonly TenantContext $tenants,
        private readonly ChatActorResolver $actors,
        private readonly CollaborationDictionary $dictionary,
        private readonly RecordDecisionAction $decisions,
        private readonly WorkflowAuditLedgerService $audit,
        private readonly ApprovalCardUpdater $updater,
    ) {}

    public function handle(HandleInteractiveCardActionWebhookCommand $command): CardActionResult
    {
        $delivery = InteractiveApprovalCardDelivery::query()->withoutGlobalScope(TenantScope::class)->find($command->deliveryId);
        $tenant = $delivery?->tenant_id === null ? null : Tenant::query()->find($delivery->tenant_id);

        if ($delivery === null || $tenant === null || $delivery->platform_type !== $command->platform || ! in_array($command->action, ['approve', 'reject'], true)) {
            return new CardActionResult(CardActionResult::NotFound, $this->dictionary->text('en', 'COLLAB_WS.ERR.CARD_NOT_FOUND'));
        }

        return $this->tenants->runWithTenant($tenant, fn (): CardActionResult => $this->process($delivery, (string) $tenant->id, $command));
    }

    private function process(InteractiveApprovalCardDelivery $delivery, string $tenantId, HandleInteractiveCardActionWebhookCommand $command): CardActionResult
    {
        $locale = $delivery->locale ?? 'en';
        $text = fn (string $key): string => $this->dictionary->text($locale, $key);

        $integration = CollaborationWorkspaceIntegration::query()->where('platform_type', $command->platform->value)->where('is_active', true)->first();

        if ($integration === null || ($command->externalWorkspaceId !== null && strcasecmp($command->externalWorkspaceId, $integration->external_tenant_or_workspace_id) !== 0)) {
            return new CardActionResult(CardActionResult::NotFound, $text('COLLAB_WS.ERR.CARD_NOT_FOUND'));
        }

        $actor = $this->actors->actor($command->platform, $command->externalUserId, $tenantId);

        if ($actor === null) {
            return new CardActionResult(CardActionResult::IdentityNotLinked, $text('COLLAB_WS.ERR.IDENTITY_NOT_LINKED'));
        }

        // The card was addressed to one person: another linked colleague of the same chat cannot decide in their place.
        if ((string) $actor['user']->id !== (string) $delivery->recipient_user_id) {
            return new CardActionResult(CardActionResult::NotAllowed, $text('COLLAB_WS.ERR.NOT_ALLOWED'));
        }

        $approved = $command->action === 'approve';
        $state = $approved ? CardState::ApprovedInChat : CardState::RejectedInChat;
        $comment = $command->comment !== null && trim($command->comment) !== '' ? trim($command->comment) : null;
        $now = now();

        try {
            $outcome = DB::transaction(function () use ($delivery, $actor, $command, $state, $comment, $now, $approved): ?CardActionResult {
                /** @var InteractiveApprovalCardDelivery $locked */
                $locked = InteractiveApprovalCardDelivery::query()->whereKey($delivery->id)->lockForUpdate()->firstOrFail();

                // Idempotency lock: a card that is not waiting for an action is never executed again.
                if ($locked->card_state !== CardState::PendingAction) {
                    return new CardActionResult(CardActionResult::AlreadyActioned, $this->dictionary->text($locked->locale ?? 'en', 'COLLAB_WS.ERR.ALREADY_ACTIONED'), $locked->card_state, null, (string) $locked->id);
                }

                // The card is final before the engine publishes its event, so the listener that closes the cards of the others leaves this one alone.
                $locked->forceFill([
                    'card_state' => $state,
                    'action_comment' => $comment,
                    'actioned_by_external_user_id' => $command->externalUserId,
                    'actioned_at' => $now,
                ])->save();

                $step = WorkflowInstanceStep::query()->findOrFail($locked->approval_step_id);
                $channel = $command->platform->auditChannel();

                $this->decisions->execute(new RecordDecisionDTO(
                    workflowInstanceStepId: (string) $step->id,
                    decision: $approved ? 'approved' : 'rejected',
                    userId: (string) $actor['user']->id,
                    comment: $comment,
                    idempotencyKey: 'collaboration:'.$locked->id,
                    ipAddress: $command->ipAddress,
                    userAgent: $command->userAgent,
                    signaturePayload: ['channel' => $command->platform->value, 'external_user_id' => $command->externalUserId, 'delivery_id' => (string) $locked->id],
                ));

                $this->audit->record(
                    WorkflowInstance::query()->findOrFail($step->workflow_instance_id),
                    'decision_via_collaboration_channel',
                    [
                        'decision' => $approved ? 'approved' : 'rejected',
                        'channel' => $command->platform->value,
                        'channel_label' => ($approved ? 'Approved via ' : 'Rejected via ').$channel,
                        'delivery_id' => (string) $locked->id,
                        'external_user_id' => $command->externalUserId,
                        'external_message_id' => $locked->external_message_id,
                        'comment' => $comment,
                    ],
                    $step,
                    (string) $actor['user']->id,
                );

                return null;
            });
        } catch (StepAlreadyDecidedException) {
            return $this->closeAsHandledElsewhere($delivery, $command);
        } catch (AuthorizationException $exception) {
            return new CardActionResult(CardActionResult::NotAllowed, $text('COLLAB_WS.ERR.NOT_ALLOWED').' '.$exception->getMessage(), null, null, (string) $delivery->id);
        } catch (ValidationException $exception) {
            return new CardActionResult(CardActionResult::NotAllowed, collect($exception->errors())->flatten()->first() ?? $text('COLLAB_WS.ERR.NOT_ALLOWED'), null, null, (string) $delivery->id);
        }

        if ($outcome !== null) {
            return $outcome;
        }

        $delivery->refresh();
        $payload = $this->updater->decidedPayload($delivery, $state, (string) $actor['user']->name, $now);

        if (! $command->respondInline) {
            $this->updater->push($delivery, $payload);
        }

        return new CardActionResult(CardActionResult::Processed, $text($approved ? 'COLLAB_WS.MSG.CARD_APPROVED' : 'COLLAB_WS.MSG.CARD_REJECTED'), $state, $payload, (string) $delivery->id);
    }

    /**
     * The step was decided meanwhile (in the ERP, by another approver or by timeout): the card closes without executing anything.
     */
    private function closeAsHandledElsewhere(InteractiveApprovalCardDelivery $delivery, HandleInteractiveCardActionWebhookCommand $command): CardActionResult
    {
        $delivery->refresh();

        if ($delivery->card_state === CardState::PendingAction) {
            $delivery->forceFill(['card_state' => CardState::Expired])->save();
        }

        $payload = $this->updater->handledElsewherePayload($delivery, 'closed', now());

        if (! $command->respondInline) {
            $this->updater->push($delivery, $payload);
        }

        return new CardActionResult(CardActionResult::AlreadyActioned, $this->dictionary->text($delivery->locale ?? 'en', 'COLLAB_WS.ERR.ALREADY_ACTIONED'), CardState::Expired, $payload, (string) $delivery->id);
    }
}
