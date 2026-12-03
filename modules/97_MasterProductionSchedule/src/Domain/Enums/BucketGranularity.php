<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Domain\Enums;

/**
 * Length of one MPS time bucket.
 */
enum BucketGranularity: string
{
    case Daily = 'Daily';
    case Weekly = 'Weekly';
    case Monthly = 'Monthly';

}
