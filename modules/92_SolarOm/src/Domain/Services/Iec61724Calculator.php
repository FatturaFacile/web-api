<?php

declare(strict_types=1);

namespace Modules\SolarOm\Domain\Services;

/**
 * The performance and availability formulas of IEC 61724-1 and of the O&M contract. Pure: no database, no clock.
 *
 *   PR      = E_ac / (P_nom * H_poa / G_stc)
 *   PR_corr = E_ac / (P_nom * H_poa / G_stc * (1 + gamma * (T_mod - T_stc)))
 *
 * Energies in kWh, power in kWp, irradiation H_poa in kWh/m2, G_stc in kW/m2, gamma in percent per degree Celsius. The
 * performance ratios are returned in percent.
 */
final class Iec61724Calculator
{
    public function __construct(
        private readonly float $gStc = 1.0,
        private readonly float $tStc = 25.0,
    ) {}

    /**
     * Multiplier of the STC power at a given module temperature (1 at 25 degrees, below 1 when hotter with a negative gamma).
     */
    public function temperatureFactor(?float $moduleTempC, float $gammaPctPerC): float
    {
        if ($moduleTempC === null) {
            return 1.0;
        }

        return 1.0 + ($gammaPctPerC / 100.0) * ($moduleTempC - $this->tStc);
    }

    /**
     * The energy the plant would produce at STC efficiency in the measured irradiation (kWh): P_nom * H_poa / G_stc.
     */
    public function referenceEnergy(float $nominalKwp, float $hPoa): float
    {
        return $nominalKwp * ($hPoa / $this->gStc);
    }

    /**
     * Budget energy: the reference energy reduced by the design performance ratio (percent).
     */
    public function expectedEnergy(float $nominalKwp, float $hPoa, float $designPrPercent): float
    {
        return $this->referenceEnergy($nominalKwp, $hPoa) * ($designPrPercent / 100.0);
    }

    public function performanceRatio(float $acEnergyKwh, float $nominalKwp, float $hPoa): ?float
    {
        $reference = $this->referenceEnergy($nominalKwp, $hPoa);

        return $reference > 0.0 ? ($acEnergyKwh / $reference) * 100.0 : null;
    }

    public function correctedPerformanceRatio(float $acEnergyKwh, float $nominalKwp, float $hPoa, float $temperatureFactor): ?float
    {
        $reference = $this->referenceEnergy($nominalKwp, $hPoa) * $temperatureFactor;

        return $reference > 0.0 ? ($acEnergyKwh / $reference) * 100.0 : null;
    }

    /**
     * Technical availability in percent over the contractual hours: the sunlight hours above the irradiance threshold, without
     * the hours of grid curtailment ordered by the DSO / TSO (teledistacco) and of force majeure.
     *
     * @return array{contractual_hours: float, available_hours: float, availability_percent: float|null}
     */
    public function availability(float $sunlightHours, float $forcedOutageHours, float $dsoCurtailmentHours, float $forceMajeureHours): array
    {
        $contractual = max(0.0, $sunlightHours - $dsoCurtailmentHours - $forceMajeureHours);
        $outage = min($contractual, max(0.0, $forcedOutageHours));
        $available = $contractual - $outage;

        return [
            'contractual_hours' => round($contractual, 2),
            'available_hours' => round($available, 2),
            'availability_percent' => $contractual > 0.0 ? round($available / $contractual * 100.0, 3) : null,
        ];
    }

    /**
     * The energy lost against the temperature corrected budget, without the share of the day spent curtailed by the grid operator.
     */
    public function lostProduction(float $temperatureCorrectedExpectedKwh, float $actualKwh, float $sunlightHours, float $dsoCurtailmentHours, float $forceMajeureHours): float
    {
        $excluded = $sunlightHours > 0.0 ? min(1.0, ($dsoCurtailmentHours + $forceMajeureHours) / $sunlightHours) : 0.0;

        return max(0.0, $temperatureCorrectedExpectedKwh * (1.0 - $excluded) - $actualKwh);
    }

    /**
     * Liquidated damages or bonus of a period against the guaranteed availability.
     *
     * Penalty: shortfall points / 100 * budget energy * tariff * penalty multiplier.
     * Bonus: the points above the bonus threshold (the guarantee when none is set) / 100 * budget energy * tariff * bonus multiplier.
     *
     * @return array{kind: string, points: float, amount: float}
     */
    public function settleSla(
        ?float $achievedPercent,
        float $guaranteedPercent,
        float $budgetEnergyKwh,
        float $tariff,
        float $penaltyMultiplier,
        float $bonusMultiplier,
        ?float $bonusThresholdPercent = null,
    ): array {
        if ($achievedPercent === null) {
            return ['kind' => 'none', 'points' => 0.0, 'amount' => 0.0];
        }

        $energyValue = $budgetEnergyKwh * $tariff;

        if ($achievedPercent < $guaranteedPercent) {
            $points = $guaranteedPercent - $achievedPercent;

            return ['kind' => 'penalty', 'points' => round($points, 3), 'amount' => round($points / 100.0 * $energyValue * $penaltyMultiplier, 2)];
        }

        $threshold = $bonusThresholdPercent ?? $guaranteedPercent;

        if ($achievedPercent > $threshold) {
            $points = $achievedPercent - $threshold;

            return ['kind' => 'bonus', 'points' => round($points, 3), 'amount' => round($points / 100.0 * $energyValue * $bonusMultiplier, 2)];
        }

        return ['kind' => 'none', 'points' => 0.0, 'amount' => 0.0];
    }
}
