<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Domain\Services;

use Modules\DangerousGoods\Domain\ValueObjects\AdrLine;
use Modules\DangerousGoods\Domain\ValueObjects\PointsResult;

/**
 * The 1,000 point rule (ADR 1.1.3.6) over the lines of a transport unit (a delivery note, an order draft or the aggregate of a multi-drop tour).
 *
 * Each line is multiplied by the factor of its transport category (1 x 50, 2 x 3, 3 x 1, 4 x 0); category 0 has no factor, any quantity of it requires
 * the full ADR. The limited (ADR 3.4) and excepted (ADR 3.5) quantities stay out of the sum, their gross mass is tracked apart. The sum is exempt up to and
 * including the threshold and subject to the full ADR above it. The most restrictive tunnel code of the loaded goods is reported with the result.
 */
final class Adr1000PointsCalculator
{
    /**
     * @param  array<int, int>  $multipliers  transport category (1 to 4) => multiplier
     */
    public function __construct(
        private readonly TunnelCodeResolver $tunnels = new TunnelCodeResolver,
        private readonly float $threshold = 1000.0,
        private readonly array $multipliers = [1 => 50, 2 => 3, 3 => 1, 4 => 0],
        private readonly float $limitedQuantityGrossLimitKg = 8000.0,
        private readonly float $limitedQuantityGrossFactor = 1.0,
    ) {}

    /**
     * @param  array<string, mixed>  $config  the dangerous_goods configuration
     */
    public static function fromConfig(array $config): self
    {
        $points = (array) ($config['points'] ?? []);

        return new self(
            new TunnelCodeResolver((array) ($config['tunnel_hierarchy'] ?? ['B', 'B/C', 'B/D', 'B/E', 'C', 'C/D', 'C/E', 'D', 'D/E', 'E', '-'])),
            (float) ($points['threshold'] ?? 1000),
            (array) ($points['multipliers'] ?? [1 => 50, 2 => 3, 3 => 1, 4 => 0]),
            (float) ($points['limited_quantity_gross_limit_kg'] ?? 8000),
            (float) ($points['limited_quantity_gross_factor'] ?? 1.0),
        );
    }

    /**
     * @param  list<AdrLine>  $lines
     */
    public function calculate(array $lines): PointsResult
    {
        $breakdown = [];

        foreach ([0, 1, 2, 3, 4] as $category) {
            $breakdown[$category] = [
                'category' => $category,
                'multiplier' => $category === 0 ? null : ($this->multipliers[$category] ?? 0),
                'net_quantity' => 0.0,
                'points' => 0.0,
                'lines' => 0,
            ];
        }

        $total = 0.0;
        $limitedGrossKg = 0.0;
        $hasCategoryZero = false;
        $tunnelCodes = [];
        $details = [];
        $warnings = [];

        foreach ($lines as $line) {
            $category = $line->transportCategory;
            $unknownCategory = ! array_key_exists($category, $breakdown);

            if ($unknownCategory) {
                // An unclassified line is treated like category 0 (the strictest) until the catalogue entry is fixed.
                $warnings[] = ['code' => 'INVALID_TRANSPORT_CATEGORY', 'context' => ['line' => $line->key, 'un_number' => $line->unNumber, 'category' => $category]];
                $category = 0;
            }

            if ($line->needsDensity()) {
                $warnings[] = ['code' => 'DENSITY_MISSING', 'context' => ['line' => $line->key, 'un_number' => $line->unNumber]];
            }

            $net = $line->netQuantity();

            if ($line->isExemptedQuantity()) {
                $limitedGrossKg += $line->netMassKg() * $this->limitedQuantityGrossFactor;
                $details[] = ['key' => $line->key, 'label' => $line->label, 'category' => $category, 'net_quantity' => $net, 'points' => null, 'exempted_quantity' => true];

                continue;
            }

            if ($net <= 0.0) {
                continue;
            }

            $multiplier = $category === 0 ? null : ($this->multipliers[$category] ?? 0);
            $points = $multiplier === null ? 0.0 : round($net * $multiplier, 6);

            if ($category === 0) {
                $hasCategoryZero = true;
            }

            $total += $points;
            $breakdown[$category]['net_quantity'] = round($breakdown[$category]['net_quantity'] + $net, 6);
            $breakdown[$category]['points'] = round($breakdown[$category]['points'] + $points, 6);
            $breakdown[$category]['lines']++;
            $tunnelCodes[] = $line->tunnelCode;
            $details[] = ['key' => $line->key, 'label' => $line->label, 'category' => $category, 'net_quantity' => $net, 'points' => $points, 'exempted_quantity' => false];
        }

        $total = round($total, 3);
        $requiresFullAdr = $hasCategoryZero || $total > $this->threshold;
        $limitedGrossKg = round($limitedGrossKg, 3);
        $limitedExceeded = $limitedGrossKg > $this->limitedQuantityGrossLimitKg;
        $requirements = [];

        if ($hasCategoryZero) {
            $warnings[] = ['code' => 'CATEGORY_ZERO_PRESENT', 'context' => []];
        }

        if ($requiresFullAdr) {
            $warnings[] = ['code' => 'FULL_ADR_REQUIRED', 'context' => ['total_points' => $total, 'threshold' => $this->threshold]];
            $requirements = ['ORANGE_PLATES', 'ADR_EQUIPMENT_KIT', 'WRITTEN_INSTRUCTIONS', 'DRIVER_CFP_ADR'];
        }

        if ($limitedExceeded) {
            $warnings[] = ['code' => 'LQ_GROSS_MASS_EXCEEDED', 'context' => ['gross_kg' => $limitedGrossKg, 'limit_kg' => $this->limitedQuantityGrossLimitKg]];

            if (! in_array('ORANGE_PLATES', $requirements, true)) {
                $requirements[] = 'ORANGE_PLATES';
            }
        }

        return new PointsResult(
            totalPoints: $total,
            requiresFullAdr: $requiresFullAdr,
            hasCategoryZero: $hasCategoryZero,
            categoryBreakdown: $breakdown,
            lines: $details,
            restrictiveTunnelCode: $this->tunnels->mostRestrictive($tunnelCodes),
            limitedQuantityGrossKg: $limitedGrossKg,
            limitedQuantityLimitExceeded: $limitedExceeded,
            warnings: $warnings,
            requirements: $requirements,
            threshold: $this->threshold,
        );
    }
}
