<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Domain\Enums;

use Modules\PoolWellness\Domain\Enums\Concerns\HasValues;

/**
 * How the dose of a rule is computed.
 */
enum CalculationMode: string
{
    use HasValues;

    case PER_DELTA = 'PER_DELTA';
    case ACTIVE_CONTENT = 'ACTIVE_CONTENT';
    case FIXED = 'FIXED';
}
