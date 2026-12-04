<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Domain\Services;

use Carbon\CarbonInterface;
use Modules\SoftwareMspOperations\Domain\Contracts\ElapsedMeter;

/**
 * Elapsed minutes on the wall clock (24x7 support).
 */
final class WallClockMeter implements ElapsedMeter
{
    public function minutesBetween(CarbonInterface $from, CarbonInterface $to): int
    {
        if ($to->lessThanOrEqualTo($from)) {
            return 0;
        }

        return intdiv($to->getTimestamp() - $from->getTimestamp(), 60);
    }
}
