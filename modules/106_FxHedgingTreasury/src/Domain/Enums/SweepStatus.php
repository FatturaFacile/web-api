<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\Enums;

use Modules\FxHedgingTreasury\Domain\Enums\Concerns\HasValues;

/**
 * State of a daily sweep.
 */
enum SweepStatus: string
{
    use HasValues;

    case Simulated = 'simulated';
    case Executed = 'executed';
}
