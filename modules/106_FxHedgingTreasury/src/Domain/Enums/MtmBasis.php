<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\Enums;

use Modules\FxHedgingTreasury\Domain\Enums\Concerns\HasValues;

/**
 * How the forward rate of a valuation was found.
 */
enum MtmBasis: string
{
    use HasValues;

    case Observed = 'observed';
    case ParityFallback = 'parity_fallback';
}
