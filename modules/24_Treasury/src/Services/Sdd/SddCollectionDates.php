<?php

declare(strict_types=1);

namespace Modules\Treasury\Services\Sdd;

use Carbon\CarbonImmutable;

/**
 * Business-day arithmetic of the SEPA Direct Debit calendar (TARGET2 closing days).
 */
final class SddCollectionDates
{
    /**
     * Whether a bank settles on the date: not a weekend and not a TARGET holiday (1 Jan, Good Friday, Easter Monday, 1 May,
     * 25 and 26 Dec).
     */
    public static function isBusinessDay(CarbonImmutable $date): bool
    {
        if ($date->isWeekend()) {
            return false;
        }

        $fixed = ['01-01', '05-01', '12-25', '12-26'];

        if (in_array($date->format('m-d'), $fixed, true)) {
            return false;
        }

        $easter = self::easter((int) $date->format('Y'));

        return ! $date->equalTo($easter->subDays(2)) && ! $date->equalTo($easter->addDay());
    }

    /**
     * Easter Sunday of the year (Meeus / Jones / Butcher algorithm, no calendar extension needed).
     */
    public static function easter(int $year): CarbonImmutable
    {
        $a = $year % 19;
        $b = intdiv($year, 100);
        $c = $year % 100;
        $d = intdiv($b, 4);
        $e = $b % 4;
        $f = intdiv($b + 8, 25);
        $g = intdiv($b - $f + 1, 3);
        $h = (19 * $a + $b - $d - $g + 15) % 30;
        $i = intdiv($c, 4);
        $k = $c % 4;
        $l = (32 + 2 * $e + 2 * $i - $h - $k) % 7;
        $m = intdiv($a + 11 * $h + 22 * $l, 451);
        $month = intdiv($h + $l - 7 * $m + 114, 31);
        $day = (($h + $l - 7 * $m + 114) % 31) + 1;

        return CarbonImmutable::create($year, $month, $day)->startOfDay();
    }

    /**
     * The date `$days` business days after `$from`.
     */
    public static function addBusinessDays(CarbonImmutable $from, int $days): CarbonImmutable
    {
        $date = $from->startOfDay();

        while ($days > 0) {
            $date = $date->addDay();

            if (self::isBusinessDay($date)) {
                $days--;
            }
        }

        return $date;
    }
}
