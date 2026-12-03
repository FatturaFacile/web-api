<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\Enums;

use Modules\FxHedgingTreasury\Domain\Enums\Concerns\HasValues;

/**
 * Origin of a market rate.
 */
enum RateSource: string
{
    use HasValues;

    case Ecb = 'ecb';
    case Snb = 'snb';
    case Manual = 'manual';
    case Seed = 'seed';
}
