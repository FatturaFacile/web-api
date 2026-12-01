<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Domain\Enums;

use Modules\InternationalTaxEngine\Domain\Enums\Concerns\HasValues;

/**
 * How a service period is allocated to the sub-periods of a rate change: exact days, or the 30/360 month convention of AFC Info 19.
 */
enum AllocationMethod: string
{
    use HasValues;

    case DayCount = 'day_count';
    case Month30 = 'month_30';
}
