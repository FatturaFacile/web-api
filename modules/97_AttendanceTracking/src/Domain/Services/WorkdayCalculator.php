<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Domain\Services;

use Carbon\CarbonImmutable;
use Modules\AttendanceTracking\Domain\Enums\ClockEventType;
use Modules\AttendanceTracking\Domain\Enums\Jurisdiction;
use Modules\AttendanceTracking\Domain\ValueObjects\PunchEvent;
use Modules\AttendanceTracking\Domain\ValueObjects\WorkdayFacts;

/**
 * Turns the punches of one working day into minutes. A small state machine walks the punches in time order: a clock in opens work, a break
 * start closes it and opens a break, a break end reopens work, a clock out closes whatever is open. A punch that does not fit the state (a
 * second clock in, a clock out without clock in) is ignored, so a duplicated tap never doubles the time. A shift without a clock out is
 * open and adds nothing: the personnel office fixes it with a correction. A shift may cross midnight: the day of the clock in owns it.
 */
final class WorkdayCalculator
{
    private const string WORK = 'work';

    private const string BREAK = 'break';

    public function __construct(private readonly HolidayCalendar $holidays) {}

    /**
     * @param  list<PunchEvent>  $events
     */
    public function calculate(array $events, Jurisdiction $jurisdiction): WorkdayFacts
    {
        usort($events, static fn (PunchEvent $a, PunchEvent $b): int => $a->at <=> $b->at);

        $simplified = null;
        $state = null;
        $since = null;
        $firstIn = null;
        $lastOut = null;
        /** @var list<array{0: CarbonImmutable, 1: CarbonImmutable}> $workIntervals */
        $workIntervals = [];
        $breakMinutes = 0;

        foreach ($events as $event) {
            switch ($event->type) {
                case ClockEventType::SimplifiedDailyEntry:
                    $simplified = $event;

                    break;
                case ClockEventType::ClockIn:
                    if ($state === null) {
                        $state = self::WORK;
                        $since = $event->at;
                        $firstIn ??= $event->at;
                    }

                    break;
                case ClockEventType::BreakStart:
                    if ($state === self::WORK && $since !== null) {
                        $workIntervals[] = [$since, $event->at];
                        $state = self::BREAK;
                        $since = $event->at;
                    }

                    break;
                case ClockEventType::BreakEnd:
                    if ($state === self::BREAK && $since !== null) {
                        $breakMinutes += $this->minutesBetween($since, $event->at);
                        $state = self::WORK;
                        $since = $event->at;
                    }

                    break;
                case ClockEventType::ClockOut:
                    if ($state === self::WORK && $since !== null) {
                        $workIntervals[] = [$since, $event->at];
                    } elseif ($state === self::BREAK && $since !== null) {
                        $breakMinutes += $this->minutesBetween($since, $event->at);
                    }

                    if ($state !== null) {
                        $lastOut = $event->at;
                        $state = null;
                        $since = null;
                    }

                    break;
            }
        }

        if ($simplified instanceof PunchEvent && $workIntervals === [] && $state === null) {
            return $this->simplifiedFacts($simplified, $jurisdiction);
        }

        $worked = 0;
        $night = 0;
        $holiday = 0;

        foreach ($workIntervals as [$start, $end]) {
            $worked += $this->minutesBetween($start, $end);
            [$intervalNight, $intervalHoliday] = $this->specialMinutes($start, $end, $jurisdiction);
            $night += $intervalNight;
            $holiday += $intervalHoliday;
        }

        return new WorkdayFacts($worked, $breakMinutes, $firstIn, $lastOut, $state !== null, $night, $holiday, false);
    }

    private function simplifiedFacts(PunchEvent $entry, Jurisdiction $jurisdiction): WorkdayFacts
    {
        $minutes = max(0, (int) $entry->durationMinutes);
        $local = $entry->at->setTimezone($jurisdiction->timezone())->startOfDay();
        $holiday = $this->holidays->isSundayOrHoliday($jurisdiction, $local) ? $minutes : 0;

        return new WorkdayFacts($minutes, 0, null, null, false, 0, $holiday, true);
    }

    private function minutesBetween(CarbonImmutable $from, CarbonImmutable $to): int
    {
        return max(0, intdiv($to->getTimestamp() - $from->getTimestamp(), 60));
    }

    /**
     * The minutes of an interval inside the night window and on a Sunday or public holiday, counted minute by minute in local time.
     *
     * @return array{0: int, 1: int}
     */
    private function specialMinutes(CarbonImmutable $start, CarbonImmutable $end, Jurisdiction $jurisdiction): array
    {
        $timezone = $jurisdiction->timezone();
        $nightStart = $jurisdiction->nightStartHour();
        $nightEnd = $jurisdiction->nightEndHour();
        $night = 0;
        $holiday = 0;
        $dayCache = [];

        for ($timestamp = $start->getTimestamp(); $timestamp < $end->getTimestamp(); $timestamp += 60) {
            $local = CarbonImmutable::createFromTimestampUTC($timestamp)->setTimezone($timezone);
            $hour = $local->hour;

            if ($hour >= $nightStart || $hour < $nightEnd) {
                $night++;
            }

            $date = $local->format('Y-m-d');
            $dayCache[$date] ??= $this->holidays->isSundayOrHoliday($jurisdiction, $local->startOfDay());

            if ($dayCache[$date]) {
                $holiday++;
            }
        }

        return [$night, $holiday];
    }
}
