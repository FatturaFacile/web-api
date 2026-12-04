<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Domain\Services;

use Modules\IntellectualProperty\Domain\Data\RoyaltyPeriod;
use Modules\IntellectualProperty\Domain\Data\RoyaltyResult;
use Modules\IntellectualProperty\Domain\Data\RoyaltyTerms;
use Modules\IntellectualProperty\Domain\Enums\GuaranteePeriod;
use Modules\IntellectualProperty\Domain\Enums\RoyaltyBasis;
use Modules\IntellectualProperty\Domain\Enums\TierMode;
use Modules\IntellectualProperty\Domain\Enums\WithholdingRegime;

/**
 * Royalty of one statement period: deductions to the net base, flat / tiered / per unit royalty with the exact per tier breakdown, advance recoupment,
 * minimum guarantee shortfall and the withholding tax (CDI CH-IT 5%, EU Interest and Royalties Directive 0%, custom rate).
 *
 * Tiers are evaluated on the cumulative quantity of the calendar year (revenue for the tiered basis, units for the per unit basis): the royalty of the
 * period is f(cumulative after) - f(cumulative before), so a statement that crosses a threshold is split exactly. PROGRESSIVE charges every slice at
 * its own rate, WHOLE_VOLUME charges the whole cumulative quantity at the rate of the bracket it reaches (retroactive volume discount).
 *
 * @phpstan-import-type Tier from RoyaltyTerms
 */
final class RoyaltyCalculator
{
    /**
     * @param  array<string, mixed>  $withholdingRates  configured rate per regime (config intellectual_property.withholding)
     */
    public function __construct(private readonly array $withholdingRates = []) {}

    public static function fromConfig(): self
    {
        return new self((array) config('intellectual_property.withholding'));
    }

    /**
     * Rate (percent) of a withholding regime; CUSTOM uses the rate of the agreement.
     */
    public function withholdingRate(WithholdingRegime $regime, float $customRate): float
    {
        return match ($regime) {
            WithholdingRegime::CUSTOM => round($customRate, 2),
            default => round((float) ($this->withholdingRates[$regime->value] ?? 0.0), 2),
        };
    }

    public function calculate(RoyaltyTerms $terms, RoyaltyPeriod $period): RoyaltyResult
    {
        $deductions = $this->deductions($terms, $period);
        $netBase = round(max(0.0, $period->grossSales - $deductions), 2);

        [$royalty, $breakdown] = $this->royalty($terms, $netBase, $period);

        $recouped = round(min(max($royalty, 0.0), max($terms->advanceBalance, 0.0)), 2);
        $afterRecoupment = round($royalty - $recouped, 2);

        [$target, $shortfall] = $this->guarantee($terms, $period, $royalty);

        $totalGross = round($afterRecoupment + $shortfall, 2);
        $rate = $this->withholdingRate($terms->withholdingRegime, $terms->withholdingRate);
        $withholding = round($totalGross * $rate / 100, 2);

        return new RoyaltyResult(
            grossSales: round($period->grossSales, 2),
            deductions: $deductions,
            netBase: $netBase,
            units: round($period->units, 4),
            tierBreakdown: $breakdown,
            calculatedRoyalty: $royalty,
            advanceRecouped: $recouped,
            netAfterRecoupment: $afterRecoupment,
            guaranteeTarget: $target,
            guaranteeShortfall: $shortfall,
            totalGross: $totalGross,
            withholdingRate: $rate,
            withholdingAmount: $withholding,
            netSettlement: round($totalGross - $withholding, 2),
        );
    }

    /**
     * Only the items the agreement lets the licensee deduct reduce the base.
     */
    private function deductions(RoyaltyTerms $terms, RoyaltyPeriod $period): float
    {
        $total = 0.0;
        $total += $terms->deductibles['returns'] ? $period->returns : 0.0;
        $total += $terms->deductibles['unconditional_discounts'] ? $period->unconditionalDiscounts : 0.0;
        $total += $terms->deductibles['freight'] ? $period->freight : 0.0;

        return round($total, 2);
    }

    /**
     * @return array{0: float, 1: list<array{tier: int, from: float, to: float|null, base: float, rate_percent: float|null, fixed_unit_amount: float|null, amount: float}>}
     */
    private function royalty(RoyaltyTerms $terms, float $netBase, RoyaltyPeriod $period): array
    {
        $perUnit = $terms->basis === RoyaltyBasis::FIXED_PER_UNIT;
        $tiers = $this->normalise($terms->tiers);

        if ($tiers === []) {
            return [0.0, []];
        }

        // NET_SALES_PERCENTAGE is a single flat rate: the first tier, whatever its limits.
        if ($terms->basis === RoyaltyBasis::NET_SALES_PERCENTAGE) {
            $rate = (float) ($tiers[0]['rate_percent'] ?? 0.0);
            $amount = round($netBase * $rate / 100, 2);

            return [$amount, [['tier' => 1, 'from' => 0.0, 'to' => null, 'base' => $netBase, 'rate_percent' => $rate, 'fixed_unit_amount' => null, 'amount' => $amount]]];
        }

        $before = $perUnit ? $period->cumulativeUnitsBefore : $period->cumulativeBaseBefore;
        $after = $before + ($perUnit ? $period->units : $netBase);

        $breakdown = $terms->tierMode === TierMode::WHOLE_VOLUME
            ? $this->wholeVolume($tiers, $before, $after, $perUnit)
            : $this->progressive($tiers, $before, $after, $perUnit);

        $total = round(array_sum(array_column($breakdown, 'amount')), 2);

        return [$total, $breakdown];
    }

    /**
     * @param  list<array{min: float, max: float|null, rate_percent: float|null, fixed_unit_amount: float|null}>  $tiers
     * @return list<array{tier: int, from: float, to: float|null, base: float, rate_percent: float|null, fixed_unit_amount: float|null, amount: float}>
     */
    private function progressive(array $tiers, float $before, float $after, bool $perUnit): array
    {
        $rows = [];

        foreach ($tiers as $index => $tier) {
            $upper = $tier['max'] ?? INF;
            $slice = max(0.0, min($after, $upper) - max($before, $tier['min']));

            if ($slice <= 0.0) {
                continue;
            }

            $rows[] = [
                'tier' => $index + 1,
                'from' => $tier['min'],
                'to' => $tier['max'],
                'base' => round($slice, 4),
                'rate_percent' => $tier['rate_percent'],
                'fixed_unit_amount' => $tier['fixed_unit_amount'],
                'amount' => round($slice * $this->unitRate($tier, $perUnit), 2),
            ];
        }

        return $rows;
    }

    /**
     * @param  list<array{min: float, max: float|null, rate_percent: float|null, fixed_unit_amount: float|null}>  $tiers
     * @return list<array{tier: int, from: float, to: float|null, base: float, rate_percent: float|null, fixed_unit_amount: float|null, amount: float}>
     */
    private function wholeVolume(array $tiers, float $before, float $after, bool $perUnit): array
    {
        $delta = round($this->wholeVolumeAmount($tiers, $after, $perUnit) - $this->wholeVolumeAmount($tiers, $before, $perUnit), 2);
        $reached = $this->bracketIndex($tiers, $after);
        $tier = $tiers[$reached];

        return [[
            'tier' => $reached + 1,
            'from' => $tier['min'],
            'to' => $tier['max'],
            'base' => round($after - $before, 4),
            'rate_percent' => $tier['rate_percent'],
            'fixed_unit_amount' => $tier['fixed_unit_amount'],
            'amount' => $delta,
        ]];
    }

    /**
     * @param  list<array{min: float, max: float|null, rate_percent: float|null, fixed_unit_amount: float|null}>  $tiers
     */
    private function wholeVolumeAmount(array $tiers, float $quantity, bool $perUnit): float
    {
        return $quantity <= 0.0 ? 0.0 : $quantity * $this->unitRate($tiers[$this->bracketIndex($tiers, $quantity)], $perUnit);
    }

    /**
     * @param  list<array{min: float, max: float|null, rate_percent: float|null, fixed_unit_amount: float|null}>  $tiers
     */
    private function bracketIndex(array $tiers, float $quantity): int
    {
        $found = 0;

        foreach ($tiers as $index => $tier) {
            if ($quantity > $tier['min'] || $index === 0) {
                $found = $index;
            }
        }

        return $found;
    }

    /**
     * @param  array{min: float, max: float|null, rate_percent: float|null, fixed_unit_amount: float|null}  $tier
     */
    private function unitRate(array $tier, bool $perUnit): float
    {
        return $perUnit ? (float) ($tier['fixed_unit_amount'] ?? 0.0) : (float) ($tier['rate_percent'] ?? 0.0) / 100;
    }

    /**
     * Minimum guarantee: a QUARTERLY guarantee is the amount per quarter (prorated to the statement length: 6 months = two quarters, 1 month = a third) and is checked on every statement; an ANNUAL
     * guarantee is checked once, on the statement that closes the guarantee year, against the royalties earned since the start of the year.
     *
     * @return array{0: float, 1: float}
     */
    private function guarantee(RoyaltyTerms $terms, RoyaltyPeriod $period, float $earned): array
    {
        if ($terms->minimumGuarantee <= 0.0 || $terms->guaranteePeriod === null) {
            return [0.0, 0.0];
        }

        if ($terms->guaranteePeriod === GuaranteePeriod::QUARTERLY) {
            $target = round($terms->minimumGuarantee * (max(1, $period->months) / 3), 2);

            return [$target, round(max(0.0, $target - $earned), 2)];
        }

        $target = round($terms->minimumGuarantee, 2);

        if (! $period->guaranteeSettlementPeriod) {
            return [$target, 0.0];
        }

        return [$target, round(max(0.0, $target - ($period->cumulativeEarnedBefore + $earned)), 2)];
    }

    /**
     * Sorted tiers with explicit types.
     *
     * @param  array<array<string, mixed>>  $tiers
     * @return list<array{min: float, max: float|null, rate_percent: float|null, fixed_unit_amount: float|null}>
     */
    private function normalise(array $tiers): array
    {
        $rows = array_map(static fn (array $tier): array => [
            'min' => (float) ($tier['min'] ?? 0),
            'max' => isset($tier['max']) ? (float) $tier['max'] : null,
            'rate_percent' => isset($tier['rate_percent']) ? (float) $tier['rate_percent'] : null,
            'fixed_unit_amount' => isset($tier['fixed_unit_amount']) ? (float) $tier['fixed_unit_amount'] : null,
        ], array_values($tiers));

        usort($rows, static fn (array $a, array $b): int => $a['min'] <=> $b['min']);

        return $rows;
    }
}
