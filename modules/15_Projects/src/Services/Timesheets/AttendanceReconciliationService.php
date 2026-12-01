<?php

declare(strict_types=1);

namespace Modules\Projects\Services\Timesheets;

use Carbon\CarbonImmutable;
use Modules\Projects\Contracts\AttendanceHoursProviderInterface;
use Modules\Projects\Models\ProjectTimesheet;
use Modules\Projects\Queries\ReconcileAttendanceVsTimesheetQuery;
use Modules\Projects\Support\IsoWeek;
use Modules\Projects\Support\Money;

/**
 * Compares the hours logged on projects (Mod 080) with the hours the employee clocked (Mod 072), for the Swiss (Labour
 * Act) and the Italian (Legislative Decree 66/2003) regimes. The delta is attendance minus logged hours:
 *
 *  - Matched: the delta is within the tolerance (also when nothing was clocked and nothing was logged);
 *  - UnderLogged: more hours were clocked than logged on projects;
 *  - OverLogged: more hours were logged than clocked;
 *  - MissingAttendance: hours were logged on a day without any clocked attendance.
 *
 * Weekly flags report when the clocked hours pass the daily or weekly ceiling of the regime, or when time is logged on a
 * public holiday. The ceilings and the tolerance come from config/project_timesheets.php.
 */
final readonly class AttendanceReconciliationService
{
    public const string Matched = 'Matched';

    public const string UnderLogged = 'UnderLogged';

    public const string OverLogged = 'OverLogged';

    public const string MissingAttendance = 'MissingAttendance';

    public function __construct(private AttendanceHoursProviderInterface $attendance) {}

    /**
     * @return array{employee_id: string, from: string, to: string, regime: string, days: list<array{date: string, attendance_hours: string, logged_hours: string, delta: string, status: string}>, weeks: list<array{week_iso: string, attendance_hours: string, logged_hours: string, delta: string, status: string, flags: list<string>}>}
     */
    public function handle(ReconcileAttendanceVsTimesheetQuery $query): array
    {
        $regime = $this->attendance->regime($query->employeeId);
        $clocked = $this->attendance->clockedHours($query->employeeId, $query->from, $query->to);
        $logged = $this->loggedHours($query->employeeId, $query->from, $query->to);
        $days = [];
        $weeks = [];

        foreach ($this->dates($query->from, $query->to) as $date) {
            $attendance = $clocked[$date] ?? '0.00';
            $hours = $logged[$date] ?? '0.00';
            $row = $this->row($date, $attendance, $hours, isset($clocked[$date]));
            $days[] = $row;

            $week = IsoWeek::fromDate($date)->toString();
            $weeks[$week] ??= ['attendance' => '0', 'logged' => '0', 'flags' => [], 'has_attendance' => false];
            $weeks[$week]['attendance'] = Money::add($weeks[$week]['attendance'], $attendance);
            $weeks[$week]['logged'] = Money::add($weeks[$week]['logged'], $hours);
            $weeks[$week]['has_attendance'] = $weeks[$week]['has_attendance'] || isset($clocked[$date]);

            if (Money::compare($attendance, $this->limit($regime, 'daily_max_hours')) > 0) {
                $weeks[$week]['flags'][] = 'DAILY_MAX_EXCEEDED';
            }

            if (Money::isPositive($hours) && $this->attendance->isPublicHoliday($query->employeeId, $date)) {
                $weeks[$week]['flags'][] = 'HOLIDAY_WORK';
            }
        }

        $weekRows = [];

        foreach ($weeks as $week => $sums) {
            if (Money::compare($sums['attendance'], $this->limit($regime, 'weekly_max_hours')) > 0) {
                $sums['flags'][] = 'WEEKLY_MAX_EXCEEDED';
            }

            $classified = $this->row($week, Money::amount($sums['attendance']), Money::amount($sums['logged']), $sums['has_attendance']);
            $weekRows[] = [
                'week_iso' => $week,
                'attendance_hours' => $classified['attendance_hours'],
                'logged_hours' => $classified['logged_hours'],
                'delta' => $classified['delta'],
                'status' => $classified['status'],
                'flags' => array_values(array_unique($sums['flags'])),
            ];
        }

        return ['employee_id' => $query->employeeId, 'from' => $query->from, 'to' => $query->to, 'regime' => $regime, 'days' => $days, 'weeks' => $weekRows];
    }

    /**
     * The comparison of one ISO week, in the shape of the matrix: totals plus one entry per day.
     *
     * @return array{has_discrepancy: bool, total: array{attendance_hours: string, logged_hours: string, delta: string, status: string}, daily: array<string, array{attendance_hours: string, logged_hours: string, delta: string, status: string}>, flags: list<string>}
     */
    public function forWeek(string $employeeId, IsoWeek $week): array
    {
        $result = $this->handle(new ReconcileAttendanceVsTimesheetQuery($employeeId, $week->start()->toDateString(), $week->end()->toDateString()));
        $daily = [];
        $discrepancy = false;

        foreach ($result['days'] as $day) {
            $daily[$day['date']] = ['attendance_hours' => $day['attendance_hours'], 'logged_hours' => $day['logged_hours'], 'delta' => $day['delta'], 'status' => $day['status']];
            $discrepancy = $discrepancy || $day['status'] !== self::Matched;
        }

        $total = $result['weeks'][0] ?? ['attendance_hours' => '0.00', 'logged_hours' => '0.00', 'delta' => '0.00', 'status' => self::Matched, 'flags' => []];

        return [
            'has_discrepancy' => $discrepancy || $total['status'] !== self::Matched,
            'total' => ['attendance_hours' => $total['attendance_hours'], 'logged_hours' => $total['logged_hours'], 'delta' => $total['delta'], 'status' => $total['status']],
            'daily' => $daily,
            'flags' => $total['flags'],
        ];
    }

    /**
     * @return array{date: string, attendance_hours: string, logged_hours: string, delta: string, status: string}
     */
    private function row(string $date, string $attendance, string $logged, bool $hasAttendance): array
    {
        $delta = Money::sub($attendance, $logged);
        $tolerance = (string) config('project_timesheets.reconciliation.tolerance_hours', '0.25');

        $status = match (true) {
            ! $hasAttendance && Money::isPositive($logged) => self::MissingAttendance,
            Money::compare(Money::abs($delta), $tolerance) <= 0 => self::Matched,
            Money::isPositive($delta) => self::UnderLogged,
            default => self::OverLogged,
        };

        return ['date' => $date, 'attendance_hours' => Money::amount($attendance), 'logged_hours' => Money::amount($logged), 'delta' => Money::amount($delta), 'status' => $status];
    }

    /**
     * @return array<string, string> Y-m-d => hours
     */
    private function loggedHours(string $employeeId, string $from, string $to): array
    {
        $hours = [];

        ProjectTimesheet::query()
            ->where('user_id', $employeeId)
            ->whereDate('work_date', '>=', $from)
            ->whereDate('work_date', '<=', $to)
            ->get(['work_date', 'hours_worked'])
            ->each(function (ProjectTimesheet $entry) use (&$hours): void {
                $day = $entry->work_date->toDateString();
                $hours[$day] = Money::add($hours[$day] ?? '0', $entry->hours_worked);
            });

        return $hours;
    }

    /**
     * @return list<string>
     */
    private function dates(string $from, string $to): array
    {
        $dates = [];

        for ($day = CarbonImmutable::parse($from); $day->lte(CarbonImmutable::parse($to)); $day = $day->addDay()) {
            $dates[] = $day->toDateString();
        }

        return $dates;
    }

    private function limit(string $regime, string $key): string
    {
        return (string) config("project_timesheets.reconciliation.{$regime}.{$key}", '999');
    }
}
