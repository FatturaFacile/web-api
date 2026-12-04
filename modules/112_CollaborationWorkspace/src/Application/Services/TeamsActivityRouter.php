<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Services;

use App\Services\Tenancy\TenantContext;
use Modules\CollaborationWorkspace\Application\Commands\HandleInteractiveCardActionWebhookCommand;
use Modules\CollaborationWorkspace\Application\Commands\UnfurlErpEntityLinkInChatCommand;
use Modules\CollaborationWorkspace\Application\Handlers\HandleInteractiveCardActionWebhookHandler;
use Modules\CollaborationWorkspace\Application\Handlers\UnfurlErpEntityLinkInChatHandler;
use Modules\CollaborationWorkspace\Domain\Enums\PlatformType;
use Modules\CollaborationWorkspace\Infrastructure\Teams\TeamsChatClient;
use Modules\CollaborationWorkspace\Jobs\ProcessChatEventJob;
use Modules\CollaborationWorkspace\Models\CollaborationWorkspaceIntegration;
use Throwable;

/**
 * Routes the verified activities of the Bot Framework for Microsoft Teams: the Action.Submit and adaptiveCard/action clicks on an approval card, the link
 * unfurling of the messaging extension (composeExtension/queryLink), messages to the bot (the Copilot) and the service URL of the Teams region, which the
 * proactive messages are sent to.
 */
final class TeamsActivityRouter
{
    public function __construct(
        private readonly TenantContext $tenants,
        private readonly ChatActorResolver $actors,
        private readonly HandleInteractiveCardActionWebhookHandler $actions,
        private readonly UnfurlErpEntityLinkInChatHandler $unfurl,
        private readonly TeamsChatClient $teams,
    ) {}

    /**
     * @param  array<string, mixed>  $activity
     * @return array{status: int, body: array<string, mixed>|null}
     */
    public function route(array $activity, ?string $ipAddress, ?string $userAgent): array
    {
        $directory = (string) data_get($activity, 'channelData.tenant.id', data_get($activity, 'conversation.tenantId', ''));
        $user = (string) data_get($activity, 'from.aadObjectId', '');
        $serviceUrl = (string) ($activity['serviceUrl'] ?? '');

        if ($directory === '') {
            return ['status' => 200, 'body' => null];
        }

        $this->rememberServiceUrl($directory, $user, $serviceUrl);

        $type = (string) ($activity['type'] ?? '');
        $name = (string) ($activity['name'] ?? '');

        if ($type === 'invoke' && $name === 'adaptiveCard/action') {
            $data = (array) data_get($activity, 'value.action.data', []);

            return $this->cardAction($activity, $data, $directory, $user, $serviceUrl, true, $ipAddress, $userAgent);
        }

        if ($type === 'invoke' && $name === 'composeExtension/queryLink') {
            return $this->queryLink($directory, $user, (string) data_get($activity, 'value.url', ''));
        }

        if ($type === 'message' && is_array($activity['value'] ?? null) && isset($activity['value']['delivery_id'])) {
            return $this->cardAction($activity, $activity['value'], $directory, $user, $serviceUrl, false, $ipAddress, $userAgent);
        }

        if ($type === 'message' && $user !== '' && trim((string) ($activity['text'] ?? '')) !== '' && isset($activity['conversation']['id'])) {
            ProcessChatEventJob::dispatch(ProcessChatEventJob::TeamsCopilot, [
                'workspace_id' => $directory, 'user_id' => $user, 'text' => (string) $activity['text'], 'channel' => (string) $activity['conversation']['id'],
                'service_url' => $serviceUrl, 'reply_to_id' => isset($activity['id']) ? (string) $activity['id'] : null,
            ]);
        }

        return ['status' => 200, 'body' => null];
    }

    /**
     * @param  array<string, mixed>  $activity
     * @param  array<string, mixed>  $data
     * @return array{status: int, body: array<string, mixed>|null}
     */
    private function cardAction(array $activity, array $data, string $directory, string $user, string $serviceUrl, bool $inline, ?string $ipAddress, ?string $userAgent): array
    {
        $result = $this->actions->handle(new HandleInteractiveCardActionWebhookCommand(
            PlatformType::MicrosoftTeamsEntraGraph,
            (string) ($data['delivery_id'] ?? ''),
            (string) ($data['action'] ?? ''),
            isset($data['comment']) ? (string) $data['comment'] : null,
            $user,
            $directory,
            $ipAddress,
            $userAgent,
            $inline,
        ));

        if ($inline) {
            return ['status' => 200, 'body' => $result->cardPayload !== null
                ? ['statusCode' => 200, 'type' => 'application/vnd.microsoft.card.adaptive', 'value' => $result->cardPayload]
                : ['statusCode' => 200, 'type' => 'application/vnd.microsoft.activity.message', 'value' => $result->message]];
        }

        if (! $result->isProcessed()) {
            $this->say($directory, $user, (string) data_get($activity, 'conversation.id', ''), $serviceUrl, $result->message);
        }

        return ['status' => 200, 'body' => null];
    }

    /**
     * @return array{status: int, body: array<string, mixed>|null}
     */
    private function queryLink(string $directory, string $user, string $url): array
    {
        $cards = $this->unfurl->handle(new UnfurlErpEntityLinkInChatCommand(PlatformType::MicrosoftTeamsEntraGraph, $directory, $user, [$url]));
        $card = $cards[$url] ?? null;

        if ($card === null) {
            return ['status' => 200, 'body' => null];
        }

        return ['status' => 200, 'body' => ['composeExtension' => [
            'type' => 'result',
            'attachmentLayout' => 'list',
            'attachments' => [[
                'contentType' => TeamsChatClient::CardContentType,
                'content' => $card,
                'preview' => ['contentType' => TeamsChatClient::CardContentType, 'content' => $card],
            ]],
        ]]];
    }

    /**
     * Keeps the Bot Framework service URL of the region of the tenant, where the proactive messages are sent.
     */
    private function rememberServiceUrl(string $directory, string $user, string $serviceUrl): void
    {
        if (! str_starts_with($serviceUrl, 'https://')) {
            return;
        }

        $tenant = $this->actors->tenantFor(PlatformType::MicrosoftTeamsEntraGraph, $directory, $user !== '' ? $user : null);

        if ($tenant === null) {
            return;
        }

        $this->tenants->runWithTenant($tenant, function () use ($serviceUrl): void {
            $integration = CollaborationWorkspaceIntegration::query()->where('platform_type', PlatformType::MicrosoftTeamsEntraGraph->value)->where('is_active', true)->first();

            if ($integration !== null && $integration->token('service_url') !== $serviceUrl) {
                $integration->mergeTokens(['service_url' => $serviceUrl]);
                $integration->save();
            }
        });
    }

    /**
     * A plain notice in the conversation of the person (the answer to a refused click that has no card to change).
     */
    private function say(string $directory, string $user, string $conversationId, string $serviceUrl, string $message): void
    {
        $tenant = $this->actors->tenantFor(PlatformType::MicrosoftTeamsEntraGraph, $directory, $user !== '' ? $user : null);

        if ($tenant === null || $conversationId === '') {
            return;
        }

        $this->tenants->runWithTenant($tenant, function () use ($conversationId, $serviceUrl, $message): void {
            $integration = CollaborationWorkspaceIntegration::query()->where('platform_type', PlatformType::MicrosoftTeamsEntraGraph->value)->where('is_active', true)->first();

            if ($integration === null) {
                return;
            }

            try {
                $this->teams->reply($integration, $conversationId, ['type' => 'AdaptiveCard', '$schema' => 'http://adaptivecards.io/schemas/adaptive-card.json', 'version' => '1.5', 'body' => [['type' => 'TextBlock', 'text' => $message, 'wrap' => true]]], ['service_url' => $serviceUrl]);
            } catch (Throwable) {
                // The click was answered with HTTP 200; the note is a courtesy.
            }
        });
    }
}
