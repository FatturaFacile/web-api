<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Domain\Services;

/**
 * Year-end premium adjustment (regolazione del premio): the final premium is the declared variable base times the rate per mille, never below the
 * minimum guaranteed premium; the adjustment is the final premium minus the provisional premium paid. A policy may price a part of the base at its own
 * rate (the USA / Canada revenue, a risk class), so the premium is the sum of its components. The tax (Italian insurance tax, Swiss stamp duty) is
 * charged on the adjustment itself, negative when the insurer owes a credit.
 */
final class PremiumAdjustmentCalculator
{
    public function __construct(private readonly PolicyTaxCalculator $taxes) {}

    /**
     * @param  array<string, string>  $bases  declared base by component key (zone, risk class, 'TOTAL')
     * @param  array<string, string>  $rates  rate per mille by component key; the default rate applies to the keys without one
     * @return array{components: list<array{key: string, base: string, rate_per_mille: string, premium: string}>, declared_base: string, computed_premium: string, minimum_applied: bool, final_premium: string, adjustment_delta: string, tax_rate: string, tax_amount: string, gross_delta: string, direction: string}
     */
    public function calculate(array $bases, string $defaultRate, array $rates, string $minimumPremium, string $provisionalPaid, string $jurisdiction, string $category, ?string $taxRate): array
    {
        $components = [];
        $declared = '0';
        $computed = '0';

        foreach ($bases as $key => $base) {
            $base = Money::round($base);
            $rate = $rates[$key] ?? $defaultRate;
            $premium = Money::round(bcdiv(bcmul($base, $rate, 8), '1000', 8));
            $components[] = ['key' => $key, 'base' => $base, 'rate_per_mille' => number_format((float) $rate, 4, '.', ''), 'premium' => $premium];
            $declared = bcadd($declared, $base, 2);
            $computed = bcadd($computed, $premium, 2);
        }

        $minimum = Money::round($minimumPremium);
        $minimumApplied = bccomp($computed, $minimum, 2) < 0;
        $final = $minimumApplied ? $minimum : $computed;
        $delta = bcsub($final, Money::round($provisionalPaid), 2);
        $tax = $this->taxes->breakdown($delta, $jurisdiction, $category, $taxRate);

        return [
            'components' => $components,
            'declared_base' => $declared,
            'computed_premium' => $computed,
            'minimum_applied' => $minimumApplied,
            'final_premium' => $final,
            'adjustment_delta' => $delta,
            'tax_rate' => $tax['tax_rate'],
            'tax_amount' => $tax['tax_amount'],
            'gross_delta' => $tax['gross_premium'],
            'direction' => bccomp($delta, '0', 2) < 0 ? 'credit' : 'payable',
        ];
    }
}
