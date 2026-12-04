<?php

declare(strict_types=1);

namespace Modules\Sustainability\Services\Extraction;

use Carbon\CarbonImmutable;
use Modules\Sustainability\Support\Decimal;

/**
 * Scope 3 category 6 (business travel) from the travel and expense modules (Mod 075): the mileage claims of both modules
 * (distance, doubled for round trips), the hotel nights of the booked travel legs and the flights and train rides, whose
 * distance is estimated from the booked cost (the leg carries no distance) and flagged as estimated data. Only approved,
 * completed or reconciled trips and approved, posted or reimbursed expense reports count.
 */
final class TravelExtractor implements EmissionSourceExtractor
{
    use QueriesSourceTables;

    private const array TripStatuses = ['approved', 'completed', 'reconciled'];

    private const array ReportStatuses = ['approved', 'posted', 'reimbursed'];

    public function key(): string
    {
        return 'travel_expenses';
    }

    public function extract(string $tenantId, CarbonImmutable $from, CarbonImmutable $to, string $region): ExtractionResult
    {
        $result = new ExtractionResult;

        $this->travelMileage($result, $tenantId, $from, $to, $region);
        $this->expenseMileage($result, $tenantId, $from, $to, $region);
        $this->travelLegs($result, $tenantId, $from, $to, $region);

        return $result;
    }

    private function travelMileage(ExtractionResult $result, string $tenantId, CarbonImmutable $from, CarbonImmutable $to, string $region): void
    {
        $claims = $this->source('travel_mileage_claims', 'c', $tenantId);

        if ($claims === null) {
            return;
        }

        $rows = $claims
            ->join('travel_trips as t', 't.id', '=', 'c.trip_id')
            ->whereIn('t.status', self::TripStatuses)
            ->whereDate('c.travel_date', '>=', $from->toDateString())
            ->whereDate('c.travel_date', '<=', $to->toDateString())
            ->select(['c.id', 'c.travel_date', 'c.distance_km', 'c.round_trip', 'c.vehicle_type', 't.number as trip_number'])
            ->get();

        foreach ($rows as $row) {
            $result->add($this->mileageCandidate('travel_mileage_claim', (string) $row->id, $this->dateOf($row->travel_date), (string) $row->distance_km, (bool) $row->round_trip, (string) $row->vehicle_type, (string) $row->trip_number, 'travel_expense', $region));
        }
    }

    private function expenseMileage(ExtractionResult $result, string $tenantId, CarbonImmutable $from, CarbonImmutable $to, string $region): void
    {
        $claims = $this->source('exm_mileage_claims', 'mc', $tenantId);

        if ($claims === null) {
            return;
        }

        $rows = $claims
            ->join('exm_lines as l', 'l.id', '=', 'mc.expense_line_id')
            ->join('exm_reports as r', 'r.id', '=', 'l.expense_report_id')
            ->whereIn('r.status', self::ReportStatuses)
            ->whereDate('l.expense_date', '>=', $from->toDateString())
            ->whereDate('l.expense_date', '<=', $to->toDateString())
            ->select(['mc.id', 'l.expense_date', 'mc.distance_km', 'mc.is_round_trip', 'mc.vehicle_class_code', 'r.report_number'])
            ->get();

        foreach ($rows as $row) {
            $result->add($this->mileageCandidate('expense_mileage_claim', (string) $row->id, $this->dateOf($row->expense_date), (string) $row->distance_km, (bool) $row->is_round_trip, (string) ($row->vehicle_class_code ?? ''), (string) $row->report_number, 'expense_management', $region));
        }
    }

    private function travelLegs(ExtractionResult $result, string $tenantId, CarbonImmutable $from, CarbonImmutable $to, string $region): void
    {
        $legs = $this->source('travel_legs', 'lg', $tenantId);

        if ($legs === null) {
            return;
        }

        $rows = $legs
            ->join('travel_trips as t', 't.id', '=', 'lg.trip_id')
            ->whereIn('t.status', self::TripStatuses)
            ->where('lg.booking_status', '!=', 'cancelled')
            ->whereIn('lg.leg_type', ['hotel', 'flight', 'train'])
            ->whereDate('lg.departs_at', '>=', $from->toDateString())
            ->whereDate('lg.departs_at', '<=', $to->toDateString())
            ->select(['lg.id', 'lg.leg_type', 'lg.departs_at', 'lg.arrives_at', 'lg.booked_cost', 'lg.currency', 'lg.provider', 't.number as trip_number'])
            ->get();

        foreach ($rows as $row) {
            $date = $this->dateOf($row->departs_at);

            if ($row->leg_type === 'hotel') {
                $nights = max(1, (int) round(CarbonImmutable::parse((string) $row->departs_at)->startOfDay()->diffInDays(CarbonImmutable::parse((string) $row->arrives_at)->startOfDay())));
                $result->add($this->candidate('business_travel_hotel', (string) $nights, 'night', $date, 'travel_leg', (string) $row->id, (string) $row->trip_number, $region, 'measured', ['source_module' => 'travel_expense', 'leg_type' => 'hotel', 'provider' => $row->provider]));

                continue;
            }

            $distance = $this->estimatedDistance((string) $row->leg_type, $row->booked_cost === null ? '0' : (string) $row->booked_cost, (string) $row->currency);

            if ($distance === null) {
                $result->skip("travel_leg:{$row->id}", 'distance_unavailable');

                continue;
            }

            $type = $row->leg_type === 'train'
                ? 'business_travel_rail'
                : ((float) $distance >= (int) config('sustainability.travel_estimation.long_haul_threshold_km') ? 'business_travel_air_long' : 'business_travel_air');

            $result->add($this->candidate($type, $distance, 'km', $date, 'travel_leg', (string) $row->id, (string) $row->trip_number, $region, 'estimated', [
                'source_module' => 'travel_expense',
                'leg_type' => (string) $row->leg_type,
                'estimation_method' => 'booked_cost_per_km',
                'booked_cost' => (string) $row->booked_cost,
                'currency' => (string) $row->currency,
                'provider' => $row->provider,
            ]));
        }
    }

    /**
     * Distance of a flight or train leg from its booked cost; null without a usable cost.
     */
    private function estimatedDistance(string $legType, string $cost, string $currency): ?string
    {
        if (! in_array($currency, ['EUR', 'CHF'], true) || ! Decimal::isPositive($cost)) {
            return null;
        }

        $perKm = (string) config($legType === 'train' ? 'sustainability.travel_estimation.train_cost_per_km' : 'sustainability.travel_estimation.flight_cost_per_km');

        return Decimal::isPositive($perKm) ? Decimal::round(Decimal::div($cost, $perKm), 2) : null;
    }

    /**
     * @return array<string, mixed>
     */
    private function mileageCandidate(string $sourceType, string $id, string $date, string $distance, bool $roundTrip, string $vehicle, string $document, string $module, string $region): array
    {
        $km = $roundTrip ? Decimal::mul($distance, '2') : $distance;

        return $this->candidate('business_travel_car', $km, 'km', $date, $sourceType, $id, $document, $region, 'measured', ['source_module' => $module, 'round_trip' => $roundTrip, 'vehicle' => $vehicle]);
    }

    /**
     * @param  array<string, mixed>  $metadata
     * @return array<string, mixed>
     */
    private function candidate(string $type, string $quantity, string $unit, string $date, string $sourceType, string $sourceId, string $document, string $region, string $quality, array $metadata): array
    {
        return [
            'activity_type' => $type,
            'quantity' => $quantity,
            'unit' => $unit,
            'activity_date' => $date,
            'region' => $region,
            'source_type' => $sourceType,
            'source_id' => $sourceId,
            'source_document_number' => $document,
            'source_document_date' => $date,
            'site' => null,
            'reference' => $document,
            'data_quality' => $quality,
            'audit_trail_metadata' => $metadata,
        ];
    }
}
