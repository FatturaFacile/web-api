<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Domain\Enums;

use Modules\PoolWellness\Domain\Enums\Concerns\HasValues;

/**
 * Water balance read from the Langelier Saturation Index.
 */
enum WaterBalanceState: string
{
    use HasValues;

    case CORROSIVE = 'CORROSIVE';
    case BALANCED = 'BALANCED';
    case SCALE_FORMING = 'SCALE_FORMING';
}
