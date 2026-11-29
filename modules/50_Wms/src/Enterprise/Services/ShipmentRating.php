<?php

declare(strict_types=1);

namespace Modules\Wms\Enterprise\Services;

use Modules\Inventory\Support\Quantity;
use Modules\Wms\Enterprise\Models\WmsCarrierService;

/**
 * Weights and price of a shipment for one carrier service: the volumetric weight (cm3 / divisor), the chargeable weight
 * (the higher of real and volumetric) and the price of the cheapest rate card row of the zone that covers it.
 */
final class ShipmentRating
{
    /**
     * Volumetric weight in kg of a box of the given volume (m3) under the divisor of a service (cm3 per kg).
     */
    public function volumetricWeight(?string $volumeM3, int $divisor): string
    {
        if ($volumeM3 === null || $divisor <= 0) {
            return '0.000';
        }

        $cubicCentimetres = Quantity::mul($volumeM3, '1000000', 3);

        return Quantity::div($cubicCentimetres, (string) $divisor, 3) ?? '0.000';
    }

    public function chargeable(string $grossKg, string $volumetricKg): string
    {
        return Quantity::max(Quantity::of($grossKg, 3), Quantity::of($volumetricKg, 3), 3);
    }

    /**
     * Price from the rate card, or null when the zone has no row that covers the weight.
     */
    public function price(WmsCarrierService $service, ?string $zone, string $chargeableKg): ?string
    {
        $best = null;

        foreach ((array) $service->rate_card as $row) {
            if ($zone !== null && (string) $row['zone'] !== $zone) {
                continue;
            }

            if (Quantity::compare((string) $row['max_weight_kg'], $chargeableKg) < 0) {
                continue;
            }

            $price = Quantity::of((string) $row['price'], 2);

            if ($best === null || Quantity::compare($price, $best) < 0) {
                $best = $price;
            }
        }

        return $best;
    }
}
