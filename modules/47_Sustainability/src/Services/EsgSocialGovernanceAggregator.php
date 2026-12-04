<?php

declare(strict_types=1);

namespace Modules\Sustainability\Services;

use Carbon\CarbonImmutable;
use Illuminate\Database\Query\Builder;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;
use Modules\Sustainability\Support\Decimal;

/**
 * Aggregates the social (S) and governance (G) metrics of a reporting period from the other modules: HR (headcount, FTE, gender
 * distribution, pay gap, turnover), training (HR and talent learning), health and safety (injury frequency and severity rates)
 * and governance (Model 231 and internal control system compliance, whistleblowing review). A module without records, or not
 * installed, yields null for its metrics instead of an error, so the cockpit works with whichever modules a company runs.
 */
final class EsgSocialGovernanceAggregator
{
    /** Standard working hours of a full-time equivalent per year, used when no timesheets exist. */
    private const int StandardHoursPerFteYear = 1720;

    /** @var list<string> */
    private const array FemaleCodes = ['f', 'female', 'donna', 'femmina', 'w', 'weiblich', 'frau', 'femme'];

    /** @var list<string> */
    private const array MaleCodes = ['m', 'male', 'uomo', 'maschio', 'maennlich', 'männlich', 'mann', 'homme'];

    /** @var list<string> */
    private const array RecordableIncidents = ['first_aid_injury', 'lost_time_accident_inail_or_suva', 'fatal_or_severe'];

    /** @var list<string> */
    private const array LostTimeIncidents = ['lost_time_accident_inail_or_suva', 'fatal_or_severe'];

    /**
     * @return array<string, mixed>
     */
    public function aggregate(string $tenantId, CarbonImmutable $from, CarbonImmutable $to): array
    {
        $people = $this->workforce($tenantId, $from, $to);
        $hours = $this->hoursWorked($tenantId, $from, $to, $people['fte']);
        $safety = $this->safety($tenantId, $from, $to, $hours['hours']);
        $governance = $this->governance($tenantId, $from, $to);
        $training = $this->trainingHours($tenantId, $from, $to);

        return [
            'headcount' => $people['headcount'],
            'fte' => $people['fte'],
            'female_count' => $people['female'],
            'male_count' => $people['male'],
            'other_gender_count' => $people['other'],
            'gender_pay_gap_unadjusted_percent' => $people['pay_gap_unadjusted'],
            'gender_pay_gap_adjusted_percent' => $people['pay_gap_adjusted'],
            'turnover_rate_percent' => $people['turnover'],
            'training_hours_per_employee' => $people['headcount'] > 0 && $training !== null ? Decimal::round(Decimal::div($training, (string) $people['headcount']), 2) : null,
            'recordable_injuries' => $safety['recordable'],
            'hours_worked' => Decimal::round($hours['hours'], 2),
            'lost_days' => $safety['lost_days'],
            'ltifr' => $safety['ltifr'],
            'severity_rate' => $safety['severity_rate'],
            'model_231_compliance_score' => $governance['score'],
            'whistleblowing_audit_status' => $governance['whistleblowing'],
            'board_female_percent' => null,
            'source_summary' => [
                'workforce' => ['source' => 'hr_employees', 'available' => $people['available']],
                'hours_worked' => ['source' => $hours['source']],
                'safety' => ['source' => 'hse_incident_reports', 'available' => $safety['available']],
                'governance' => ['components' => $governance['components']],
                'training' => ['source' => 'hr_training_records,tl_enrolments', 'available' => $training !== null],
                'board' => ['source' => null, 'note' => 'no_board_register'],
            ],
        ];
    }

    /**
     * @return array{available: bool, headcount: int, fte: string, female: int, male: int, other: int, pay_gap_unadjusted: string|null, pay_gap_adjusted: string|null, turnover: string|null}
     */
    private function workforce(string $tenantId, CarbonImmutable $from, CarbonImmutable $to): array
    {
        $empty = ['available' => false, 'headcount' => 0, 'fte' => '0.00', 'female' => 0, 'male' => 0, 'other' => 0, 'pay_gap_unadjusted' => null, 'pay_gap_adjusted' => null, 'turnover' => null];
        $query = $this->table('hr_employees', $tenantId);

        if ($query === null) {
            return $empty;
        }

        $staff = $query
            ->whereDate('hire_date', '<=', $to->toDateString())
            ->where(static fn ($inner) => $inner->whereNull('termination_date')->orWhereDate('termination_date', '>', $to->toDateString()))
            ->get(['gender', 'department_id', 'employment_type', 'base_annual_salary', 'fte_ratio']);

        $headcount = $staff->count();
        $fte = '0';
        $counts = ['female' => 0, 'male' => 0, 'other' => 0];
        $salaries = ['female' => [], 'male' => []];
        $groups = [];

        foreach ($staff as $person) {
            $ratio = $person->fte_ratio === null || ! Decimal::isPositive((string) $person->fte_ratio) ? '1' : (string) $person->fte_ratio;
            $fte = Decimal::add($fte, $ratio);
            $gender = $this->genderOf((string) $person->gender);
            $counts[$gender]++;

            if ($gender !== 'other' && $person->base_annual_salary !== null && Decimal::isPositive((string) $person->base_annual_salary)) {
                $annual = Decimal::div((string) $person->base_annual_salary, $ratio);
                $salaries[$gender][] = $annual;
                $groups[(string) $person->department_id.'|'.(string) $person->employment_type][$gender][] = $annual;
            }
        }

        $atStart = $this->headcountAt($tenantId, $from->subDay());
        $left = $this->table('hr_employees', $tenantId)
            ?->whereNotNull('termination_date')
            ->whereDate('termination_date', '>=', $from->toDateString())
            ->whereDate('termination_date', '<=', $to->toDateString())
            ->count() ?? 0;
        $average = Decimal::div(Decimal::add((string) $atStart, (string) $headcount), '2');

        return [
            'available' => $headcount > 0,
            'headcount' => $headcount,
            'fte' => Decimal::round($fte, 2),
            'female' => $counts['female'],
            'male' => $counts['male'],
            'other' => $counts['other'],
            'pay_gap_unadjusted' => $this->gap($salaries['male'], $salaries['female']),
            'pay_gap_adjusted' => $this->adjustedGap($groups),
            'turnover' => Decimal::isPositive($average) ? Decimal::round(Decimal::div(Decimal::mul((string) $left, '100'), $average), 2) : null,
        ];
    }

    private function headcountAt(string $tenantId, CarbonImmutable $date): int
    {
        $query = $this->table('hr_employees', $tenantId);

        return $query === null ? 0 : $query
            ->whereDate('hire_date', '<=', $date->toDateString())
            ->where(static fn ($inner) => $inner->whereNull('termination_date')->orWhereDate('termination_date', '>', $date->toDateString()))
            ->count();
    }

    private function genderOf(string $value): string
    {
        $normalized = mb_strtolower(trim($value));

        return match (true) {
            in_array($normalized, self::FemaleCodes, true) => 'female',
            in_array($normalized, self::MaleCodes, true) => 'male',
            default => 'other',
        };
    }

    /**
     * Unadjusted gender pay gap in percent: (average male - average female) / average male, on full-time equivalent salaries.
     *
     * @param  list<string>  $male
     * @param  list<string>  $female
     */
    private function gap(array $male, array $female): ?string
    {
        if ($male === [] || $female === []) {
            return null;
        }

        $averageMale = $this->average($male);

        return Decimal::round(Decimal::div(Decimal::mul(Decimal::sub($averageMale, $this->average($female)), '100'), $averageMale), 2);
    }

    /**
     * Adjusted pay gap: the gap inside each department and employment type with both genders, weighted by the people in it.
     *
     * @param  array<string, array<string, list<string>>>  $groups
     */
    private function adjustedGap(array $groups): ?string
    {
        $weighted = '0';
        $weight = 0;

        foreach ($groups as $group) {
            $male = $group['male'] ?? [];
            $female = $group['female'] ?? [];
            $gap = $this->gap($male, $female);

            if ($gap === null) {
                continue;
            }

            $size = count($male) + count($female);
            $weighted = Decimal::add($weighted, Decimal::mul($gap, (string) $size));
            $weight += $size;
        }

        return $weight === 0 ? null : Decimal::round(Decimal::div($weighted, (string) $weight), 2);
    }

    /**
     * @param  list<string>  $values
     */
    private function average(array $values): string
    {
        $sum = '0';

        foreach ($values as $value) {
            $sum = Decimal::add($sum, $value);
        }

        return Decimal::div($sum, (string) count($values));
    }

    /**
     * Hours worked in the period: approved timesheets, then attendance records, then the standard hours of the FTE.
     *
     * @return array{hours: string, source: string}
     */
    private function hoursWorked(string $tenantId, CarbonImmutable $from, CarbonImmutable $to, string $fte): array
    {
        $timesheets = $this->table('hr_timesheets', $tenantId);

        if ($timesheets !== null) {
            $total = $this->sumOf($timesheets->whereDate('work_date', '>=', $from->toDateString())->whereDate('work_date', '<=', $to->toDateString()), ['total_hours']);

            if (Decimal::isPositive($total)) {
                return ['hours' => $total, 'source' => 'hr_timesheets'];
            }
        }

        $attendance = $this->table('hr_attendance_records', $tenantId);

        if ($attendance !== null) {
            $total = $this->sumOf($attendance->whereDate('work_date', '>=', $from->toDateString())->whereDate('work_date', '<=', $to->toDateString()), ['regular_hours', 'overtime_hours']);

            if (Decimal::isPositive($total)) {
                return ['hours' => $total, 'source' => 'hr_attendance_records'];
            }
        }

        $days = (int) round($from->startOfDay()->diffInDays($to->startOfDay())) + 1;
        $yearDays = $from->isLeapYear() ? 366 : 365;
        $standard = Decimal::mul(Decimal::mul($fte, (string) self::StandardHoursPerFteYear), Decimal::div((string) $days, (string) $yearDays));

        return ['hours' => $standard, 'source' => 'standard_hours_estimate'];
    }

    /**
     * @param  list<string>  $columns
     */
    private function sumOf(Builder $query, array $columns): string
    {
        $total = '0';

        foreach ($query->get($columns) as $row) {
            foreach ($columns as $column) {
                $total = Decimal::add($total, (string) ($row->{$column} ?? '0'));
            }
        }

        return $total;
    }

    /**
     * @return array{available: bool, recordable: int, lost_days: int, ltifr: string|null, severity_rate: string|null}
     */
    private function safety(string $tenantId, CarbonImmutable $from, CarbonImmutable $to, string $hours): array
    {
        $query = $this->table('hse_incident_reports', $tenantId);

        if ($query === null) {
            return ['available' => false, 'recordable' => 0, 'lost_days' => 0, 'ltifr' => null, 'severity_rate' => null];
        }

        $incidents = $query
            ->where('status', '!=', 'draft')
            ->whereDate('incident_date', '>=', $from->toDateString())
            ->whereDate('incident_date', '<=', $to->toDateString())
            ->get(['incident_type', 'prognosis_days']);

        $recordable = 0;
        $lostTime = 0;
        $lostDays = 0;

        foreach ($incidents as $incident) {
            $type = (string) $incident->incident_type;

            if (in_array($type, self::RecordableIncidents, true)) {
                $recordable++;
            }

            if (in_array($type, self::LostTimeIncidents, true)) {
                $lostTime++;
                $lostDays += (int) $incident->prognosis_days;
            }
        }

        $hasHours = Decimal::isPositive($hours);

        return [
            'available' => true,
            'recordable' => $recordable,
            'lost_days' => $lostDays,
            'ltifr' => $hasHours ? Decimal::round(Decimal::div(Decimal::mul((string) $lostTime, '1000000'), $hours), 3) : null,
            'severity_rate' => $hasHours ? Decimal::round(Decimal::div(Decimal::mul((string) $lostDays, '1000'), $hours), 3) : null,
        ];
    }

    /**
     * Training hours completed in the period by the HR training records and the talent learning enrolments; null when neither
     * module holds a completion.
     */
    private function trainingHours(string $tenantId, CarbonImmutable $from, CarbonImmutable $to): ?string
    {
        $total = '0';
        $found = false;

        $records = $this->table('hr_training_records', $tenantId);

        if ($records !== null && Schema::hasTable('hr_training_courses')) {
            $rows = $records
                ->join('hr_training_courses as c', 'c.id', '=', 'hr_training_records.course_id')
                ->where('hr_training_records.status', 'completed')
                ->whereDate('hr_training_records.completed_date', '>=', $from->toDateString())
                ->whereDate('hr_training_records.completed_date', '<=', $to->toDateString())
                ->get(['c.duration_hours']);

            foreach ($rows as $row) {
                $found = true;
                $total = Decimal::add($total, (string) ($row->duration_hours ?? '0'));
            }
        }

        $enrolments = $this->table('tl_enrolments', $tenantId);

        if ($enrolments !== null && Schema::hasTable('tl_courses')) {
            $rows = $enrolments
                ->join('tl_courses as c', 'c.id', '=', 'tl_enrolments.course_id')
                ->where('tl_enrolments.status', 'completed')
                ->whereDate('tl_enrolments.completed_at', '>=', $from->toDateString())
                ->whereDate('tl_enrolments.completed_at', '<=', $to->toDateString())
                ->get(['c.duration_hours']);

            foreach ($rows as $row) {
                $found = true;
                $total = Decimal::add($total, (string) ($row->duration_hours ?? '0'));
            }
        }

        return $found ? $total : null;
    }

    /**
     * Compliance score (percent) of the Model 231 obligations and the internal control system tests, and the status of the
     * whistleblowing review.
     *
     * @return array{score: string|null, whistleblowing: string, components: array<string, string|null>}
     */
    private function governance(string $tenantId, CarbonImmutable $from, CarbonImmutable $to): array
    {
        $components = ['obligations_231' => null, 'control_tests' => null];
        $obligations = $this->table('gov_obligations', $tenantId);
        $whistleblowing = 'not_available';

        if ($obligations !== null) {
            $rows = $obligations->clone()
                ->where('framework', 'd_lgs_231')
                ->where('status', '!=', 'cancelled')
                ->whereDate('due_date', '<=', $to->toDateString())
                ->get(['status']);

            if ($rows->isNotEmpty()) {
                $done = $rows->where('status', 'completed')->count();
                $components['obligations_231'] = Decimal::round(Decimal::div(Decimal::mul((string) $done, '100'), (string) $rows->count()), 2);
            }

            $review = $obligations->clone()->where('template_key', '231.whistleblowing_review')->where('status', '!=', 'cancelled')->orderByDesc('due_date')->first(['status']);

            if ($review !== null) {
                $whistleblowing = $review->status === 'completed' ? 'compliant' : 'not_audited';
            }
        }

        $findings = $this->table('gov_findings', $tenantId);

        if ($findings !== null && $whistleblowing !== 'not_available'
            && $findings->where('source', 'like', '%whistle%')->whereIn('status', ['open', 'remediation'])->exists()) {
            $whistleblowing = 'findings_open';
        }

        $tests = $this->table('gov_control_test_runs', $tenantId);

        if ($tests !== null) {
            $rows = $tests->whereDate('tested_on', '>=', $from->toDateString())->whereDate('tested_on', '<=', $to->toDateString())->get(['result']);

            if ($rows->isNotEmpty()) {
                $passed = $rows->where('result', 'pass')->count();
                $components['control_tests'] = Decimal::round(Decimal::div(Decimal::mul((string) $passed, '100'), (string) $rows->count()), 2);
            }
        }

        $available = array_values(array_filter($components, static fn (?string $value): bool => $value !== null));
        $score = null;

        if ($available !== []) {
            $sum = '0';
            foreach ($available as $value) {
                $sum = Decimal::add($sum, $value);
            }
            $score = Decimal::round(Decimal::div($sum, (string) count($available)), 2);
        }

        return ['score' => $score, 'whistleblowing' => $whistleblowing, 'components' => $components];
    }

    /**
     * A tenant-scoped query on a table of another module; null when the table is not installed.
     */
    private function table(string $table, string $tenantId): ?Builder
    {
        if (! Schema::hasTable($table)) {
            return null;
        }

        $query = DB::table($table)->where("{$table}.tenant_id", $tenantId);

        return Schema::hasColumn($table, 'deleted_at') ? $query->whereNull("{$table}.deleted_at") : $query;
    }
}
