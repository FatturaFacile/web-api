<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Services;

use Illuminate\Support\Facades\Cache;
use Modules\CollaborationWorkspace\Jobs\ProcessChatEventJob;

/**
 * Routes the verified events of the Slack Events API: the URL verification challenge, shared links (link_shared), mentions of the app (app_mention) and
 * direct messages to it (message.im). Slack retries an event it did not see acknowledged: an event id is handled once.
 */
final class SlackEventRouter
{
    /**
     * @param  array<string, mixed>  $payload
     * @return array<string, mixed> the JSON answer
     */
    public function route(array $payload): array
    {
        if (($payload['type'] ?? '') === 'url_verification') {
            return ['challenge' => (string) ($payload['challenge'] ?? '')];
        }

        if (($payload['type'] ?? '') !== 'event_callback' || ! is_array($payload['event'] ?? null)) {
            return ['ok' => true];
        }

        $eventId = (string) ($payload['event_id'] ?? '');

        if ($eventId !== '' && ! Cache::add('collaboration:slack-event:'.$eventId, 1, 600)) {
            return ['ok' => true];
        }

        /** @var array<string, mixed> $event */
        $event = $payload['event'];
        $workspace = (string) ($payload['team_id'] ?? $event['team'] ?? '');
        $user = (string) ($event['user'] ?? '');

        if ($workspace === '' || $user === '' || isset($event['bot_id'])) {
            return ['ok' => true];
        }

        match ($event['type'] ?? '') {
            'link_shared' => $this->linkShared($workspace, $user, $event),
            'app_mention' => $this->copilot($workspace, $user, $event, (string) ($event['thread_ts'] ?? $event['ts'] ?? '')),
            'message' => ($event['channel_type'] ?? '') === 'im' && ! isset($event['subtype']) ? $this->copilot($workspace, $user, $event, null) : null,
            default => null,
        };

        return ['ok' => true];
    }

    /**
     * @param  array<string, mixed>  $event
     */
    private function linkShared(string $workspace, string $user, array $event): void
    {
        $urls = array_values(array_filter(array_map(static fn (mixed $link): ?string => is_array($link) && isset($link['url']) ? (string) $link['url'] : null, (array) ($event['links'] ?? []))));

        if ($urls === []) {
            return;
        }

        ProcessChatEventJob::dispatch(ProcessChatEventJob::SlackLinkShared, [
            'workspace_id' => $workspace, 'user_id' => $user, 'urls' => $urls, 'channel' => (string) ($event['channel'] ?? ''), 'message_ts' => (string) ($event['message_ts'] ?? ''),
        ]);
    }

    /**
     * @param  array<string, mixed>  $event
     */
    private function copilot(string $workspace, string $user, array $event, ?string $threadTs): void
    {
        $text = (string) ($event['text'] ?? '');

        if (trim($text) === '' || ! isset($event['channel'])) {
            return;
        }

        ProcessChatEventJob::dispatch(ProcessChatEventJob::SlackCopilot, [
            'workspace_id' => $workspace, 'user_id' => $user, 'text' => $text, 'channel' => (string) $event['channel'], 'thread_ts' => $threadTs,
        ]);
    }
}
