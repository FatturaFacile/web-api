<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Domain\Enums;

use Modules\AttendanceTracking\Domain\Enums\Concerns\HasValues;

/**
 * Actions captured in the strictly immutable time entry audit log.
 */
enum AuditLogAction: string
{
    use HasValues;

    case Created = 'created';
    case Rectified = 'rectified';
    case Approved = 'approved';
    case Rejected = 'rejected';
}
