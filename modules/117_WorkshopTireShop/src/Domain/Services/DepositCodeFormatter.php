<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\Services;

/**
 * Format of the code of a tire deposit and of a work order number: PREFIX-YEAR-NUMBER, the number padded with zeros (HG-2027-00001).
 */
final class DepositCodeFormatter
{
    public static function format(string $prefix, int $year, int $number, int $padding = 5): string
    {
        return sprintf('%s-%04d-%0'.max(1, $padding).'d', $prefix, $year, $number);
    }
}
