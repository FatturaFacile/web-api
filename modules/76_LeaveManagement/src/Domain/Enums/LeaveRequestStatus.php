<?php

declare(strict_types=1);

namespace Modules\LeaveManagement\Domain\Enums;

/**
 * Lifecycle of a leave request. IN_APPROVAL is the intermediate state of a multi-step approval chain: at least one step
 * is approved and at least one is still waiting. The balance ledger moves only on the final approval, so IN_APPROVAL
 * behaves like PENDING_APPROVAL everywhere (calendar, overlap, staffing, cancel and reject).
 */
enum LeaveRequestStatus: string
{
    case DRAFT = 'draft';
    case PENDING_APPROVAL = 'pending_approval';
    case IN_APPROVAL = 'in_approval';
    case APPROVED = 'approved';
    case REJECTED = 'rejected';
    case CANCELLED = 'cancelled';

    public function isPending(): bool
    {
        return $this === self::PENDING_APPROVAL || $this === self::IN_APPROVAL;
    }

    public function isActiveOnCalendar(): bool
    {
        return $this->isPending() || $this === self::APPROVED;
    }

    /**
     * The stored values of the statuses that wait for a decision.
     *
     * @return list<string>
     */
    public static function pendingValues(): array
    {
        return [self::PENDING_APPROVAL->value, self::IN_APPROVAL->value];
    }

    /**
     * The stored values of the statuses that occupy the calendar (waiting for a decision or approved).
     *
     * @return list<string>
     */
    public static function activeValues(): array
    {
        return [self::PENDING_APPROVAL->value, self::IN_APPROVAL->value, self::APPROVED->value];
    }
}
