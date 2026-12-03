<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Services;

use Enterprise\MultiTenant\Scopes\TenantScope;
use Illuminate\Support\Facades\Http;
use Illuminate\Support\Str;
use Modules\CollaborationWorkspace\Application\Commands\HandleInteractiveCardActionWebhookCommand;
use Modules\CollaborationWorkspace\Application\Dto\CardActionResult;
use Modules\CollaborationWorkspace\Application\Handlers\HandleInteractiveCardActionWebhookHandler;
use Modules\CollaborationWorkspace\Domain\Enums\PlatformType;
use Modules\CollaborationWorkspace\Infrastructure\Slack\BlockKitRenderer;
use Modules\CollaborationWorkspace\Infrastructure\Slack\SlackChatClient;
use Modules\CollaborationWorkspace\Models\CollaborationWorkspaceIntegration;
use Modules\CollaborationWorkspace\Models\InteractiveApprovalCardDelivery;
use Throwable;

/**
 * Routes the verified interactions of Slack: the Approve / Reject buttons of an approval card (block_actions) and the rejection reason modal
 * (view_submission). Approve executes at once; Reject without a typed comment opens the modal that asks for the optional reason, so the click is never lost.
 */
final class SlackInteractionRouter
{
    public const string ModalCallbackId = 'approval_reject_modal';

    public function __construct(
        private readonly HandleInteractiveCardActionWebhookHandler $actions,
        private readonly CollaborationDictionary $dictionary,
        private readonly SlackChatClient $slack,
    ) {}

    /**
     * @param  array<string, mixed>  $payload  the decoded "payload" field of the request
     * @return array<string, mixed>|null the JSON answer (null: an empty 200)
     */
    public function route(array $payload, ?string $ipAddress, ?string $userAgent): ?array
    {
        return match ($payload['type'] ?? '') {
            'block_actions' => $this->blockActions($payload, $ipAddress, $userAgent),
            'view_submission' => $this->viewSubmission($payload, $ipAddress, $userAgent),
            default => null,
        };
    }

    /**
     * @param  array<string, mixed>  $payload
     * @return array<string, mixed>|null
     */
    private function blockActions(array $payload, ?string $ipAddress, ?string $userAgent): ?array
    {
        $action = (array) (($payload['actions'] ?? [])[0] ?? []);
        $actionId = (string) ($action['action_id'] ?? '');
        $deliveryId = (string) ($action['value'] ?? '');

        if (! in_array($actionId, [BlockKitRenderer::ApproveActionId, BlockKitRenderer::RejectActionId], true) || ! Str::isUuid($deliveryId)) {
            return null;
        }

        $approve = $actionId === BlockKitRenderer::ApproveActionId;
        $comment = data_get($payload, 'state.values.'.BlockKitRenderer::CommentBlockId.'.'.BlockKitRenderer::CommentActionId.'.value');
        $workspace = (string) data_get($payload, 'team.id', data_get($payload, 'user.team_id', ''));
        $user = (string) data_get($payload, 'user.id', '');

        if (! $approve && (! is_string($comment) || trim($comment) === '') && isset($payload['trigger_id'])) {
            $this->openReasonModal($deliveryId, $workspace, (string) $payload['trigger_id']);

            return null;
        }

        $result = $this->actions->handle(new HandleInteractiveCardActionWebhookCommand(
            PlatformType::SlackApp, $deliveryId, $approve ? 'approve' : 'reject', is_string($comment) ? $comment : null, $user, $workspace, $ipAddress, $userAgent,
        ));

        if (! $result->isProcessed()) {
            $this->tell((string) ($payload['response_url'] ?? ''), $result->message);
        }

        return null;
    }

    /**
     * @param  array<string, mixed>  $payload
     * @return array<string, mixed>|null
     */
    private function viewSubmission(array $payload, ?string $ipAddress, ?string $userAgent): ?array
    {
        if (data_get($payload, 'view.callback_id') !== self::ModalCallbackId) {
            return null;
        }

        /** @var array<string, mixed> $metadata */
        $metadata = (array) json_decode((string) data_get($payload, 'view.private_metadata', '{}'), true);
        $deliveryId = (string) ($metadata['delivery_id'] ?? '');
        $comment = data_get($payload, 'view.state.values.reason_block.reason.value');

        if (! Str::isUuid($deliveryId)) {
            return null;
        }

        $result = $this->actions->handle(new HandleInteractiveCardActionWebhookCommand(
            PlatformType::SlackApp, $deliveryId, 'reject', is_string($comment) ? $comment : null, (string) data_get($payload, 'user.id', ''), (string) data_get($payload, 'team.id', ''), $ipAddress, $userAgent,
        ));

        return $result->status === CardActionResult::Processed || $result->status === CardActionResult::AlreadyActioned
            ? null
            : ['response_action' => 'errors', 'errors' => ['reason_block' => $result->message]];
    }

    private function openReasonModal(string $deliveryId, string $workspace, string $triggerId): void
    {
        $delivery = InteractiveApprovalCardDelivery::query()->withoutGlobalScope(TenantScope::class)->find($deliveryId);
        $integration = CollaborationWorkspaceIntegration::query()->withoutGlobalScope(TenantScope::class)
            ->where('platform_type', PlatformType::SlackApp->value)->where('external_tenant_or_workspace_id', $workspace)->where('is_active', true)
            ->where('tenant_id', $delivery?->tenant_id)->first();

        if ($delivery === null || $integration === null) {
            return;
        }

        $locale = $delivery->locale ?? 'en';
        $text = fn (string $key): string => $this->dictionary->text($locale, 'COLLAB_WS.CARD.MODAL.'.$key);

        try {
            $this->slack->openModal($integration, $triggerId, [
                'type' => 'modal',
                'callback_id' => self::ModalCallbackId,
                'private_metadata' => (string) json_encode(['delivery_id' => $deliveryId]),
                'title' => ['type' => 'plain_text', 'text' => $text('TITLE')],
                'submit' => ['type' => 'plain_text', 'text' => $text('SUBMIT')],
                'close' => ['type' => 'plain_text', 'text' => $text('CANCEL')],
                'blocks' => [[
                    'type' => 'input',
                    'block_id' => 'reason_block',
                    'optional' => true,
                    'label' => ['type' => 'plain_text', 'text' => $text('REASON_LABEL')],
                    'element' => ['type' => 'plain_text_input', 'action_id' => 'reason', 'multiline' => true, 'max_length' => 1000],
                ]],
            ]);
        } catch (Throwable $exception) {
            report($exception);
        }
    }

    /**
     * An ephemeral note only the person who clicked sees (the response_url of the interaction).
     */
    private function tell(string $responseUrl, string $message): void
    {
        if ($responseUrl === '' || ! str_starts_with($responseUrl, 'https://')) {
            return;
        }

        try {
            Http::timeout(10)->post($responseUrl, ['response_type' => 'ephemeral', 'replace_original' => false, 'text' => $message]);
        } catch (Throwable) {
            // The click was answered; the note is a courtesy.
        }
    }
}
