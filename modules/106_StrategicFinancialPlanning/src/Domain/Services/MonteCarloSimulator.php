<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Domain\Services;

use Modules\StrategicFinancialPlanning\Domain\Data\EngineInput;

/**
 * Lightweight Monte Carlo on the key drivers (triangular distributions for volume growth and price, normal distributions for
 * the cost inflation, the days of working capital, the rate shock and the exchange rate) with a seeded generator, so a run is
 * reproducible. It reports P10 / P50 / P90 bands of the net liquidity and of the 12 month DSCR per month, and the probability of
 * running out of liquidity or of breaching a DSCR of 1.
 */
final class MonteCarloSimulator
{
    public const int MIN_ITERATIONS = 50;

    public const int MAX_ITERATIONS = 500;

    private int $state = 1;

    public function __construct(private readonly ThreeStatementEngine $engine) {}

    /**
     * @return array<string, mixed>
     */
    public function simulate(EngineInput $input, int $iterations = 250, int $seed = 20260101): array
    {
        $iterations = max(self::MIN_ITERATIONS, min(self::MAX_ITERATIONS, $iterations));
        $this->state = $seed === 0 ? 1 : $seed;
        $horizon = $input->horizonMonths;
        $cash = array_fill(0, $horizon, []);
        $dscr = array_fill(0, $horizon, []);
        $ending = [];
        $minDscr = [];
        $liquidityBreaches = 0;
        $dscrBreaches = 0;
        $window = min(12, $horizon);

        for ($run = 0; $run < $iterations; $run++) {
            $drivers = $input->drivers->shifted('volume_growth_pct', $this->triangular(-8.0, 0.0, 5.0))
                ->shifted('price_index_pct', $this->triangular(-3.0, 0.0, 2.0))
                ->shifted('cogs_inflation_pct', $this->normal(0.0, 2.5))
                ->shifted('dso', $this->normal(0.0, 5.0))
                ->shifted('dpo', $this->normal(0.0, 4.0))
                ->shifted('dio', $this->normal(0.0, 5.0))
                ->shifted('interest_shock_bps', $this->normal(0.0, 100.0))
                ->shifted('fx_delta_pct', $this->normal(0.0, 5.0));

            $months = $this->engine->project($input->withDrivers($drivers))['months'];
            $series = CovenantEvaluator::dscrSeries($months, $window);
            $breached = false;

            foreach ($months as $i => $month) {
                $cash[$i][] = $month['cashflow']['closing_cash'];

                if ($series[$i] !== null) {
                    $dscr[$i][] = $series[$i];
                }

                $breached = $breached || $month['debt']['liquidity'] < 0;
            }

            $values = array_filter($series, static fn (?float $v): bool => $v !== null);
            $worst = $values === [] ? null : min($values);
            $liquidityBreaches += $breached ? 1 : 0;
            $dscrBreaches += ($worst !== null && $worst < CovenantEvaluator::LEGAL_DSCR) ? 1 : 0;
            $ending[] = $months[$horizon - 1]['cashflow']['closing_cash'];

            if ($worst !== null) {
                $minDscr[] = $worst;
            }
        }

        $months = [];

        foreach ($cash as $i => $values) {
            $months[] = [
                'index' => $i + 1,
                'cash' => $this->bands($values),
                'dscr' => $dscr[$i] === [] ? null : $this->bands($dscr[$i]),
            ];
        }

        return [
            'iterations' => $iterations,
            'seed' => $seed,
            'months' => $months,
            'ending_cash' => $this->bands($ending),
            'min_dscr' => $minDscr === [] ? null : $this->bands($minDscr),
            'probability_liquidity_shortfall' => round($liquidityBreaches / $iterations, 4),
            'probability_dscr_below_one' => round($dscrBreaches / $iterations, 4),
        ];
    }

    /**
     * @param  list<float>  $values
     * @return array{p10: float, p50: float, p90: float}
     */
    private function bands(array $values): array
    {
        sort($values);

        return ['p10' => $this->percentile($values, 0.10), 'p50' => $this->percentile($values, 0.50), 'p90' => $this->percentile($values, 0.90)];
    }

    /**
     * @param  list<float>  $sorted
     */
    private function percentile(array $sorted, float $p): float
    {
        $count = count($sorted);
        $rank = $p * ($count - 1);
        $low = (int) floor($rank);
        $high = (int) ceil($rank);

        return round($sorted[$low] + ($sorted[$high] - $sorted[$low]) * ($rank - $low), 4);
    }

    /** Park-Miller minimal standard generator: portable and reproducible across PHP versions. */
    private function uniform(): float
    {
        $this->state = ($this->state * 48271) % 2147483647;

        return $this->state / 2147483647;
    }

    private function triangular(float $min, float $mode, float $max): float
    {
        $u = $this->uniform();
        $cut = ($mode - $min) / ($max - $min);

        return $u < $cut
            ? $min + sqrt($u * ($max - $min) * ($mode - $min))
            : $max - sqrt((1 - $u) * ($max - $min) * ($max - $mode));
    }

    /** Box-Muller transform. */
    private function normal(float $mean, float $deviation): float
    {
        $u1 = max(1e-12, $this->uniform());
        $u2 = $this->uniform();

        return $mean + $deviation * sqrt(-2 * log($u1)) * cos(2 * M_PI * $u2);
    }
}
