<?php

declare(strict_types=1);

namespace Modules\Payroll\Services\Frontier;

use Carbon\CarbonImmutable;
use Modules\Payroll\Calculation\Dec;

/**
 * The teleworking ratio of the IT-CH agreement: the days worked from Italy over the effective working days of the calendar
 * year, pro-rated for hire and termination and for the part-time percentage. Beyond 25 % the worker loses the frontier
 * status and the employer risks a permanent establishment and a change of social security (EU Reg. 883/2004).
 *
 * `remote_ratio_percent` is the formula of the agreement on the days logged so far; `projected_ratio_percent` measures the
 * remote days against the whole year (the days still to come count as office days) and drives the level: it is the figure
 * the annual threshold applies to. Pure: logs and rules come in as parameters.
 */
final class TeleworkThresholdMonitorService
{
    /**
     * @param  list<array{date: string, location: WorkLocation, fraction: string}>  $logs
     * @return array<string, mixed>
     */
    public function summarize(int $year, ?string $employmentFrom, ?string $employmentTo, string $fteRatio, array $logs, FrontierRules $rules): array
    {
        $remote = '0';
        $swiss = '0';
        $effective = '0';
        $leave = '0';

        foreach ($logs as $log) {
            if (! str_starts_with($log['date'], (string) $year)) {
                continue;
            }

            if ($log['location'] === WorkLocation::LeaveHoliday) {
                $leave = Dec::add($leave, $log['fraction']);

                continue;
            }

            $effective = Dec::add($effective, $log['fraction']);

            if ($log['location'] === WorkLocation::ItalyRemote) {
                $remote = Dec::add($remote, $log['fraction']);
            }

            if ($log['location']->isSwissWork()) {
                $swiss = Dec::add($swiss, $log['fraction']);
            }
        }

        $expected = $this->expectedWorkingDays($year, $employmentFrom, $employmentTo, $fteRatio);
        $base = Dec::max(Dec::max('0', Dec::sub($expected, $leave)), $effective);
        $ratio = Dec::isPositive($effective) ? $this->percent($remote, $effective) : '0.00';
        $annual = Dec::isPositive($base) ? $this->percent($remote, $base) : '0.00';
        $allowed = Dec::round(Dec::div(Dec::mul($base, $rules->breachPercent), '100'));
        $level = $this->level(Dec::isPositive($base) ? Dec::div(Dec::mul($remote, '100'), $base) : '0', $rules);

        return [
            'fte_ratio' => (float) $fteRatio,
            'expected_working_days' => (float) Dec::round($expected),
            'total_working_days' => (float) Dec::round($effective),
            'remote_days' => (float) Dec::round($remote),
            'ch_days' => (float) Dec::round($swiss),
            'leave_days' => (float) Dec::round($leave),
            'remote_ratio_percent' => (float) $ratio,
            'projected_ratio_percent' => (float) $annual,
            'allowed_remote_days' => (float) $allowed,
            'remaining_remote_days' => (float) Dec::max('0', Dec::round(Dec::sub($allowed, $remote))),
            'level' => $level->value,
        ];
    }

    /**
     * The level of a ratio: ok below 20 %, warning from 20 %, critical from 23 %, breach from 25 %.
     */
    public function level(string $percent, FrontierRules $rules): TeleworkLevel
    {
        return match (true) {
            Dec::cmp($percent, $rules->breachPercent) >= 0 => TeleworkLevel::Breach,
            Dec::cmp($percent, $rules->criticalPercent) >= 0 => TeleworkLevel::Critical,
            Dec::cmp($percent, $rules->warningPercent) >= 0 => TeleworkLevel::Warning,
            default => TeleworkLevel::Ok,
        };
    }

    /**
     * Weekdays of the employment inside the year, times the part-time percentage.
     */
    public function expectedWorkingDays(int $year, ?string $employmentFrom, ?string $employmentTo, string $fteRatio): string
    {
        $yearStart = CarbonImmutable::create($year, 1, 1)->startOfDay();
        $yearEnd = CarbonImmutable::create($year, 12, 31)->startOfDay();
        $from = $employmentFrom !== null && CarbonImmutable::parse($employmentFrom)->startOfDay() > $yearStart ? CarbonImmutable::parse($employmentFrom)->startOfDay() : $yearStart;
        $to = $employmentTo !== null && CarbonImmutable::parse($employmentTo)->startOfDay() < $yearEnd ? CarbonImmutable::parse($employmentTo)->startOfDay() : $yearEnd;
        $weekdays = 0;

        for ($day = $from; $day <= $to; $day = $day->addDay()) {
            if (! $day->isWeekend()) {
                $weekdays++;
            }
        }

        return Dec::round(Dec::mul((string) $weekdays, $fteRatio));
    }

    /**
     * Pre-approval check of teleworking days: would the request push the projected annual ratio over the threshold?
     *
     * @param  array<string, mixed>  $summary  Result of {@see self::summarize()}.
     * @return array<string, mixed>
     */
    public function validateRequest(array $summary, string $requestedDays, FrontierRules $rules): array
    {
        $remote = Dec::add((string) $summary['remote_days'], $requestedDays);
        $base = Dec::max((string) $summary['expected_working_days'], Dec::add((string) $summary['total_working_days'], $requestedDays));
        $base = Dec::max(Dec::sub($base, (string) $summary['leave_days']), Dec::add((string) $summary['total_working_days'], $requestedDays));
        $after = Dec::isPositive($base) ? $this->percent($remote, $base) : '0.00';
        $level = $this->level(Dec::isPositive($base) ? Dec::div(Dec::mul($remote, '100'), $base) : '0', $rules);
        $warnings = [];
        $risks = [];

        if ($level === TeleworkLevel::Breach) {
            $warnings[] = 'telework_over_threshold';
            $risks = ['frontier_status_loss', 'permanent_establishment', 'social_security_coordination'];
        } elseif ($level !== TeleworkLevel::Ok) {
            $warnings[] = 'telework_near_threshold';
        }

        return [
            'approved' => $level !== TeleworkLevel::Breach,
            'requested_days' => (float) Dec::round($requestedDays),
            'current_ratio_percent' => $summary['projected_ratio_percent'],
            'projected_ratio_percent' => (float) $after,
            'level_after' => $level->value,
            'warnings' => $warnings,
            'risks' => $risks,
        ];
    }

    /**
     * The risks a level exposes the company and the worker to.
     *
     * @return list<string>
     */
    public function risksOf(TeleworkLevel $level): array
    {
        return $level === TeleworkLevel::Breach ? ['frontier_status_loss', 'permanent_establishment', 'social_security_coordination'] : [];
    }

    private function percent(string $part, string $whole): string
    {
        return Dec::round(Dec::div(Dec::mul($part, '100'), $whole), 2);
    }
}
