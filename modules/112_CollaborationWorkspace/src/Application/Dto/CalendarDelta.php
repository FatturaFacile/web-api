<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Dto;

/**
 * The changes of a calendar since the last sync token: the changed events, the ids of the deleted ones and the token for the next round. When the
 * provider no longer knows the token (HTTP 410) the delta is empty and asks for a full resync.
 */
final readonly class CalendarDelta
{
    /**
     * @param  list<ExternalCalendarEvent>  $changed
     * @param  list<string>  $deletedIds
     */
    public function __construct(
        public array $changed,
        public array $deletedIds,
        public ?string $nextToken,
        public bool $resetRequired = false,
    ) {}
}
