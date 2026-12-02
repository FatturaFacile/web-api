<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Domain\Services;

use Modules\StrategicFinancialPlanning\Domain\Data\OpeningBalance;
use Modules\StrategicFinancialPlanning\Domain\Enums\Jurisdiction;
use Modules\StrategicFinancialPlanning\Domain\Enums\ScenarioKind;

/**
 * The parametric drivers of a scenario: group, unit, bounds and slider step (labels live in the seeded dictionary under
 * `sfp.driver.<key>`), the defaults derived from the opening balance and the jurisdiction, the scenario presets and the
 * shocks of the tornado analysis.
 */
final class DriverCatalog
{
    /**
     * key => [group, unit, min, max, step, timeVarying]
     *
     * @var array<string, array{0: string, 1: string, 2: float, 3: float, 4: float, 5: bool}>
     */
    private const array DEFINITIONS = [
        'base_monthly_revenue' => ['revenue', 'amount', 0, 1_000_000_000, 1000, false],
        'volume_growth_pct' => ['revenue', 'pct', -50, 100, 0.5, true],
        'price_index_pct' => ['revenue', 'pct', -20, 30, 0.5, true],
        'gross_margin_pct' => ['costs', 'pct', 0, 95, 0.5, false],
        'cogs_inflation_pct' => ['costs', 'pct', -20, 60, 0.5, true],
        'opex_monthly' => ['costs', 'amount', 0, 1_000_000_000, 1000, false],
        'opex_inflation_pct' => ['costs', 'pct', -10, 40, 0.5, true],
        'base_monthly_personnel_cost' => ['hr', 'amount', 0, 1_000_000_000, 1000, false],
        'salary_inflation_pct' => ['hr', 'pct', 0, 20, 0.25, true],
        'employer_social_pct' => ['hr', 'pct', 0, 45, 0.1, false],
        'pension_lpp_pct' => ['hr', 'pct', 0, 25, 0.1, false],
        'tfr_rate_pct' => ['hr', 'pct', 0, 10, 0.01, false],
        'tfr_revaluation_pct' => ['hr', 'pct', 0, 10, 0.1, true],
        'dso' => ['working_capital', 'days', 0, 180, 1, true],
        'dpo' => ['working_capital', 'days', 0, 180, 1, true],
        'dio' => ['working_capital', 'days', 0, 180, 1, true],
        'vat_rate_pct' => ['working_capital', 'pct', 0, 30, 0.1, false],
        'vat_deductible_pct' => ['working_capital', 'pct', 0, 100, 1, false],
        'vat_quarterly' => ['working_capital', 'flag', 0, 1, 1, false],
        'ires_pct' => ['tax', 'pct', 0, 40, 0.1, false],
        'irap_pct' => ['tax', 'pct', 0, 10, 0.1, false],
        'ch_tax_pct' => ['tax', 'pct', 0, 40, 0.1, false],
        'nol_limit_pct' => ['tax', 'pct', 0, 100, 5, false],
        'euribor_pct' => ['macro', 'pct', -2, 15, 0.05, true],
        'saron_pct' => ['macro', 'pct', -2, 15, 0.05, true],
        'interest_shock_bps' => ['macro', 'bps', -500, 1000, 25, true],
        'overdraft_spread_bps' => ['macro', 'bps', 0, 1500, 25, false],
        'deposit_rate_pct' => ['macro', 'pct', -2, 10, 0.05, false],
        'fx_delta_pct' => ['macro', 'pct', -40, 40, 0.5, true],
        'foreign_revenue_share_pct' => ['macro', 'pct', 0, 100, 1, false],
        'foreign_cost_share_pct' => ['macro', 'pct', 0, 100, 1, false],
        'overdraft_limit' => ['liquidity', 'amount', 0, 1_000_000_000, 1000, false],
        'min_cash_buffer' => ['liquidity', 'amount', 0, 1_000_000_000, 1000, false],
        'dividend_payout_pct' => ['capital', 'pct', 0, 100, 1, false],
        'existing_debt_remaining_months' => ['capital', 'months', 1, 360, 1, false],
        'existing_debt_rate_pct' => ['capital', 'pct', 0, 20, 0.05, false],
        'existing_ppe_remaining_months' => ['capital', 'months', 1, 360, 1, false],
    ];

    /**
     * @return array<string, array{group: string, unit: string, min: float, max: float, step: float, time_varying: bool}>
     */
    public static function definitions(): array
    {
        $out = [];

        foreach (self::DEFINITIONS as $key => [$group, $unit, $min, $max, $step, $varying]) {
            $out[$key] = ['group' => $group, 'unit' => $unit, 'min' => (float) $min, 'max' => (float) $max, 'step' => (float) $step, 'time_varying' => $varying];
        }

        return $out;
    }

    /**
     * @return list<string>
     */
    public static function keys(): array
    {
        return array_keys(self::DEFINITIONS);
    }

    public static function isKnown(string $key): bool
    {
        return isset(self::DEFINITIONS[$key]);
    }

    /**
     * Defaults of the base case: steady run rate of the last twelve months, working capital days implied by the opening balance sheet.
     *
     * @return array<string, float>
     */
    public static function defaults(Jurisdiction $jurisdiction, OpeningBalance $opening): array
    {
        $italy = $jurisdiction === Jurisdiction::IT_OIC;
        $revenue = $opening->get('ltm_revenue') / 100.0 / 12.0;
        $cogs = $opening->get('ltm_cogs') / 100.0 / 12.0;
        $opex = $opening->get('ltm_opex') / 100.0 / 12.0;
        $personnel = $opening->get('ltm_personnel') / 100.0 / 12.0;
        $vat = $italy ? 22.0 : 8.1;
        $grossSales = $revenue * (1 + $vat / 100);
        $purchases = ($cogs + $opex) * (1 + $vat / 100);

        $days = static fn (int $balance, float $monthly): float => $monthly > 0 ? max(0.0, min(180.0, round($balance / 100.0 / $monthly * 30.0, 1))) : 30.0;
        $fixedCosts = $opex + $personnel;

        return [
            'base_monthly_revenue' => round($revenue, 2),
            'volume_growth_pct' => 2.0,
            'price_index_pct' => 1.5,
            'gross_margin_pct' => $revenue > 0 ? round(max(0.0, min(95.0, (1 - $cogs / $revenue) * 100)), 2) : 35.0,
            'cogs_inflation_pct' => 2.0,
            'opex_monthly' => round($opex, 2),
            'opex_inflation_pct' => 2.0,
            'base_monthly_personnel_cost' => round($personnel, 2),
            'salary_inflation_pct' => 2.0,
            'employer_social_pct' => $italy ? 30.0 : 6.4,
            'pension_lpp_pct' => $italy ? 0.0 : 8.0,
            'tfr_rate_pct' => $italy ? 6.91 : 0.0,
            'tfr_revaluation_pct' => $italy ? 2.5 : 0.0,
            'dso' => $days($opening->get('receivables'), $grossSales),
            'dpo' => $days($opening->get('payables'), $purchases),
            'dio' => $days($opening->get('inventory'), $cogs),
            'vat_rate_pct' => $vat,
            'vat_deductible_pct' => 100.0,
            'vat_quarterly' => $italy ? 0.0 : 1.0,
            'ires_pct' => 24.0,
            'irap_pct' => 3.9,
            'ch_tax_pct' => 14.6,
            'nol_limit_pct' => $italy ? 80.0 : 100.0,
            'euribor_pct' => 2.0,
            'saron_pct' => 0.5,
            'interest_shock_bps' => 0.0,
            'overdraft_spread_bps' => 350.0,
            'deposit_rate_pct' => 0.0,
            'fx_delta_pct' => 0.0,
            'foreign_revenue_share_pct' => 0.0,
            'foreign_cost_share_pct' => 0.0,
            'overdraft_limit' => round($opening->get('credit_line_limit') / 100.0, 2),
            'min_cash_buffer' => round($fixedCosts, 2),
            'dividend_payout_pct' => 0.0,
            'existing_debt_remaining_months' => 60.0,
            'existing_debt_rate_pct' => $italy ? 4.5 : 2.5,
            'existing_ppe_remaining_months' => 60.0,
        ];
    }

    /**
     * Deltas of the preset scenarios against the base case.
     *
     * @return array<string, float>
     */
    public static function presetDeltas(ScenarioKind $kind): array
    {
        return match ($kind) {
            ScenarioKind::OPTIMISTIC => ['volume_growth_pct' => 4.0, 'price_index_pct' => 1.0, 'cogs_inflation_pct' => -1.0, 'dso' => -5.0, 'dpo' => 5.0, 'dio' => -5.0, 'interest_shock_bps' => -50.0],
            ScenarioKind::STRESS => ['volume_growth_pct' => -12.0, 'price_index_pct' => -2.0, 'cogs_inflation_pct' => 6.0, 'dso' => 20.0, 'dpo' => -10.0, 'dio' => 10.0, 'interest_shock_bps' => 300.0, 'fx_delta_pct' => -8.0],
            default => [],
        };
    }

    /**
     * Shocks of the tornado analysis: driver => absolute shock applied up and down.
     *
     * @return array<string, float>
     */
    public static function sensitivityShocks(): array
    {
        return [
            'volume_growth_pct' => 5.0,
            'price_index_pct' => 3.0,
            'cogs_inflation_pct' => 5.0,
            'dso' => 10.0,
            'dpo' => 10.0,
            'dio' => 10.0,
            'interest_shock_bps' => 200.0,
            'fx_delta_pct' => 10.0,
        ];
    }
}
