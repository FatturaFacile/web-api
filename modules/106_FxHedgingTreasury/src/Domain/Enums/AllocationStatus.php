<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\Enums;

use Modules\FxHedgingTreasury\Domain\Enums\Concerns\HasValues;

/**
 * State of the allocation of a contract to a commercial item.
 */
enum AllocationStatus: string
{
    use HasValues;

    case Open = 'open';
    case Settled = 'settled';
    case Cancelled = 'cancelled';
}
