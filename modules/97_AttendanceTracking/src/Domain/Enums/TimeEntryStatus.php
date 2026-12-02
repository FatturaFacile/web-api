<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Domain\Enums;

use Modules\AttendanceTracking\Domain\Enums\Concerns\HasValues;

/**
 * Verification status of an individual punch event.
 */
enum TimeEntryStatus: string
{
    use HasValues;

    case Valid = 'valid';
    case PendingApproval = 'pending_approval';
    case Rejected = 'rejected';
    case Rectified = 'rectified';
}
