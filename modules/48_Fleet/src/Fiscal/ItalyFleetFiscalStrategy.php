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
use Modules\Fleet\Fiscal\Enums\AcquisitionType;
use Modules\Fleet\Fiscal\Enums\ExpenseCategory;
use Modules\Fleet\Fiscal\Enums\FiscalJurisdiction;
use Modules\Fleet\Fiscal\Enums\UsageClassification;

/**
 * Italy: fringe benefit of the vehicle given to the employee for mixed use (Art. 51 c. 4 lett. a TUIR), VAT deduction
 * (Art. 19-bis1 DPR 633/72) and deduction of the cost from IRES / IRPEF (Art. 164 TUIR).
 *
 * The fringe benefit is 15,000 km x the ACI tariff per km, taxed at a share that depends on the assignment date: for the
 * assignments from 2025 on the share follows the powertrain (10% electric, 20% plug-in hybrid, 50% the others); before 2025 it
 * followed the CO2 emissions of the vehicle (25% up to 60 g/km, 30% up to 160, 50% up to 190, 60% above). The monthly amount is the
 * yearly one over twelve, prorated by the days of assignment, less the contribution withheld from the employee, never below zero.
 */
final class ItalyFleetFiscalStrategy implements FleetFiscalAndFringeBenefitStrategyInterface
{
    public const string RegimePowertrain = 'it_powertrain_2025';

    public const string RegimeLegacyCo2 = 'it_legacy_co2';

    public const string RegimeNotApplicable = 'not_applicable';

    public function jurisdiction(): FiscalJurisdiction
    {
        return FiscalJurisdiction::Italy;
    }

    public function monthlyFringeBenefit(FleetFiscalProfile $profile, FringePeriod $period, string $monthlyWithholding): FringeBenefitData
    {
        if ($profile->usage !== UsageClassification::MixedEmployeeAssigned) {
            return new FringeBenefitData('IT', $profile->currency, self::RegimeNotApplicable, '0.00', '0.00', '0.00', '0.00', '0.00', '0.00', $period->assignedDays, $period->daysInMonth, ['usage' => $profile->usage->value]);
        }

        if ($profile->aciTariffPerKm === null || ! FleetDecimal::isPositive($profile->aciTariffPerKm)) {
            throw FleetFiscalException::because('aci_tariff_missing');
        }

        $start = $period->assignmentStart ?? $profile->assignmentDate ?? $profile->registrationDate;
        $powertrainRegime = $start === null || $start->toDateString() >= FleetFiscalParameters::PowertrainRegimeFrom;

        if ($powertrainRegime) {
            $regime = self::RegimePowertrain;
            $percent = FleetFiscalParameters::powertrainPercent($profile->powertrain);
        } else {
            if ($profile->co2GramsPerKm === null) {
                throw FleetFiscalException::because('co2_missing');
            }

            $regime = self::RegimeLegacyCo2;
            $percent = FleetFiscalParameters::legacyPercent($profile->co2GramsPerKm);
        }

        $yearlyBase = FleetDecimal::mul((string) FleetFiscalParameters::AciReferenceKm, $profile->aciTariffPerKm);
        $monthlyBase = FleetDecimal::div($yearlyBase, '12');
        $share = FleetDecimal::div((string) $period->assignedDays, (string) $period->daysInMonth);
        $gross = FleetDecimal::round(FleetDecimal::mul(FleetDecimal::percentOf($monthlyBase, $percent), $share));
        $withholding = FleetDecimal::round(FleetDecimal::mul($monthlyWithholding, $share));
        $net = FleetDecimal::max(FleetDecimal::sub($gross, $withholding), '0');

        return new FringeBenefitData(
            jurisdiction: 'IT',
            currency: $profile->currency,
            regime: $regime,
            baseAmount: FleetDecimal::round($monthlyBase),
            percentage: FleetDecimal::round($percent),
            grossBenefit: $gross,
            employeeWithholding: $withholding,
            netBenefit: FleetDecimal::round($net),
            vatPrivateShare: '0.00',
            assignedDays: $period->assignedDays,
            daysInMonth: $period->daysInMonth,
            details: [
                'aci_tariff_per_km' => FleetDecimal::round($profile->aciTariffPerKm, 4),
                'reference_km' => FleetFiscalParameters::AciReferenceKm,
                'yearly_base' => FleetDecimal::round($yearlyBase),
                'powertrain' => $profile->powertrain->value,
                'co2_g_per_km' => $profile->co2GramsPerKm,
                'assignment_start' => $start?->toDateString(),
                'withholding_exceeds_benefit' => FleetDecimal::compare(FleetDecimal::sub($gross, $withholding), '0') < 0,
            ],
        );
    }

    public function expenseDeductibility(FleetFiscalProfile $profile, ExpenseCategory $category, string $netAmount, string $vatAmount, CarbonInterface $date): DeductibilityData
    {
        $percents = FleetFiscalParameters::italyDeductibility($profile->usage);
        $nonDeductibleVat = FleetDecimal::round(FleetDecimal::percentOf($vatAmount, FleetDecimal::sub('100', $percents['vat'])));
        $costBase = FleetDecimal::add($netAmount, $nonDeductibleVat);
        $ratio = $this->capRatio($profile, $category, $costBase, (int) $date->format('Y'));
        $deductible = FleetDecimal::round(FleetDecimal::mul(FleetDecimal::percentOf($costBase, $percents['cost']), $ratio));

        return new DeductibilityData(
            deductibleVatPercent: FleetDecimal::round($percents['vat']),
            nonDeductibleVatAmount: $nonDeductibleVat,
            deductibleCostPercent: FleetDecimal::round($percents['cost']),
            deductibleCostAmount: $deductible,
            capRatio: FleetDecimal::round($ratio, 4),
        );
    }

    public function deductibilityPercents(FleetFiscalProfile $profile): array
    {
        $percents = FleetFiscalParameters::italyDeductibility($profile->usage);

        return [
            'deductible_vat_percent' => FleetDecimal::round($percents['vat']),
            'deductible_cost_percent' => FleetDecimal::round($percents['cost']),
        ];
    }

    /**
     * Share of the cost that stays inside the Art. 164 ceilings: the ceiling limits the purchase cost (and so the cost base of a
     * financial lease) and the yearly quota of a long term rental (a monthly installment is compared to a twelfth of it); fuel,
     * tolls, maintenance and insurance have no ceiling.
     */
    private function capRatio(FleetFiscalProfile $profile, ExpenseCategory $category, string $costBase, int $year): string
    {
        $caps = FleetFiscalParameters::art164Caps($profile->usage, $year);

        if ($caps === null || $category !== ExpenseCategory::LeaseInstallment) {
            return '1';
        }

        if ($profile->acquisition === AcquisitionType::LongTermRental) {
            if (! FleetDecimal::isPositive($costBase)) {
                return '1';
            }

            return FleetDecimal::min('1', FleetDecimal::div(FleetDecimal::div($caps['rental_year'], '12'), $costBase));
        }

        if ($profile->acquisition === AcquisitionType::FinancialLease) {
            $price = $profile->priceGross ?? $profile->priceNetVat;

            if ($price === null || ! FleetDecimal::isPositive($price)) {
                return '1';
            }

            return FleetDecimal::min('1', FleetDecimal::div($caps['purchase'], $price));
        }

        return '1';
    }
}
