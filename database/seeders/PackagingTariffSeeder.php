<?php

declare(strict_types=1);

namespace Database\Seeders;

use Database\Seeders\Data\PackagingTariffData;
use Modules\PackagingCompliance\Models\PackagingTariff;

/**
 * Global reference tariffs of the packaging module (Mod 151): CONAI by material and the Swiss SWICO / SENS / INOBAT / VetroSwiss fees. Idempotent: a row is
 * matched by scheme, tariff code and the start of its validity. The values are reference values to be checked against the lists in force.
 */
final class PackagingTariffSeeder extends GlobalDataSeeder
{
    protected function seedGlobalData(): void
    {
        foreach (PackagingTariffData::rows() as $row) {
            $tariff = PackagingTariff::query()->withoutGlobalScopes()
                ->whereNull('tenant_id')
                ->where('scheme', $row['scheme'])
                ->where('tariff_code', $row['tariff_code'])
                ->whereDate('valid_from', $row['valid_from'])
                ->first();

            if ($tariff === null) {
                PackagingTariff::createGlobal($row);

                continue;
            }

            $tariff->fill($row)->save();
        }
    }
}
