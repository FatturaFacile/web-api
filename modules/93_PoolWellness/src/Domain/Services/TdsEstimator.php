<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Domain\Services;

/**
 * Estimate of the total dissolved solids of a reading that has none, from the dissolved species that were measured:
 * base residue of the fill water + calcium hardness + alkalinity + cyanuric acid + salt.
 */
final class TdsEstimator
{
    /**
     * @param  array{base: float, hardness_factor: float, alkalinity_factor: float, cyanuric_factor: float, salinity_factor: float}  $coefficients
     */
    public function __construct(private readonly array $coefficients) {}

    /**
     * @param  array<string, float|null>  $readings
     */
    public function estimate(array $readings): float
    {
        $c = $this->coefficients;

        $tds = $c['base']
            + $c['hardness_factor'] * (float) ($readings['calcium_hardness_th_mg_l'] ?? 0)
            + $c['alkalinity_factor'] * (float) ($readings['total_alkalinity_tac_mg_l'] ?? 0)
            + $c['cyanuric_factor'] * (float) ($readings['cyanuric_acid_mg_l'] ?? 0)
            + $c['salinity_factor'] * (float) ($readings['salinity_g_l'] ?? 0);

        return round($tds, 0);
    }
}
