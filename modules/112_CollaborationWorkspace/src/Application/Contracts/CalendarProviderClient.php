<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Contracts;

use Carbon\CarbonImmutable;
use Modules\CollaborationWorkspace\Application\Dto\CalendarDelta;
use Modules\CollaborationWorkspace\Application\Dto\ExternalEventRef;
use Modules\CollaborationWorkspace\Domain\Enums\CalendarProvider;
use Modules\CollaborationWorkspace\Domain\Privacy\CalendarEventContent;

/**
 * Microsoft Graph (Outlook 365) or Google Calendar, reached with the delegated access token of the user.
 */
interface CalendarProviderClient
{
    public function provider(): CalendarProvider;

    /**
     * The calendars the user can write to.
     *
     * @return list<array{id: string, name: string}>
     *
     * @throws \Modules\CollaborationWorkspace\Application\Exceptions\ChatPlatformException
     */
    public function calendars(string $accessToken): array;

    /**
     * The changes since the token; a first call (null token) lists the events of the window and returns the token to continue from.
     *
     * @throws \Modules\CollaborationWorkspace\Application\Exceptions\ChatPlatformException
     */
    public function delta(string $accessToken, string $calendarId, ?string $token, CarbonImmutable $from, CarbonImmutable $to): CalendarDelta;

    /**
     * @throws \Modules\CollaborationWorkspace\Application\Exceptions\ChatPlatformException
     */
    public function create(string $accessToken, string $calendarId, CalendarEventContent $content, string $entityKey): ExternalEventRef;

    /**
     * @throws \Modules\CollaborationWorkspace\Application\Exceptions\ChatPlatformException
     */
    public function update(string $accessToken, string $calendarId, string $eventId, CalendarEventContent $content): ExternalEventRef;

    /**
     * @throws \Modules\CollaborationWorkspace\Application\Exceptions\ChatPlatformException
     */
    public function delete(string $accessToken, string $calendarId, string $eventId): void;
}
