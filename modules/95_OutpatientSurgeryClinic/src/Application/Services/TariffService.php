<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Application\Services;

use Modules\OutpatientSurgeryClinic\Domain\Enums\TariffSystem;
use Modules\OutpatientSurgeryClinic\Models\ClinicTariffCode;

/**
 * Values of the tariff codes: tax points times the tax point value (TARMED / TARDOC), cost weight times the base rate (SwissDRG) or the fixed amount of
 * the regional nomenclature (Italy). The company rows override the global reference rows of the same code.
 */
final class TariffService
{
    public function find(?string $system, ?string $code): ?ClinicTariffCode
    {
        if ($system === null || $code === null) {
            return null;
        }

        return ClinicTariffCode::query()->where('system', $system)->where('code', $code)
            ->orderByRaw('CASE WHEN tenant_id IS NULL THEN 1 ELSE 0 END')->first();
    }

    public function pointValue(TariffSystem $system): float
    {
        return (float) config('outpatient_surgery_clinic.tariffs.tax_point_value.'.$system->value, 0.0);
    }

    public function baseRate(): float
    {
        return (float) config('outpatient_surgery_clinic.tariffs.swissdrg_base_rate', 0.0);
    }

    /**
     * The amount of a code, or null when the code is unknown.
     */
    public function amount(?string $system, ?string $code): ?float
    {
        $tariff = $this->find($system, $code);

        if ($tariff === null || $system === null) {
            return null;
        }

        return match (TariffSystem::from($system)) {
            TariffSystem::TARMED, TariffSystem::TARDOC => round((float) $tariff->points * $this->pointValue(TariffSystem::from($system)), 2),
            TariffSystem::SWISSDRG => round((float) $tariff->points * $this->baseRate(), 2),
            TariffSystem::IT_NOMENCLATURE => $tariff->fixed_amount === null ? null : round((float) $tariff->fixed_amount, 2),
        };
    }
}
