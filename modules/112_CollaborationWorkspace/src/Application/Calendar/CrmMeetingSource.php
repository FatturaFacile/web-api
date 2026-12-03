<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Calendar;

use App\Models\Appointment;
use App\Models\User;
use Carbon\CarbonImmutable;
use Modules\CollaborationWorkspace\Application\Contracts\ErpCalendarEventSource;
use Modules\CollaborationWorkspace\Application\Dto\ErpCalendarItem;
use Modules\CollaborationWorkspace\Application\Services\CollaborationDictionary;
use Modules\CollaborationWorkspace\Domain\Enums\ErpEntityType;
use Modules\CollaborationWorkspace\Domain\Privacy\CalendarEventContent;

/**
 * CRM meetings (Mod 033) the user attends or organised. A change of time or title made in the calendar is applied back to the meeting.
 */
final class CrmMeetingSource implements ErpCalendarEventSource
{
    public function __construct(private readonly CollaborationDictionary $dictionary) {}

    public function type(): ErpEntityType
    {
        return ErpEntityType::CrmMeeting;
    }

    public function items(User $user, CarbonImmutable $from, CarbonImmutable $to, string $locale): array
    {
        $prefix = $this->dictionary->text($locale, 'COLLAB_WS.CALENDAR.PREFIX.CRM_MEETING');
        $link = $this->dictionary->text($locale, 'COLLAB_WS.CALENDAR.DESC.OPEN_IN_ERP');
        $items = [];

        foreach ($this->mine($user)->whereNull('cancelled_at')->where('starts_at', '<=', $to)->where('ends_at', '>=', $from)->get() as $meeting) {
            $items[] = new ErpCalendarItem((string) $meeting->id, new CalendarEventContent(
                summary: $prefix.': '.$meeting->title,
                description: trim((string) $meeting->description."\n".str_replace('{url}', rtrim((string) config('app.frontend_url'), '/').'/appointments/'.$meeting->id, $link)),
                start: CarbonImmutable::instance($meeting->starts_at)->utc(),
                end: CarbonImmutable::instance($meeting->ends_at)->utc(),
                allDay: (bool) $meeting->all_day,
                location: $meeting->address !== null && $meeting->address !== '' ? (string) $meeting->address : null,
            ));
        }

        return $items;
    }

    public function applyExternalChange(string $entityId, User $user, CalendarEventContent $content): bool
    {
        /** @var Appointment|null $meeting */
        $meeting = $this->mine($user)->whereNull('cancelled_at')->whereKey($entityId)->first();

        if ($meeting === null) {
            return false;
        }

        $changes = ['starts_at' => $content->start, 'ends_at' => $content->end, 'all_day' => $content->allDay];

        foreach (['it', 'de', 'fr', 'en'] as $language) {
            $prefix = $this->dictionary->text($language, 'COLLAB_WS.CALENDAR.PREFIX.CRM_MEETING').': ';

            if (str_starts_with($content->summary, $prefix) && trim(substr($content->summary, strlen($prefix))) !== '') {
                $changes['title'] = trim(substr($content->summary, strlen($prefix)));

                break;
            }
        }

        $meeting->fill($changes);

        if (! $meeting->isDirty()) {
            return false;
        }

        $meeting->save();

        return true;
    }

    /**
     * @return \Illuminate\Database\Eloquent\Builder<Appointment>
     */
    private function mine(User $user): \Illuminate\Database\Eloquent\Builder
    {
        return Appointment::query()->where(fn ($query) => $query
            ->whereHas('attendees', fn ($attendees) => $attendees->where('user_id', $user->id))
            ->orWhere('created_by', $user->id));
    }
}
