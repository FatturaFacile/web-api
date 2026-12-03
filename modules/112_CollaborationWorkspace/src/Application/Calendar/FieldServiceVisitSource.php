<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Calendar;

use App\Models\User;
use Carbon\CarbonImmutable;
use Modules\CollaborationWorkspace\Application\Contracts\ErpCalendarEventSource;
use Modules\CollaborationWorkspace\Application\Dto\ErpCalendarItem;
use Modules\CollaborationWorkspace\Application\Services\CollaborationDictionary;
use Modules\CollaborationWorkspace\Domain\Enums\ErpEntityType;
use Modules\CollaborationWorkspace\Domain\Privacy\CalendarEventContent;
use Modules\ServiceManagement\Models\ServiceAppointment;

/**
 * The scheduled field service visits (Mod 084) of the technician the user is. The ERP planning is the master: a change made in the calendar is put back.
 */
final class FieldServiceVisitSource implements ErpCalendarEventSource
{
    public function __construct(private readonly CollaborationDictionary $dictionary) {}

    public function type(): ErpEntityType
    {
        return ErpEntityType::FieldServiceVisit;
    }

    public function items(User $user, CarbonImmutable $from, CarbonImmutable $to, string $locale): array
    {
        $prefix = $this->dictionary->text($locale, 'COLLAB_WS.CALENDAR.PREFIX.FIELD_VISIT');
        $link = $this->dictionary->text($locale, 'COLLAB_WS.CALENDAR.DESC.OPEN_IN_ERP');
        $items = [];

        $visits = ServiceAppointment::query()->with('workOrder')
            ->whereHas('technician', fn ($technician) => $technician->where('user_id', $user->id))
            ->whereNotIn('status', ['cancelled', 'missed'])
            ->where('start_time', '<=', $to)->where('end_time', '>=', $from)
            ->get();

        foreach ($visits as $visit) {
            $title = (string) ($visit->workOrder?->title ?? $visit->appointment_number);

            $items[] = new ErpCalendarItem((string) $visit->id, new CalendarEventContent(
                summary: $prefix.': '.$title,
                description: trim(implode("\n", array_filter([
                    (string) ($visit->workOrder?->work_order_number ?? ''),
                    (string) ($visit->notes ?? ''),
                    str_replace('{url}', rtrim((string) config('app.frontend_url'), '/').'/field-service/work-orders/'.($visit->work_order_id ?? ''), $link),
                ]))),
                start: CarbonImmutable::instance($visit->start_time)->utc(),
                end: CarbonImmutable::instance($visit->end_time)->utc(),
                allDay: false,
            ));
        }

        return $items;
    }

    public function applyExternalChange(string $entityId, User $user, CalendarEventContent $content): bool
    {
        // The dispatch board owns the planning of a technician: the calendar only shows it.
        return false;
    }
}
