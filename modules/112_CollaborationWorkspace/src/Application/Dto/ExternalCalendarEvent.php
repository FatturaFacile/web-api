<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Dto;

use Carbon\CarbonImmutable;
use Modules\CollaborationWorkspace\Domain\Privacy\CalendarEventContent;

/**
 * An event as the calendar provider reports it in a delta.
 */
final readonly class ExternalCalendarEvent
{
    public function __construct(
        public string $id,
        public ?string $etag,
        public string $summary,
        public string $description,
        public CarbonImmutable $start,
        public CarbonImmutable $end,
        public bool $allDay,
        public ?string $location = null,
    ) {}

    public function toContent(): CalendarEventContent
    {
        return new CalendarEventContent($this->summary, $this->description, $this->start, $this->end, $this->allDay, $this->location);
    }
}
