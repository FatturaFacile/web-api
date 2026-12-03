<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Infrastructure\Slack;

use Illuminate\Http\Client\ConnectionException;
use Illuminate\Http\Client\PendingRequest;
use Illuminate\Support\Facades\Http;
use Modules\CollaborationWorkspace\Application\Contracts\ChatPlatformClient;
use Modules\CollaborationWorkspace\Application\Dto\ChatMessageRef;
use Modules\CollaborationWorkspace\Application\Exceptions\ChatPlatformException;
use Modules\CollaborationWorkspace\Domain\Enums\PlatformType;
use Modules\CollaborationWorkspace\Models\CollaborationWorkspaceIntegration;

/**
 * The Slack Web API with the bot token of the connected workspace (xoxb-, stored encrypted in the integration).
 */
final class SlackChatClient implements ChatPlatformClient
{
    public function platform(): PlatformType
    {
        return PlatformType::SlackApp;
    }

    public function sendDirect(CollaborationWorkspaceIntegration $integration, string $externalUserId, array $payload): ChatMessageRef
    {
        $conversation = $this->call($integration, 'conversations.open', ['users' => $externalUserId]);
        $channel = (string) ($conversation['channel']['id'] ?? '');

        if ($channel === '') {
            throw new ChatPlatformException('Slack did not open the conversation.');
        }

        $posted = $this->call($integration, 'chat.postMessage', ['channel' => $channel] + $payload);

        return new ChatMessageRef((string) ($posted['channel'] ?? $channel), (string) ($posted['ts'] ?? ''));
    }

    public function update(CollaborationWorkspaceIntegration $integration, string $channelId, string $messageId, array $payload): void
    {
        $this->call($integration, 'chat.update', ['channel' => $channelId, 'ts' => $messageId] + $payload);
    }

    public function reply(CollaborationWorkspaceIntegration $integration, string $channelId, array $payload, array $context = []): void
    {
        $threadTs = $context['thread_ts'] ?? null;

        $this->call($integration, 'chat.postMessage', ['channel' => $channelId] + $payload + ($threadTs !== null ? ['thread_ts' => $threadTs] : []));
    }

    public function health(CollaborationWorkspaceIntegration $integration): array
    {
        try {
            $this->call($integration, 'auth.test', []);

            return ['ok' => true, 'error' => null];
        } catch (ChatPlatformException $exception) {
            return ['ok' => false, 'error' => $exception->getMessage()];
        }
    }

    public function channels(CollaborationWorkspaceIntegration $integration): array
    {
        $result = $this->call($integration, 'conversations.list', ['types' => 'public_channel,private_channel', 'exclude_archived' => 'true', 'limit' => 200], 'get');
        $channels = [];

        foreach ((array) ($result['channels'] ?? []) as $channel) {
            if (is_array($channel) && isset($channel['id'], $channel['name'])) {
                $channels[] = ['id' => (string) $channel['id'], 'name' => '#'.$channel['name']];
            }
        }

        return $channels;
    }

    /**
     * Replaces the preview of the links shared in a message (chat.unfurl).
     *
     * @param  array<string, array<string, mixed>>  $unfurls  link => {blocks: [...]}
     */
    public function unfurl(CollaborationWorkspaceIntegration $integration, string $channelId, string $messageTs, array $unfurls): void
    {
        $this->call($integration, 'chat.unfurl', ['channel' => $channelId, 'ts' => $messageTs, 'unfurls' => $unfurls]);
    }

    /**
     * Opens the modal that asks the reason of a rejection (views.open).
     *
     * @param  array<string, mixed>  $view
     */
    public function openModal(CollaborationWorkspaceIntegration $integration, string $triggerId, array $view): void
    {
        $this->call($integration, 'views.open', ['trigger_id' => $triggerId, 'view' => $view]);
    }

    /**
     * @param  array<string, mixed>  $payload
     * @return array<string, mixed>
     */
    private function call(CollaborationWorkspaceIntegration $integration, string $method, array $payload, string $verb = 'post'): array
    {
        $token = $integration->token('bot_access_token');

        if ($token === null) {
            throw new ChatPlatformException('The Slack workspace has no bot token.');
        }

        $url = rtrim((string) config('collaboration_workspace.slack.api_base_url'), '/').'/'.$method;

        try {
            $response = $this->request($token);
            $response = $verb === 'get' ? $response->get($url, $payload) : $response->post($url, $payload);
        } catch (ConnectionException) {
            throw new ChatPlatformException("Slack {$method} could not be reached.");
        }

        /** @var array<string, mixed> $body */
        $body = (array) $response->json();

        if (! $response->successful() || ($body['ok'] ?? false) !== true) {
            throw new ChatPlatformException("Slack {$method} failed: ".(string) ($body['error'] ?? 'http_'.$response->status()));
        }

        return $body;
    }

    private function request(string $token): PendingRequest
    {
        return Http::withToken($token)->acceptJson()->asJson()->timeout(15);
    }
}
