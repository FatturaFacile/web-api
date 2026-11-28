<?php

declare(strict_types=1);

namespace Modules\SolarOm\Domain\Services;

use Carbon\CarbonImmutable;
use Modules\SolarOm\Domain\Enums\ComplianceStatus;

/**
 * The regulatory calendar of a plant. A rule either recurs a number of years after the last completion (SPI relay test every
 * five years, ADM fiscal meter calibration every three, OIBT inspection) or falls on a fixed day of the year (ADM annual
 * declaration on 31 March, ADM licence fee on 16 December). Pure: the caller gives the reference date.
 *
 * @phpstan-type Rule array{country: string, every_years?: int, annual?: string, needs_officina_elettrica?: bool}
 */
final class ComplianceCalendar
{
    /**
     * Whether the rule applies to a plant of the given country that does (or does not) hold the ADM officina elettrica licence.
     *
     * @param  Rule  $rule
     */
    public function applies(array $rule, string $country, bool $officinaElettrica): bool
    {
        if ($rule['country'] !== $country) {
            return false;
        }

        return ! ($rule['needs_officina_elettrica'] ?? false) || $officinaElettrica;
    }

    /**
     * The next due date of an obligation.
     *
     * @param  Rule  $rule
     */
    public function nextDue(array $rule, ?CarbonImmutable $lastCompleted, ?CarbonImmutable $commissioning, CarbonImmutable $asOf): CarbonImmutable
    {
        if (isset($rule['every_years'])) {
            $base = $lastCompleted ?? $commissioning ?? $asOf;

            return $base->addYears((int) $rule['every_years'])->startOfDay();
        }

        [$month, $day] = array_map('intval', explode('-', (string) ($rule['annual'] ?? '12-31')));
        $year = $asOf->year;

        // A cycle is satisfied by a completion after the due date of the previous cycle.
        while ($lastCompleted !== null && $lastCompleted->greaterThan(CarbonImmutable::create($year - 1, $month, $day)->endOfDay())) {
            $year++;
        }

        return CarbonImmutable::create($year, $month, $day)->startOfDay();
    }

    /**
     * The due date of the cycle that follows a fulfilled obligation: a periodic inspection recurs from the day it was really done,
     * a fixed day of the year simply moves to the next year after the completion (a late declaration does not skip a cycle).
     *
     * @param  Rule  $rule
     */
    public function nextAfterCompletion(array $rule, CarbonImmutable $previousDue, CarbonImmutable $completedOn): CarbonImmutable
    {
        if (isset($rule['every_years'])) {
            $next = $completedOn->addYears((int) $rule['every_years'])->startOfDay();

            return $next->greaterThan($previousDue) ? $next : $previousDue->startOfDay()->addDay();
        }

        $next = $previousDue->startOfDay()->addYear();

        while ($next->lessThanOrEqualTo($completedOn->startOfDay())) {
            $next = $next->addYear();
        }

        return $next;
    }

    /**
     * Status of an open obligation.
     */
    public function status(CarbonImmutable $due, bool $submitted, CarbonImmutable $asOf, int $expiringSoonDays): ComplianceStatus
    {
        if ($submitted) {
            return ComplianceStatus::Submitted;
        }

        if ($due->startOfDay()->lessThan($asOf->startOfDay())) {
            return ComplianceStatus::Overdue;
        }

        return $due->startOfDay()->lessThanOrEqualTo($asOf->startOfDay()->addDays($expiringSoonDays)) ? ComplianceStatus::ExpiringSoon : ComplianceStatus::Compliant;
    }

    /**
     * Days to the due date (negative once it has passed).
     */
    public function daysLeft(CarbonImmutable $due, CarbonImmutable $asOf): int
    {
        return (int) $asOf->startOfDay()->diffInDays($due->startOfDay(), false);
    }
}
