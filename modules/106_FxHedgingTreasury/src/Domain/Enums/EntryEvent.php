<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\Enums;

use Modules\FxHedgingTreasury\Domain\Enums\Concerns\HasValues;

/**
 * Accounting event that generates a derivative entry.
 */
enum EntryEvent: string
{
    use HasValues;

    case Valuation = 'valuation';
    case Settlement = 'settlement';
    case Recycling = 'recycling';
}
