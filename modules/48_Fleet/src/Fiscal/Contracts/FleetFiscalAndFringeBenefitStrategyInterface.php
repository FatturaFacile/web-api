<?php

declare(strict_types=1);

namespace Modules\Fleet\Fiscal\Contracts;

use Carbon\CarbonInterface;
use Modules\Fleet\Exceptions\FleetFiscalException;
use Modules\Fleet\Fiscal\Data\DeductibilityData;
use Modules\Fleet\Fiscal\Data\FleetFiscalProfile;
use Modules\Fleet\Fiscal\Data\FringeBenefitData;
use Modules\Fleet\Fiscal\Data\FringePeriod;
use Modules\Fleet\Fiscal\Enums\ExpenseCategory;
use Modules\Fleet\Fiscal\Enums\FiscalJurisdiction;

/**
 * The fiscal rules of one country for company vehicles: the monthly fringe benefit of the employee who uses the vehicle for
 * private purposes, and the deductibility of the vehicle expenses. One strategy per jurisdiction (Italy, Switzerland).
 */
interface FleetFiscalAndFringeBenefitStrategyInterface
{
    public function jurisdiction(): FiscalJurisdiction;

    /**
     * Fringe benefit of the month, prorated by the days of assignment and reduced by the employee contribution (never below zero).
     *
     * @param  string  $monthlyWithholding  Gross monthly contribution of the employee for the whole month.
     *
     * @throws FleetFiscalException when the profile misses a figure the rule needs
     */
    public function monthlyFringeBenefit(FleetFiscalProfile $profile, FringePeriod $period, string $monthlyWithholding): FringeBenefitData;

    /**
     * VAT that can be recovered and cost that the direct tax allows for an expense of the vehicle.
     */
    public function expenseDeductibility(FleetFiscalProfile $profile, ExpenseCategory $category, string $netAmount, string $vatAmount, CarbonInterface $date): DeductibilityData;

    /**
     * Share (%) of VAT and of the cost that is deductible for the usage of the vehicle, for the live preview.
     *
     * @return array{deductible_vat_percent: string, deductible_cost_percent: string}
     */
    public function deductibilityPercents(FleetFiscalProfile $profile): array;
}
