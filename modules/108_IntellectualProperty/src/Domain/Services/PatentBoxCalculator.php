<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Domain\Services;

/**
 * Patent Box mathematics: the OECD BEPS Action 5 nexus ratio, the Swiss cantonal Patent Box (Art. 24a-24b LAID) with the Art. 25a LAID R&D super
 * deduction simulation, and the Italian D.L. 146/2021 super deduction with the 8-year recapture of the costs incurred before the right is granted.
 * Pure: costs, incomes and years are passed in.
 *
 * Nexus ratio = min(1, (a + b) x 1.30 / (a + b + c + d)) with a = internal R&D, b = outsourced R&D to unrelated parties, c = outsourced R&D to related
 * parties, d = acquisition of the IP.
 */
final class PatentBoxCalculator
{
    /**
     * @param  array<string, mixed>  $config  the `patent_box` configuration
     */
    public function __construct(private readonly array $config) {}

    public static function fromConfig(): self
    {
        return new self((array) config('intellectual_property.patent_box'));
    }

    /**
     * Without any cost there is no nexus. The uplift never lifts the ratio above 1.
     */
    public function nexusRatio(float $internal, float $unrelatedOutsourced, float $relatedOutsourced, float $acquisition): float
    {
        $qualifying = max(0.0, $internal) + max(0.0, $unrelatedOutsourced);
        $total = $qualifying + max(0.0, $relatedOutsourced) + max(0.0, $acquisition);

        if ($total <= 0.0) {
            return 0.0;
        }

        return round(min(1.0, $qualifying * (float) $this->config['nexus_uplift'] / $total), 4);
    }

    /**
     * Swiss cantonal Patent Box: the nexus share of the net IP profit is relieved by the cantonal percentage (capped at 90%).
     *
     * @return array{nexus_qualifying_profit: float, relief_pct: float, tax_exempt_ip_income: float, estimated_tax_saving: float, rd_super_deduction_total: float, rd_super_deduction_extra: float}
     */
    public function swiss(float $netIpProfit, float $nexusRatio, ?float $reliefPct, float $qualifyingRdCosts): array
    {
        $ch = (array) $this->config['ch'];
        $relief = min((float) $ch['max_relief_pct'], max(0.0, $reliefPct ?? (float) $ch['default_relief_pct']));
        $qualifyingProfit = max(0.0, $netIpProfit) * $nexusRatio;
        $exempt = round($qualifyingProfit * $relief / 100, 2);
        $rate = (float) $ch['rd_super_deduction_rate'];
        $rdBase = max(0.0, $qualifyingRdCosts);

        return [
            'nexus_qualifying_profit' => round($qualifyingProfit, 2),
            'relief_pct' => round($relief, 2),
            'tax_exempt_ip_income' => $exempt,
            'estimated_tax_saving' => round($exempt * (float) $this->config['ch_tax_rate_pct'] / 100, 2),
            'rd_super_deduction_total' => round($rdBase * $rate, 2),
            'rd_super_deduction_extra' => round($rdBase * ($rate - 1), 2),
        ];
    }

    /**
     * Italian super deduction with the 8-year recapture, stateless: the qualifying costs of every year of the window are passed in and the status of each
     * year is derived again. A year is ACCUMULATING while the right is not granted and not older than the recapture window, UNLOCKED in the fiscal year of
     * the grant (costs of the years before the grant are unlocked then, costs of the grant year and later in their own year) and EXPIRED when the grant
     * comes later than the window allows.
     *
     * @param  array<int, float>  $costsByYear  fiscal year => qualifying costs (a + b)
     * @return array{tracking: list<array{fiscal_year: int, qualifying_costs: float, status: string, unlock_year: int|null}>, unlocked_costs: float, super_deduction_amount: float, accumulating_costs: float, expired_costs: float, estimated_tax_saving: float}
     */
    public function italian(array $costsByYear, int $fiscalYear, ?int $grantYear): array
    {
        $it = (array) $this->config['it'];
        $window = (int) $it['recapture_years'];
        $tracking = [];
        $unlocked = 0.0;
        $accumulating = 0.0;
        $expired = 0.0;

        ksort($costsByYear);

        foreach ($costsByYear as $year => $costs) {
            if ($year > $fiscalYear || $year < $fiscalYear - $window || $costs <= 0.0) {
                continue;
            }

            $status = 'ACCUMULATING';
            $unlockYear = null;

            if ($grantYear !== null && $grantYear <= $fiscalYear) {
                if ($year >= $grantYear) {
                    $status = 'UNLOCKED';
                    $unlockYear = $year;
                } elseif ($grantYear - $year <= $window) {
                    $status = 'UNLOCKED';
                    $unlockYear = $grantYear;
                } else {
                    $status = 'EXPIRED';
                }
            } elseif ($fiscalYear - $year >= $window) {
                $status = 'EXPIRED';
            }

            $tracking[] = ['fiscal_year' => $year, 'qualifying_costs' => round($costs, 2), 'status' => $status, 'unlock_year' => $unlockYear];

            match (true) {
                $status === 'UNLOCKED' && $unlockYear === $fiscalYear => $unlocked += $costs,
                $status === 'ACCUMULATING' => $accumulating += $costs,
                $status === 'EXPIRED' => $expired += $costs,
                default => null,
            };
        }

        $amount = round($unlocked * (float) $it['super_deduction_rate'], 2);

        return [
            'tracking' => $tracking,
            'unlocked_costs' => round($unlocked, 2),
            'super_deduction_amount' => $amount,
            'accumulating_costs' => round($accumulating, 2),
            'expired_costs' => round($expired, 2),
            'estimated_tax_saving' => round($amount * ((float) $it['ires_rate_pct'] + (float) $it['irap_rate_pct']) / 100, 2),
        ];
    }
}
