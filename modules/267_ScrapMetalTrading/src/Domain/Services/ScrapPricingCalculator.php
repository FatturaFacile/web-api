<?php

declare(strict_types=1);

namespace Modules\ScrapMetalTrading\Domain\Services;

use Modules\ScrapMetalTrading\Domain\ValueObjects\LmePriceQuote;
use Modules\ScrapMetalTrading\Domain\ValueObjects\WeightMeasurement;
use Modules\ScrapMetalTrading\Models\LmeFixingContract;

final class ScrapPricingCalculator
{
    /**
     * Calculate payable weight and line total for a scrap metal item.
     *
     * @return array{payable_kg: float, unit_price_per_kg: float, line_total: float}
     */
    public function calculateItem(
        float $grossItemKg,
        float $impurityDeductionPct,
        float $yieldPct,
        string $pricingSource,
        string $currency,
        ?LmePriceQuote $lmeQuote = null,
        ?LmeFixingContract $fixingContract = null,
        ?float $manualUnitPricePerKg = null,
    ): array {
        $measurement = new WeightMeasurement(
            grossKg: $grossItemKg,
            tareKg: 0.0,
            impurityDeductionPct: $impurityDeductionPct,
            yieldPct: $yieldPct,
        );

        $unitPricePerKg = match ($pricingSource) {
            'FIXING_CONTRACT' => $fixingContract !== null
                ? round($fixingContract->fixed_price_per_ton / 1000.0, 4)
                : ($manualUnitPricePerKg ?? 0.0),
            'LME_SPOT' => $lmeQuote !== null
                ? $lmeQuote->pricePerKgInCurrency($currency)
                : ($manualUnitPricePerKg ?? 0.0),
            default => round($manualUnitPricePerKg ?? 0.0, 4),
        };

        $lineTotal = round($measurement->payableNetKg * $unitPricePerKg, 2);

        return [
            'payable_kg' => $measurement->payableNetKg,
            'unit_price_per_kg' => $unitPricePerKg,
            'line_total' => $lineTotal,
        ];
    }
}
