<?php

declare(strict_types=1);

namespace Modules\Projects\Wbs;

use Carbon\CarbonImmutable;

/**
 * Working-day arithmetic of a project: a Monday-to-Sunday mask ("1111100" = Monday to Friday) plus explicit holidays.
 *
 * `offset()` counts working days in [from, to) and `addDays()` is its inverse, so the CPM can run on working-day
 * indexes and map the result back to calendar dates. A calendar without any working day falls back to all days.
 */
final readonly class WorkingCalendar
{
    /** @var array<string, true> */
    private array $holidays;

    /**
     * @param  list<string>  $nonWorkingDates  Y-m-d holidays
     */
    public function __construct(private string $mask = '1111100', array $nonWorkingDates = [])
    {
        $this->holidays = array_fill_keys($nonWorkingDates, true);
    }

    /**
     * @param  list<string>|null  $nonWorkingDates
     */
    public static function fromProject(?string $mask, ?array $nonWorkingDates): self
    {
        $valid = $mask !== null && preg_match('/^[01]{7}$/', $mask) === 1 && str_contains($mask, '1');

        return new self($valid ? $mask : '1111100', array_values(array_filter($nonWorkingDates ?? [], is_string(...))));
    }

    public function isWorkingDay(\DateTimeInterface $date): bool
    {
        $day = CarbonImmutable::instance($date);

        return $this->mask[$day->dayOfWeekIso - 1] === '1' && ! isset($this->holidays[$day->toDateString()]);
    }

    /**
     * The date itself when it is a working day, otherwise the next one.
     */
    public function snapForward(\DateTimeInterface $date): CarbonImmutable
    {
        $day = CarbonImmutable::instance($date)->startOfDay();

        for ($guard = 0; $guard < 3660 && ! $this->isWorkingDay($day); $guard++) {
            $day = $day->addDay();
        }

        return $day;
    }

    /**
     * Signed number of working days in [from, to).
     */
    public function offset(\DateTimeInterface $from, \DateTimeInterface $to): int
    {
        $start = CarbonImmutable::instance($from)->startOfDay();
        $end = CarbonImmutable::instance($to)->startOfDay();

        if ($end->lt($start)) {
            return -$this->offset($end, $start);
        }

        $count = 0;

        for ($day = $start; $day->lt($end); $day = $day->addDay()) {
            if ($this->isWorkingDay($day)) {
                $count++;
            }
        }

        return $count;
    }

    /**
     * Working days in [start, end], both inclusive.
     */
    public function span(\DateTimeInterface $start, \DateTimeInterface $end): int
    {
        return $this->offset($start, CarbonImmutable::instance($end)->startOfDay()->addDay());
    }

    /**
     * The working day `$days` working days after (or before, when negative) the first working day on or after `$base`.
     */
    public function addDays(\DateTimeInterface $base, int $days): CarbonImmutable
    {
        $day = $this->snapForward($base);
        $step = $days >= 0 ? 1 : -1;

        for ($remaining = abs($days), $guard = 0; $remaining > 0 && $guard < 36600; $guard++) {
            $day = $day->addDays($step);

            if ($this->isWorkingDay($day)) {
                $remaining--;
            }
        }

        return $day;
    }
}
