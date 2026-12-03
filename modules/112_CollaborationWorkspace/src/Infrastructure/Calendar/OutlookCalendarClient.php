<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Infrastructure\Calendar;

use Carbon\CarbonImmutable;
use Illuminate\Http\Client\ConnectionException;
use Illuminate\Http\Client\PendingRequest;
use Illuminate\Http\Client\Response;
use Illuminate\Support\Facades\Http;
use Modules\CollaborationWorkspace\Application\Contracts\CalendarProviderClient;
use Modules\CollaborationWorkspace\Application\Dto\CalendarDelta;
use Modules\CollaborationWorkspace\Application\Dto\ExternalCalendarEvent;
use Modules\CollaborationWorkspace\Application\Dto\ExternalEventRef;
use Modules\CollaborationWorkspace\Application\Exceptions\ChatPlatformException;
use Modules\CollaborationWorkspace\Domain\Enums\CalendarProvider;
use Modules\CollaborationWorkspace\Domain\Privacy\CalendarEventContent;

/**
 * Outlook 365 through Microsoft Graph: the calendar list, the delta of /calendarView (the token is the @odata.deltaLink) and the events of the user.
 * Every time is exchanged in UTC (Prefer: outlook.timezone="UTC"). An absence is written as an opaque, private "out of office" block.
 */
final class OutlookCalendarClient implements CalendarProviderClient
{
    public function provider(): CalendarProvider
    {
        return CalendarProvider::MicrosoftGraphOutlook;
    }

    public function calendars(string $accessToken): array
    {
        $body = $this->send($accessToken, 'get', '/me/calendars', ['$select' => 'id,name,canEdit', '$top' => 50]);
        $calendars = [];

        foreach ((array) ($body['value'] ?? []) as $calendar) {
            if (is_array($calendar) && isset($calendar['id']) && ($calendar['canEdit'] ?? true)) {
                $calendars[] = ['id' => (string) $calendar['id'], 'name' => (string) ($calendar['name'] ?? $calendar['id'])];
            }
        }

        return $calendars;
    }

    public function delta(string $accessToken, string $calendarId, ?string $token, CarbonImmutable $from, CarbonImmutable $to): CalendarDelta
    {
        $url = $token ?? $this->url('/me/calendars/'.rawurlencode($calendarId).'/calendarView/delta').'?'.http_build_query([
            'startDateTime' => $from->utc()->format('Y-m-d\TH:i:s\Z'),
            'endDateTime' => $to->utc()->format('Y-m-d\TH:i:s\Z'),
        ]);

        $changed = [];
        $deleted = [];
        $next = null;

        for ($page = 0; $page < 50; $page++) {
            $response = $this->raw($accessToken, 'get', $url);

            if ($response->status() === 410) {
                return new CalendarDelta([], [], null, true);
            }

            $body = $this->body($response);

            foreach ((array) ($body['value'] ?? []) as $event) {
                if (! is_array($event) || ! isset($event['id'])) {
                    continue;
                }

                if (isset($event['@removed'])) {
                    $deleted[] = (string) $event['id'];

                    continue;
                }

                $changed[] = $this->event($event);
            }

            if (isset($body['@odata.nextLink'])) {
                $url = (string) $body['@odata.nextLink'];

                continue;
            }

            $next = isset($body['@odata.deltaLink']) ? (string) $body['@odata.deltaLink'] : null;

            break;
        }

        return new CalendarDelta($changed, $deleted, $next);
    }

    public function create(string $accessToken, string $calendarId, CalendarEventContent $content, string $entityKey): ExternalEventRef
    {
        $body = $this->send($accessToken, 'post', '/me/calendars/'.rawurlencode($calendarId).'/events', $this->payload($content));

        return new ExternalEventRef((string) ($body['id'] ?? ''), isset($body['@odata.etag']) ? (string) $body['@odata.etag'] : null);
    }

    public function update(string $accessToken, string $calendarId, string $eventId, CalendarEventContent $content): ExternalEventRef
    {
        $body = $this->send($accessToken, 'patch', '/me/events/'.rawurlencode($eventId), $this->payload($content));

        return new ExternalEventRef($eventId, isset($body['@odata.etag']) ? (string) $body['@odata.etag'] : null);
    }

    public function delete(string $accessToken, string $calendarId, string $eventId): void
    {
        $response = $this->raw($accessToken, 'delete', $this->url('/me/events/'.rawurlencode($eventId)));

        if (! $response->successful() && $response->status() !== 404) {
            throw new ChatPlatformException('Microsoft Graph answered HTTP '.$response->status().' deleting an event.');
        }
    }

    /**
     * @return array<string, mixed>
     */
    private function payload(CalendarEventContent $content): array
    {
        $format = $content->allDay ? 'Y-m-d\T00:00:00' : 'Y-m-d\TH:i:s';

        return [
            'subject' => $content->summary,
            'body' => ['contentType' => 'text', 'content' => $content->description],
            'start' => ['dateTime' => $content->start->utc()->format($format), 'timeZone' => 'UTC'],
            'end' => ['dateTime' => $content->end->utc()->format($format), 'timeZone' => 'UTC'],
            'isAllDay' => $content->allDay,
            'location' => ['displayName' => (string) $content->location],
            'showAs' => in_array($content->showAs, ['busy', 'oof', 'free'], true) ? $content->showAs : 'busy',
            'sensitivity' => $content->showAs === 'oof' ? 'private' : 'normal',
            'isReminderOn' => false,
        ];
    }

    /**
     * @param  array<string, mixed>  $event
     */
    private function event(array $event): ExternalCalendarEvent
    {
        $body = (array) ($event['body'] ?? []);
        $description = (string) ($body['content'] ?? $event['bodyPreview'] ?? '');

        if (($body['contentType'] ?? 'text') === 'html') {
            $description = trim(html_entity_decode(strip_tags($description)));
        }

        return new ExternalCalendarEvent(
            id: (string) $event['id'],
            etag: isset($event['@odata.etag']) ? (string) $event['@odata.etag'] : null,
            summary: (string) ($event['subject'] ?? ''),
            description: $description,
            start: CarbonImmutable::parse((string) ($event['start']['dateTime'] ?? 'now'), 'UTC')->utc(),
            end: CarbonImmutable::parse((string) ($event['end']['dateTime'] ?? 'now'), 'UTC')->utc(),
            allDay: (bool) ($event['isAllDay'] ?? false),
            location: isset($event['location']['displayName']) && $event['location']['displayName'] !== '' ? (string) $event['location']['displayName'] : null,
        );
    }

    /**
     * @param  array<string, mixed>  $payload
     * @return array<string, mixed>
     */
    private function send(string $accessToken, string $verb, string $path, array $payload = []): array
    {
        $response = $this->raw($accessToken, $verb, $this->url($path), $payload);

        if (! $response->successful()) {
            throw new ChatPlatformException('Microsoft Graph answered HTTP '.$response->status().' for '.$path.'.');
        }

        return $this->body($response);
    }

    /**
     * @param  array<string, mixed>  $payload
     */
    private function raw(string $accessToken, string $verb, string $url, array $payload = []): Response
    {
        try {
            return $this->request($accessToken)->{$verb}($url, $payload);
        } catch (ConnectionException) {
            throw new ChatPlatformException('Microsoft Graph could not be reached.');
        }
    }

    /**
     * @return array<string, mixed>
     */
    private function body(Response $response): array
    {
        if (! $response->successful()) {
            throw new ChatPlatformException('Microsoft Graph answered HTTP '.$response->status().'.');
        }

        return (array) $response->json();
    }

    private function request(string $accessToken): PendingRequest
    {
        return Http::withToken($accessToken)->acceptJson()->asJson()->timeout(20)->withHeaders(['Prefer' => 'outlook.timezone="UTC"']);
    }

    private function url(string $path): string
    {
        return rtrim((string) config('collaboration_workspace.teams.graph_base_url'), '/').$path;
    }
}
