<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Domain\Services;

/**
 * Headline figures of a projected scenario: the KPIs of the scenario comparison, the tornado and the Monte Carlo analyses.
 */
final class ScenarioMetrics
{
    /**
     * @param  list<array<string, mixed>>  $months
     * @param  array<string, list<float|null>>  $series  covenant series (dscr_6m, dscr_12m, ...)
     * @return array<string, float|int|null>
     */
    public static function summarize(array $months, array $series): array
    {
        $closing = array_column(array_column($months, 'cashflow'), 'closing_cash');
        $liquidity = array_column(array_column($months, 'debt'), 'liquidity');
        $overdrafts = array_column(array_column($months, 'balance'), 'overdraft');
        $revenue = array_sum(array_column(array_column($months, 'income'), 'revenue'));
        $ebitda = array_sum(array_column(array_column($months, 'income'), 'ebitda'));
        $last = $months[count($months) - 1];

        $firstNegative = null;

        foreach ($closing as $i => $value) {
            if ($value < 0) {
                $firstNegative = $i + 1;
                break;
            }
        }

        $minOf = static function (array $values): ?float {
            $values = array_filter($values, static fn (?float $v): bool => $v !== null);

            return $values === [] ? null : min($values);
        };

        $pfnEbitda = array_filter($series['pfn_ebitda'] ?? [], static fn (?float $v): bool => $v !== null);

        return [
            'ending_cash' => round($last['cashflow']['closing_cash'], 2),
            'min_cash' => round(min($closing), 2),
            'min_liquidity' => round(min($liquidity), 2),
            'peak_overdraft' => round(max($overdrafts), 2),
            'months_in_overdraft' => count(array_filter($overdrafts, static fn (float $v): bool => $v > 0.005)),
            'first_negative_cash_month' => $firstNegative,
            'total_revenue' => round($revenue, 2),
            'total_ebitda' => round($ebitda, 2),
            'ebitda_margin_pct' => $revenue > 0 ? round($ebitda / $revenue * 100, 2) : null,
            'total_net_income' => round(array_sum(array_column(array_column($months, 'income'), 'net_income')), 2),
            'total_capex' => round(-array_sum(array_column(array_column($months, 'cashflow'), 'capex')), 2),
            'total_debt_service' => round(array_sum(array_column(array_column($months, 'debt'), 'debt_service')), 2),
            'ending_equity' => round($last['balance']['total_equity'], 2),
            'ending_net_financial_position' => round($last['debt']['net_financial_position'], 2),
            'min_dscr_6m' => $minOf($series['dscr_6m'] ?? []),
            'min_dscr_12m' => $minOf($series['dscr_12m'] ?? []),
            'max_pfn_ebitda' => $pfnEbitda === [] ? null : max($pfnEbitda),
        ];
    }
}
