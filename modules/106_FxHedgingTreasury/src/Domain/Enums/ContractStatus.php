<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\Enums;

use Modules\FxHedgingTreasury\Domain\Enums\Concerns\HasValues;

/**
 * Lifecycle of an FX derivative contract.
 */
enum ContractStatus: string
{
    use HasValues;

    case Draft = 'draft';
    case Active = 'active';
    case PartiallyAllocated = 'partially_allocated';
    case Settled = 'settled';
    case Expired = 'expired';
    case Cancelled = 'cancelled';
}
