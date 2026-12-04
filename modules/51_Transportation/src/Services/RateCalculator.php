<?php

declare(strict_types=1);

namespace Modules\Transportation\Services;

use Illuminate\Support\Carbon;
use Modules\Transportation\Models\TmsCarrier;
use Modules\Transportation\Models\TmsTariffBand;
use Modules\Transportation\Models\TmsTariffSurcharge;
use Modules\Transportation\Models\TmsTariffTable;
use Modules\Transportation\Models\TmsTransportOrder;
use RoundingMode;

/**
 * Prices a shipment with the tariff tables of a carrier. Among the active tables valid on the date (newest first) the first
 * one with a band that fits wins; inside a table the most specific band wins (origin and destination zone, then destination
 * zone, then origin zone, then any zone). A band covers a weight and a distance range with its lower bound included and its
 * upper bound excluded. The amount is the fixed amount plus the price per kg and per km the rate basis allows, raised to the
 * minimum charge of the table, plus the fuel surcharge of the table and the typed surcharges of the carrier (percent of the base amount
 * or fixed; adr, tail_lift, island and toll only when the shipment asks for them, fuel and other always). All amounts are exact decimals rounded
 * half away from zero to cents. A shipment of a transport order is priced on its chargeable weight and on the zones its postcodes resolve to.
 */
final class RateCalculator
{
    public function __construct(private readonly ChargeableWeightCalculator $weights, private readonly ZoneResolver $zones) {}

    /**
     * Prices a transport order: chargeable weight of the carrier, the zone of each postcode (the free-text zone of the order stays the fallback) and
     * the surcharges the order asks for (its surcharge types, plus adr when it carries dangerous goods).
     *
     * @return array{carrier_id: string, carrier_name: string, tariff_table_id: string, tariff_band_id: string, currency: string, fixed_amount: string, weight_amount: string, distance_amount: string, minimum_applied: bool, base_amount: string, fuel_surcharge: string, surcharges: list<array{type: string, calc_mode: string, label: string|null, amount: string}>, surcharge_total: string, total_amount: string, rank: int|null}|null
     */
    public function rateOrder(TmsCarrier $carrier, TmsTransportOrder $order, Carbon|string $date, ?string $currency = null): ?array
    {
        return $this->rate(
            $carrier,
            $this->orderChargeableWeight($carrier, $order),
            $order->distance_km !== null ? (string) $order->distance_km : null,
            $this->zones->resolve((string) $carrier->tenant_id, $order->getAttribute('origin_country'), $order->getAttribute('origin_postcode')) ?? $order->origin_zone,
            $this->zones->resolve((string) $carrier->tenant_id, $order->getAttribute('destination_country'), $order->getAttribute('destination_postcode')) ?? $order->destination_zone,
            $date,
            $currency,
            $this->orderSurchargeTypes($order),
        );
    }

    /**
     * The weight the carrier charges for the order.
     */
    public function orderChargeableWeight(TmsCarrier $carrier, TmsTransportOrder $order): string
    {
        $loadingMeters = $order->getAttribute('loading_meters');

        return $this->weights->chargeable($carrier, (string) $order->weight_kg, (string) $order->volume_cbm, $loadingMeters !== null ? (string) $loadingMeters : null);
    }

    /**
     * @return list<string>
     */
    public function orderSurchargeTypes(TmsTransportOrder $order): array
    {
        $types = array_values(array_filter((array) ($order->getAttribute('surcharge_types') ?? []), 'is_string'));

        if ((bool) $order->getAttribute('adr_has_dangerous_goods')) {
            $types[] = 'adr';
        }

        return array_values(array_unique($types));
    }

    /**
     * The weight the carrier charges for a shipment of the given actual weight, volume and loading meters.
     */
    public function chargeableWeight(TmsCarrier $carrier, string $weightKg, ?string $volumeCbm, ?string $loadingMeters): string
    {
        return $this->weights->chargeable($carrier, $weightKg, $volumeCbm, $loadingMeters);
    }

    /**
     * The zone code of an address, or null when no prefix matches.
     */
    public function zoneOf(string $tenantId, ?string $country, ?string $postcode): ?string
    {
        return $this->zones->resolve($tenantId, $country, $postcode);
    }

    /**
     * @return array{carrier_id: string, carrier_name: string, tariff_table_id: string, tariff_band_id: string, currency: string, fixed_amount: string, weight_amount: string, distance_amount: string, minimum_applied: bool, base_amount: string, fuel_surcharge: string, surcharges: list<array{type: string, calc_mode: string, label: string|null, amount: string}>, surcharge_total: string, total_amount: string, rank: int|null}|null
     */
    public function rate(TmsCarrier $carrier, string $weightKg, ?string $distanceKm, ?string $originZone, ?string $destinationZone, Carbon|string $date, ?string $currency = null, array $requestedSurcharges = []): ?array
    {
        $day = Carbon::parse($date)->toDateString();
        $tables = TmsTariffTable::query()
            ->where('tenant_id', $carrier->tenant_id)
            ->where('carrier_id', $carrier->id)
            ->where('is_active', true)
            ->whereDate('valid_from', '<=', $day)
            ->where(static fn ($query) => $query->whereNull('valid_to')->orWhereDate('valid_to', '>=', $day))
            ->when($currency !== null, static fn ($query) => $query->where('currency', $currency))
            ->orderByDesc('valid_from')
            ->orderBy('id')
            ->get();

        foreach ($tables as $table) {
            $band = $this->bestBand($table, $weightKg, $distanceKm, $originZone, $destinationZone);

            if ($band !== null) {
                return $this->price($carrier, $table, $band, $weightKg, $distanceKm, $requestedSurcharges);
            }
        }

        return null;
    }

    /**
     * The offer of every active carrier that can price the shipment, cheapest first (ties by carrier name).
     *
     * @return list<array{carrier_id: string, carrier_name: string, tariff_table_id: string, tariff_band_id: string, currency: string, fixed_amount: string, weight_amount: string, distance_amount: string, minimum_applied: bool, base_amount: string, fuel_surcharge: string, surcharges: list<array{type: string, calc_mode: string, label: string|null, amount: string}>, surcharge_total: string, total_amount: string, rank: int|null}>
     */
    public function compare(string $tenantId, string $weightKg, ?string $distanceKm, ?string $originZone, ?string $destinationZone, Carbon|string $date, string $currency, array $requestedSurcharges = []): array
    {
        $offers = [];

        foreach (TmsCarrier::query()->where('tenant_id', $tenantId)->where('is_active', true)->orderBy('name')->get() as $carrier) {
            $offer = $this->rate($carrier, $weightKg, $distanceKm, $originZone, $destinationZone, $date, $currency, $requestedSurcharges);

            if ($offer !== null) {
                $offers[] = $offer;
            }
        }

        usort($offers, static fn (array $left, array $right): int => bccomp($left['total_amount'], $right['total_amount'], 2) ?: strcmp($left['carrier_name'], $right['carrier_name']));

        foreach ($offers as $index => $offer) {
            $offers[$index]['rank'] = $index + 1;
        }

        return $offers;
    }

    private function bestBand(TmsTariffTable $table, string $weightKg, ?string $distanceKm, ?string $originZone, ?string $destinationZone): ?TmsTariffBand
    {
        $needsDistance = in_array($table->rate_basis, ['distance', 'weight_distance'], true);

        if ($needsDistance && $distanceKm === null) {
            return null;
        }

        $best = null;
        $bestScore = -1;

        foreach (TmsTariffBand::query()->where('tenant_id', $table->tenant_id)->where('tariff_table_id', $table->id)->orderBy('weight_from_kg')->orderBy('id')->get() as $band) {
            if ($band->origin_zone !== null && $band->origin_zone !== $originZone) {
                continue;
            }

            if ($band->destination_zone !== null && $band->destination_zone !== $destinationZone) {
                continue;
            }

            if (! $this->within($weightKg, (string) $band->weight_from_kg, $band->weight_to_kg !== null ? (string) $band->weight_to_kg : null, 3)) {
                continue;
            }

            if ($distanceKm !== null && ! $this->within($distanceKm, (string) $band->distance_from_km, $band->distance_to_km !== null ? (string) $band->distance_to_km : null, 2)) {
                continue;
            }

            $score = ($band->origin_zone !== null ? 1 : 0) + ($band->destination_zone !== null ? 2 : 0);

            if ($score > $bestScore) {
                $best = $band;
                $bestScore = $score;
            }
        }

        return $best;
    }

    /**
     * Whether from <= value < to (open ended without upper bound).
     */
    private function within(string $value, string $from, ?string $to, int $scale): bool
    {
        return bccomp($value, $from, $scale) >= 0 && ($to === null || bccomp($value, $to, $scale) < 0);
    }

    /**
     * @return array{carrier_id: string, carrier_name: string, tariff_table_id: string, tariff_band_id: string, currency: string, fixed_amount: string, weight_amount: string, distance_amount: string, minimum_applied: bool, base_amount: string, fuel_surcharge: string, surcharges: list<array{type: string, calc_mode: string, label: string|null, amount: string}>, surcharge_total: string, total_amount: string, rank: int|null}
     */
    private function price(TmsCarrier $carrier, TmsTariffTable $table, TmsTariffBand $band, string $weightKg, ?string $distanceKm, array $requestedSurcharges): array
    {
        $basis = $table->rate_basis;
        $fixed = $this->cents((string) $band->fixed_amount);
        $weightAmount = in_array($basis, ['weight', 'weight_distance'], true) ? $this->cents(bcmul((string) $band->price_per_kg, $weightKg, 8)) : '0.00';
        $distanceAmount = in_array($basis, ['distance', 'weight_distance'], true) && $distanceKm !== null ? $this->cents(bcmul((string) $band->price_per_km, $distanceKm, 8)) : '0.00';

        $base = bcadd(bcadd($fixed, $weightAmount, 2), $distanceAmount, 2);
        $minimum = $this->cents((string) $table->minimum_charge);
        $minimumApplied = bccomp($base, $minimum, 2) < 0;

        if ($minimumApplied) {
            $base = $minimum;
        }

        $fuel = $this->cents(bcdiv(bcmul($base, (string) $table->fuel_surcharge_percent, 8), '100', 8));
        [$surcharges, $surchargeTotal] = $this->typedSurcharges($carrier, $table, $base, $requestedSurcharges);

        return [
            'carrier_id' => $carrier->id,
            'carrier_name' => $carrier->name,
            'tariff_table_id' => $table->id,
            'tariff_band_id' => $band->id,
            'currency' => $table->currency,
            'fixed_amount' => $fixed,
            'weight_amount' => $weightAmount,
            'distance_amount' => $distanceAmount,
            'minimum_applied' => $minimumApplied,
            'base_amount' => $base,
            'fuel_surcharge' => $fuel,
            'surcharges' => $surcharges,
            'surcharge_total' => $surchargeTotal,
            'total_amount' => bcadd(bcadd($base, $fuel, 2), $surchargeTotal, 2),
            'rank' => null,
        ];
    }

    /**
     * The active surcharges of the carrier that apply to the shipment (the ones of the carrier and the ones of this table), each rounded to cents.
     *
     * @param  list<string>  $requested
     * @return array{0: list<array{type: string, calc_mode: string, label: string|null, amount: string}>, 1: string}
     */
    private function typedSurcharges(TmsCarrier $carrier, TmsTariffTable $table, string $base, array $requested): array
    {
        $applied = [];
        $total = '0.00';

        $rows = TmsTariffSurcharge::query()
            ->where('tenant_id', $carrier->tenant_id)
            ->where('carrier_id', $carrier->id)
            ->where('is_active', true)
            ->where(static fn ($query) => $query->whereNull('tariff_table_id')->orWhere('tariff_table_id', $table->id))
            ->orderBy('surcharge_type')
            ->orderBy('id')
            ->get();

        foreach ($rows as $row) {
            if (in_array($row->surcharge_type, TmsTariffSurcharge::OnRequest, true) && ! in_array($row->surcharge_type, $requested, true)) {
                continue;
            }

            $amount = $row->calc_mode === TmsTariffSurcharge::Percent
                ? $this->cents(bcdiv(bcmul($base, (string) $row->value, 8), '100', 8))
                : $this->cents((string) $row->value);

            $applied[] = ['type' => $row->surcharge_type, 'calc_mode' => $row->calc_mode, 'label' => $row->label, 'amount' => $amount];
            $total = bcadd($total, $amount, 2);
        }

        return [$applied, $total];
    }

    private function cents(string $value): string
    {
        return bcround($value, 2, RoundingMode::HalfAwayFromZero);
    }
}
