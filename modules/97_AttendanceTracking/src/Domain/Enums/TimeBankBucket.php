<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Domain\Enums;

use Modules\AttendanceTracking\Domain\Enums\Concerns\HasValues;

enum TimeBankBucket: string
{
    use HasValues;

    /** The flexitime balance (Gleitzeit, banca ore): worked minus scheduled minutes. */
    case Gleitzeit = 'gleitzeit';
    /** The statutory overtime (Ueberzeit, art. 12/13 ArG) that is owed as time off or as a 25% surcharge. */
    case UeberzeitArg = 'ueberzeit_arg';
}
