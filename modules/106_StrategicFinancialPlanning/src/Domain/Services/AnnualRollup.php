<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Domain\Services;

/**
 * Annual view of the monthly statements: plan years of twelve months. Flows are summed, balances are those of the last month.
 */
final class AnnualRollup
{
    /** Debt lines that are balances, not flows. */
    private const array DEBT_BALANCES = ['net_financial_position', 'liquidity', 'credit_limit', 'min_cash_buffer'];

    /**
     * @param  list<array<string, mixed>>  $months
     * @return list<array<string, mixed>>
     */
    public function rollup(array $months): array
    {
        $years = [];

        foreach (array_chunk($months, 12) as $index => $chunk) {
            $first = $chunk[0];
            $last = $chunk[count($chunk) - 1];

            $income = [];

            foreach (array_keys($first['income']) as $line) {
                $income[$line] = round(array_sum(array_column(array_column($chunk, 'income'), $line)), 2);
            }

            $cashflow = [];

            foreach (array_keys($first['cashflow']) as $line) {
                $cashflow[$line] = match (true) {
                    $line === 'opening_cash' => $first['cashflow']['opening_cash'],
                    $line === 'closing_cash' => $last['cashflow']['closing_cash'],
                    default => round(array_sum(array_column(array_column($chunk, 'cashflow'), $line)), 2),
                };
            }

            $debt = [];

            foreach (array_keys($first['debt']) as $line) {
                $debt[$line] = in_array($line, self::DEBT_BALANCES, true)
                    ? $last['debt'][$line]
                    : round(array_sum(array_column(array_column($chunk, 'debt'), $line)), 2);
            }

            $years[] = [
                'index' => $index + 1,
                'label' => substr((string) $last['period'], 0, 4),
                'from' => $first['period'],
                'to' => $last['period'],
                'months' => count($chunk),
                'income' => $income,
                'balance' => $last['balance'],
                'cashflow' => $cashflow,
                'debt' => $debt,
            ];
        }

        return $years;
    }
}
