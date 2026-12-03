<?php

declare(strict_types=1);

namespace Modules\HumanResources\Services\Reconciliation;

use App\Models\Tenant;
use Modules\HumanResources\Models\Employee;
use Modules\HumanResources\Models\PayrollReconciliation;
use Modules\HumanResources\Models\TimeRecordingProfile;
use Modules\HumanResources\Support\Decimal;
use Modules\Payroll\Swissdec\SwissdecCertificationStatus;

/**
 * Builds the salary declaration structure of Swissdec ELM (the one Payroll serialises with SwissdecElmXmlSerializer) for a
 * locked attendance month. Attendance feeds only the working time part of the salary declaration: the company, the person
 * particulars, `Work` (entry and withdrawal dates, weekly hours, activity rate) and `StatisticSalary` (month, weekly hours,
 * activity rate). The wage amounts and contributions belong to the payroll run and are not filled here.
 *
 * The payable hours of the month travel in an `x-AttendanceSummary` element of each person: it is NOT part of the Swissdec
 * schema, so the document is ELM-ready in structure but is not validated against the official schema and the application is
 * not Swissdec certified (see SwissdecCertificationStatus).
 */
final class SwissdecAttendanceDeclarationBuilder
{
    /**
     * @param  list<array<string, mixed>>  $employees  the employee rows of the snapshot to declare
     * @return array{certification: array<string, mixed>, SalaryDeclaration: array<string, mixed>}
     */
    public function build(Tenant $tenant, PayrollReconciliation $snapshot, array $employees): array
    {
        $ids = array_column($employees, 'employee_id');
        $records = Employee::query()->withTrashed()->whereIn('id', $ids)->get()->keyBy('id');
        $profiles = TimeRecordingProfile::query()->whereIn('user_id', array_filter(array_column($employees, 'user_id')))->get()->keyBy('user_id');
        $persons = [];

        foreach ($employees as $row) {
            $employee = $records->get($row['employee_id']);
            $profile = $row['user_id'] === null ? null : $profiles->get($row['user_id']);
            $fte = Decimal::of((string) $row['fte_ratio']);
            $weeklyHours = $profile !== null && (float) $profile->weekly_hours > 0
                ? Decimal::round(Decimal::of((string) $profile->weekly_hours))
                : Decimal::round(Decimal::mul((string) config('hr_reconciliation.full_time_weekly_hours.CH', 42), $fte));
            $activityRate = Decimal::round(Decimal::mul($fte, '100'));
            $breakdown = (array) $row['breakdown'];

            $persons[] = [
                'Particulars' => [
                    'EmployeeNumber' => $row['employee_number'],
                    'Lastname' => $employee?->last_name,
                    'Firstname' => $employee?->first_name,
                ],
                'Work' => [
                    'EntryDate' => $employee?->hire_date?->format('Y-m-d'),
                    'WithdrawalDate' => $employee?->termination_date?->format('Y-m-d'),
                    'WorkingTime' => ['Steady' => ['WeeklyHours' => $weeklyHours]],
                    'ActivityRate' => $activityRate,
                ],
                'StatisticSalaries' => [
                    'StatisticSalary' => [
                        'Month' => $snapshot->month,
                        'WeeklyHours' => $weeklyHours,
                        'ActivityRate' => $activityRate,
                    ],
                ],
                'x-AttendanceSummary' => [
                    'Period' => sprintf('%04d-%02d', $snapshot->year, $snapshot->month),
                    'WorkedMinutes' => $breakdown['worked_minutes'],
                    'OrdinaryMinutes' => $breakdown['ordinary_minutes'],
                    'OvertimeMinutes' => $breakdown['overtime_minutes'],
                    'NightMinutes' => $breakdown['night_minutes'],
                    'SundayHolidayMinutes' => $breakdown['sunday_holiday_minutes'],
                    'PaidLeaveMinutes' => $breakdown['paid_leave_minutes'],
                    'UnpaidLeaveMinutes' => $breakdown['unpaid_leave_minutes'],
                    'SickMinutes' => $breakdown['sick_minutes'],
                    'AccidentMinutes' => $breakdown['accident_minutes'],
                    'PayableMinutes' => $breakdown['payable_minutes'],
                    'TargetMinutes' => $breakdown['target_minutes'],
                    'FteTargetMinutes' => $breakdown['fte_target_minutes'],
                ],
            ];
        }

        return [
            'certification' => SwissdecCertificationStatus::toArray(),
            'SalaryDeclaration' => [
                'Company' => [
                    'CompanyDescription' => [
                        'Name' => ['HR-RC-Name' => $tenant->legal_name ?? $tenant->name],
                        'UID-BFS' => ['UID' => $tenant->vat_number ?? 'CHE-000.000.000'],
                    ],
                    'Person' => $persons,
                    'SalaryCounters' => ['NumberOf-Statistic-Salary-Tags' => count($persons)],
                ],
                'GeneralSalaryDeclarationDescription' => [
                    'CreationDate' => $snapshot->locked_at?->toIso8601String(),
                    'AccountingPeriod' => $snapshot->year,
                ],
            ],
        ];
    }
}
