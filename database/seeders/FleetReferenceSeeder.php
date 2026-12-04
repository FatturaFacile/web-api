<?php

declare(strict_types=1);

namespace Database\Seeders;

use Illuminate\Database\Seeder;
use Modules\Fleet\Models\FleetAciTariff;

/**
 * Shared reference ACI tariffs of the fleet module (global rows, tenant_id null), idempotent. They are generic rows per powertrain
 * (make "*") so that the fringe benefit can be calculated out of the box; they are NOT the official ACI figures of a make and model.
 * A company records the tariffs of its vehicles from the yearly ACI tables (they win over these rows), and the figures here must be
 * reviewed every January.
 */
final class FleetReferenceSeeder extends Seeder
{
    private const string Source = 'Generic reference row: replace with the official ACI table of the make and model';

    public function run(): void
    {
        foreach ([2025, 2026] as $year) {
            foreach (['bev' => '0.4200', 'phev' => '0.5200', 'ice' => '0.5000'] as $powertrain => $tariff) {
                FleetAciTariff::updateOrCreateGlobal(
                    ['make' => FleetAciTariff::GenericMake, 'model' => null, 'powertrain_type' => $powertrain, 'tariff_year' => $year],
                    ['tariff_per_km' => $tariff, 'source' => self::Source],
                );
            }
        }
    }
}
