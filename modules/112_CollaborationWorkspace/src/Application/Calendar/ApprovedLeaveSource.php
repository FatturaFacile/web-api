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
use Modules\CollaborationWorkspace\Domain\Privacy\CalendarEventPrivacyMasker;
use Modules\LeaveManagement\Models\LeaveRequest;

/**
 * The approved absences (Mod 074) of the employee the user is, published ONLY as the masked "Out of Office" block (GDPR Art. 9, Swiss nLPD): the leave
 * type, the reasons, the notes and the medical, accident or insurance references of the request are never read into the event.
 */
final class ApprovedLeaveSource implements ErpCalendarEventSource
{
    public function __construct(
        private readonly CollaborationDictionary $dictionary,
        private readonly CalendarEventPrivacyMasker $masker,
    ) {}

    public function type(): ErpEntityType
    {
        return ErpEntityType::HrLeave;
    }

    public function items(User $user, CarbonImmutable $from, CarbonImmutable $to, string $locale): array
    {
        $title = $this->dictionary->text($locale, 'COLLAB_WS.CALENDAR.OUT_OF_OFFICE');
        $items = [];

        // Only the id and the dates are selected: nothing else of the request can reach the event.
        $leaves = LeaveRequest::query()->select(['id', 'start_date', 'end_date'])
            ->where('status', 'approved')
            ->whereHas('employee', fn ($employee) => $employee->where('user_id', $user->id))
            ->where('start_date', '<=', $to->toDateString())->where('end_date', '>=', $from->toDateString())
            ->get();

        foreach ($leaves as $leave) {
            $items[] = new ErpCalendarItem((string) $leave->id, $this->masker->maskLeave(
                CarbonImmutable::parse($leave->start_date->toDateString(), 'UTC'),
                CarbonImmutable::parse($leave->end_date->toDateString(), 'UTC'),
                $title,
            ));
        }

        return $items;
    }

    public function applyExternalChange(string $entityId, User $user, CalendarEventContent $content): bool
    {
        // An absence is decided by the approval workflow: the calendar can never change it.
        return false;
    }
}
