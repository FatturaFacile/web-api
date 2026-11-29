<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Domain\Services;

use Modules\StatisticalSurveys\Domain\Enums\CheckSeverity;
use Modules\StatisticalSurveys\Domain\Enums\PlausibilityStatus;
use Modules\StatisticalSurveys\Domain\Enums\SurveyCode;
use Modules\StatisticalSurveys\Domain\ValueObjects\CheckResult;

/**
 * Plausibility cross checks (Plausibilitätsprüfung / controlli di coerenza ISTAT) run on the effective questionnaire values before every export:
 * FTE against worked hours, labour cost against FTE, value added and fixed asset reconciliation, the geographic split of FOI, vacancy sanity, the
 * splits of the workforce, the workforce flow of VELA and the occupancy of HESTA. An ERROR blocks the official export until it is resolved; a WARNING
 * allows it when acknowledged. Every check, passed or not, is part of the report.
 */
final class SurveyPlausibilityValidatorService
{
    /**
     * @param  array<string, float>  $bounds  configured plausibility bounds (see config/statistical_surveys.php, "bounds")
     */
    public function __construct(
        private readonly SurveyCatalog $catalog = new SurveyCatalog,
        private readonly array $bounds = [],
    ) {}

    /**
     * @param  array<string, float>  $values  effective value per field code
     * @return list<CheckResult>
     */
    public function validate(SurveyCode $survey, array $values): array
    {
        $checks = match ($survey) {
            SurveyCode::LSE_RSS => [
                $this->fteHours($values, 'weekly_hours_total', 'fte_total', 1.0),
                $this->laborCost($values, 'standardized_gross_total', 'employees_total', 'lse_monthly_wage', ['standardized_gross_total', 'employees_total']),
                $this->match('GENDER_SPLIT', $values, ['employees_male' => 1, 'employees_female' => 1], 'employees_total', CheckSeverity::WARNING),
                $this->match('PERMIT_SPLIT', $values, ['permit_ch' => 1, 'permit_b' => 1, 'permit_c' => 1, 'permit_g' => 1, 'permit_l' => 1], 'employees_total', CheckSeverity::WARNING),
            ],
            SurveyCode::BESTA => [
                $this->match('GENDER_SPLIT', $values, ['headcount_male' => 1, 'headcount_female' => 1], 'headcount_total', CheckSeverity::WARNING),
                $this->match('WORKTIME_BANDS', $values, ['headcount_full_time' => 1, 'headcount_part_time_1' => 1, 'headcount_part_time_2' => 1], 'headcount_total', CheckSeverity::ERROR),
                ...$this->vacancies($values, 'vacancies_open', 'headcount_total'),
            ],
            SurveyCode::WS => [
                $this->valueAdded($values, 'gross_value_added', ['operating_revenue' => 1, 'inventory_changes' => 1, 'goods_materials' => -1, 'external_services' => -1]),
            ],
            SurveyCode::HESTA => [
                $this->occupancy($values),
                $this->arrivalsVsOvernights($values),
            ],
            SurveyCode::ISTAT_SCI_PMI => [
                $this->valueAdded($values, 'value_added', ['revenues_total' => 1, 'inventory_changes' => 1, 'cost_materials' => -1, 'cost_services' => -1, 'cost_rentals' => -1, 'cost_other' => -1]),
                $this->fixedAssets($values),
                $this->laborCost($values, 'gross_wages_total', 'avg_headcount_total', 'sci_annual_wage', ['gross_wages_total', 'avg_headcount_total']),
                $this->match('QUALIFICATION_SPLIT', $values, [
                    'avg_headcount_executives' => 1, 'avg_headcount_middle_managers' => 1, 'avg_headcount_white_collar' => 1, 'avg_headcount_blue_collar' => 1, 'avg_headcount_apprentices' => 1,
                ], 'avg_headcount_total', CheckSeverity::WARNING),
            ],
            SurveyCode::ISTAT_VELA => [
                $this->velaHours($values),
                $this->laborCost($values, 'gross_wages_total', 'fte_total', 'vela_quarter_wage', ['gross_wages_total', 'fte_total']),
                $this->match('WORKFORCE_FLOW', $values, ['occupied_start' => 1, 'hires' => 1, 'terminations' => -1], 'occupied_end', CheckSeverity::WARNING),
                ...$this->vacancies($values, 'vacancies_open', 'occupied_end'),
            ],
            SurveyCode::ISTAT_FOI => [
                $this->match('GEO_SPLIT_TURNOVER', $values, ['turnover_domestic' => 1, 'turnover_eurozone' => 1, 'turnover_extra_eu' => 1], 'turnover_total', CheckSeverity::ERROR),
                $this->match('GEO_SPLIT_ORDERS', $values, ['orders_domestic' => 1, 'orders_eurozone' => 1, 'orders_extra_eu' => 1], 'orders_total', CheckSeverity::ERROR),
            ],
            SurveyCode::ISTAT_DETT => [
                $this->match('RETAIL_TOTAL', $values, ['retail_store_food' => 1, 'retail_store_nonfood' => 1, 'retail_ecommerce_total' => 1], 'retail_total', CheckSeverity::ERROR),
            ],
        };

        $checks[] = $this->negativeValues($survey, $values);

        return $checks;
    }

    /**
     * @param  list<CheckResult>  $results
     */
    public function statusOf(array $results): PlausibilityStatus
    {
        $severities = array_map(static fn (CheckResult $r): CheckSeverity => $r->severity, $results);

        return match (true) {
            in_array(CheckSeverity::ERROR, $severities, true) => PlausibilityStatus::FAILED,
            in_array(CheckSeverity::WARNING, $severities, true) => PlausibilityStatus::WARNINGS,
            default => PlausibilityStatus::PASSED,
        };
    }

    /**
     * @param  array<string, float>  $values
     * @param  array<string, int>  $parts  field => sign of the components that must add up to the total
     */
    private function match(string $code, array $values, array $parts, string $total, CheckSeverity $severity): CheckResult
    {
        $sum = 0.0;

        foreach ($parts as $field => $sign) {
            $sum += $sign * ($values[$field] ?? 0.0);
        }

        $expected = $values[$total] ?? 0.0;

        return $this->result($code, abs($sum - $expected) <= $this->splitTolerance($total, count($parts)), $severity, $expected, $sum, [...array_keys($parts), $total]);
    }

    /**
     * Value added = revenues and inventory changes less intermediate consumption, on the declared (rounded and overridden) figures.
     *
     * @param  array<string, float>  $values
     * @param  array<string, int>  $terms
     */
    private function valueAdded(array $values, string $field, array $terms): CheckResult
    {
        $expected = 0.0;

        foreach ($terms as $term => $sign) {
            $expected += $sign * ($values[$term] ?? 0.0);
        }

        $actual = $values[$field] ?? 0.0;

        return $this->result('VALUE_ADDED', abs($expected - $actual) <= $this->splitTolerance($field, 1), CheckSeverity::ERROR, $expected, $actual, [...array_keys($terms), $field]);
    }

    /**
     * Fixed assets roll forward: closing net value = opening + acquisitions + revaluations - disposals - depreciation.
     *
     * @param  array<string, float>  $values
     */
    private function fixedAssets(array $values): CheckResult
    {
        $expected = ($values['opening_net_value'] ?? 0.0) + ($values['fa_acquisitions'] ?? 0.0) + ($values['fa_revaluations'] ?? 0.0) - ($values['fa_disposals'] ?? 0.0) - ($values['fa_depreciation'] ?? 0.0);
        $actual = $values['closing_net_value'] ?? 0.0;

        return $this->result('FIXED_ASSETS_ROLLFORWARD', abs($expected - $actual) <= $this->tolerance('closing_net_value') * 4, CheckSeverity::ERROR, $expected, $actual, ['opening_net_value', 'fa_acquisitions', 'fa_revaluations', 'fa_disposals', 'fa_depreciation', 'closing_net_value']);
    }

    /**
     * Average worked hours per FTE and week must stay inside the statutory range.
     *
     * @param  array<string, float>  $values
     */
    private function fteHours(array $values, string $hoursField, string $fteField, float $weeks): CheckResult
    {
        $fte = $values[$fteField] ?? 0.0;
        $perWeek = $fte > 0 ? ($values[$hoursField] ?? 0.0) / $fte / $weeks : 0.0;

        return $this->range('FTE_HOURS', $perWeek, $this->bound('hours_per_fte_week_min', 35.0), $this->bound('hours_per_fte_week_max', 48.0), $fte > 0, [$hoursField, $fteField]);
    }

    /**
     * VELA: ordinary plus paid non worked hours of the quarter per FTE and week.
     *
     * @param  array<string, float>  $values
     */
    private function velaHours(array $values): CheckResult
    {
        $fte = $values['fte_total'] ?? 0.0;
        $hours = ($values['hours_ordinary'] ?? 0.0) + ($values['hours_paid_not_worked'] ?? 0.0);
        $perWeek = $fte > 0 ? $hours / $fte / 13.0 : 0.0;

        return $this->range('FTE_HOURS', $perWeek, $this->bound('hours_per_fte_week_min', 35.0), $this->bound('hours_per_fte_week_max', 48.0), $fte > 0, ['hours_ordinary', 'hours_paid_not_worked', 'fte_total']);
    }

    /**
     * Average gross wage per head or FTE: positive for paid staff and inside the configured outlier bounds of the survey.
     *
     * @param  array<string, float>  $values
     * @param  list<string>  $fields
     */
    private function laborCost(array $values, string $wageField, string $headField, string $boundKey, array $fields): CheckResult
    {
        $heads = $values[$headField] ?? 0.0;
        $wages = $values[$wageField] ?? 0.0;

        if ($heads > 0 && $wages <= 0) {
            return $this->result('LABOR_COST_PER_FTE', false, CheckSeverity::ERROR, 0.01, 0.0, $fields);
        }

        $average = $heads > 0 ? $wages / $heads : 0.0;

        return $this->range('LABOR_COST_PER_FTE', $average, $this->bound($boundKey.'_min', 0.0), $this->bound($boundKey.'_max', PHP_FLOAT_MAX), $heads > 0, $fields);
    }

    /**
     * Open vacancies are never negative and do not exceed half of the active headcount.
     *
     * @param  array<string, float>  $values
     * @return list<CheckResult>
     */
    private function vacancies(array $values, string $vacancyField, string $headField): array
    {
        $vacancies = $values[$vacancyField] ?? 0.0;
        $heads = $values[$headField] ?? 0.0;

        return [
            $this->result('VACANCY_NEGATIVE', $vacancies >= 0, CheckSeverity::ERROR, 0.0, $vacancies, [$vacancyField]),
            $this->result('VACANCY_RATE', $vacancies <= $heads * 0.5, CheckSeverity::WARNING, $heads * 0.5, $vacancies, [$vacancyField, $headField]),
        ];
    }

    /**
     * @param  array<string, float>  $values
     */
    private function occupancy(array $values): CheckResult
    {
        $rate = $values['occupancy_rate'] ?? 0.0;

        return $this->range('OCCUPANCY_RATE', $rate, 0.0, 100.0, true, ['overnights_total', 'bed_nights_available', 'occupancy_rate'], CheckSeverity::ERROR);
    }

    /**
     * Every arriving guest stays at least one night: the overnights are not fewer than the arrivals.
     *
     * @param  array<string, float>  $values
     */
    private function arrivalsVsOvernights(array $values): CheckResult
    {
        $arrivals = $values['arrivals_total'] ?? 0.0;
        $nights = $values['overnights_total'] ?? 0.0;

        return $this->result('ARRIVALS_VS_OVERNIGHTS', $nights >= $arrivals, CheckSeverity::WARNING, $arrivals, $nights, ['arrivals_total', 'overnights_total']);
    }

    /**
     * @param  array<string, float>  $values
     */
    private function negativeValues(SurveyCode $survey, array $values): CheckResult
    {
        $signed = ['inventory_changes', 'fa_revaluations', 'standardized_gross_avg'];
        $offending = [];

        foreach ($this->catalog->fields($survey) as $definition) {
            if (! in_array($definition->field, $signed, true) && ($values[$definition->field] ?? 0.0) < 0) {
                $offending[] = $definition->field;
            }
        }

        return $this->result('NEGATIVE_VALUES', $offending === [], CheckSeverity::WARNING, 0.0, (float) count($offending), $offending);
    }

    /**
     * @param  list<string>  $fields
     */
    private function range(string $code, float $actual, float $min, float $max, bool $applicable, array $fields, CheckSeverity $severity = CheckSeverity::WARNING): CheckResult
    {
        $passed = ! $applicable || ($actual >= $min && $actual <= $max);
        $expected = $actual < $min ? $min : ($actual > $max ? $max : $actual);

        return $this->result($code, $passed, $severity, $expected, $actual, $fields);
    }

    /**
     * @param  list<string>  $fields
     */
    private function result(string $code, bool $passed, CheckSeverity $severity, float $expected, float $actual, array $fields): CheckResult
    {
        return new CheckResult(
            $code,
            $passed ? CheckSeverity::OK : $severity,
            'STATSURVEY.PLAUS.'.$code.($passed ? '.OK' : '.FAIL'),
            round($expected, 4),
            round($actual, 4),
            array_values(array_unique($fields)),
            'STATSURVEY.PLAUS.'.$code.'.HINT',
        );
    }

    private function tolerance(string $field): float
    {
        foreach (SurveyCode::cases() as $survey) {
            $definition = $this->catalog->field($survey, $field);

            if ($definition !== null) {
                return $definition->rounding->step();
            }
        }

        return 0.01;
    }

    /**
     * Parts and total are declared with the same official rounding: whole units and thousands must reconcile exactly, decimal figures may differ by the
     * rounding of each part.
     */
    private function splitTolerance(string $field, int $parts): float
    {
        $step = $this->tolerance($field);

        return $step >= 1.0 ? $step / 2 : $step / 2 * max(1, $parts);
    }

    private function bound(string $key, float $default): float
    {
        return (float) ($this->bounds[$key] ?? $default);
    }
}
