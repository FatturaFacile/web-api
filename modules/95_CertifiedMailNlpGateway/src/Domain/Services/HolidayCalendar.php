<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Domain\Services;

use DateTimeImmutable;
use Modules\CertifiedMailNlpGateway\Domain\Enums\Jurisdiction;

/**
 * Public holidays that move a statutory term when it ends on one of them (art. 155 c.p.c. and art. 31 SchKG: a term that ends on a Saturday, a Sunday or
 * a public holiday ends on the next working day). Italy: the national holidays. Switzerland: the federal holidays plus Good Friday, Easter Monday,
 * Ascension, Whit Monday and 26 December, which every canton observes as a day of rest for the purposes of the term.
 */
final class HolidayCalendar
{
    /**
     * @return list<string> Y-m-d dates
     */
    public function holidays(Jurisdiction $jurisdiction, int $year): array
    {
        $easter = $this->easter($year);
        $fixed = fn (int $month, int $day): string => sprintf('%04d-%02d-%02d', $year, $month, $day);
        $moving = fn (int $days): string => $easter->modify(($days >= 0 ? '+' : '').$days.' days')->format('Y-m-d');

        return match ($jurisdiction) {
            Jurisdiction::Italy => [
                $fixed(1, 1), $fixed(1, 6), $moving(1), $fixed(4, 25), $fixed(5, 1), $fixed(6, 2), $fixed(8, 15), $fixed(11, 1), $fixed(12, 8), $fixed(12, 25), $fixed(12, 26),
            ],
            Jurisdiction::Switzerland => [
                $fixed(1, 1), $moving(-2), $moving(1), $moving(39), $moving(50), $fixed(8, 1), $fixed(12, 25), $fixed(12, 26),
            ],
        };
    }

    public function isHoliday(Jurisdiction $jurisdiction, DateTimeImmutable $date): bool
    {
        return in_array($date->format('Y-m-d'), $this->holidays($jurisdiction, (int) $date->format('Y')), true);
    }

    public function isWorkingDay(Jurisdiction $jurisdiction, DateTimeImmutable $date): bool
    {
        return (int) $date->format('N') < 6 && ! $this->isHoliday($jurisdiction, $date);
    }

    /**
     * The date itself when it is a working day, otherwise the next working day.
     */
    public function rollForward(Jurisdiction $jurisdiction, DateTimeImmutable $date): DateTimeImmutable
    {
        while (! $this->isWorkingDay($jurisdiction, $date)) {
            $date = $date->modify('+1 day');
        }

        return $date;
    }

    /**
     * Easter Sunday of the Gregorian calendar (anonymous Gregorian algorithm), computed so the module does not depend on the calendar extension.
     */
    private function easter(int $year): DateTimeImmutable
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

        return new DateTimeImmutable(sprintf('%04d-%02d-%02d', $year, $month, $day));
    }
}
