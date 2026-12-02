<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Domain\Enums;

use Modules\AttendanceTracking\Domain\Enums\Concerns\HasValues;

enum TimeBankTransactionType: string
{
    use HasValues;

    /** The first posting of a day. */
    case DailyDelta = 'daily_delta';
    /** A later posting of a day whose punches or corrections changed: the difference with what is already posted. */
    case Adjustment = 'adjustment';
    /** The approved overtime paid with the payroll at the monthly close: leaves the bank. */
    case PayrollPayout = 'payroll_payout';
    /** Hours bank accrual posting (positive delta). */
    case Accrual = 'accrual';
    /** Hours bank usage / compensatory leave consumption (negative delta). */
    case Usage = 'usage';
    /** Explicit manual adjustment by HR / personnel office with mandatory reason. */
    case ManualAdjustment = 'manual_adjustment';
    /** Period close settlement posting. */
    case MonthlyClose = 'monthly_close';
}
