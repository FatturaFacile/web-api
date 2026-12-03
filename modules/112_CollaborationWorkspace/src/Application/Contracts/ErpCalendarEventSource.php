<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Contracts;

use App\Models\User;
use Carbon\CarbonImmutable;
use Modules\CollaborationWorkspace\Application\Dto\ErpCalendarItem;
use Modules\CollaborationWorkspace\Domain\Enums\ErpEntityType;
use Modules\CollaborationWorkspace\Domain\Privacy\CalendarEventContent;

/**
 * The ERP records of one kind that belong in the calendar of a user, in a window of time, already masked of everything that must not leave the ERP.
 */
interface ErpCalendarEventSource
{
    public function type(): ErpEntityType;

    /**
     * Must run inside the tenant context of the company.
     *
     * @return list<ErpCalendarItem>
     */
    public function items(User $user, CarbonImmutable $from, CarbonImmutable $to, string $locale): array;

    /**
     * Applies a change made in the calendar (time, title) to the ERP record, when this kind of record accepts it.
     *
     * @return bool whether the record was changed
     */
    public function applyExternalChange(string $entityId, User $user, CalendarEventContent $content): bool;
}
