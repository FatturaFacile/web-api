<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Domain\Services;

use Carbon\CarbonImmutable;
use Carbon\CarbonInterface;
use Modules\SoftwareMspOperations\Domain\Enums\TimeBand;
use Modules\SoftwareMspOperations\Domain\ValueObjects\BusinessWindow;

/**
 * Time band of a moment: a public holiday beats everything, then the weekend, then the hours outside the working window of the contract.
 */
final class TimeBandClassifier
{
    /**
     * @param  array<string, mixed>|list<string>  $holidays  holiday dates (Y-m-d), as list or as set keyed by date
     */
    public function classify(CarbonInterface $at, BusinessWindow $window, array $holidays = []): TimeBand
    {
        $local = CarbonImmutable::instance($at)->setTimezone($window->timezone);
        $set = array_flip(array_map('strval', array_is_list($holidays) ? $holidays : array_keys($holidays)));

        if (isset($set[$local->toDateString()])) {
            return TimeBand::HOLIDAY;
        }

        $weekday = (int) $local->isoWeekday();

        if ($weekday >= 6) {
            return TimeBand::WEEKEND;
        }

        if (! in_array($weekday, $window->days, true)) {
            return TimeBand::AFTER_HOURS;
        }

        $minute = (int) $local->format('H') * 60 + (int) $local->format('i');

        return $minute >= $this->minutes($window->start) && $minute < $this->minutes($window->end) ? TimeBand::BUSINESS : TimeBand::AFTER_HOURS;
    }

    private function minutes(string $hhmm): int
    {
        [$hour, $minute] = array_pad(array_map('intval', explode(':', $hhmm)), 2, 0);

        return $hour * 60 + $minute;
    }
}
