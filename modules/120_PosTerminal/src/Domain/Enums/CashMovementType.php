<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Domain\Enums;

use Modules\PosTerminal\Domain\Enums\Concerns\HasValues;

/**
 * Mid-shift movement of the cash drawer.
 */
enum CashMovementType: string
{
    use HasValues;

    case CASH_IN = 'cash_in';
    case CASH_OUT = 'cash_out';
    case SAFE_DROP = 'safe_drop';

    /** +1 when the movement adds cash to the drawer, -1 when it takes cash out. */
    public function sign(): int
    {
        return $this === self::CASH_IN ? 1 : -1;
    }
}
