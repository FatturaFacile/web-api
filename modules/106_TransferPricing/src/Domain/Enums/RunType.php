<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Domain\Enums;

use Modules\TransferPricing\Domain\Enums\Concerns\HasValues;

/**
 * Kind of allocation run.
 */
enum RunType: string
{
    use HasValues;

    case REGULAR = 'REGULAR';
    case YEAR_END_ADJUSTMENT = 'YEAR_END_ADJUSTMENT';
}
