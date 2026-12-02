<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\Services;

use Modules\Treasury\Currency\Domain\Support\Dec;

/**
 * Sensitivity of the result to a move of foreign currencies against the reporting currency. A shock of +5 for EUR means EUR appreciates by 5%
 * against the reporting currency. Per currency: the P&L of the open exposure without hedges and with them, and the effect on the gross margin of
 * the last twelve months (its foreign-currency component, reduced by the hedge ratio).
 */
final class SensitivityCalculator
{
    /**
     * @param  array<string, array{net_exposure: string, forward_position: string, to_reporting_rate: string, operating_margin: string, hedge_ratio: string|null}>  $positions
     * @param  array<string, string>  $shocks  percent per currency
     * @return array{currencies: array<string, array<string, string|null>>, totals: array<string, string|null>}
     */
    public function simulate(array $positions, array $shocks, string $grossMarginBase): array
    {
        $rows = [];
        $totals = ['unhedged_pnl' => '0.00', 'hedged_pnl' => '0.00', 'hedge_effect' => '0.00', 'margin_impact_unhedged' => '0.00', 'margin_impact_hedged' => '0.00'];

        foreach ($positions as $currency => $position) {
            $shock = Dec::div($shocks[$currency] ?? '0', '100');
            $rate = $position['to_reporting_rate'];
            $unhedged = Dec::mul(Dec::mul($position['net_exposure'], $rate), $shock);
            $hedged = Dec::mul(Dec::mul(Dec::add($position['net_exposure'], $position['forward_position']), $rate), $shock);
            $marginUnhedged = Dec::mul(Dec::mul($position['operating_margin'], $rate), $shock);
            $coverage = $position['hedge_ratio'] === null ? '0' : $position['hedge_ratio'];
            $coverage = Dec::cmp($coverage, '0') < 0 ? '0' : (Dec::cmp($coverage, '100') > 0 ? '100' : $coverage);
            $marginHedged = Dec::mul($marginUnhedged, Dec::sub('1', Dec::div($coverage, '100')));

            $rows[$currency] = [
                'shock_percent' => Dec::round(Dec::mul($shock, '100'), 2),
                'unhedged_pnl' => Dec::money($unhedged),
                'hedged_pnl' => Dec::money($hedged),
                'hedge_effect' => Dec::money(Dec::sub($hedged, $unhedged)),
                'margin_impact_unhedged' => Dec::money($marginUnhedged),
                'margin_impact_hedged' => Dec::money($marginHedged),
            ];

            foreach (array_keys($totals) as $field) {
                $totals[$field] = Dec::money(Dec::add($totals[$field], $rows[$currency][$field]));
            }
        }

        $totals['gross_margin_base'] = Dec::money($grossMarginBase);
        $totals['margin_percent_unhedged'] = Dec::isZero($grossMarginBase) ? null : Dec::round(Dec::mul(Dec::div($totals['margin_impact_unhedged'], $grossMarginBase), '100'), 2);
        $totals['margin_percent_hedged'] = Dec::isZero($grossMarginBase) ? null : Dec::round(Dec::mul(Dec::div($totals['margin_impact_hedged'], $grossMarginBase), '100'), 2);
        $totals['variance_hedged_vs_unhedged'] = Dec::money(Dec::sub($totals['margin_impact_hedged'], $totals['margin_impact_unhedged']));

        return ['currencies' => $rows, 'totals' => $totals];
    }
}
