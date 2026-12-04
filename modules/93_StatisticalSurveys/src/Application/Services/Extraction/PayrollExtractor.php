<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Application\Services\Extraction;

use DateTimeImmutable;
use Illuminate\Database\Query\Builder;
use Modules\StatisticalSurveys\Domain\Enums\AggregationMethod;
use Modules\StatisticalSurveys\Domain\Enums\LineageKind;
use Modules\StatisticalSurveys\Domain\Enums\SourceDomain;

/**
 * Payroll and HR master data. Payslip metrics (employees, fte, weekly_hours, paid_hours, age_years, service_years, gross_total, employee_deductions,
 * employer_contributions, standardized_gross, wage_lines) read the payslips of the approved payroll runs whose month falls into the window; the
 * employee master metrics (headcount_at, hires, terminations) read the HR employees; local_units counts the active company sites. Filters: `gender`,
 * `permit` (CH, B, C, G, L), `band` (activity rate band) and `qualification` (ISTAT staff category). The standardized gross wage is the monthly gross
 * wage converted to a full time position (gross / activity rate), as required by the wage structure survey.
 */
final class PayrollExtractor extends AbstractExtractor
{
    private const array MASTER_METRICS = ['headcount_at', 'hires', 'terminations'];

    private const string FTE = 'COALESCE(e.fte_ratio, 1)';

    public function domain(): SourceDomain
    {
        return SourceDomain::HR_PAYROLL;
    }

    protected function kind(ExtractionSpec $spec): LineageKind
    {
        return match (true) {
            $spec->metric() === 'local_units' => LineageKind::SITES,
            in_array($spec->metric(), self::MASTER_METRICS, true) => LineageKind::EMPLOYEES,
            default => LineageKind::PAYSLIPS,
        };
    }

    protected function columns(ExtractionSpec $spec): array
    {
        return match (true) {
            $spec->metric() === 'local_units' => [$this->col('reference'), $this->col('description'), $this->col('country'), $this->col('amount', 'number')],
            in_array($spec->metric(), self::MASTER_METRICS, true) => [
                $this->col('employee_number'), $this->col('employee'), $this->col('hire_date', 'date'), $this->col('termination_date', 'date'), $this->col('fte', 'number'), $this->col('amount', 'number'),
            ],
            $spec->metric() === 'wage_lines' => [
                $this->col('employee_number'), $this->col('employee'), $this->col('period'), $this->col('wage_type'), $this->col('description'), $this->col('amount', 'money'),
            ],
            default => [
                $this->col('employee_number'), $this->col('employee'), $this->col('period'), $this->col('gross_salary', 'money'), $this->col('fte', 'number'), $this->col('amount', 'number'),
            ],
        };
    }

    protected function computesInPhp(ExtractionSpec $spec): bool
    {
        return in_array($spec->metric(), ['age_years', 'service_years'], true);
    }

    protected function rowAmount(object $row, ExtractionSpec $spec): float
    {
        if (! $this->computesInPhp($spec)) {
            return (float) ($row->amount ?? 0);
        }

        $date = $spec->metric() === 'age_years' ? ($row->birth_date ?? null) : ($row->hire_date ?? null);

        if ($date === null || $date === '') {
            return 0.0;
        }

        return max(0.0, round((float) (new DateTimeImmutable((string) $date))->diff($spec->to)->days / 365.25, 4));
    }

    protected function query(ExtractionSpec $spec): ?Builder
    {
        if (! $this->hasTables(['payroll_payslips', 'payroll_runs', 'hr_employees', 'payroll_employee_profiles', 'hr_job_grades', 'company_sites'])) {
            return null;
        }

        return match (true) {
            $spec->metric() === 'local_units' => $this->sites($spec),
            in_array($spec->metric(), self::MASTER_METRICS, true) => $this->employees($spec),
            default => $this->payslips($spec),
        };
    }

    private function sites(ExtractionSpec $spec): Builder
    {
        return $this->table('company_sites', 's', $spec)
            ->where('s.is_active', true)
            ->selectRaw('s.id as id, s.id as subject_key, s.code as reference, s.name as description, s.country as country, 1 as amount');
    }

    private function employees(ExtractionSpec $spec): Builder
    {
        $asOf = $spec->criterion('as_of') === 'START' ? $spec->from->modify('-1 day')->format('Y-m-d') : $spec->toDate();
        $amount = $spec->aggregation === AggregationMethod::FTE_ETP ? self::FTE : '1';

        $query = $this->table('hr_employees', 'e', $spec)
            ->leftJoin('payroll_employee_profiles as pr', 'pr.employee_id', '=', 'e.id')
            ->leftJoin('hr_job_grades as jg', 'jg.id', '=', 'e.job_grade_id')
            ->selectRaw('e.id as id, e.id as subject_key, e.employee_number as employee_number, e.full_name as employee, e.hire_date as hire_date, e.termination_date as termination_date, '.self::FTE." as fte, {$amount} as amount");

        match ($spec->metric()) {
            'hires' => $query->whereBetween('e.hire_date', [$spec->fromDate(), $spec->toDate()]),
            'terminations' => $query->whereBetween('e.termination_date', [$spec->fromDate(), $spec->toDate()]),
            default => $query->where('e.hire_date', '<=', $asOf)->where(fn (Builder $q) => $q->whereNull('e.termination_date')->orWhere('e.termination_date', '>', $asOf)),
        };

        return $this->filters($query, $spec);
    }

    private function payslips(ExtractionSpec $spec): Builder
    {
        $fte = self::FTE;
        $hours = "COALESCE(pr.weekly_hours, 40 * {$fte})";
        $metric = $spec->metric();
        $amount = match ($metric) {
            'employees' => $spec->aggregation === AggregationMethod::FTE_ETP ? $fte : '1',
            'fte' => $fte,
            'weekly_hours' => $hours,
            'paid_hours' => "({$hours} * 52.0 / 12.0)",
            'gross_total' => 'COALESCE(p.gross_salary, 0)',
            'employer_contributions' => 'COALESCE(p.employer_contributions, 0)',
            'employee_deductions' => 'COALESCE(p.employee_deductions, 0)',
            'standardized_gross' => "(COALESCE(p.gross_salary, 0) / CASE WHEN {$fte} <= 0 THEN 1 ELSE {$fte} END)",
            'age_years', 'service_years' => '0',
            default => 'COALESCE(pl.amount, 0)',
        };
        $subject = $spec->criterion('monthly_average') === true ? 'p.id' : 'p.employee_id';

        $query = $this->table('payroll_payslips', 'p', $spec)
            ->join('payroll_runs as r', 'r.id', '=', 'p.payroll_run_id')
            ->whereIn('r.status', (array) config('statistical_surveys.payroll_run_statuses'))
            ->leftJoin('hr_employees as e', 'e.id', '=', 'p.employee_id')
            ->leftJoin('payroll_employee_profiles as pr', 'pr.employee_id', '=', 'p.employee_id')
            ->leftJoin('hr_job_grades as jg', 'jg.id', '=', 'e.job_grade_id')
            ->whereRaw('(p.year * 100 + p.month) BETWEEN ? AND ?', [(int) $spec->from->format('Ym'), (int) $spec->to->format('Ym')]);

        if ($metric === 'wage_lines') {
            $query->join('payroll_payslip_lines as pl', 'pl.payslip_id', '=', 'p.id')->whereNull('pl.deleted_at')
                ->where(function (Builder $q) use ($spec): void {
                    $q->whereRaw('1 = 0');

                    foreach ((array) $spec->criterion('wage_type_codes', []) as $code) {
                        $q->orWhere('pl.wage_type_code', (string) $code);
                    }
                })
                ->selectRaw("pl.id as id, pl.id as subject_key, e.employee_number as employee_number, p.employee_name as employee, (p.year * 100 + p.month) as period, pl.wage_type_code as wage_type, pl.description as description, {$amount} as amount");
        } else {
            $query->selectRaw("p.id as id, {$subject} as subject_key, e.employee_number as employee_number, p.employee_name as employee, (p.year * 100 + p.month) as period, COALESCE(p.gross_salary, 0) as gross_salary, {$fte} as fte, e.birth_date as birth_date, e.hire_date as hire_date, {$amount} as amount");
        }

        return $this->filters($query, $spec);
    }

    private function filters(Builder $query, ExtractionSpec $spec): Builder
    {
        $gender = $spec->criterion('gender');

        if (is_string($gender)) {
            $spellings = (array) config('statistical_surveys.genders.'.$gender, []);
            $query->whereRaw('LOWER(COALESCE(pr.gender, e.gender, \'\')) IN ('.implode(',', array_fill(0, max(1, count($spellings)), '?')).')', $spellings === [] ? [''] : $spellings);
        }

        $permit = $spec->criterion('permit');

        if ($permit === 'CH') {
            $query->whereRaw('UPPER(COALESCE(e.nationality, \'\')) = ?', ['CH']);
        } elseif (is_string($permit)) {
            $query->whereRaw('UPPER(COALESCE(pr.residence_permit, \'\')) = ?', [strtoupper($permit)])->whereRaw('UPPER(COALESCE(e.nationality, \'\')) <> ?', ['CH']);
        }

        $band = $spec->criterion('band');

        if (is_string($band)) {
            [$min, $max] = (array) config('statistical_surveys.bands.'.$band, [null, null]);

            if ($min !== null) {
                // The bound is inlined (a float from the configuration): a bound parameter reaches SQLite as text, which sorts after every number.
                $query->whereRaw(self::FTE.' >= '.sprintf('%.4F', (float) $min));
            }

            if ($max !== null) {
                $query->whereRaw(self::FTE.' < '.sprintf('%.4F', (float) $max));
            }
        }

        $qualification = $spec->criterion('qualification');

        if (is_string($qualification)) {
            $config = (array) config('statistical_surveys.qualifications.'.$qualification, []);
            $query->where(function (Builder $q) use ($config): void {
                $q->whereRaw('1 = 0');

                foreach ((array) ($config['grades'] ?? []) as $grade) {
                    $q->orWhereRaw('UPPER(jg.code) LIKE ?', [strtoupper((string) $grade).'%']);
                }

                foreach ((array) ($config['employment_types'] ?? []) as $type) {
                    $q->orWhereRaw('LOWER(e.employment_type) = ?', [strtolower((string) $type)]);
                }
            });
        }

        return $query;
    }
}
