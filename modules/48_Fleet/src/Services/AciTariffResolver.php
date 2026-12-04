<?php

declare(strict_types=1);

namespace Modules\Fleet\Services;

use Modules\Fleet\Models\FleetAciTariff;
use Modules\Fleet\Models\FleetVehicle;

/**
 * Finds the ACI tariff per km of a vehicle: the value recorded on the vehicle wins; otherwise the best row of the tariff table
 * for its make, model, powertrain and the year: a row of the company over a shared one, the model over the make over the
 * generic row of the powertrain, then the latest year not after the one asked.
 */
final readonly class AciTariffResolver
{
    public function resolve(FleetVehicle $vehicle, int $year): ?string
    {
        if ($vehicle->aci_annual_tariff_per_km !== null && (float) $vehicle->aci_annual_tariff_per_km > 0) {
            return (string) $vehicle->aci_annual_tariff_per_km;
        }

        return $this->lookup((string) $vehicle->tenant_id, (string) $vehicle->make, (string) $vehicle->model, (string) $vehicle->powertrain_type, $year)?->tariff_per_km;
    }

    public function lookup(string $tenantId, string $make, ?string $model, string $powertrain, int $year): ?FleetAciTariff
    {
        $make = mb_strtolower(trim($make));
        $model = $model === null ? null : mb_strtolower(trim($model));

        $candidates = FleetAciTariff::withoutGlobalScopes()
            ->where('powertrain_type', $powertrain)
            ->where('tariff_year', '<=', $year)
            ->where(static fn ($query) => $query->whereNull('tenant_id')->orWhere('tenant_id', $tenantId))
            ->get();

        $best = null;
        $bestScore = -1;

        foreach ($candidates as $tariff) {
            $tariffMake = mb_strtolower($tariff->make);
            $tariffModel = $tariff->model === null ? null : mb_strtolower($tariff->model);

            if ($tariffMake !== FleetAciTariff::GenericMake && $tariffMake !== $make) {
                continue;
            }

            if ($tariffModel !== null && $tariffModel !== $model) {
                continue;
            }

            $score = ($tariff->tenant_id !== null ? 1_000_000 : 0)
                + ($tariffMake !== FleetAciTariff::GenericMake ? 100_000 : 0)
                + ($tariffModel !== null ? 10_000 : 0)
                + $tariff->tariff_year;

            if ($score > $bestScore) {
                $best = $tariff;
                $bestScore = $score;
            }
        }

        return $best;
    }
}
