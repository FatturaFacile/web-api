<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Domain\Enums;

use Modules\AttendanceTracking\Domain\Enums\Concerns\HasValues;

enum TimesheetStatus: string
{
    use HasValues;

    case Open = 'open';
    case AnomalyPending = 'anomaly_pending';
    case Validated = 'validated';
    case ClosedForPayroll = 'closed_for_payroll';
}
