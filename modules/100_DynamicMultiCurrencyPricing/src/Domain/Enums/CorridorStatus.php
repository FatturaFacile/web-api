<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Domain\Enums;

use Modules\DynamicMultiCurrencyPricing\Domain\Enums\Concerns\HasValues;

/**
 * Position of a price list against its FX corridor (derived, not stored).
 */
enum CorridorStatus: string
{
    use HasValues;

    case IN_CORRIDOR = 'IN_CORRIDOR';
    case WARNING = 'WARNING';
    case BREACH_PROPOSAL_READY = 'BREACH_PROPOSAL_READY';
}
