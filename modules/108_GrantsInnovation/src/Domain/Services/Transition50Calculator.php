<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Domain\Services;

use Modules\GrantsInnovation\Domain\Enums\EnergyTier;
use Modules\GrantsInnovation\Domain\Enums\PvTier;

/**
 * Transizione 5.0 tax credit (Art. 38 D.L. 19/2024). The eligible investment is split in three brackets and every bracket has its own rate per energy
 * reduction class:
 *
 *   bracket                 class I   class II   class III
 *   up to 2.5 million         35 %      40 %       45 %
 *   2.5 - 10 million          15 %      20 %       25 %
 *   10 - 50 million            5 %      10 %       15 %
 *
 * Class I: reduction of the facility from 3 % up to 6 % or of the process from 5 % up to 10 %; class II: more than 6 % / 10 % (up to 10 % / 15 %);
 * class III: more than 10 % / 15 %. The class is the highest of the two measures. Below class I the investment gets no credit. The cost of photovoltaic
 * modules made in the EU and listed in the ENEA registry is enhanced to 130 / 140 / 150 percent: the difference is added to the eligible basis.
 */
final class Transition50Calculator
{
    /** @var list<array{0: int, 1: array{0: string, 1: string, 2: string}}> upper limit of the bracket and the rates (percent) of the classes I, II, III */
    public const array BRACKETS = [
        [2_500_000, ['35', '40', '45']],
        [10_000_000, ['15', '20', '25']],
        [50_000_000, ['5', '10', '15']],
    ];

    public function classify(?float $facilityPct, ?float $processPct): EnergyTier
    {
        $facility = match (true) {
            $facilityPct === null || $facilityPct < 3.0 => EnergyTier::None,
            $facilityPct <= 6.0 => EnergyTier::Tier1,
            $facilityPct <= 10.0 => EnergyTier::Tier2,
            default => EnergyTier::Tier3,
        };
        $process = match (true) {
            $processPct === null || $processPct < 5.0 => EnergyTier::None,
            $processPct <= 10.0 => EnergyTier::Tier1,
            $processPct <= 15.0 => EnergyTier::Tier2,
            default => EnergyTier::Tier3,
        };

        return $facility->rank() >= $process->rank() ? $facility : $process;
    }

    /**
     * @return array{tier: EnergyTier, pv_bonus_amount: float, eligible_basis: float, credit_amount: float, credit_rate_pct: float, brackets: list<array{upper_limit: int, amount: float, rate_pct: float, credit: float}>}
     */
    public function calculate(float $investment, float $pvInvestment, PvTier $pvTier, EnergyTier $tier): array
    {
        $investment = max(0.0, $investment);
        $pvInvestment = min($investment, max(0.0, $pvInvestment));
        $pvBonus = round($pvInvestment * ((float) $pvTier->multiplier() - 1.0), 2);
        $basis = round($investment + $pvBonus, 2);

        $brackets = [];
        $credit = 0.0;
        $lower = 0;

        foreach (self::BRACKETS as [$upper, $rates]) {
            $portion = max(0.0, min($basis, (float) $upper) - $lower);
            $rate = $tier === EnergyTier::None ? 0.0 : (float) $rates[$tier->rank() - 1];
            $bracketCredit = round($portion * $rate / 100, 2);
            $brackets[] = ['upper_limit' => $upper, 'amount' => round($portion, 2), 'rate_pct' => $rate, 'credit' => $bracketCredit];
            $credit += $bracketCredit;
            $lower = $upper;
        }

        $credit = round($credit, 2);

        return [
            'tier' => $tier,
            'pv_bonus_amount' => $pvBonus,
            'eligible_basis' => $basis,
            'credit_amount' => $credit,
            'credit_rate_pct' => $basis > 0 ? round($credit / $basis * 100, 4) : 0.0,
            'brackets' => $brackets,
        ];
    }
}
