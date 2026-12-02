<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Domain\Enums;

use Modules\AttendanceTracking\Domain\Enums\Concerns\HasValues;

enum AnomalySeverity: string
{
    use HasValues;

    case Warning = 'warning';
    case Violation = 'violation';
}
