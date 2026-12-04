<?php

declare(strict_types=1);

namespace Modules\Sustainability\Services\Extraction;

use Carbon\CarbonImmutable;

/**
 * Scope 1 mobile combustion from the fuel entries of the fleet module (Mod 110): litres of diesel, petrol, LPG and biofuel,
 * kilograms of CNG, and the electricity of electric vehicles charged on the company's own meters (Scope 2). The fuel comes
 * from the vehicle; hybrids are accounted as petrol vehicles.
 */
final class FleetFuelExtractor implements EmissionSourceExtractor
{
    use QueriesSourceTables;

    /** @var array<string, string> fuel type of the vehicle (litres) => activity type */
    private const array LiquidFuels = [
        'diesel' => 'fuel_diesel',
        'petrol' => 'fuel_petrol',
        'hybrid' => 'fuel_petrol',
        'plugin_hybrid' => 'fuel_petrol',
        'lpg' => 'fuel_lpg',
        'biofuel' => 'fuel_biofuel',
    ];

    public function key(): string
    {
        return 'fleet';
    }

    public function extract(string $tenantId, CarbonImmutable $from, CarbonImmutable $to, string $region): ExtractionResult
    {
        $result = new ExtractionResult;
        $entries = $this->source('fleet_fuel_entries', 'fe', $tenantId);

        if ($entries === null) {
            return $result;
        }

        $rows = $entries
            ->leftJoin('fleet_vehicles as v', 'v.id', '=', 'fe.vehicle_id')
            ->whereDate('fe.entry_date', '>=', $from->toDateString())
            ->whereDate('fe.entry_date', '<=', $to->toDateString())
            ->select(['fe.id', 'fe.entry_date', 'fe.energy_unit', 'fe.quantity', 'v.fuel_type', 'v.license_plate'])
            ->get();

        foreach ($rows as $row) {
            $mapped = $this->activityOf((string) $row->energy_unit, (string) $row->fuel_type);

            if ($mapped === null) {
                $result->skip("fleet_fuel_entry:{$row->id}", 'fuel_not_mapped');

                continue;
            }

            [$type, $unit] = $mapped;
            $result->add([
                'activity_type' => $type,
                'quantity' => (string) $row->quantity,
                'unit' => $unit,
                'activity_date' => $this->dateOf($row->entry_date),
                'region' => $region,
                'source_type' => 'fleet_fuel_entry',
                'source_id' => (string) $row->id,
                'source_document_number' => null,
                'source_document_date' => $this->dateOf($row->entry_date),
                'site' => null,
                'reference' => $row->license_plate === null ? null : (string) $row->license_plate,
                'data_quality' => 'measured',
                'audit_trail_metadata' => [
                    'source_module' => 'fleet',
                    'fuel_type' => $row->fuel_type === null ? null : (string) $row->fuel_type,
                    'vehicle_plate' => $row->license_plate === null ? null : (string) $row->license_plate,
                    'assumed_fuel' => in_array($row->fuel_type, ['hybrid', 'plugin_hybrid'], true) ? 'petrol' : null,
                ],
            ]);
        }

        return $result;
    }

    /**
     * @return array{0: string, 1: string}|null activity type and unit
     */
    private function activityOf(string $energyUnit, string $fuelType): ?array
    {
        return match ($energyUnit) {
            'liter' => isset(self::LiquidFuels[$fuelType]) ? [self::LiquidFuels[$fuelType], 'l'] : null,
            'kg' => $fuelType === 'cng' ? ['fuel_cng', 'kg'] : null,
            'kwh' => ['electricity_grid', 'kWh'],
            default => null,
        };
    }
}
