<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Domain\Enums;

use Modules\PoolWellness\Domain\Enums\Concerns\HasValues;

/**
 * Overflow / circulation system of the basin.
 */
enum CirculationType: string
{
    use HasValues;

    case SKIMMER = 'SKIMMER';
    case INFINITY_OVERFLOW_WITH_BALANCE_TANK = 'INFINITY_OVERFLOW_WITH_BALANCE_TANK';
}
