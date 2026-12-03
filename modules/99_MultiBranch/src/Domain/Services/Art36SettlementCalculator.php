<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Domain\Services;

/**
 * Periodic VAT settlement of the separate activities of Art. 36 DPR 633/72. Every activity is settled on its own registers: the VAT on sales is due, the VAT on
 * purchases is deducted at the pro-rata percentage of the activity (mixed exempt / taxable activities), then the credit carried from the previous period is
 * applied. The balances are summed into a single payment (F24) and into the LIPE summary (Quadro VP). Amounts are computed in cents to avoid float drift.
 */
final class Art36SettlementCalculator
{
    /** Below this amount (euro) a periodic debit is not paid and is carried to the next period (Art. 1 DPR 100/1998). */
    public const float MINIMUM_PAYABLE = 25.82;

    /** Quarterly payers add 1% interest to the debit of the first three quarters (Art. 7 DPR 542/1999). */
    public const float QUARTERLY_INTEREST_PCT = 1.0;

    /**
     * Settlement of one activity.
     *
     * @param  float  $salesTaxable  Taxable amount of the sales registers of the period (VP2).
     * @param  float  $purchasesTaxable  Taxable amount of the purchases registers of the period (VP3).
     * @param  float  $outputVat  VAT on sales (VP4).
     * @param  float  $inputVatDeductibleAtRegister  VAT on purchases as registered, before the activity pro-rata.
     * @param  float  $proRataPct  Pro-rata percentage of the activity, 0 - 100.
     * @param  float  $creditCarriedForward  Credit of the previous period or year for the activity (VP8 / VP9).
     * @param  float  $debitCarriedForward  Debit below the minimum of the previous period (VP7).
     * @param  float  $inputVatAlreadyDeducted  VAT on purchases whose line already carries the pro-rata (the internal transfers received): not reduced twice.
     * @return array<string, float>
     */
    public static function settleActivity(float $salesTaxable, float $purchasesTaxable, float $outputVat, float $inputVatDeductibleAtRegister, float $proRataPct, float $creditCarriedForward = 0.0, float $debitCarriedForward = 0.0, float $inputVatAlreadyDeducted = 0.0): array
    {
        $output = self::cents($outputVat);
        $already = self::cents($inputVatAlreadyDeducted);
        $input = self::cents($inputVatDeductibleAtRegister) + $already;
        $deducted = (int) round(self::cents($inputVatDeductibleAtRegister) * max(0.0, min(100.0, $proRataPct)) / 100) + $already;
        $notDeductible = $input - $deducted;
        $periodBalance = $output - $deducted;
        $balance = $periodBalance - self::cents($creditCarriedForward) + self::cents($debitCarriedForward);

        return [
            'vp2_sales_taxable' => self::amount(self::cents($salesTaxable)),
            'vp3_purchases_taxable' => self::amount(self::cents($purchasesTaxable)),
            'vp4_output_vat' => self::amount($output),
            'vp5_input_vat_registered' => self::amount($input),
            'pro_rata_pct' => round($proRataPct, 2),
            'vp5_input_vat_deducted' => self::amount($deducted),
            'input_vat_not_deductible' => self::amount($notDeductible),
            'vp6_period_balance' => self::amount($periodBalance),
            'vp7_debit_carried_forward' => self::amount(self::cents($debitCarriedForward)),
            'vp8_credit_carried_forward' => self::amount(self::cents($creditCarriedForward)),
            'balance' => self::amount($balance),
        ];
    }

    /**
     * Consolidates the settlements of the activities of a period into the LIPE Quadro VP and the F24 payload.
     *
     * @param  list<array<string, float>>  $settlements  Results of settleActivity().
     * @param  string  $periodType  monthly | quarterly
     * @param  int  $period  Month (1-12) or quarter (1-4)
     * @param  float  $debitCarriedForward  Consolidated debit of the previous period that was below the minimum and was not paid.
     * @param  float  $creditCarriedForward  Consolidated credit of the previous period or year (VP8 / VP9), used before paying.
     * @return array{vp: array<string, float>, f24: array<string, mixed>}
     */
    public static function consolidate(array $settlements, string $periodType, int $period, float $debitCarriedForward = 0.0, float $creditCarriedForward = 0.0): array
    {
        $sum = static fn (string $key): int => array_sum(array_map(static fn (array $row): int => self::cents($row[$key] ?? 0.0), $settlements));
        $balance = $sum('balance') + self::cents($debitCarriedForward) - self::cents($creditCarriedForward);
        $quarterlyInterest = $periodType === 'quarterly' && $period < 4 && $balance > 0;
        $interest = $quarterlyInterest ? (int) round($balance * self::QUARTERLY_INTEREST_PCT / 100) : 0;
        $due = $balance + $interest;
        $payable = $due > 0 && $due >= self::cents(self::MINIMUM_PAYABLE);

        $vp = [
            'vp2_sales_taxable' => self::amount($sum('vp2_sales_taxable')),
            'vp3_purchases_taxable' => self::amount($sum('vp3_purchases_taxable')),
            'vp4_output_vat' => self::amount($sum('vp4_output_vat')),
            'vp5_input_vat_deducted' => self::amount($sum('vp5_input_vat_deducted')),
            'vp6_period_balance' => self::amount($sum('vp6_period_balance')),
            'vp7_debit_carried_forward' => self::amount($sum('vp7_debit_carried_forward') + self::cents($debitCarriedForward)),
            'vp8_credit_carried_forward' => self::amount($sum('vp8_credit_carried_forward') + self::cents($creditCarriedForward)),
            'vp11_interest' => self::amount($interest),
            'vp14_vat_due' => self::amount($due > 0 ? $due : 0),
            'vp14_vat_credit' => self::amount($due < 0 ? -$due : 0),
        ];

        $taxCode = self::f24TaxCode($periodType, $period);

        return [
            'vp' => $vp,
            'f24' => [
                'tax_code' => $taxCode,
                'period_type' => $periodType,
                'period' => $period,
                'amount_due' => self::amount($payable ? $due : 0),
                'amount_credit' => self::amount($due < 0 ? -$due : 0),
                'carried_forward_debit' => self::amount($due > 0 && ! $payable ? $due : 0),
                'payable' => $payable,
            ],
        ];
    }

    /** Tributo code of the F24 for the periodic payment: monthly 6001-6012, quarterly 6031-6033 and 6099 for the fourth quarter (annual settlement). */
    public static function f24TaxCode(string $periodType, int $period): string
    {
        if ($periodType === 'monthly') {
            return (string) (6000 + max(1, min(12, $period)));
        }

        return $period >= 4 ? '6099' : (string) (6030 + max(1, $period));
    }

    public static function cents(float|int|string $amount): int
    {
        return (int) round(((float) $amount) * 100);
    }

    private static function amount(int $cents): float
    {
        return round($cents / 100, 2);
    }
}
