<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\Enums;

use Modules\FxHedgingTreasury\Domain\Enums\Concerns\HasValues;

/**
 * What a safe harbour breach does to a cash pool operation.
 */
enum SafeHarbourEnforcement: string
{
    use HasValues;

    case Warn = 'warn';
    case Block = 'block';
}
