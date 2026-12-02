<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Domain\Enums;

use Modules\PackagingCompliance\Domain\Enums\Concerns\HasValues;

/**
 * Length of a declaration period.
 */
enum PeriodType: string
{
    use HasValues;

    case Monthly = 'MONTHLY';
    case Quarterly = 'QUARTERLY';
    case Annual = 'ANNUAL';
}
