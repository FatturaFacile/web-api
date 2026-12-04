<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Application\Services;

use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;

/**
 * Reads the payroll cost (payslips of the month: gross salary and employer contributions) and the worked hours (attendance records of the month: regular
 * and overtime hours of the days present or working remotely) of an employee. Every figure can be overridden on the request, for the payrolls that live in
 * another module (the Italian payroll feeds the same figures: gross, INPS / INAIL, TFR and the 13th / 14th accruals).
 */
final class PayrollCostResolver
{
    public function __construct(private readonly TenantContext $tenantContext) {}

    /**
     * @return array{gross_salary: float, social_contributions: float}|null null when the employee has no payslip in the month
     */
    public function payslipCost(string $employeeId, int $year, int $month): ?array
    {
        if (! Schema::hasTable('payroll_payslips')) {
            return null;
        }

        $row = DB::table('payroll_payslips')
            ->where('tenant_id', $this->tenantContext->getTenantId())
            ->where('employee_id', $employeeId)->where('year', $year)->where('month', $month)
            ->selectRaw('COUNT(*) AS payslips, COALESCE(SUM(gross_salary), 0) AS gross, COALESCE(SUM(employer_contributions), 0) AS contributions')
            ->first();

        if ($row === null || (int) $row->payslips === 0) {
            return null;
        }

        return ['gross_salary' => (float) $row->gross, 'social_contributions' => (float) $row->contributions];
    }

    public function workedHours(string $employeeId, int $year, int $month): float
    {
        if (! Schema::hasTable('hr_attendance_records')) {
            return 0.0;
        }

        $from = sprintf('%04d-%02d-01', $year, $month);
        $to = date('Y-m-t', (int) strtotime($from));

        $hours = DB::table('hr_attendance_records')
            ->where('tenant_id', $this->tenantContext->getTenantId())
            ->where('employee_id', $employeeId)->whereNull('deleted_at')
            ->whereIn('status', ['present', 'remote'])
            ->whereBetween('work_date', [$from, $to])
            ->selectRaw('COALESCE(SUM(regular_hours + overtime_hours), 0) AS hours')
            ->value('hours');

        return round((float) $hours, 2);
    }

    /**
     * The user account linked to the employee (the only identity allowed to sign the employee's timesheets as researcher).
     */
    public function employeeUserId(string $employeeId): ?string
    {
        if (! Schema::hasTable('hr_employees') || ! Schema::hasColumn('hr_employees', 'user_id')) {
            return null;
        }

        $userId = DB::table('hr_employees')->where('tenant_id', $this->tenantContext->getTenantId())->where('id', $employeeId)->value('user_id');

        return $userId === null ? null : (string) $userId;
    }
}
