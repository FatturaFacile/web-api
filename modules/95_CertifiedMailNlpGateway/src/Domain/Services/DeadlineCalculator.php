<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Domain\Services;

use DateTimeImmutable;
use Modules\CertifiedMailNlpGateway\Domain\Enums\Jurisdiction;
use Modules\CertifiedMailNlpGateway\Domain\Enums\OffsetUnit;
use Modules\CertifiedMailNlpGateway\Domain\ValueObjects\DeadlineComputation;

/**
 * Computes the end of a term from the date of the legal notification: the day of the notification does not count (dies a quo non computatur), a term in
 * months ends on the same day number of the month that follows (the last day of a shorter month), and a term that ends on a Saturday, a Sunday or a
 * public holiday of the jurisdiction moves to the next working day.
 */
final class DeadlineCalculator
{
    public function __construct(private readonly HolidayCalendar $calendar = new HolidayCalendar) {}

    public function compute(DateTimeImmutable $notifiedOn, int $value, OffsetUnit $unit, Jurisdiction $jurisdiction): DeadlineComputation
    {
        $start = $notifiedOn->setTime(0, 0);
        $raw = match ($unit) {
            OffsetUnit::Days => $start->modify('+'.$value.' days'),
            OffsetUnit::Months => $this->addMonths($start, $value),
        };
        $due = $this->calendar->rollForward($jurisdiction, $raw);

        return new DeadlineComputation($start, $raw, $due, $due->format('Y-m-d') !== $raw->format('Y-m-d'));
    }

    /**
     * A term without a length (an immediate effect) ends the day of the notification.
     */
    public function immediate(DateTimeImmutable $notifiedOn): DeadlineComputation
    {
        $start = $notifiedOn->setTime(0, 0);

        return new DeadlineComputation($start, $start, $start, false);
    }

    private function addMonths(DateTimeImmutable $date, int $months): DateTimeImmutable
    {
        $first = $date->modify('first day of this month')->modify('+'.$months.' months');
        $day = min((int) $date->format('j'), (int) $first->format('t'));

        return $first->setDate((int) $first->format('Y'), (int) $first->format('n'), $day);
    }
}
