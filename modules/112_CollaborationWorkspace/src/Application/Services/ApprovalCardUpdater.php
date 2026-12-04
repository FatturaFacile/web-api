<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Services;

use Carbon\CarbonInterface;
use Illuminate\Support\Facades\Log;
use Modules\CollaborationWorkspace\Domain\Enums\CardState;
use Modules\CollaborationWorkspace\Models\CollaborationWorkspaceIntegration;
use Modules\CollaborationWorkspace\Models\InteractiveApprovalCardDelivery;
use Modules\Workflow\Models\WorkflowInstance;
use Throwable;

/**
 * Replaces an approval card in place once the approval was decided: the facts stay, the buttons and the comment field go and a status line tells who
 * decided and when (in the chat) or that the approval was handled in the ERP. A platform that cannot be reached never undoes the decision.
 */
final class ApprovalCardUpdater
{
    public function __construct(
        private readonly ChatPlatforms $platforms,
        private readonly ApprovalCardDataFactory $cards,
    ) {}

    /**
     * The payload of the card decided in the chat.
     *
     * @return array<string, mixed>
     */
    public function decidedPayload(InteractiveApprovalCardDelivery $delivery, CardState $state, string $actorName, CarbonInterface $at): array
    {
        $card = $this->cards->make($this->instanceOf($delivery), (string) $delivery->id, $this->localeOf($delivery));

        return $this->platforms->renderer($delivery->platform_type)->approval($this->cards->decided($card, $state, $actorName, $at));
    }

    /**
     * The payload of the card of an approval handled somewhere else.
     *
     * @return array<string, mixed>
     */
    public function handledElsewherePayload(InteractiveApprovalCardDelivery $delivery, string $outcome, CarbonInterface $at): array
    {
        $card = $this->cards->make($this->instanceOf($delivery), (string) $delivery->id, $this->localeOf($delivery));

        return $this->platforms->renderer($delivery->platform_type)->approval($this->cards->handledElsewhere($card, $outcome, $at));
    }

    /**
     * Sends the payload over the message of the delivery. Failures are logged, not raised.
     *
     * @param  array<string, mixed>  $payload
     */
    public function push(InteractiveApprovalCardDelivery $delivery, array $payload): bool
    {
        if ($delivery->external_channel_or_chat_id === null || $delivery->external_message_id === null) {
            return false;
        }

        $integration = CollaborationWorkspaceIntegration::query()->where('platform_type', $delivery->platform_type->value)->where('is_active', true)->first();

        if ($integration === null) {
            return false;
        }

        try {
            $this->platforms->client($delivery->platform_type)->update($integration, $delivery->external_channel_or_chat_id, $delivery->external_message_id, $payload);

            return true;
        } catch (Throwable $exception) {
            Log::warning('Approval card could not be updated.', ['delivery_id' => $delivery->id, 'error' => $exception->getMessage()]);

            return false;
        }
    }

    private function instanceOf(InteractiveApprovalCardDelivery $delivery): WorkflowInstance
    {
        return WorkflowInstance::query()->findOrFail($delivery->approval_instance_id);
    }

    private function localeOf(InteractiveApprovalCardDelivery $delivery): string
    {
        return $delivery->locale ?? 'en';
    }
}
