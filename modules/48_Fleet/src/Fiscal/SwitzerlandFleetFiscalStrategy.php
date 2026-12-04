<?php

declare(strict_types=1);

namespace Modules\Fleet\Fiscal;

use Carbon\CarbonInterface;
use Modules\Fleet\Exceptions\FleetFiscalException;
use Modules\Fleet\Fiscal\Contracts\FleetFiscalAndFringeBenefitStrategyInterface;
use Modules\Fleet\Fiscal\Data\DeductibilityData;
use Modules\Fleet\Fiscal\Data\FleetFiscalProfile;
use Modules\Fleet\Fiscal\Data\FringeBenefitData;
use Modules\Fleet\Fiscal\Data\FringePeriod;
use Modules\Fleet\Fiscal\Enums\ExpenseCategory;
use Modules\Fleet\Fiscal\Enums\FiscalJurisdiction;
use Modules\Fleet\Fiscal\Enums\UsageClassification;

/**
 * Switzerland: private share of a business vehicle (Privatanteil Geschäftsfahrzeug, box 2.2 of the salary certificate): 0.9% of
 * the purchase price excluding VAT per month (10.8% a year), at least CHF 150 a month, prorated by the days of assignment, less
 * the contribution of the employee. The private share is a supply to the employee: the VAT it contains (8.1/108.1 of the share, the
 * standard rate being included in it) is reported in the VAT return as Eigenverbrauch. The input tax of the vehicle expenses is
 * recovered in full, the private use being corrected by the share, not by the deduction.
 */
final class SwitzerlandFleetFiscalStrategy implements FleetFiscalAndFringeBenefitStrategyInterface
{
    public const string RegimePrivateShare = 'ch_privatanteil';

    public const string RegimeNotApplicable = 'not_applicable';

    public function jurisdiction(): FiscalJurisdiction
    {
        return FiscalJurisdiction::Switzerland;
    }

    public function monthlyFringeBenefit(FleetFiscalProfile $profile, FringePeriod $period, string $monthlyWithholding): FringeBenefitData
    {
        if ($profile->usage !== UsageClassification::MixedEmployeeAssigned) {
            return new FringeBenefitData('CH', 'CHF', self::RegimeNotApplicable, '0.00', '0.00', '0.00', '0.00', '0.00', '0.00', $period->assignedDays, $period->daysInMonth, ['usage' => $profile->usage->value]);
        }

        $vatRate = FleetFiscalParameters::swissVatRate($period->year);
        $priceNet = $profile->priceNetVat;

        if (($priceNet === null || ! FleetDecimal::isPositive($priceNet)) && $profile->priceGross !== null && FleetDecimal::isPositive($profile->priceGross)) {
            $priceNet = FleetDecimal::round(FleetDecimal::div($profile->priceGross, FleetDecimal::add('1', FleetDecimal::div($vatRate, '100'))));
        }

        if ($priceNet === null || ! FleetDecimal::isPositive($priceNet)) {
            throw FleetFiscalException::because('purchase_price_missing');
        }

        $rawMonthly = FleetDecimal::percentOf($priceNet, FleetFiscalParameters::SwissMonthlyRatePercent);
        $monthly = FleetDecimal::max($rawMonthly, FleetFiscalParameters::SwissMonthlyMinimum);
        $share = FleetDecimal::div((string) $period->assignedDays, (string) $period->daysInMonth);
        $gross = FleetDecimal::round(FleetDecimal::mul($monthly, $share));
        $withholding = FleetDecimal::round(FleetDecimal::mul($monthlyWithholding, $share));
        $net = FleetDecimal::max(FleetDecimal::sub($gross, $withholding), '0');
        $vat = FleetDecimal::round(FleetDecimal::div(FleetDecimal::mul($gross, $vatRate), FleetDecimal::add('100', $vatRate)));

        return new FringeBenefitData(
            jurisdiction: 'CH',
            currency: 'CHF',
            regime: self::RegimePrivateShare,
            baseAmount: FleetDecimal::round($priceNet),
            percentage: FleetDecimal::round(FleetFiscalParameters::SwissMonthlyRatePercent),
            grossBenefit: $gross,
            employeeWithholding: $withholding,
            netBenefit: FleetDecimal::round($net),
            vatPrivateShare: $vat,
            assignedDays: $period->assignedDays,
            daysInMonth: $period->daysInMonth,
            details: [
                'purchase_price_net_vat' => FleetDecimal::round($priceNet),
                'monthly_rate_percent' => FleetFiscalParameters::SwissMonthlyRatePercent,
                'monthly_before_minimum' => FleetDecimal::round($rawMonthly),
                'monthly_minimum' => FleetFiscalParameters::SwissMonthlyMinimum,
                'minimum_applied' => FleetDecimal::compare($rawMonthly, FleetFiscalParameters::SwissMonthlyMinimum) < 0,
                'vat_rate' => $vatRate,
                'vat_method' => 'inclusive',
                'salary_certificate_box' => '2.2',
            ],
        );
    }

    public function expenseDeductibility(FleetFiscalProfile $profile, ExpenseCategory $category, string $netAmount, string $vatAmount, CarbonInterface $date): DeductibilityData
    {
        return new DeductibilityData('100.00', '0.00', '100.00', FleetDecimal::round($netAmount), '1.0000');
    }

    public function deductibilityPercents(FleetFiscalProfile $profile): array
    {
        return ['deductible_vat_percent' => '100.00', 'deductible_cost_percent' => '100.00'];
    }
}
