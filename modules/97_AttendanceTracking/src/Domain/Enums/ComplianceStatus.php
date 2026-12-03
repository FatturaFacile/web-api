<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Domain\Enums;

use Modules\AttendanceTracking\Domain\Enums\Concerns\HasValues;

enum ComplianceStatus: string
{
    use HasValues;

    case Compliant = 'compliant';
    case Warning = 'warning';
    case Violation = 'violation';
}
