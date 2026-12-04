<?php

declare(strict_types=1);

namespace Modules\Sustainability\Services\Extraction;

use Carbon\CarbonImmutable;
use Modules\Sustainability\Support\Decimal;

/**
 * Stationary combustion (Scope 1: natural gas), purchased electricity (Scope 2) and water (Scope 3) from the meter readings of
 * the facility module. The consumption of a reading is already the difference to the previous one, rollovers included.
 */
final class FacilityMeterExtractor implements EmissionSourceExtractor
{
    use QueriesSourceTables;

    public function key(): string
    {
        return 'facility_meters';
    }

    public function extract(string $tenantId, CarbonImmutable $from, CarbonImmutable $to, string $region): ExtractionResult
    {
        $result = new ExtractionResult;
        $readings = $this->source('fac_meter_readings', 'r', $tenantId);

        if ($readings === null) {
            return $result;
        }

        $rows = $readings
            ->join('fac_meters as m', 'm.id', '=', 'r.meter_id')
            ->whereDate('r.read_on', '>=', $from->toDateString())
            ->whereDate('r.read_on', '<=', $to->toDateString())
            ->select(['r.id', 'r.read_on', 'r.consumption', 'm.kind', 'm.unit', 'm.code', 'm.name'])
            ->get();

        foreach ($rows as $row) {
            if ($row->consumption === null || ! Decimal::isPositive((string) $row->consumption)) {
                continue;
            }

            $mapped = $this->activityOf((string) $row->kind, (string) $row->unit, (string) $row->consumption);

            if ($mapped === null) {
                $result->skip("fac_meter_reading:{$row->id}", 'meter_unit_not_mapped');

                continue;
            }

            [$type, $quantity, $unit] = $mapped;
            $result->add([
                'activity_type' => $type,
                'quantity' => $quantity,
                'unit' => $unit,
                'activity_date' => $this->dateOf($row->read_on),
                'region' => $region,
                'source_type' => 'facility_meter_reading',
                'source_id' => (string) $row->id,
                'source_document_number' => (string) $row->code,
                'source_document_date' => $this->dateOf($row->read_on),
                'site' => (string) $row->name,
                'reference' => (string) $row->code,
                'data_quality' => 'measured',
                'audit_trail_metadata' => ['source_module' => 'facility', 'meter_code' => (string) $row->code, 'meter_kind' => (string) $row->kind, 'meter_unit' => (string) $row->unit],
            ]);
        }

        return $result;
    }

    /**
     * @return array{0: string, 1: string, 2: string}|null activity type, quantity and unit of the emission factor
     */
    private function activityOf(string $kind, string $unit, string $consumption): ?array
    {
        return match ([$kind, $unit]) {
            ['electricity', 'kWh'] => ['electricity_grid', $consumption, 'kWh'],
            ['electricity', 'MWh'] => ['electricity_grid', Decimal::mul($consumption, '1000'), 'kWh'],
            ['gas', 'Sm3'], ['gas', 'm3'] => ['natural_gas', $consumption, 'm3'],
            ['gas', 'kWh'] => ['natural_gas', $consumption, 'kWh'],
            ['water', 'm3'] => ['water', $consumption, 'm3'],
            ['water', 'l'] => ['water', Decimal::div($consumption, '1000'), 'm3'],
            default => null,
        };
    }
}
