<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Infrastructure\Teams;

use Illuminate\Http\Client\ConnectionException;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\Http;
use Modules\CollaborationWorkspace\Application\Contracts\ChatPlatformClient;
use Modules\CollaborationWorkspace\Application\Dto\ChatMessageRef;
use Modules\CollaborationWorkspace\Application\Exceptions\ChatPlatformException;
use Modules\CollaborationWorkspace\Domain\Enums\PlatformType;
use Modules\CollaborationWorkspace\Models\CollaborationWorkspaceIntegration;

/**
 * Microsoft Teams through the Bot Framework Connector (proactive one to one messages, in place card updates, replies) and Microsoft Graph (channel list),
 * with the client credentials of the FatturaFacile bot application. The service URL of the Teams region is stored by the first activity of the tenant.
 */
final class TeamsChatClient implements ChatPlatformClient
{
    public const string DefaultServiceUrl = 'https://smba.trafficmanager.net/teams/';

    public const string CardContentType = 'application/vnd.microsoft.card.adaptive';

    public function platform(): PlatformType
    {
        return PlatformType::MicrosoftTeamsEntraGraph;
    }

    public function sendDirect(CollaborationWorkspaceIntegration $integration, string $externalUserId, array $payload): ChatMessageRef
    {
        $tenantId = $integration->external_tenant_or_workspace_id;

        $created = $this->connector($integration, 'post', '/v3/conversations', [
            'bot' => ['id' => '28:'.config('collaboration_workspace.teams.bot_app_id')],
            'members' => [['id' => $externalUserId]],
            'isGroup' => false,
            'tenantId' => $tenantId,
            'channelData' => ['tenant' => ['id' => $tenantId]],
            'activity' => $this->activity($payload),
        ]);

        $conversationId = (string) ($created['id'] ?? '');

        if ($conversationId === '') {
            throw new ChatPlatformException('Teams did not create the conversation.');
        }

        return new ChatMessageRef($conversationId, (string) ($created['activityId'] ?? ''));
    }

    public function update(CollaborationWorkspaceIntegration $integration, string $channelId, string $messageId, array $payload): void
    {
        $this->connector($integration, 'put', '/v3/conversations/'.rawurlencode($channelId).'/activities/'.rawurlencode($messageId), $this->activity($payload) + ['id' => $messageId]);
    }

    public function reply(CollaborationWorkspaceIntegration $integration, string $channelId, array $payload, array $context = []): void
    {
        $activity = $this->activity($payload);
        $replyTo = $context['reply_to_id'] ?? null;

        if ($replyTo !== null) {
            $activity['replyToId'] = $replyTo;
        }

        $this->connector($integration, 'post', '/v3/conversations/'.rawurlencode($channelId).'/activities', $activity, $context['service_url'] ?? null);
    }

    public function health(CollaborationWorkspaceIntegration $integration): array
    {
        try {
            $this->botToken();

            return ['ok' => true, 'error' => null];
        } catch (ChatPlatformException $exception) {
            return ['ok' => false, 'error' => $exception->getMessage()];
        }
    }

    public function channels(CollaborationWorkspaceIntegration $integration): array
    {
        $graph = rtrim((string) config('collaboration_workspace.teams.graph_base_url'), '/');
        $token = $this->appToken($integration->external_tenant_or_workspace_id, 'https://graph.microsoft.com/.default');
        $channels = [];

        try {
            $teams = Http::withToken($token)->acceptJson()->timeout(15)
                ->get($graph.'/groups', ['$filter' => "resourceProvisioningOptions/Any(x:x eq 'Team')", '$select' => 'id,displayName', '$top' => 20])
                ->json('value', []);

            foreach ((array) $teams as $team) {
                if (! is_array($team) || ! isset($team['id'])) {
                    continue;
                }

                $list = Http::withToken($token)->acceptJson()->timeout(15)->get($graph.'/teams/'.$team['id'].'/channels', ['$select' => 'id,displayName'])->json('value', []);

                foreach ((array) $list as $channel) {
                    if (is_array($channel) && isset($channel['id'], $channel['displayName'])) {
                        $channels[] = ['id' => (string) $channel['id'], 'name' => (string) ($team['displayName'] ?? '').' / '.$channel['displayName']];
                    }
                }
            }
        } catch (ConnectionException) {
            throw new ChatPlatformException('Microsoft Graph could not be reached.');
        }

        return $channels;
    }

    /**
     * The Adaptive Card of the payload as a message activity.
     *
     * @param  array<string, mixed>  $card
     * @return array<string, mixed>
     */
    public function activity(array $card): array
    {
        return ['type' => 'message', 'attachments' => [['contentType' => self::CardContentType, 'content' => $card]]];
    }

    /**
     * @param  array<string, mixed>  $body
     * @return array<string, mixed>
     */
    private function connector(CollaborationWorkspaceIntegration $integration, string $verb, string $path, array $body, ?string $serviceUrl = null): array
    {
        $base = rtrim($serviceUrl ?? $integration->token('service_url') ?? self::DefaultServiceUrl, '/');

        try {
            $response = Http::withToken($this->botToken())->acceptJson()->asJson()->timeout(15)->{$verb}($base.$path, $body);
        } catch (ConnectionException) {
            throw new ChatPlatformException('The Teams connector could not be reached.');
        }

        if (! $response->successful()) {
            throw new ChatPlatformException('The Teams connector answered HTTP '.$response->status().'.');
        }

        return (array) $response->json();
    }

    /**
     * The token of the bot application for the Bot Framework Connector.
     */
    private function botToken(): string
    {
        return $this->appToken('botframework.com', (string) config('collaboration_workspace.teams.bot_token_scope'));
    }

    /**
     * A client credentials token of the FatturaFacile application, cached until shortly before it expires.
     */
    private function appToken(string $directory, string $scope): string
    {
        $cacheKey = 'collaboration:ms-app-token:'.hash('sha256', $directory.'|'.$scope);
        $cached = Cache::get($cacheKey);

        if (is_string($cached) && $cached !== '') {
            return $cached;
        }

        $clientId = (string) config('collaboration_workspace.teams.client_id');
        $secret = (string) config('collaboration_workspace.teams.client_secret');

        if ($clientId === '' || $secret === '') {
            throw new ChatPlatformException('The Microsoft application is not configured.');
        }

        try {
            $response = Http::asForm()->acceptJson()->timeout(15)->post(
                rtrim((string) config('collaboration_workspace.teams.login_base_url'), '/').'/'.$directory.'/oauth2/v2.0/token',
                ['grant_type' => 'client_credentials', 'client_id' => $clientId, 'client_secret' => $secret, 'scope' => $scope],
            );
        } catch (ConnectionException) {
            throw new ChatPlatformException('Microsoft sign-in could not be reached.');
        }

        $token = $response->json('access_token');

        if (! $response->successful() || ! is_string($token) || $token === '') {
            throw new ChatPlatformException('Microsoft refused the application credentials.');
        }

        Cache::put($cacheKey, $token, max(60, (int) $response->json('expires_in', 3600) - 120));

        return $token;
    }
}
