<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Domain\Services;

use Modules\StrategicFinancialPlanning\Domain\Data\EngineInput;

/**
 * Tornado analysis: every driver is shocked down and up on its own and the ending cash, the minimum 12 month DSCR and the
 * cumulated EBITDA are compared with the unshocked scenario. The drivers are ranked by the swing of the ending cash.
 */
final class SensitivityAnalyzer
{
    public function __construct(private readonly ThreeStatementEngine $engine) {}

    /**
     * @param  array<string, float>|null  $shocks  driver => absolute shock (defaults to the catalog shocks)
     * @return array{baseline: array<string, float|null>, drivers: list<array<string, mixed>>}
     */
    public function analyze(EngineInput $input, ?array $shocks = null): array
    {
        $baseline = $this->measure($input);
        $rows = [];

        foreach ($shocks ?? DriverCatalog::sensitivityShocks() as $driver => $shock) {
            $low = $this->measure($input->withDrivers($input->drivers->shifted($driver, -$shock)));
            $high = $this->measure($input->withDrivers($input->drivers->shifted($driver, $shock)));

            $rows[] = [
                'driver' => $driver,
                'shock' => $shock,
                'low' => $low,
                'high' => $high,
                'delta_low' => $this->delta($low, $baseline),
                'delta_high' => $this->delta($high, $baseline),
                'swing_ending_cash' => round(abs($high['ending_cash'] - $low['ending_cash']), 2),
            ];
        }

        usort($rows, static fn (array $a, array $b): int => $b['swing_ending_cash'] <=> $a['swing_ending_cash']);

        return ['baseline' => $baseline, 'drivers' => $rows];
    }

    /**
     * @return array{ending_cash: float, min_dscr_12m: float|null, total_ebitda: float}
     */
    private function measure(EngineInput $input): array
    {
        $months = $this->engine->project($input)['months'];
        $dscr = array_filter(CovenantEvaluator::dscrSeries($months, min(12, count($months))), static fn (?float $v): bool => $v !== null);

        return [
            'ending_cash' => $months[count($months) - 1]['cashflow']['closing_cash'],
            'min_dscr_12m' => $dscr === [] ? null : min($dscr),
            'total_ebitda' => round(array_sum(array_column(array_column($months, 'income'), 'ebitda')), 2),
        ];
    }

    /**
     * @param  array<string, float|null>  $shocked
     * @param  array<string, float|null>  $baseline
     * @return array<string, float|null>
     */
    private function delta(array $shocked, array $baseline): array
    {
        $out = [];

        foreach ($shocked as $key => $value) {
            $out[$key] = $value === null || $baseline[$key] === null ? null : round($value - $baseline[$key], 4);
        }

        return $out;
    }
}
