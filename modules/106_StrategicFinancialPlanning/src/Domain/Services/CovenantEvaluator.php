<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Domain\Services;

use Modules\StrategicFinancialPlanning\Domain\Enums\CovenantCode;
use Modules\StrategicFinancialPlanning\Domain\Enums\Jurisdiction;
use Modules\StrategicFinancialPlanning\Domain\Enums\TrafficLight;

/**
 * Bank covenants (DSCR 6 and 12 months, net financial position over EBITDA and over equity, minimum liquidity) and the statutory
 * early warning checks of the jurisdiction:
 *  - IT_OIC: Art. 2086 c.c. and D.Lgs. 14/2019 (CCII) forward DSCR >= 1, equity erosion Art. 2446 / 2447 c.c., overdue fiscal and social debt;
 *  - CH_FER: Art. 716a and 725 CO liquidity runway, Art. 725a CO capital loss (equity below half of share capital plus legal reserves) and
 *    Art. 725b CO over-indebtedness (assets below liabilities).
 * Every check reports the traffic light, the worst value, and the first month of warning and breach. The texts (titles, legal
 * references, remediation guidance) are seeded dictionary keys `sfp.assess.<code>.*`.
 */
final class CovenantEvaluator
{
    public const float LEGAL_DSCR = 1.0;

    public const float LEGAL_DSCR_MARGIN = 0.1;

    public const float IT_CAPITAL_LOSS_RATIO = 2 / 3;

    public const float IT_MINIMUM_CAPITAL_FALLBACK = 10_000.0;

    public const float CH_CAPITAL_LOSS_RATIO = 0.5;

    public const float CH_CAPITAL_LOSS_MARGIN = 0.1;

    public const float CH_EQUITY_TO_ASSETS_MARGIN = 0.1;

    public const float FISCAL_DEBT_RED_RATIO = 0.05;

    public const int CH_RUNWAY_MONTHS = 12;

    /**
     * Defaults of the configurable bank covenants.
     *
     * @return array<string, array{comparator: string, threshold: float, margin: float}>
     */
    public static function defaultThresholds(float $minCashBuffer = 0.0): array
    {
        return [
            CovenantCode::DSCR_6M->value => ['comparator' => 'min', 'threshold' => 1.0, 'margin' => 0.2],
            CovenantCode::DSCR_12M->value => ['comparator' => 'min', 'threshold' => 1.0, 'margin' => 0.2],
            CovenantCode::PFN_EBITDA->value => ['comparator' => 'max', 'threshold' => 4.0, 'margin' => 0.5],
            CovenantCode::PFN_EQUITY->value => ['comparator' => 'max', 'threshold' => 2.0, 'margin' => 0.25],
            CovenantCode::MIN_LIQUIDITY->value => ['comparator' => 'min', 'threshold' => 0.0, 'margin' => round($minCashBuffer, 2)],
        ];
    }

    /**
     * Forward looking DSCR: operating cash flow before debt service over principal plus interest of the next n months, for every
     * month whose full window fits in the horizon (null elsewhere and when there is no debt service).
     *
     * @param  list<array<string, mixed>>  $months
     * @return list<float|null>
     */
    public static function dscrSeries(array $months, int $window): array
    {
        $count = count($months);
        $series = [];

        for ($i = 0; $i < $count; $i++) {
            if ($i + $window > $count) {
                $series[] = null;

                continue;
            }

            $cashFlow = 0.0;
            $service = 0.0;

            for ($j = $i; $j < $i + $window; $j++) {
                $cashFlow += $months[$j]['cashflow']['operating'];
                $service += $months[$j]['debt']['debt_service'];
            }

            $series[] = $service > 0.005 ? round($cashFlow / $service, 4) : null;
        }

        return $series;
    }

    /**
     * @param  list<array<string, mixed>>  $months
     * @param  array<string, array{comparator: string, threshold: float, margin: float, active?: bool}>  $thresholds
     * @param  array<string, float>  $opening  opening balance amounts
     * @return array{overall: string, assessments: list<array<string, mixed>>, governance: array<string, mixed>, series: array<string, list<float|null>>}
     */
    public function evaluate(array $months, Jurisdiction $jurisdiction, array $thresholds, array $opening): array
    {
        $thresholds = array_replace(self::defaultThresholds((float) ($months[0]['debt']['min_cash_buffer'] ?? 0)), $thresholds);
        $series = $this->series($months);
        $assessments = [];

        foreach ($thresholds as $code => $spec) {
            if (($spec['active'] ?? true) === false || ! in_array($code, CovenantCode::values(), true)) {
                continue;
            }

            $assessments[] = $this->assess($code, 'covenant', $months, $series[$code], $spec['comparator'], (float) $spec['threshold'], (float) $spec['margin']);
        }

        $governance = $jurisdiction === Jurisdiction::IT_OIC
            ? $this->italianChecks($months, $series, $opening)
            : $this->swissChecks($months, $series, $opening);

        $assessments = [...$assessments, ...$governance];
        $codes = array_column($governance, 'code');

        return [
            'overall' => $this->worst(array_column($assessments, 'status')),
            'assessments' => $assessments,
            'governance' => [
                'code' => $jurisdiction === Jurisdiction::IT_OIC ? 'it_art_2086' : 'ch_art_716a_725',
                'status' => $this->worst(array_column($governance, 'status')),
                'checks' => $codes,
            ],
            'series' => array_map(
                static fn (array $values): array => array_map(static fn (?float $value): ?float => $value !== null && is_infinite($value) ? null : $value, $values),
                $series,
            ),
        ];
    }

    /**
     * @param  list<array<string, mixed>>  $months
     * @return array<string, list<float|null>>
     */
    public function series(array $months): array
    {
        $ebitda = [];
        $pfnEbitda = [];
        $pfnEquity = [];
        $liquidity = [];
        $equity = [];
        $assets = [];

        foreach ($months as $i => $month) {
            $ebitda[] = $month['income']['ebitda'];
            $window = array_slice($ebitda, max(0, $i - 11));
            $annualized = array_sum($window) * 12 / count($window);
            $pfn = $month['debt']['net_financial_position'];
            $pfnEbitda[] = $this->ratio($pfn, $annualized);
            $pfnEquity[] = $this->ratio($pfn, $month['balance']['total_equity']);
            $liquidity[] = $month['debt']['liquidity'];
            $equity[] = $month['balance']['total_equity'];
            $assets[] = $month['balance']['total_assets'];
        }

        return [
            CovenantCode::DSCR_6M->value => self::dscrSeries($months, 6),
            CovenantCode::DSCR_12M->value => self::dscrSeries($months, 12),
            CovenantCode::PFN_EBITDA->value => $pfnEbitda,
            CovenantCode::PFN_EQUITY->value => $pfnEquity,
            CovenantCode::MIN_LIQUIDITY->value => $liquidity,
            'equity' => $equity,
            'total_assets' => $assets,
        ];
    }

    /**
     * @param  list<array<string, mixed>>  $months
     * @param  array<string, list<float|null>>  $series
     * @param  array<string, float>  $opening
     * @return list<array<string, mixed>>
     */
    private function italianChecks(array $months, array $series, array $opening): array
    {
        $capital = (float) ($opening['share_capital'] ?? 0);
        $minimum = (float) ($opening['legal_minimum_capital'] ?? 0) > 0 ? (float) $opening['legal_minimum_capital'] : self::IT_MINIMUM_CAPITAL_FALLBACK;
        $liabilities = (float) ($months[0]['balance']['total_liabilities'] ?? 0);
        $overdue = (float) ($opening['overdue_fiscal_social_debt'] ?? 0);
        $count = count($months);

        return [
            $this->assess('it_dscr_6m', 'governance', $months, $series[CovenantCode::DSCR_6M->value], 'min', self::LEGAL_DSCR, self::LEGAL_DSCR_MARGIN),
            $this->assess('it_dscr_12m', 'governance', $months, $series[CovenantCode::DSCR_12M->value], 'min', self::LEGAL_DSCR, self::LEGAL_DSCR_MARGIN),
            $this->assess(
                'it_art_2446', 'governance', $months,
                $capital > 0 ? array_map(static fn (?float $equity): float => round($equity / $capital, 4), $series['equity']) : array_fill(0, $count, null),
                'min', round(self::IT_CAPITAL_LOSS_RATIO, 4), 0.0, TrafficLight::AMBER,
            ),
            $this->assess('it_art_2447', 'governance', $months, array_map(static fn (?float $equity): float => round($equity / $minimum, 4), $series['equity']), 'min', 1.0, 0.25),
            $this->assess(
                'it_fiscal_debt', 'governance', $months,
                array_fill(0, $count, $liabilities > 0 ? round($overdue / $liabilities, 4) : 0.0),
                'max', self::FISCAL_DEBT_RED_RATIO, self::FISCAL_DEBT_RED_RATIO,
            ),
        ];
    }

    /**
     * @param  list<array<string, mixed>>  $months
     * @param  array<string, list<float|null>>  $series
     * @param  array<string, float>  $opening
     * @return list<array<string, mixed>>
     */
    private function swissChecks(array $months, array $series, array $opening): array
    {
        $required = (float) ($opening['share_capital'] ?? 0) + (float) ($opening['legal_reserves'] ?? 0);
        $buffer = (float) ($months[0]['debt']['min_cash_buffer'] ?? 0);
        $runway = array_slice($series[CovenantCode::MIN_LIQUIDITY->value], 0, self::CH_RUNWAY_MONTHS);

        return [
            $this->assess('ch_art_725_liquidity', 'governance', array_slice($months, 0, self::CH_RUNWAY_MONTHS), $runway, 'min', 0.0, $buffer),
            $this->assess(
                'ch_art_725a', 'governance', $months,
                $required > 0 ? array_map(static fn (?float $equity): float => round($equity / $required, 4), $series['equity']) : array_fill(0, count($months), null),
                'min', self::CH_CAPITAL_LOSS_RATIO, self::CH_CAPITAL_LOSS_MARGIN,
            ),
            $this->assess(
                'ch_art_725b', 'governance', $months,
                array_map(static fn (?float $equity, ?float $assets): ?float => $assets > 0 ? round($equity / $assets, 4) : null, $series['equity'], $series['total_assets']),
                'min', 0.0, self::CH_EQUITY_TO_ASSETS_MARGIN,
            ),
        ];
    }

    /**
     * @param  list<array<string, mixed>>  $months
     * @param  list<float|null>  $values
     * @return array<string, mixed>
     */
    private function assess(string $code, string $group, array $months, array $values, string $comparator, float $threshold, float $margin, ?TrafficLight $cap = null): array
    {
        $worst = null;
        $worstMonth = null;
        $firstWarning = null;
        $firstBreach = null;
        $breachMonths = 0;
        $status = TrafficLight::GREEN;

        foreach ($values as $i => $value) {
            $light = $this->grade($value, $comparator, $threshold, $margin);

            if ($cap === TrafficLight::AMBER && $light === TrafficLight::RED) {
                $light = TrafficLight::AMBER;
            }

            if ($light !== TrafficLight::GREEN) {
                $firstWarning ??= $i + 1;
            }

            if ($light === TrafficLight::RED) {
                $firstBreach ??= $i + 1;
                $breachMonths++;
            }

            if ($this->rank($light) > $this->rank($status)) {
                $status = $light;
            }

            if ($value !== null && ($worst === null || ($comparator === 'min' ? $value < $worst : $value > $worst))) {
                $worst = $value;
                $worstMonth = $i + 1;
            }

            if ($value === INF) {
                $worst = INF;
                $worstMonth = $i + 1;
            }
        }

        $period = static fn (?int $month): ?string => $month === null ? null : ($months[$month - 1]['period'] ?? null);

        return [
            'code' => $code,
            'group' => $group,
            'status' => $status->value,
            'comparator' => $comparator,
            'threshold' => $threshold,
            'margin' => $margin,
            'worst_value' => $worst === INF ? null : $worst,
            'unbounded' => $worst === INF,
            'worst_month' => $worstMonth,
            'first_warning_month' => $firstWarning,
            'first_warning_period' => $period($firstWarning),
            'first_breach_month' => $firstBreach,
            'first_breach_period' => $period($firstBreach),
            'breach_months' => $breachMonths,
        ];
    }

    private function grade(?float $value, string $comparator, float $threshold, float $margin): TrafficLight
    {
        if ($value === null) {
            return TrafficLight::GREEN;
        }

        if ($comparator === 'min') {
            return $value < $threshold ? TrafficLight::RED : ($value < $threshold + $margin ? TrafficLight::AMBER : TrafficLight::GREEN);
        }

        return $value > $threshold ? TrafficLight::RED : ($value > $threshold - $margin ? TrafficLight::AMBER : TrafficLight::GREEN);
    }

    /** Leverage ratio: infinite when the denominator is not positive and there is net debt, zero when there is net cash. */
    private function ratio(float $numerator, float $denominator): float
    {
        if ($denominator > 0.005) {
            return round($numerator / $denominator, 4);
        }

        return $numerator > 0.005 ? INF : 0.0;
    }

    private function rank(TrafficLight $light): int
    {
        return match ($light) {
            TrafficLight::GREEN => 0,
            TrafficLight::AMBER => 1,
            TrafficLight::RED => 2,
        };
    }

    /**
     * @param  list<string>  $statuses
     */
    private function worst(array $statuses): string
    {
        return in_array('red', $statuses, true) ? 'red' : (in_array('amber', $statuses, true) ? 'amber' : 'green');
    }
}
