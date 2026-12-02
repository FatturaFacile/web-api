<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\Enums;

use Modules\FxHedgingTreasury\Domain\Enums\Concerns\HasValues;

/**
 * State of a quarterly cash pool interest liquidation.
 */
enum LiquidationStatus: string
{
    use HasValues;

    case Simulated = 'simulated';
    case Posted = 'posted';
}
