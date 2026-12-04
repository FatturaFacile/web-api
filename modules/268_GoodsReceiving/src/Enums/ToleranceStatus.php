<?php

declare(strict_types=1);

namespace Modules\GoodsReceiving\Enums;

/**
 * Outcome of the delivery tolerance check of a receipt line.
 */
enum ToleranceStatus: string
{
    case WithinTolerance = 'within_tolerance';
    case OverToleranceWarning = 'over_tolerance_warning';
    case OverToleranceBlocked = 'over_tolerance_blocked';
    case UnderToleranceWarning = 'under_tolerance_warning';
    case UnderToleranceBlocked = 'under_tolerance_blocked';
    case ApprovedOverride = 'approved_override';

    public function isBlocked(): bool
    {
        return $this === self::OverToleranceBlocked || $this === self::UnderToleranceBlocked;
    }

    public function isWarning(): bool
    {
        return $this === self::OverToleranceWarning || $this === self::UnderToleranceWarning;
    }
}
