<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Domain\Services;

/**
 * OIC 16 indirect method for a grant on a fixed asset: the grant is booked as deferred income (risconto passivo pluriennale) and released to the profit and
 * loss account every year in the same proportion as the depreciation of the asset (revenue of the year = grant x depreciation of the year / depreciable
 * amount). The released amount is capped by the remaining balance and the last year closes the balance to zero.
 */
final class Oic16Calculator
{
    /**
     * @param  array<int, float>  $depreciationByYear  depreciation of the asset by fiscal year
     * @return list<array{fiscal_year: int, asset_depreciation_rate_pct: float, asset_depreciation_amount: float, grant_revenue_recognized_amount: float, remaining_deferred_income_balance: float}>
     */
    public function schedule(float $grantAmount, float $depreciableAmount, array $depreciationByYear): array
    {
        ksort($depreciationByYear);

        $rows = [];
        $balance = round($grantAmount, 2);
        $cumulativeDepreciation = 0.0;
        $lastYear = array_key_last($depreciationByYear);

        foreach ($depreciationByYear as $year => $depreciation) {
            $cumulativeDepreciation += $depreciation;
            $revenue = $depreciableAmount > 0 ? round($grantAmount * $depreciation / $depreciableAmount, 2) : 0.0;
            $revenue = min($revenue, $balance);

            // The depreciation plan is complete: the rounding residue goes to the last year.
            if ($year === $lastYear && $depreciableAmount > 0 && round($cumulativeDepreciation, 2) >= round($depreciableAmount, 2)) {
                $revenue = $balance;
            }

            $balance = round($balance - $revenue, 2);
            $rows[] = [
                'fiscal_year' => (int) $year,
                'asset_depreciation_rate_pct' => $depreciableAmount > 0 ? round($depreciation / $depreciableAmount * 100, 4) : 0.0,
                'asset_depreciation_amount' => round($depreciation, 2),
                'grant_revenue_recognized_amount' => round($revenue, 2),
                'remaining_deferred_income_balance' => $balance,
            ];
        }

        return $rows;
    }
}
