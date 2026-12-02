<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\Enums;

use Modules\FxHedgingTreasury\Domain\Enums\Concerns\HasValues;

/**
 * Jurisdiction whose compliance strategy applies.
 */
enum Jurisdiction: string
{
    use HasValues;

    case Ch = 'CH';
    case It = 'IT';
}
