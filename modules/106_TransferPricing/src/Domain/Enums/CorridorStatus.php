<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Domain\Enums;

use Modules\TransferPricing\Domain\Enums\Concerns\HasValues;

/**
 * Position of a profit level indicator against the interquartile range.
 */
enum CorridorStatus: string
{
    use HasValues;

    case WITHIN_IQR = 'WITHIN_IQR';
    case WARNING_NEAR_BOUNDARY = 'WARNING_NEAR_BOUNDARY';
    case OUT_OF_RANGE_BELOW_Q1 = 'OUT_OF_RANGE_BELOW_Q1';
    case OUT_OF_RANGE_ABOVE_Q3 = 'OUT_OF_RANGE_ABOVE_Q3';
    case NO_BENCHMARK = 'NO_BENCHMARK';
    case NO_DATA = 'NO_DATA';
}
