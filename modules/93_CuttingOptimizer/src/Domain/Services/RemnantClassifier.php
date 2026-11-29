<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Domain\Services;

use Modules\CuttingOptimizer\Domain\Values\CuttingParams;
use Modules\CuttingOptimizer\Domain\Values\StockUnit;

/**
 * Classifies a free rectangle of a sheet as a reusable remnant (green) or scrap (red) with the minimum remnant size, and carries the surface
 * defect boxes that fall inside it (in the coordinates of the new remnant).
 */
final class RemnantClassifier
{
    private const float EPS = 1.0e-6;

    /**
     * @return array{x: float, y: float, length: float, width: float, reusable: bool, defects: list<array<string, float>>}
     */
    public static function classify(StockUnit $stock, CuttingParams $p, float $x, float $y, float $w, float $h): array
    {
        $long = max($w, $h);
        $short = min($w, $h);
        $thicknessOk = $p->minRemnantHeight <= 0 || $stock->thickness <= 0 || $stock->thickness >= $p->minRemnantHeight - self::EPS;
        $reusable = $long >= $p->minRemnantLength - self::EPS && $short >= $p->minRemnantWidth - self::EPS && $thicknessOk;
        $defects = [];

        foreach ($stock->defects as $d) {
            if ($d['x'] < $x + $w && $x < $d['x'] + $d['width'] && $d['y'] < $y + $h && $y < $d['y'] + $d['height']) {
                $defects[] = [
                    'x' => round(max($d['x'], $x) - $x, 3),
                    'y' => round(max($d['y'], $y) - $y, 3),
                    'width' => round(min($d['x'] + $d['width'], $x + $w) - max($d['x'], $x), 3),
                    'height' => round(min($d['y'] + $d['height'], $y + $h) - max($d['y'], $y), 3),
                ];
            }
        }

        return ['x' => round($x, 3), 'y' => round($y, 3), 'length' => round($w, 3), 'width' => round($h, 3), 'reusable' => $reusable, 'defects' => $defects];
    }

    /**
     * Area based metrics of a 2D pattern.
     *
     * @param  list<array<string, mixed>>  $placements
     * @param  list<array<string, mixed>>  $cuts
     * @param  list<array<string, mixed>>  $remnants
     * @return array<string, mixed>
     */
    public static function pattern(StockUnit $stock, array $placements, array $cuts, array $remnants): array
    {
        $area = max($stock->area(), 1.0);
        $placed = array_sum(array_map(static fn (array $pl): float => (float) ($pl['area'] ?? $pl['width'] * $pl['height']), $placements));
        $reusable = array_sum(array_map(static fn (array $r): float => $r['reusable'] ? $r['length'] * $r['width'] : 0.0, $remnants));
        $yield = $placed / $area * 100;
        $reusablePercent = $reusable / $area * 100;

        return [
            'stock' => $stock, 'placements' => $placements, 'cuts' => $cuts, 'remnants' => $remnants,
            'yield' => round($yield, 3), 'reusable' => round($reusablePercent, 3), 'scrap' => round(max(0.0, 100.0 - $yield - $reusablePercent), 3),
        ];
    }
}
