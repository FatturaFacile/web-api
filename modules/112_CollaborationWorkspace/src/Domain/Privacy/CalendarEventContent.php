<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Domain\Privacy;

use Carbon\CarbonImmutable;

/**
 * What an ERP record looks like in an external calendar, already free of what must not leave the ERP.
 */
final readonly class CalendarEventContent
{
    public function __construct(
        public string $summary,
        public string $description,
        public CarbonImmutable $start,
        public CarbonImmutable $end,
        public bool $allDay,
        public ?string $location = null,
        /** busy, oof (out of office) or free */
        public string $showAs = 'busy',
    ) {}

    /**
     * Hash of what a person can see and change in the calendar (title, notes, place, time). An unchanged record is not pushed again, and an event that
     * comes back from the calendar with the same hash is the echo of our own write. The availability is left out on purpose: Google cannot return "out of
     * office", so it would make every echo look like an edit.
     */
    public function hash(): string
    {
        return hash('sha256', (string) json_encode([
            self::normalise($this->summary),
            self::normalise($this->description),
            $this->start->utc()->format('Y-m-d\TH:i:s'),
            $this->end->utc()->format('Y-m-d\TH:i:s'),
            $this->allDay,
            self::normalise((string) $this->location),
        ], JSON_UNESCAPED_UNICODE | JSON_UNESCAPED_SLASHES));
    }

    /**
     * Calendars return text with other line breaks and trailing blanks than the ones sent.
     */
    private static function normalise(string $text): string
    {
        return trim(str_replace(["\r\n", "\r"], "\n", $text));
    }
}
