<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Domain\Privacy;

use Carbon\CarbonImmutable;

/**
 * GDPR (Art. 9, health data) and Swiss nLPD (Art. 5 let. c, particularly sensitive personal data): an absence leaves the ERP only as a bare
 * "out of office" block. The kind of leave (sickness, accident, maternity, family care, ...), the employee's reason, the notes and the
 * medical or insurance references are never part of the event, whatever the calendar is shared with. The title is the localised text
 * of the seeded dictionary; the event is all day, opaque and shown as out of office.
 */
final class CalendarEventPrivacyMasker
{
    /**
     * The event of an approved leave. The last day is the last day of absence (inclusive); calendars take an exclusive end.
     */
    public function maskLeave(CarbonImmutable $firstDay, CarbonImmutable $lastDay, string $outOfOfficeTitle): CalendarEventContent
    {
        return new CalendarEventContent(
            summary: $outOfOfficeTitle,
            description: '',
            start: $firstDay->startOfDay(),
            end: $lastDay->startOfDay()->addDay(),
            allDay: true,
            location: null,
            showAs: 'oof',
        );
    }

    /**
     * Whether the event is exactly the masked block: the given title, no notes, no place, out of office.
     */
    public function isMasked(CalendarEventContent $event, string $outOfOfficeTitle): bool
    {
        return $event->summary === $outOfOfficeTitle && $event->description === '' && ($event->location === null || $event->location === '') && $event->showAs === 'oof' && $event->allDay;
    }

    /**
     * Whether any published text of the event contains one of the sensitive values.
     *
     * @param  list<string>  $sensitiveValues
     */
    public function leaks(CalendarEventContent $event, array $sensitiveValues): bool
    {
        $published = mb_strtolower($event->summary.' '.$event->description.' '.(string) $event->location);

        foreach ($sensitiveValues as $value) {
            $value = mb_strtolower(trim($value));

            if ($value !== '' && str_contains($published, $value)) {
                return true;
            }
        }

        return false;
    }
}
