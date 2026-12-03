<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Domain\Enums;

use Modules\AttendanceTracking\Domain\Enums\Concerns\HasValues;

enum OvertimeCompensationMode: string
{
    use HasValues;

    /** The overtime stays in the time bank (Gleitzeit, banca ore) and is taken as time off. */
    case TimeBankGleitzeit = 'time_bank_gleitzeit';
    /** The overtime is paid with the payroll (Mod 076 / 077). */
    case PayrollPayout = 'payroll_payout';
}
