<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Infrastructure\Calendar;

use Carbon\CarbonImmutable;
use Illuminate\Http\Client\ConnectionException;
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
 * Google Calendar: the calendar list, events.list with an incremental syncToken (HTTP 410 means the token expired and the calendar is listed again) and the
 * events of the user. An absence is written opaque (busy) and private, with the masked title only.
 */
final class GoogleCalendarClient implements CalendarProviderClient
{
    public function provider(): CalendarProvider
    {
        return CalendarProvider::GoogleCalendar;
    }

    public function calendars(string $accessToken): array
    {
        $body = $this->send($accessToken, 'get', '/users/me/calendarList', ['minAccessRole' => 'writer']);
        $calendars = [];

        foreach ((array) ($body['items'] ?? []) as $calendar) {
            if (is_array($calendar) && isset($calendar['id'])) {
                $calendars[] = ['id' => (string) $calendar['id'], 'name' => (string) ($calendar['summary'] ?? $calendar['id'])];
            }
        }

        return $calendars;
    }

    public function delta(string $accessToken, string $calendarId, ?string $token, CarbonImmutable $from, CarbonImmutable $to): CalendarDelta
    {
        $query = ['showDeleted' => 'true', 'maxResults' => 250];
        $query += $token !== null ? ['syncToken' => $token] : ['timeMin' => $from->utc()->toRfc3339String(), 'timeMax' => $to->utc()->toRfc3339String()];

        $changed = [];
        $deleted = [];
        $next = null;

        for ($page = 0; $page < 50; $page++) {
            $response = $this->raw($accessToken, 'get', '/calendars/'.rawurlencode($calendarId).'/events', $query);

            if ($response->status() === 410) {
                return new CalendarDelta([], [], null, true);
            }

            if (! $response->successful()) {
                throw new ChatPlatformException('Google Calendar answered HTTP '.$response->status().' listing events.');
            }

            $body = (array) $response->json();

            foreach ((array) ($body['items'] ?? []) as $event) {
                if (! is_array($event) || ! isset($event['id'])) {
                    continue;
                }

                if (($event['status'] ?? '') === 'cancelled') {
                    $deleted[] = (string) $event['id'];

                    continue;
                }

                $changed[] = $this->event($event);
            }

            if (isset($body['nextPageToken'])) {
                $query['pageToken'] = (string) $body['nextPageToken'];

                continue;
            }

            $next = isset($body['nextSyncToken']) ? (string) $body['nextSyncToken'] : null;

            break;
        }

        return new CalendarDelta($changed, $deleted, $next);
    }

    public function create(string $accessToken, string $calendarId, CalendarEventContent $content, string $entityKey): ExternalEventRef
    {
        $payload = $this->payload($content) + ['extendedProperties' => ['private' => [(string) config('collaboration_workspace.calendar.event_marker_key') => $entityKey]]];
        $body = $this->send($accessToken, 'post', '/calendars/'.rawurlencode($calendarId).'/events', $payload);

        return new ExternalEventRef((string) ($body['id'] ?? ''), isset($body['etag']) ? (string) $body['etag'] : null);
    }

    public function update(string $accessToken, string $calendarId, string $eventId, CalendarEventContent $content): ExternalEventRef
    {
        $body = $this->send($accessToken, 'patch', '/calendars/'.rawurlencode($calendarId).'/events/'.rawurlencode($eventId), $this->payload($content));

        return new ExternalEventRef($eventId, isset($body['etag']) ? (string) $body['etag'] : null);
    }

    public function delete(string $accessToken, string $calendarId, string $eventId): void
    {
        $response = $this->raw($accessToken, 'delete', '/calendars/'.rawurlencode($calendarId).'/events/'.rawurlencode($eventId));

        if (! $response->successful() && ! in_array($response->status(), [404, 410], true)) {
            throw new ChatPlatformException('Google Calendar answered HTTP '.$response->status().' deleting an event.');
        }
    }

    /**
     * @return array<string, mixed>
     */
    private function payload(CalendarEventContent $content): array
    {
        $time = fn (CarbonImmutable $moment): array => $content->allDay
            ? ['date' => $moment->utc()->format('Y-m-d')]
            : ['dateTime' => $moment->utc()->toRfc3339String(), 'timeZone' => 'UTC'];

        return [
            'summary' => $content->summary,
            'description' => $content->description,
            'location' => (string) $content->location,
            'start' => $time($content->start),
            'end' => $time($content->end),
            'transparency' => $content->showAs === 'free' ? 'transparent' : 'opaque',
            'visibility' => $content->showAs === 'oof' ? 'private' : 'default',
            'reminders' => ['useDefault' => false],
        ];
    }

    /**
     * @param  array<string, mixed>  $event
     */
    private function event(array $event): ExternalCalendarEvent
    {
        $allDay = isset($event['start']['date']);

        return new ExternalCalendarEvent(
            id: (string) $event['id'],
            etag: isset($event['etag']) ? (string) $event['etag'] : null,
            summary: (string) ($event['summary'] ?? ''),
            description: (string) ($event['description'] ?? ''),
            start: CarbonImmutable::parse((string) ($event['start']['dateTime'] ?? $event['start']['date'] ?? 'now'), 'UTC')->utc(),
            end: CarbonImmutable::parse((string) ($event['end']['dateTime'] ?? $event['end']['date'] ?? 'now'), 'UTC')->utc(),
            allDay: $allDay,
            location: isset($event['location']) && $event['location'] !== '' ? (string) $event['location'] : null,
        );
    }

    /**
     * @param  array<string, mixed>  $payload
     * @return array<string, mixed>
     */
    private function send(string $accessToken, string $verb, string $path, array $payload = []): array
    {
        $response = $this->raw($accessToken, $verb, $path, $payload);

        if (! $response->successful()) {
            throw new ChatPlatformException('Google Calendar answered HTTP '.$response->status().' for '.$path.'.');
        }

        return (array) $response->json();
    }

    /**
     * @param  array<string, mixed>  $payload
     */
    private function raw(string $accessToken, string $verb, string $path, array $payload = []): Response
    {
        try {
            return Http::withToken($accessToken)->acceptJson()->asJson()->timeout(20)->{$verb}(rtrim((string) config('collaboration_workspace.google.calendar_base_url'), '/').$path, $payload);
        } catch (ConnectionException) {
            throw new ChatPlatformException('Google Calendar could not be reached.');
        }
    }
}
