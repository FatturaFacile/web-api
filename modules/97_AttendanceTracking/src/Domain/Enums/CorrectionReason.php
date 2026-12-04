<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Domain\Enums;

use Modules\AttendanceTracking\Domain\Enums\Concerns\HasValues;

enum CorrectionReason: string
{
    use HasValues;

    case ForgotToClock = 'forgot_to_clock';
    case BadgeMalfunction = 'badge_malfunction';
    case ExternalClientMeeting = 'external_client_meeting';
    case ConnectivityIssue = 'connectivity_issue';
    case Other = 'other';
}
