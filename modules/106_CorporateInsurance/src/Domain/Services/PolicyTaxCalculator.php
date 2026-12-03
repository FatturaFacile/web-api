<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Domain\Services;

/**
 * Taxes of an insurance premium. A premium is VAT exempt (IT art. 10 n. 2 D.P.R. 633/72, CH art. 21 para. 2 no. 18 LTVA) and carries instead the
 * Italian insurance tax (imposta sulle assicurazioni) or the Swiss federal stamp duty, a percent of the net premium. Both are a cost of the company:
 * there is no input VAT to recover. Amounts are decimal strings with 2 decimals (half-up rounding).
 */
final class PolicyTaxCalculator
{
    /**
     * @param  array<string, array<string, float|int|string>>  $presets  rate presets by jurisdiction and category (config corporate_insurance.tax_rates)
     */
    public function __construct(private readonly array $presets) {}

    /**
     * The preset rate of the jurisdiction and category, 0 when there is none.
     */
    public function presetRate(string $jurisdiction, string $category): string
    {
        return number_format((float) ($this->presets[$jurisdiction][$category] ?? 0), 3, '.', '');
    }

    /**
     * @param  string|null  $rate  percent override of the policy; the preset applies when null
     * @return array{net_premium: string, tax_rate: string, tax_amount: string, gross_premium: string}
     */
    public function breakdown(string $netPremium, string $jurisdiction, string $category, ?string $rate = null): array
    {
        $net = $this->round($netPremium);
        $percent = $rate ?? $this->presetRate($jurisdiction, $category);
        $tax = $this->round(bcdiv(bcmul($net, $percent, 6), '100', 6));

        return [
            'net_premium' => $net,
            'tax_rate' => number_format((float) $percent, 3, '.', ''),
            'tax_amount' => $tax,
            'gross_premium' => bcadd($net, $tax, 2),
        ];
    }

    public function round(string $value): string
    {
        return Money::round($value);
    }
}
