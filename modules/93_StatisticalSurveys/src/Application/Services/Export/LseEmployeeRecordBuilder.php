<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Application\Services\Export;

use DateTimeImmutable;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;
use Modules\StatisticalSurveys\Domain\ValueObjects\ReferencePeriod;

/**
 * The anonymised employee records of the wage structure survey (LSE / RSS, Swissdec ELM statistics profile) for the reference month: demographics, contract,
 * paid hours, the wage components, the pro rata 13th salary and irregular bonuses (1/12 of the year), the social deductions and the standardised full time
 * gross monthly wage. The employee is identified by a keyed hash, never by name. Education and function level are not kept in the HR master data and are
 * exported as unknown (the respondent completes them in the eSurvey portal).
 */
final class LseEmployeeRecordBuilder
{
    /**
     * @return list<array<string, string|float|int|null>>
     */
    public function build(string $tenantId, ReferencePeriod $period): array
    {
        foreach (['payroll_payslips', 'payroll_runs', 'payroll_payslip_lines', 'hr_employees', 'payroll_employee_profiles'] as $table) {
            if (! Schema::hasTable($table)) {
                return [];
            }
        }

        $year = $period->year;
        $rows = DB::table('payroll_payslips as p')
            ->join('payroll_runs as r', 'r.id', '=', 'p.payroll_run_id')
            ->leftJoin('hr_employees as e', 'e.id', '=', 'p.employee_id')
            ->leftJoin('payroll_employee_profiles as pr', 'pr.employee_id', '=', 'p.employee_id')
            ->where('p.tenant_id', $tenantId)
            ->whereNull('p.deleted_at')
            ->whereIn('r.status', (array) config('statistical_surveys.payroll_run_statuses'))
            ->whereRaw('(p.year * 100 + p.month) BETWEEN ? AND ?', [(int) $period->from->format('Ym'), (int) $period->to->format('Ym')])
            ->orderBy('p.id')
            ->get(['p.id', 'p.month', 'p.employee_id', 'p.gross_salary', 'e.birth_date', 'e.hire_date', 'e.gender', 'e.nationality', 'e.fte_ratio', 'pr.gender as profile_gender', 'pr.residence_permit', 'pr.weekly_hours']);

        $lines = DB::table('payroll_payslip_lines as pl')
            ->join('payroll_payslips as p', 'p.id', '=', 'pl.payslip_id')
            ->where('p.tenant_id', $tenantId)
            ->whereNull('pl.deleted_at')
            ->whereRaw('p.year = ?', [$year])
            ->get(['p.employee_id', 'p.month', 'p.id as payslip_id', 'pl.wage_type_code', 'pl.amount'])
            ->groupBy('employee_id');

        $records = [];

        foreach ($rows as $row) {
            $employeeLines = $lines->get($row->employee_id, collect());
            $sum = static fn (array $codes, bool $monthOnly): float => (float) $employeeLines
                ->filter(static fn (object $l): bool => in_array((string) $l->wage_type_code, $codes, true) && (! $monthOnly || (int) $l->month === (int) $row->month))
                ->sum('amount');
            $fte = (float) ($row->fte_ratio ?? 1);
            $fte = $fte > 0 ? $fte : 1.0;
            $weekly = (float) ($row->weekly_hours ?? 40 * $fte);
            $gross = (float) $row->gross_salary;

            $records[] = [
                'employee_ref' => substr(hash_hmac('sha256', (string) $row->employee_id, (string) config('app.key')), 0, 16),
                'birth_year' => $row->birth_date === null ? null : (int) substr((string) $row->birth_date, 0, 4),
                'gender' => $this->gender((string) ($row->profile_gender ?? $row->gender ?? '')),
                'nationality' => $row->nationality === null ? null : strtoupper((string) $row->nationality),
                'permit' => strtoupper((string) ($row->nationality ?? '')) === 'CH' ? 'CH' : strtoupper((string) ($row->residence_permit ?? '')),
                'education_level' => null,
                'function_level' => null,
                'years_of_service' => $row->hire_date === null ? null : round((new DateTimeImmutable((string) $row->hire_date))->diff($period->to)->days / 365.25, 2),
                'weekly_hours' => round($weekly, 2),
                'activity_rate' => round($fte * 100, 1),
                'paid_hours' => round($weekly * 52 / 12, 1),
                'gross_salary' => round($gross, 2),
                'base_salary' => round($sum(['1000', '1005', '1006'], true), 2),
                'allowances' => round($sum(['1010', '1020', '1030'], true), 2),
                'thirteenth_pro_rata' => round($sum(['1200'], false) / 12, 2),
                'bonus_pro_rata' => round($sum(['1100'], false) / 12, 2),
                'social_ahv_iv_eo' => round(abs($sum(['9000'], true)), 2),
                'social_alv' => round(abs($sum(['9010'], true)), 2),
                'social_nbu' => round(abs($sum(['9020'], true)), 2),
                'social_bvg' => round(abs($sum(['9040'], true)), 2),
                'standardized_gross' => round($gross / $fte, 2),
            ];
        }

        return $records;
    }

    private function gender(string $value): string
    {
        $value = strtolower($value);

        return match (true) {
            in_array($value, (array) config('statistical_surveys.genders.M'), true) => 'M',
            in_array($value, (array) config('statistical_surveys.genders.F'), true) => 'F',
            default => 'U',
        };
    }
}
