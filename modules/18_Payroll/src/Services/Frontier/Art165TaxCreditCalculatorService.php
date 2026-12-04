<?php

declare(strict_types=1);

namespace Modules\Payroll\Services\Frontier;

use Modules\Payroll\Calculation\Dec;

/**
 * Italian side of the new regime: IRPEF on the cross-border income after the statutory franchigia and the deductible Swiss
 * social contributions, and the foreign tax credit of art. 165 TUIR for the Swiss tax paid. Law 83/2023 lifts the
 * proportional reduction of par. 10, so the credit is limited only by the IRPEF due on the income. Amounts in euro are
 * decimal strings; the figures in CHF are converted with the average rate of the year.
 */
final class Art165TaxCreditCalculatorService
{
    /**
     * @return array<string, mixed>
     */
    public function calculate(
        FrontierRegime $regime,
        string $grossChf,
        string $socialChf,
        string $swissTaxPaidChf,
        string $rate,
        FrontierRules $rules,
        string $otherIncomeEur = '0',
        string $italianTaxCreditsEur = '0',
        string $theoreticalTax100Chf = '0',
    ): array {
        $grossEur = Dec::round(Dec::mul($grossChf, $rate));
        $socialEur = Dec::round(Dec::mul($socialChf, $rate));
        $paidEur = Dec::round(Dec::mul($swissTaxPaidChf, $rate));
        $applicable = $regime === FrontierRegime::New;
        $warnings = $applicable ? [] : ['regime_not_applicable'];

        $taxable = $applicable ? Dec::max('0', Dec::sub(Dec::sub($grossEur, $socialEur), $rules->franchigiaEur)) : '0';
        $base = Dec::add($taxable, $otherIncomeEur);
        $bracketRows = $this->brackets($base, $rules->irpefBrackets);
        $irpef = Dec::round(Dec::sum(array_map(static fn (array $row): string => $row['amount_eur'], $bracketRows)));
        $irpef = Dec::max('0', Dec::sub($irpef, $italianTaxCreditsEur));
        $attributable = Dec::isPositive($base) ? Dec::round(Dec::div(Dec::mul($irpef, $taxable), $base)) : '0';
        $credit = $applicable ? Dec::min($paidEur, $attributable) : '0';
        $residual = Dec::max('0', Dec::sub($irpef, $credit));
        $excess = $applicable ? Dec::sub($paidEur, $credit) : '0';

        return [
            'regime' => $regime->value,
            'applicable' => $applicable,
            'exchange_rate' => $rate,
            'income' => [
                'gross_chf' => Dec::round($grossChf),
                'gross_eur' => $grossEur,
                'social_chf' => Dec::round($socialChf),
                'social_eur' => $socialEur,
            ],
            'franchigia_eur' => $applicable ? Dec::round($rules->franchigiaEur) : '0.00',
            'taxable_base_eur' => Dec::round($taxable),
            'swiss_tax' => [
                'theoretical_100_chf' => Dec::round($theoreticalTax100Chf),
                'share_percent' => Dec::trimmed($rules->swissSharePercent),
                'paid_chf' => Dec::round($swissTaxPaidChf),
                'paid_eur' => $paidEur,
            ],
            'irpef' => [
                'gross_due_eur' => Dec::round($irpef),
                'attributable_eur' => $attributable,
                'brackets' => $bracketRows,
            ],
            'credit_art165_eur' => Dec::round($credit),
            'residual_irpef_eur' => Dec::round($residual),
            'excess_credit_eur' => Dec::round($excess),
            'warnings' => $warnings,
        ];
    }

    /**
     * @param  list<array{upto: string|null, rate: string}>  $brackets
     * @return list<array{from: string, to: string|null, rate_percent: string, amount_eur: string}>
     */
    private function brackets(string $base, array $brackets): array
    {
        $rows = [];
        $from = '0';

        foreach ($brackets as $bracket) {
            $upto = $bracket['upto'];
            $top = $upto === null ? $base : Dec::min($base, $upto);
            $slice = Dec::max('0', Dec::sub($top, $from));
            $rows[] = [
                'from' => Dec::round($from),
                'to' => $upto === null ? null : Dec::round($upto),
                'rate_percent' => Dec::trimmed($bracket['rate']),
                'amount_eur' => Dec::round(Dec::div(Dec::mul($slice, $bracket['rate']), '100')),
            ];

            if ($upto === null) {
                break;
            }

            $from = $upto;
        }

        return $rows;
    }
}
