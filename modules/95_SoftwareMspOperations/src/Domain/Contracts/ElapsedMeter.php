<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Domain\Contracts;

use Carbon\CarbonInterface;

/**
 * How time is measured for an SLA: wall-clock minutes (24x7 support) or the minutes inside the business hours calendar of the customer.
 */
interface ElapsedMeter
{
    public function minutesBetween(CarbonInterface $from, CarbonInterface $to): int;
}
