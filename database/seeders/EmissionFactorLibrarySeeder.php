<?php

declare(strict_types=1);

namespace Database\Seeders;

use App\Models\Tenant;
use Illuminate\Database\Seeder;
use Modules\Sustainability\Services\EmissionFactorService;

/**
 * Installs the official emission factor library of the ESG cockpit (BAFU/FOEN for Switzerland, ISPRA for Italy, DEFRA and Ecoinvent;
 * Scope 2 factors carry the market-based residual mix) for every company. Idempotent by factor code: a factor a company already
 * versioned or replaced is never touched. New companies get the library when they run their first automatic calculation or install
 * it from the factor library tab.
 */
final class EmissionFactorLibrarySeeder extends Seeder
{
    public function run(EmissionFactorService $factors): void
    {
        Tenant::query()->select('id')->each(static function (Tenant $tenant) use ($factors): void {
            $factors->installOfficialLibrary((string) $tenant->id);
        });
    }
}
