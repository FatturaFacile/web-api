<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Domain\Enums;

use Modules\SoftwareMspOperations\Domain\Enums\Concerns\HasValues;

/**
 * Time-of-day band of the work: the multiplier of a deduction depends on it.
 */
enum TimeBand: string
{
    use HasValues;

    case BUSINESS = 'business';
    case AFTER_HOURS = 'after_hours';
    case WEEKEND = 'weekend';
    case HOLIDAY = 'holiday';
}
