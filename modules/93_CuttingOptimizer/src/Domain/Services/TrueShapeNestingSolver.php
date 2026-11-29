<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Domain\Services;

use Modules\CuttingOptimizer\Domain\Values\CuttingParams;
use Modules\CuttingOptimizer\Domain\Values\Piece;
use Modules\CuttingOptimizer\Domain\Values\SolveResult;
use Modules\CuttingOptimizer\Domain\Values\StockUnit;
use Random\Engine\Mt19937;
use Random\Randomizer;

/**
 * 2D true-shape nesting (laser / plasma / punch / waterjet sheets) of polygon / DXF contours and rectangles.
 *
 * Placement is a bottom-left fill over No-Fit-Polygon style anchor points: the candidate translations are the points where a vertex of the part
 * touches a vertex or bounding box corner of an already placed part, of a defect box or of the sheet border; the lowest valid one wins and is then
 * compacted down / left. The part order and rotations are refined with simulated annealing (deterministic for a seed, bounded by an iteration count
 * and a time budget). Part spacing (web width) is honoured with an exact contour distance test.
 */
final class TrueShapeNestingSolver
{
    private const float EPS = 1.0e-6;

    private const int ANCHOR_SAMPLES = 10;

    /**
     * @param  list<Piece>  $pieces
     * @param  list<StockUnit>  $stocks
     */
    public function solve(array $pieces, array $stocks, CuttingParams $params): SolveResult
    {
        $parts = array_values(array_filter($pieces, static fn (Piece $piece): bool => $piece->length > 0 && ($piece->width > 0 || $piece->polygon !== null)));
        $invalid = array_values(array_filter($pieces, static fn (Piece $piece): bool => ! ($piece->length > 0 && ($piece->width > 0 || $piece->polygon !== null))));
        usort($parts, fn (Piece $a, Piece $b): int => $this->areaOf($b) <=> $this->areaOf($a) ?: $a->index <=> $b->index);

        $order = array_keys($parts);
        $rotations = array_fill(0, count($parts), 0);
        $best = $this->pack($parts, $stocks, $params, $order, $rotations);
        $bestScore = $this->score($best);

        if ($parts !== [] && $params->iterations > 0 && count($parts) > 1) {
            $random = new Randomizer(new Mt19937($params->seed));
            $deadline = microtime(true) + $params->timeBudgetSeconds;
            $currentOrder = $order;
            $currentRot = $rotations;
            $currentScore = $bestScore;
            $temperature = max($bestScore * 0.01, 1.0);

            for ($i = 0; $i < $params->iterations && microtime(true) < $deadline; $i++) {
                $candidateOrder = $currentOrder;
                $candidateRot = $currentRot;
                $a = $random->getInt(0, count($parts) - 1);

                if ($random->getInt(0, 1) === 0) {
                    $b = $random->getInt(0, count($parts) - 1);
                    [$candidateOrder[$a], $candidateOrder[$b]] = [$candidateOrder[$b], $candidateOrder[$a]];
                } else {
                    $candidateRot[$candidateOrder[$a]] = $random->getInt(0, 3);
                }

                $result = $this->pack($parts, $stocks, $params, $candidateOrder, $candidateRot);
                $score = $this->score($result);
                $delta = $score - $currentScore;

                if ($delta <= 0 || exp(-$delta / $temperature) > $random->getInt(0, 1_000_000) / 1_000_000) {
                    $currentOrder = $candidateOrder;
                    $currentRot = $candidateRot;
                    $currentScore = $score;

                    if ($score < $bestScore) {
                        $best = $result;
                        $bestScore = $score;
                    }
                }

                $temperature *= 0.97;
            }
        }

        return new SolveResult($best->patterns, [...$best->unplaced, ...$invalid]);
    }

    private function areaOf(Piece $piece): float
    {
        return $piece->polygon !== null ? PolygonGeometry::area($piece->polygon) : $piece->area();
    }

    private function score(SolveResult $result): float
    {
        $score = count($result->unplaced) * 1.0e12;

        foreach ($result->patterns as $pattern) {
            /** @var StockUnit $stock */
            $stock = $pattern['stock'];
            $score += $stock->isRemnant() ? 0.0 : $stock->unitCost * 1.0e6 + $stock->area();
            $score += (float) ($pattern['extent_area'] ?? 0.0);
        }

        return $score;
    }

    /**
     * @return list<array{0: float, 1: float}>
     */
    private function contour(Piece $piece): array
    {
        return $piece->polygon ?? PolygonGeometry::rectangle(0.0, 0.0, $piece->length, $piece->width);
    }

    /**
     * @return list<int> rotation angles allowed for a part
     */
    private function angles(Piece $piece, CuttingParams $p): array
    {
        if ($p->enforceGrain && $piece->grain === 'Horizontal') {
            return [0, 180];
        }

        if ($p->enforceGrain && $piece->grain === 'Vertical') {
            return [90, 270];
        }

        return $p->allow90 ? [0, 90, 180, 270] : [0];
    }

    /**
     * @param  list<Piece>  $parts
     * @param  list<StockUnit>  $stocks
     * @param  list<int>  $order
     * @param  list<int>  $rotations  preferred rotation slot per part
     */
    private function pack(array $parts, array $stocks, CuttingParams $p, array $order, array $rotations): SolveResult
    {
        $sheets = [];
        $unplaced = [];
        $available = [];

        foreach ($stocks as $stock) {
            $available[$stock->key] = $stock->available;
        }

        foreach ($order as $partIndex) {
            $piece = $parts[$partIndex];
            $angles = $this->angles($piece, $p);
            $first = $rotations[$partIndex] % count($angles);
            $angles = [...array_slice($angles, $first), ...array_slice($angles, 0, $first)];
            $done = false;

            foreach (array_keys($sheets) as $key) {
                if ($this->place($sheets[$key], $piece, $angles, $p)) {
                    $done = true;
                    break;
                }
            }

            if ($done) {
                continue;
            }

            foreach (StockSelector::pools($stocks, $available, $p) as $pool) {
                usort($pool, static fn (StockUnit $a, StockUnit $b): int => $a->isRemnant() ? $a->area() <=> $b->area() : ($a->unitCost / max($a->area(), 1.0) <=> $b->unitCost / max($b->area(), 1.0) ?: $b->area() <=> $a->area()));

                foreach ($pool as $stock) {
                    $sheet = ['stock' => $stock, 'placed' => [], 'obstacles' => $this->defectObstacles($stock)];

                    if ($this->place($sheet, $piece, $angles, $p)) {
                        StockSelector::consume($stock, $available);
                        $sheets[] = $sheet;
                        $done = true;
                        break 2;
                    }
                }
            }

            if (! $done) {
                $unplaced[] = $piece;
            }
        }

        return new SolveResult(array_map(fn (array $sheet): array => $this->pattern($sheet, $p), $sheets), $unplaced);
    }

    /**
     * @return list<list<array{0: float, 1: float}>>
     */
    private function defectObstacles(StockUnit $stock): array
    {
        return array_map(static fn (array $d): array => PolygonGeometry::rectangle($d['x'], $d['y'], $d['width'], $d['height']), $stock->defects);
    }

    /**
     * Bottom-left fill of one part on one sheet over all the allowed rotations.
     *
     * @param  array{stock: StockUnit, placed: list<array<string, mixed>>, obstacles: list<list<array{0: float, 1: float}>>}  $sheet
     * @param  list<int>  $angles
     */
    private function place(array &$sheet, Piece $piece, array $angles, CuttingParams $p): bool
    {
        /** @var StockUnit $stock */
        $stock = $sheet['stock'];
        $minX = $p->headTrim;
        $minY = $p->headTrim;
        $maxX = $stock->length - $p->tailTrim;
        $maxY = $stock->width - $p->tailTrim;
        $spacing = max($p->partSpacing, 0.0);
        $best = null;

        foreach ($angles as $angle) {
            $shape = PolygonGeometry::normalize(PolygonGeometry::rotate($this->contour($piece), (float) $angle));
            [, , $w, $h] = PolygonGeometry::bbox($shape);

            if ($w > $maxX - $minX + self::EPS || $h > $maxY - $minY + self::EPS) {
                continue;
            }

            $found = $this->firstFit($sheet['obstacles'], $shape, $w, $h, $minX, $minY, $maxX, $maxY, $spacing);

            if ($found === null) {
                continue;
            }

            $key = [round($found[1] + $h, 3), round($found[0], 3)];

            if ($best === null || $key < $best['key']) {
                $best = ['key' => $key, 'x' => $found[0], 'y' => $found[1], 'shape' => $shape, 'w' => $w, 'h' => $h, 'angle' => $angle];
            }
        }

        if ($best === null) {
            return false;
        }

        $placed = PolygonGeometry::translate($best['shape'], $best['x'], $best['y']);
        $sheet['placed'][] = ['piece' => $piece, 'outline' => $placed, 'x' => $best['x'], 'y' => $best['y'], 'w' => $best['w'], 'h' => $best['h'], 'angle' => $best['angle']];
        $sheet['obstacles'][] = $placed;

        return true;
    }

    /**
     * @param  list<list<array{0: float, 1: float}>>  $obstacles
     * @param  list<array{0: float, 1: float}>  $shape
     * @return array{0: float, 1: float}|null
     */
    private function firstFit(array $obstacles, array $shape, float $w, float $h, float $minX, float $minY, float $maxX, float $maxY, float $spacing): ?array
    {
        $candidates = [[$minX, $minY]];
        $anchors = PolygonGeometry::sample($shape, self::ANCHOR_SAMPLES);
        $offsets = [[0.0, 0.0], [$spacing, 0.0], [0.0, $spacing], [$spacing, $spacing]];

        foreach ($obstacles as $obstacle) {
            [$ox0, $oy0, $ox1, $oy1] = PolygonGeometry::bbox($obstacle);
            array_push($candidates, [$ox1 + $spacing, $minY], [$minX, $oy1 + $spacing], [$ox1 + $spacing, $oy0], [$ox0, $oy1 + $spacing], [$ox1 + $spacing, $oy1 + $spacing]);

            foreach (PolygonGeometry::sample($obstacle, self::ANCHOR_SAMPLES) as $v) {
                foreach ($anchors as $u) {
                    foreach ($offsets as $o) {
                        $candidates[] = [$v[0] - $u[0] + $o[0], $v[1] - $u[1] + $o[1]];
                    }
                }
            }
        }

        $valid = [];

        foreach ($candidates as [$x, $y]) {
            if ($x >= $minX - self::EPS && $y >= $minY - self::EPS && $x + $w <= $maxX + self::EPS && $y + $h <= $maxY + self::EPS) {
                $valid[] = [round($y + $h, 4), round($x, 4), $x, $y];
            }
        }

        sort($valid);
        $seen = [];

        foreach ($valid as [, , $x, $y]) {
            $id = round($x, 3).'|'.round($y, 3);

            if (isset($seen[$id])) {
                continue;
            }

            $seen[$id] = true;

            if (! $this->collides($obstacles, PolygonGeometry::translate($shape, $x, $y), $spacing)) {
                return $this->compact($obstacles, $shape, $x, $y, $minX, $minY, $spacing);
            }
        }

        return null;
    }

    /**
     * @param  list<list<array{0: float, 1: float}>>  $obstacles
     * @param  list<array{0: float, 1: float}>  $moved
     */
    private function collides(array $obstacles, array $moved, float $spacing): bool
    {
        foreach ($obstacles as $obstacle) {
            if (PolygonGeometry::conflict($moved, $obstacle, $spacing)) {
                return true;
            }
        }

        return false;
    }

    /**
     * Slide the part down and left with shrinking steps while it stays free.
     *
     * @param  list<list<array{0: float, 1: float}>>  $obstacles
     * @param  list<array{0: float, 1: float}>  $shape
     * @return array{0: float, 1: float}
     */
    private function compact(array $obstacles, array $shape, float $x, float $y, float $minX, float $minY, float $spacing): array
    {
        foreach ([8.0, 4.0, 2.0, 1.0, 0.5] as $step) {
            do {
                $moved = false;

                if ($y - $step >= $minY - self::EPS && ! $this->collides($obstacles, PolygonGeometry::translate($shape, $x, $y - $step), $spacing)) {
                    $y -= $step;
                    $moved = true;
                }

                if ($x - $step >= $minX - self::EPS && ! $this->collides($obstacles, PolygonGeometry::translate($shape, $x - $step, $y), $spacing)) {
                    $x -= $step;
                    $moved = true;
                }
            } while ($moved);
        }

        return [$x, $y];
    }

    /**
     * @param  array{stock: StockUnit, placed: list<array<string, mixed>>, obstacles: list<mixed>}  $sheet
     * @return array<string, mixed>
     */
    private function pattern(array $sheet, CuttingParams $p): array
    {
        /** @var StockUnit $stock */
        $stock = $sheet['stock'];
        $items = $sheet['placed'];
        usort($items, static fn (array $a, array $b): int => [round($a['y'], 1), $a['x']] <=> [round($b['y'], 1), $b['x']]);

        $placements = [];
        $cuts = [];
        $extentX = $p->headTrim;
        $extentY = $p->headTrim;
        $partsArea = 0.0;

        foreach ($items as $i => $item) {
            /** @var Piece $piece */
            $piece = $item['piece'];
            $outline = array_map(static fn (array $pt): array => [round($pt[0], 3), round($pt[1], 3)], $item['outline']);
            $area = $piece->polygon !== null ? PolygonGeometry::area($piece->polygon) : $piece->area();
            $partsArea += $area;
            $extentX = max($extentX, $item['x'] + $item['w']);
            $extentY = max($extentY, $item['y'] + $item['h']);
            $placements[] = [
                'piece' => $piece, 'x' => round($item['x'], 3), 'y' => round($item['y'], 3), 'width' => round($item['w'], 3), 'height' => round($item['h'], 3), 'length' => $piece->length,
                'rotation' => (float) $item['angle'], 'left_angle' => 90.0, 'right_angle' => 90.0, 'step' => $i + 1, 'stage' => 1, 'outline' => $outline, 'area' => $area,
            ];
            $cuts[] = ['sequence' => $i + 1, 'stage' => 1, 'orientation' => 'C', 'position' => 0.0, 'from' => 0.0, 'to' => 0.0, 'points' => $outline];
        }

        $maxX = $stock->length - $p->tailTrim;
        $maxY = $stock->width - $p->tailTrim;
        $remnants = [];

        if ($items !== []) {
            $right = ['x' => $extentX + $p->partSpacing, 'y' => $p->headTrim, 'w' => $maxX - $extentX - $p->partSpacing, 'h' => $maxY - $p->headTrim];
            $top = ['x' => $p->headTrim, 'y' => $extentY + $p->partSpacing, 'w' => $maxX - $p->headTrim, 'h' => $maxY - $extentY - $p->partSpacing];
            $free = $right['w'] * $right['h'] >= $top['w'] * $top['h'] ? $right : $top;

            if ($free['w'] > 0.5 && $free['h'] > 0.5) {
                $remnants[] = RemnantClassifier::classify($stock, $p, $free['x'], $free['y'], $free['w'], $free['h']);
            }
        }

        $pattern = RemnantClassifier::pattern($stock, $placements, $cuts, $remnants);
        $pattern['extent_area'] = $extentX * $extentY;
        $pattern['parts_area'] = $partsArea;

        return $pattern;
    }
}
