<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Domain\Services;

use Modules\CuttingOptimizer\Domain\Values\CuttingParams;
use Modules\CuttingOptimizer\Domain\Values\Piece;
use Modules\CuttingOptimizer\Domain\Values\SolveResult;
use Modules\CuttingOptimizer\Domain\Values\StockUnit;

/**
 * 2D guillotine solver for rectangular parts (wood / MDF, glass, stone): shelf best-fit decreasing with edge-to-edge cuts.
 *
 * Stage 1 rips the sheet into full width strips (shelves), stage 2 cross-cuts every strip into columns and stage 3 trims the strip above a part
 * that is lower than its strip. Cuts are numbered in machine order. Grain is enforced when asked (Horizontal = length along the sheet X axis,
 * Vertical = length across it), parts avoid the mapped surface defect boxes and the free rectangles left over are classified as reusable
 * remnants or scrap with the minimum remnant size.
 */
final class GuillotineCuttingSolver
{
    private const float EPS = 1.0e-6;

    /**
     * @param  list<Piece>  $pieces
     * @param  list<StockUnit>  $stocks
     */
    public function solve(array $pieces, array $stocks, CuttingParams $params): SolveResult
    {
        $remaining = array_values(array_filter($pieces, static fn (Piece $piece): bool => $piece->length > 0 && $piece->width > 0));
        $unplaced = array_values(array_filter($pieces, static fn (Piece $piece): bool => ! ($piece->length > 0 && $piece->width > 0)));
        usort($remaining, static fn (Piece $a, Piece $b): int => max($b->length, $b->width) <=> max($a->length, $a->width) ?: $b->area() <=> $a->area() ?: $a->index <=> $b->index);

        $available = [];

        foreach ($stocks as $stock) {
            $available[$stock->key] = $stock->available;
        }

        $patterns = [];

        while ($remaining !== []) {
            $best = null;
            $bestScore = null;

            foreach (StockSelector::pools($stocks, $available, $params) as $pool) {
                foreach ($pool as $stock) {
                    $layout = $this->fillSheet($stock, $remaining, $params);

                    if ($layout === null) {
                        continue;
                    }

                    $score = StockSelector::score($stock, $layout['used_area']);

                    if ($bestScore === null || $score < $bestScore) {
                        $bestScore = $score;
                        $best = [$stock, $layout];
                    }
                }

                if ($best !== null) {
                    break;
                }
            }

            if ($best === null) {
                $unplaced[] = array_shift($remaining);

                continue;
            }

            [$stock, $layout] = $best;
            StockSelector::consume($stock, $available);
            $patterns[] = $this->pattern($stock, $layout, $params);

            foreach ($layout['indexes'] as $index) {
                unset($remaining[$index]);
            }

            $remaining = array_values($remaining);
        }

        return new SolveResult($patterns, $unplaced);
    }

    /**
     * @return list<array{0: float, 1: float, 2: float}> [x extent, y extent, rotation]
     */
    private function orientations(Piece $piece, CuttingParams $p): array
    {
        $straight = [$piece->length, $piece->width, 0.0];
        $turned = [$piece->width, $piece->length, 90.0];

        if ($p->enforceGrain && $piece->grain === 'Horizontal') {
            return [$straight];
        }

        if ($p->enforceGrain && $piece->grain === 'Vertical') {
            return [$turned];
        }

        return $p->allow90 ? [$straight, $turned] : [$straight];
    }

    /**
     * @param  list<array{x: float, y: float, width: float, height: float}>  $defects
     */
    private function freeX(float $x, float $y, float $w, float $h, array $defects, float $maxX): ?float
    {
        for ($guard = 0; $guard < 64; $guard++) {
            $moved = false;

            foreach ($defects as $d) {
                if ($x < $d['x'] + $d['width'] - self::EPS && $x + $w > $d['x'] + self::EPS && $y < $d['y'] + $d['height'] - self::EPS && $y + $h > $d['y'] + self::EPS) {
                    $x = $d['x'] + $d['width'];
                    $moved = true;
                }
            }

            if (! $moved) {
                return $x + $w <= $maxX + self::EPS ? $x : null;
            }
        }

        return null;
    }

    /**
     * @param  list<Piece>  $remaining
     * @return array{shelves: list<array<string, mixed>>, indexes: list<int>, used_area: float}|null
     */
    private function fillSheet(StockUnit $stock, array $remaining, CuttingParams $p): ?array
    {
        $minX = $p->headTrim;
        $minY = $p->headTrim;
        $maxX = $stock->length - $p->tailTrim;
        $maxY = $stock->width - $p->tailTrim;

        if ($maxX <= $minX || $maxY <= $minY) {
            return null;
        }

        $left = $remaining;
        $shelves = [];
        $y = $minY;
        $indexes = [];
        $usedArea = 0.0;

        while ($left !== [] && $y < $maxY - self::EPS) {
            $shelf = ['y' => $y, 'h' => 0.0, 'items' => []];
            $cursor = $minX;
            $first = true;

            foreach ($left as $idx => $piece) {
                $choice = null;

                foreach ($this->orientations($piece, $p) as [$w, $h, $rot]) {
                    if ($first) {
                        if ($h > $maxY - $y + self::EPS || $w > $maxX - $minX + self::EPS) {
                            continue;
                        }

                        $x = $this->freeX($minX, $y, $w, $h, $stock->defects, $maxX);

                        if ($x !== null && ($choice === null || $h < $choice['h'])) {
                            $choice = ['x' => $x, 'w' => $w, 'h' => $h, 'rot' => $rot];
                        }

                        continue;
                    }

                    if ($h > $shelf['h'] + self::EPS) {
                        continue;
                    }

                    $x = $this->freeX($cursor, $y, $w, $h, $stock->defects, $maxX);

                    if ($x !== null && ($choice === null || $h > $choice['h'])) {
                        $choice = ['x' => $x, 'w' => $w, 'h' => $h, 'rot' => $rot];
                    }
                }

                if ($choice === null) {
                    continue;
                }

                if ($first) {
                    $shelf['h'] = $choice['h'];
                    $first = false;
                }

                $shelf['items'][] = ['idx' => $idx, 'piece' => $piece, 'x' => $choice['x'], 'y' => $y, 'w' => $choice['w'], 'h' => $choice['h'], 'rot' => $choice['rot']];
                $cursor = $choice['x'] + $choice['w'] + $p->kerf;
                $usedArea += $choice['w'] * $choice['h'];
                $indexes[] = $idx;
                unset($left[$idx]);
            }

            if ($first) {
                break;
            }

            $shelves[] = $shelf;
            $y += $shelf['h'] + $p->kerf;
        }

        return $shelves === [] ? null : ['shelves' => $shelves, 'indexes' => $indexes, 'used_area' => $usedArea];
    }

    /**
     * @param  array{shelves: list<array<string, mixed>>, indexes: list<int>, used_area: float}  $layout
     * @return array<string, mixed>
     */
    private function pattern(StockUnit $stock, array $layout, CuttingParams $p): array
    {
        $minX = $p->headTrim;
        $maxX = $stock->length - $p->tailTrim;
        $maxY = $stock->width - $p->tailTrim;
        $placements = [];
        $cuts = [];
        $remnants = [];
        $sequence = 1;
        $lastShelfEnd = $p->headTrim;

        foreach ($layout['shelves'] as $shelf) {
            $cuts[] = ['sequence' => $sequence++, 'stage' => 1, 'orientation' => 'H', 'position' => round($shelf['y'] + $shelf['h'], 3), 'from' => 0.0, 'to' => $stock->length];
            $previous = $minX - $p->kerf;

            usort($shelf['items'], static fn (array $a, array $b): int => $a['x'] <=> $b['x']);

            foreach ($shelf['items'] as $item) {
                if ($item['x'] - ($previous + $p->kerf) > 0.5) {
                    $cuts[] = ['sequence' => $sequence++, 'stage' => 2, 'orientation' => 'V', 'position' => round($item['x'], 3), 'from' => round($shelf['y'], 3), 'to' => round($shelf['y'] + $shelf['h'], 3)];
                }

                $cuts[] = ['sequence' => $sequence++, 'stage' => 2, 'orientation' => 'V', 'position' => round($item['x'] + $item['w'], 3), 'from' => round($shelf['y'], 3), 'to' => round($shelf['y'] + $shelf['h'], 3)];
                $step = $sequence - 1;
                $stage = 2;

                if ($item['h'] < $shelf['h'] - 0.5) {
                    $cuts[] = ['sequence' => $sequence++, 'stage' => 3, 'orientation' => 'H', 'position' => round($item['y'] + $item['h'], 3), 'from' => round($item['x'], 3), 'to' => round($item['x'] + $item['w'], 3)];
                    $step = $sequence - 1;
                    $stage = 3;
                }

                /** @var Piece $piece */
                $piece = $item['piece'];
                $placements[] = [
                    'piece' => $piece, 'x' => round($item['x'], 3), 'y' => round($item['y'], 3), 'width' => round($item['w'], 3), 'height' => round($item['h'], 3), 'length' => $piece->length,
                    'rotation' => $item['rot'], 'left_angle' => 90.0, 'right_angle' => 90.0, 'step' => $step, 'stage' => $stage, 'outline' => null,
                ];
                $previous = $item['x'] + $item['w'];
            }

            $freeX = $previous + $p->kerf;

            if ($maxX - $freeX > 0.5) {
                $remnants[] = RemnantClassifier::classify($stock, $p, $freeX, $shelf['y'], $maxX - $freeX, $shelf['h']);
            }

            $lastShelfEnd = $shelf['y'] + $shelf['h'];
        }

        $freeY = $lastShelfEnd + $p->kerf;

        if ($maxY - $freeY > 0.5) {
            $remnants[] = RemnantClassifier::classify($stock, $p, $minX, $freeY, $maxX - $minX, $maxY - $freeY);
        }

        return RemnantClassifier::pattern($stock, $placements, $cuts, $remnants);
    }
}
