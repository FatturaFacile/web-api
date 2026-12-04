<?php

declare(strict_types=1);

namespace Database\Seeders;

use Modules\IndustrialCostAccounting\Domain\Enums\DriverSource;
use Modules\IndustrialCostAccounting\Domain\Enums\DriverType;
use Modules\IndustrialCostAccounting\Models\CostAllocationDriver;

/**
 * Default allocation drivers of the industrial cost accounting (Mod 148, Issue #394): global read-only rows shared by every tenant. The label of each
 * driver is the `ica.driverName.<code>` text of the frontend dictionary. Idempotent.
 */
final class IndustrialCostDriverSeeder extends GlobalDataSeeder
{
    /**
     * @return list<array{code: string, name: string, unit_of_measure: string, source_module: DriverSource, driver_type: DriverType}>
     */
    public static function drivers(): array
    {
        return [
            ['code' => 'sqm', 'name' => 'Floor area', 'unit_of_measure' => 'sqm', 'source_module' => DriverSource::MANUAL, 'driver_type' => DriverType::FIXED],
            ['code' => 'kwh', 'name' => 'Energy consumption', 'unit_of_measure' => 'kWh', 'source_module' => DriverSource::MANUAL, 'driver_type' => DriverType::VARIABLE],
            ['code' => 'machine_hours', 'name' => 'Machine hours', 'unit_of_measure' => 'h', 'source_module' => DriverSource::MES_MOD061, 'driver_type' => DriverType::VARIABLE],
            ['code' => 'man_hours', 'name' => 'Man hours', 'unit_of_measure' => 'h', 'source_module' => DriverSource::PAYROLL_MOD075, 'driver_type' => DriverType::VARIABLE],
            ['code' => 'setup_count', 'name' => 'Set-ups', 'unit_of_measure' => 'n', 'source_module' => DriverSource::MES_MOD061, 'driver_type' => DriverType::VARIABLE],
            ['code' => 'quality_checks', 'name' => 'Quality checks', 'unit_of_measure' => 'n', 'source_module' => DriverSource::MES_MOD061, 'driver_type' => DriverType::VARIABLE],
            ['code' => 'order_lines', 'name' => 'Order lines', 'unit_of_measure' => 'n', 'source_module' => DriverSource::WMS_MOD051, 'driver_type' => DriverType::VARIABLE],
            ['code' => 'pallet_moves', 'name' => 'Pallet moves', 'unit_of_measure' => 'n', 'source_module' => DriverSource::WMS_MOD051, 'driver_type' => DriverType::VARIABLE],
            ['code' => 'headcount', 'name' => 'Headcount', 'unit_of_measure' => 'n', 'source_module' => DriverSource::PAYROLL_MOD075, 'driver_type' => DriverType::STATISTICAL],
        ];
    }

    protected function seedGlobalData(): void
    {
        foreach (self::drivers() as $driver) {
            CostAllocationDriver::updateOrCreateGlobal(['code' => $driver['code']], [
                'name' => $driver['name'],
                'unit_of_measure' => $driver['unit_of_measure'],
                'source_module' => $driver['source_module'],
                'driver_type' => $driver['driver_type'],
            ]);
        }
    }
}
