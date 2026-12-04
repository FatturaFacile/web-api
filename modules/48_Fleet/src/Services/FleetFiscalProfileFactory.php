<?php

declare(strict_types=1);

namespace Modules\Fleet\Services;

use Carbon\CarbonInterface;
use Modules\Fleet\Fiscal\Data\FleetFiscalProfile;
use Modules\Fleet\Fiscal\Enums\AcquisitionType;
use Modules\Fleet\Fiscal\Enums\FiscalJurisdiction;
use Modules\Fleet\Fiscal\Enums\PowertrainType;
use Modules\Fleet\Fiscal\Enums\UsageClassification;
use Modules\Fleet\Models\FleetVehicle;
use Modules\Fleet\Models\FleetVehicleAssignment;

/**
 * Builds the fiscal profile of a vehicle (optionally as used in one assignment) for the strategies.
 */
final readonly class FleetFiscalProfileFactory
{
    public function __construct(private AciTariffResolver $tariffs) {}

    public function make(FleetVehicle $vehicle, ?FleetVehicleAssignment $assignment, CarbonInterface $at): FleetFiscalProfile
    {
        $jurisdiction = FiscalJurisdiction::tryFrom((string) $vehicle->fiscal_jurisdiction) ?? FiscalJurisdiction::Italy;
        $usage = UsageClassification::tryFrom((string) ($assignment->usage_classification ?? $vehicle->usage_classification)) ?? UsageClassification::UnassignedBusiness;

        return new FleetFiscalProfile(
            jurisdiction: $jurisdiction,
            powertrain: PowertrainType::tryFrom((string) $vehicle->powertrain_type) ?? PowertrainType::Ice,
            acquisition: AcquisitionType::tryFrom((string) $vehicle->acquisition_type) ?? AcquisitionType::OwnedFixedAsset,
            usage: $usage,
            co2GramsPerKm: $vehicle->co2_emissions_g_per_km,
            aciTariffPerKm: $jurisdiction === FiscalJurisdiction::Italy ? $this->tariffs->resolve($vehicle, (int) $at->format('Y')) : null,
            priceGross: $vehicle->purchase_or_catalog_price_gross,
            priceNetVat: $vehicle->purchase_price_net_vat,
            assignmentDate: $assignment->starts_on ?? $vehicle->assignment_date,
            registrationDate: $vehicle->registration_date,
            currency: $jurisdiction === FiscalJurisdiction::Switzerland ? 'CHF' : (string) ($vehicle->currency ?: 'EUR'),
        );
    }
}
