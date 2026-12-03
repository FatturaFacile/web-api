<?php

declare(strict_types=1);

namespace Modules\Sustainability\Services;

use Modules\Sustainability\Support\Decimal;

/**
 * The GHG Protocol calculation engine: pure functions on exact decimal strings, with no database access.
 *
 *  - CO2e (kg) = activity quantity x emission factor (kgCO2e per unit);
 *  - Scope 2 dual reporting: the location-based result uses the grid average factor, the market-based result uses the
 *    supplier-specific factor, zero for a guarantee of origin or a renewable tariff, or the residual mix of the library, and
 *    falls back to the location-based factor when none is known;
 *  - tonne-kilometres of a shipment, and the intensity ratios (per million of revenue, per unit of revenue, per FTE).
 */
final class GhgCalculationService
{
    /**
     * @return array{co2e_kg: string, market_based_co2e_kg: string|null, formula: array<string, string>}
     */
    public function calculate(string $quantity, string $factorValue, string $unit, int $scope, ?string $residualMixFactor = null, bool $renewableCertificate = false, ?string $supplierFactor = null): array
    {
        $co2e = Decimal::round(Decimal::mul($quantity, $factorValue), 4);
        $rounded = Decimal::round($quantity, 4);

        return [
            'co2e_kg' => $co2e,
            'market_based_co2e_kg' => $scope === 2 ? $this->marketBased($quantity, $factorValue, $residualMixFactor, $renewableCertificate, $supplierFactor) : null,
            'formula' => [
                'activity_quantity' => $rounded,
                'unit' => $unit,
                'kg_co2e_per_unit' => $factorValue,
                'co2e_kg' => $co2e,
                'expression' => "{$rounded} {$unit} x {$factorValue} kgCO2e/{$unit} = {$co2e} kgCO2e",
            ],
        ];
    }

    /**
     * Scope 2 market-based CO2e (kg): zero with a guarantee of origin or any renewable certificate, otherwise the supplier
     * factor, then the residual mix, then the location-based factor.
     */
    public function marketBased(string $quantity, string $locationFactor, ?string $residualMixFactor, bool $renewableCertificate, ?string $supplierFactor): string
    {
        if ($renewableCertificate) {
            return '0.0000';
        }

        return Decimal::round(Decimal::mul($quantity, $supplierFactor ?? $residualMixFactor ?? $locationFactor), 4);
    }

    /**
     * Tonne-kilometres of a shipment: distance (km) x weight (kg) / 1000.
     */
    public function tonneKilometres(string $distanceKm, string $weightKg): string
    {
        return Decimal::round(Decimal::div(Decimal::mul($distanceKm, $weightKg), '1000'), 4);
    }

    /**
     * Emission intensity: tCO2e per million of revenue, per unit of revenue and per FTE; null for a missing or zero
     * denominator.
     *
     * @return array{tco2e_per_million_revenue: string|null, tco2e_per_revenue: string|null, tco2e_per_fte: string|null}
     */
    public function intensity(string $totalKg, ?string $revenue, ?string $fte): array
    {
        $tonnes = Decimal::div($totalKg, '1000');
        $hasRevenue = $revenue !== null && Decimal::isPositive($revenue);

        return [
            'tco2e_per_million_revenue' => $hasRevenue ? Decimal::round(Decimal::div($tonnes, Decimal::div($revenue, '1000000')), 3) : null,
            'tco2e_per_revenue' => $hasRevenue ? Decimal::round(Decimal::div($tonnes, $revenue), 9) : null,
            'tco2e_per_fte' => $fte !== null && Decimal::isPositive($fte) ? Decimal::round(Decimal::div($tonnes, $fte), 3) : null,
        ];
    }
}
