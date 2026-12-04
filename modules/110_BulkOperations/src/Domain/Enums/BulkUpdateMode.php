<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Domain\Enums;

enum BulkUpdateMode: string
{
    case Set = 'set';
    case Clear = 'clear';
    case IncreasePercent = 'increase_percent';
    case DecreasePercent = 'decrease_percent';
    case IncreaseAmount = 'increase_amount';
    case DecreaseAmount = 'decrease_amount';

    public function isArithmetic(): bool
    {
        return in_array($this, [self::IncreasePercent, self::DecreasePercent, self::IncreaseAmount, self::DecreaseAmount], true);
    }
}
