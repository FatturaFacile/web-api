<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\Enums;

use Modules\FxHedgingTreasury\Domain\Enums\Concerns\HasValues;

/**
 * Day-count convention of the intercompany interest.
 */
enum DayCountConvention: string
{
    use HasValues;

    case Act360 = 'act_360';
    case Act365 = 'act_365';
    case Thirty360 = 'thirty_360';
}
