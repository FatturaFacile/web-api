<?php

declare(strict_types=1);

namespace Modules\Sustainability\Services\Extraction;

use Carbon\CarbonImmutable;
use Modules\Sustainability\Services\GhgCalculationService;
use Modules\Sustainability\Support\Decimal;

/**
 * Scope 3 category 4 (upstream transport and distribution) from the delivered transport orders of the logistics modules
 * (Mod 057): tonne-kilometres = distance x weight / 1000, with the freight mode of the carrier selecting the emission factor.
 * The distance of the order is used; without it the distance of its trip (actual, then planned).
 */
final class ShipmentFreightExtractor implements EmissionSourceExtractor
{
    use QueriesSourceTables;

    /** @var array<string, string> carrier mode => activity type */
    private const array ModeActivities = [
        'road' => 'freight_road',
        'courier' => 'freight_road',
        'rail' => 'freight_rail',
        'sea' => 'freight_sea',
        'air' => 'freight_air',
    ];

    public function __construct(private readonly GhgCalculationService $ghg) {}

    public function key(): string
    {
        return 'shipments';
    }

    public function extract(string $tenantId, CarbonImmutable $from, CarbonImmutable $to, string $region): ExtractionResult
    {
        $result = new ExtractionResult;
        $orders = $this->source('tms_transport_orders', 'o', $tenantId);

        if ($orders === null) {
            return $result;
        }

        $rows = $orders
            ->leftJoin('tms_carriers as c', 'c.id', '=', 'o.carrier_id')
            ->leftJoin('tms_trips as t', 't.id', '=', 'o.trip_id')
            ->where('o.status', 'delivered')
            ->whereDate('o.delivered_at', '>=', $from->toDateString())
            ->whereDate('o.delivered_at', '<=', $to->toDateString())
            ->select(['o.id', 'o.number', 'o.delivered_at', 'o.weight_kg', 'o.distance_km', 'c.mode', 'c.name as carrier_name', 't.actual_distance_km', 't.planned_distance_km'])
            ->get();

        foreach ($rows as $row) {
            $type = self::ModeActivities[(string) ($row->mode ?? 'road')] ?? null;
            $distance = $this->firstPositive([$row->distance_km, $row->actual_distance_km, $row->planned_distance_km]);

            if ($type === null || $distance === null || $row->weight_kg === null || ! Decimal::isPositive((string) $row->weight_kg)) {
                $result->skip("tms_transport_order:{$row->id}", $type === null ? 'carrier_mode_not_mapped' : 'distance_or_weight_unavailable');

                continue;
            }

            $date = $this->dateOf($row->delivered_at);
            $result->add([
                'activity_type' => $type,
                'quantity' => $this->ghg->tonneKilometres($distance, (string) $row->weight_kg),
                'unit' => 'tkm',
                'activity_date' => $date,
                'region' => $region,
                'source_type' => 'tms_transport_order',
                'source_id' => (string) $row->id,
                'source_document_number' => (string) $row->number,
                'source_document_date' => $date,
                'site' => null,
                'reference' => (string) $row->number,
                'data_quality' => $row->distance_km !== null && Decimal::isPositive((string) $row->distance_km) ? 'measured' : 'estimated',
                'audit_trail_metadata' => [
                    'source_module' => 'transportation',
                    'carrier' => $row->carrier_name === null ? null : (string) $row->carrier_name,
                    'carrier_mode' => (string) ($row->mode ?? 'road'),
                    'distance_km' => $distance,
                    'weight_kg' => (string) $row->weight_kg,
                ],
            ]);
        }

        return $result;
    }

    /**
     * @param  list<mixed>  $values
     */
    private function firstPositive(array $values): ?string
    {
        foreach ($values as $value) {
            if ($value !== null && Decimal::isPositive((string) $value)) {
                return (string) $value;
            }
        }

        return null;
    }
}
