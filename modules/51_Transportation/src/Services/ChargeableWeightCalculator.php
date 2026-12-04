<?php

declare(strict_types=1);

namespace Modules\Transportation\Services;

use Modules\Transportation\Models\TmsCarrier;
use RoundingMode;

/**
 * The weight a carrier charges for: the greatest of the actual weight, the volumetric weight (cubic metres times the kg per cubic metre of the carrier)
 * and the loading meter weight (loading meters times the kg per loading meter of the carrier). A carrier without a divisor or loading meter weight does
 * not charge that component. All values are exact decimals with three decimals.
 */
final class ChargeableWeightCalculator
{
    private const int Scale = 3;

    public function chargeable(TmsCarrier $carrier, string $actualKg, ?string $volumeCbm, ?string $loadingMeters): string
    {
        return $this->greatest(
            $this->round($actualKg),
            $this->volumetric($carrier, $volumeCbm),
            $this->loadingMeterWeight($carrier, $loadingMeters),
        );
    }

    public function volumetric(TmsCarrier $carrier, ?string $volumeCbm): string
    {
        return $this->component($volumeCbm, $carrier->volumetric_kg_per_cbm);
    }

    public function loadingMeterWeight(TmsCarrier $carrier, ?string $loadingMeters): string
    {
        return $this->component($loadingMeters, $carrier->ldm_weight_kg);
    }

    private function component(?string $quantity, ?string $kgPerUnit): string
    {
        if ($quantity === null || $kgPerUnit === null || bccomp((string) $kgPerUnit, '0', 2) <= 0) {
            return '0.000';
        }

        return $this->round(bcmul($quantity, (string) $kgPerUnit, 6));
    }

    private function greatest(string ...$values): string
    {
        $best = '0.000';

        foreach ($values as $value) {
            if (bccomp($value, $best, self::Scale) > 0) {
                $best = $value;
            }
        }

        return $best;
    }

    private function round(string $value): string
    {
        return bcround($value, self::Scale, RoundingMode::HalfAwayFromZero);
    }
}
