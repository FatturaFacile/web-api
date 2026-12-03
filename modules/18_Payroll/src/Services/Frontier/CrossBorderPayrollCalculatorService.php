<?php

declare(strict_types=1);

namespace Modules\Payroll\Services\Frontier;

use Modules\Payroll\Calculation\Dec;
use Modules\Payroll\Calculation\Swiss\SwissWageTypeCodes;
use Modules\Payroll\Models\Payslip;
use Modules\Payroll\Models\PayslipLine;

/**
 * Gross to net of a worker resident in Italy with the Swiss withholding tax of the regime: 100 % for the old frontier
 * workers, the Swiss share (80 %) of the ordinary tax for the new ones. It keeps the theoretical 100 % tax next to the one
 * really withheld and converts to euro for the Italian fields. Amounts are decimal strings in CHF.
 */
final class CrossBorderPayrollCalculatorService
{
    /** @var array<string, string> Wage type code => key of the social breakdown. */
    private const array SocialKeys = [
        SwissWageTypeCodes::Ahv => 'avs',
        SwissWageTypeCodes::Alv => 'alv',
        SwissWageTypeCodes::Nbu => 'nbu',
        SwissWageTypeCodes::Ktg => 'ijm',
        SwissWageTypeCodes::Bvg => 'bvg',
    ];

    /**
     * @param  array<string, string>  $social  Positive amounts by key: avs, alv, nbu, ijm, bvg.
     * @return array<string, mixed>
     */
    public function calculate(string $grossChf, array $social, string $theoreticalTaxChf, FrontierRegime $regime, string $sharePercent, ?string $rate = null): array
    {
        $breakdown = $this->socialBreakdown($social);
        $withheld = $regime === FrontierRegime::New
            ? Dec::round(Dec::div(Dec::mul($theoreticalTaxChf, $sharePercent), '100'))
            : Dec::round($theoreticalTaxChf);

        return $this->result($grossChf, $breakdown, $theoreticalTaxChf, $withheld, $withheld, $regime, $sharePercent, $rate);
    }

    /**
     * From a payslip: the tax is the one the engine withheld. When the new regime flag reduced the basis already, the
     * theoretical 100 % tax is the withheld one divided by the share; otherwise the engine withheld the whole tariff and
     * the difference to the share is reported, not corrected.
     *
     * @return array<string, mixed>
     */
    public function fromPayslip(Payslip $payslip, FrontierRegime $regime, string $sharePercent, bool $shareAlreadyApplied, ?string $rate = null): array
    {
        $lines = $payslip->lines;
        $social = [];

        foreach (self::SocialKeys as $code => $key) {
            $social[$key] = $this->absolute($lines->where('wage_type_code', $code)->all());
        }

        $withheld = $this->absolute($lines->where('wage_type_code', SwissWageTypeCodes::WithholdingTax)->all());
        $reduces = $regime === FrontierRegime::New;
        $theoretical = $reduces && $shareAlreadyApplied && ! Dec::isZero($sharePercent)
            ? Dec::round(Dec::div(Dec::mul($withheld, '100'), $sharePercent))
            : $withheld;
        $expected = $reduces ? Dec::round(Dec::div(Dec::mul($theoretical, $sharePercent), '100')) : $theoretical;

        return $this->result((string) $payslip->gross_salary, $this->socialBreakdown($social), $theoretical, $withheld, $expected, $regime, $sharePercent, $rate);
    }

    /**
     * @param  array<string, string>  $social
     * @return array<string, string>
     */
    private function socialBreakdown(array $social): array
    {
        $breakdown = [];

        foreach (self::SocialKeys as $key) {
            $breakdown[$key] = Dec::round($social[$key] ?? '0');
        }

        $breakdown['total'] = Dec::round(Dec::sum($breakdown));

        return $breakdown;
    }

    /**
     * @param  array<string, string>  $social
     * @return array<string, mixed>
     */
    private function result(string $gross, array $social, string $theoretical, string $withheld, string $expected, FrontierRegime $regime, string $sharePercent, ?string $rate): array
    {
        $gross = Dec::round($gross);
        $net = Dec::round(Dec::sub(Dec::sub($gross, $social['total']), $withheld));
        $warnings = Dec::cmp($withheld, $expected) !== 0 ? ['share_not_applied'] : [];

        $result = [
            'regime' => $regime->value,
            'swiss_share_percent' => $regime === FrontierRegime::New ? Dec::trimmed($sharePercent) : '100',
            'gross_chf' => $gross,
            'social' => $social,
            'theoretical_tax_100_chf' => Dec::round($theoretical),
            'withheld_tax_chf' => Dec::round($withheld),
            'expected_withheld_tax_chf' => Dec::round($expected),
            'net_chf' => $net,
            'exchange_rate' => $rate,
            'gross_eur' => null,
            'social_total_eur' => null,
            'withheld_tax_eur' => null,
            'net_eur' => null,
            'warnings' => $warnings,
        ];

        if ($rate !== null) {
            $result['gross_eur'] = Dec::round(Dec::mul($gross, $rate));
            $result['social_total_eur'] = Dec::round(Dec::mul($social['total'], $rate));
            $result['withheld_tax_eur'] = Dec::round(Dec::mul($withheld, $rate));
            $result['net_eur'] = Dec::round(Dec::mul($net, $rate));
        }

        return $result;
    }

    /**
     * @param  array<int, PayslipLine>  $lines  Deductions are negative on the lines.
     */
    private function absolute(array $lines): string
    {
        $total = Dec::sum(array_map(static fn (PayslipLine $line): string => (string) $line->amount, $lines));

        return Dec::round(Dec::isNegative($total) ? Dec::neg($total) : $total);
    }
}
