<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Domain\Enums;

use Modules\IndustrialCostAccounting\Domain\Enums\Concerns\HasValues;

/**
 * Allocation algorithm of the secondary costs.
 */
enum AllocationMethod: string
{
    use HasValues;

    case STEP_DOWN = 'STEP_DOWN';
    case RECIPROCAL_MATRIX = 'RECIPROCAL_MATRIX';
}
