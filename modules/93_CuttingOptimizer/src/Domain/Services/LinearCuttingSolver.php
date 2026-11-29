<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Domain\Services;

use Modules\CuttingOptimizer\Domain\Values\CuttingParams;
use Modules\CuttingOptimizer\Domain\Values\Piece;
use Modules\CuttingOptimizer\Domain\Values\SolveResult;
use Modules\CuttingOptimizer\Domain\Values\StockUnit;

/**
 * 1D cutting stock solver (bars, profiles, tubes, slitting coils) over several commercial lengths and reusable remnants.
 *
 * Strategies (the best outcome wins: fewest unplaced pieces, lowest virgin cost, fewest virgin bars, highest yield):
 *  - greedy pattern generation: bar by bar, each stock candidate is trial filled with first-fit decreasing and the one with the lowest cost per
 *    used millimetre wins (remnants cost nothing and are tried first when the remnant priority is on);
 *  - column generation (Gilmore-Gomory): the pattern of each bar is the exact optimum of a bounded knapsack over the remaining demand (dynamic
 *    programming), applied repeatedly until the demand is covered (sequential heuristic procedure, used when no piece has a mitre).
 * Mitred pieces are chained so that complementary angles (45° + 45°) nest back to back: the wedge `width / tan(angle)` is not lost.
 */
final class LinearCuttingSolver
{
    private const float EPS = 1.0e-6;

    /**
     * @param  list<Piece>  $pieces
     * @param  list<StockUnit>  $stocks
     */
    public function solve(array $pieces, array $stocks, CuttingParams $params): SolveResult
    {
        $miter = array_filter($pieces, static fn (Piece $piece): bool => $piece->hasMiter()) !== [];
        $best = $this->run($pieces, $stocks, $params, false);

        if (! $miter) {
            $candidate = $this->run($pieces, $stocks, $params, true);

            if ($this->better($candidate, $best)) {
                $best = $candidate;
            }
        }

        return $best;
    }

    private function better(SolveResult $a, SolveResult $b): bool
    {
        return [count($a->unplaced), round($a->virginCost(), 4), $a->virginCount(), -round($a->averageYield(), 4)]
            < [count($b->unplaced), round($b->virginCost(), 4), $b->virginCount(), -round($b->averageYield(), 4)];
    }

    /**
     * @param  list<Piece>  $pieces
     * @param  list<StockUnit>  $stocks
     */
    private function run(array $pieces, array $stocks, CuttingParams $p, bool $knapsack): SolveResult
    {
        usort($pieces, static fn (Piece $a, Piece $b): int => $b->length <=> $a->length ?: $a->index <=> $b->index);
        $remaining = $pieces;
        $available = [];

        foreach ($stocks as $stock) {
            $available[$stock->key] = $stock->available;
        }

        $patterns = [];
        $unplaced = [];

        while ($remaining !== []) {
            $best = $this->bestBin($stocks, $available, $remaining, $p, $knapsack);

            if ($best === null) {
                $unplaced[] = array_shift($remaining);

                continue;
            }

            [$stock, $indexes] = $best;
            $chosen = [];

            foreach ($indexes as $index) {
                $chosen[] = $remaining[$index];
                unset($remaining[$index]);
            }

            $remaining = array_values($remaining);

            if ($available[$stock->key] !== null) {
                $available[$stock->key]--;
            }

            $patterns[] = $this->pattern($stock, $chosen, $p);
        }

        return new SolveResult($patterns, $unplaced);
    }

    /**
     * @param  list<StockUnit>  $stocks
     * @param  array<string, int|null>  $available
     * @param  list<Piece>  $remaining
     * @return array{0: StockUnit, 1: list<int>}|null
     */
    private function bestBin(array $stocks, array $available, array $remaining, CuttingParams $p, bool $knapsack): ?array
    {
        $usable = array_values(array_filter($stocks, static fn (StockUnit $s): bool => $available[$s->key] === null || $available[$s->key] > 0));
        $pools = $p->remnantFirst
            ? [array_values(array_filter($usable, static fn (StockUnit $s): bool => $s->isRemnant())), array_values(array_filter($usable, static fn (StockUnit $s): bool => ! $s->isRemnant()))]
            : [$usable];

        foreach ($pools as $pool) {
            $best = null;
            $bestScore = null;

            foreach ($pool as $stock) {
                $indexes = $this->fill($stock, $remaining, $p, $knapsack);

                if ($indexes === []) {
                    continue;
                }

                $used = 0.0;

                foreach ($indexes as $index) {
                    $used += $remaining[$index]->length;
                }

                $cost = $stock->isRemnant() ? 0.0 : $stock->unitCost;
                $score = [round($cost / max($used, 1.0), 8), -round($used / max($stock->length, 1.0), 6), $stock->length];

                if ($bestScore === null || $score < $bestScore) {
                    $bestScore = $score;
                    $best = [$stock, $indexes];
                }
            }

            if ($best !== null) {
                return $best;
            }
        }

        return null;
    }

    /**
     * @param  list<Piece>  $remaining  sorted by length, longest first
     * @return list<int> indexes into $remaining that go on this stock
     */
    private function fill(StockUnit $stock, array $remaining, CuttingParams $p, bool $knapsack): array
    {
        $usable = $stock->length - $p->headTrim - $p->tailTrim - $p->clampGrip;

        if ($usable <= 0) {
            return [];
        }

        if ($knapsack) {
            return $this->knapsack($remaining, $usable, $p);
        }

        $set = [];

        foreach ($remaining as $index => $piece) {
            $try = [...array_values($set), $piece];
            $ordered = $this->order($try);

            if ($this->endOf($ordered, $p, 0.0) <= $usable + self::EPS) {
                $set[$index] = $piece;
            }
        }

        return array_keys($set);
    }

    /**
     * Bounded knapsack by dynamic programming: maximises the cut length of one bar (no mitres, so every cut costs one kerf).
     *
     * @param  list<Piece>  $remaining
     * @return list<int>
     */
    private function knapsack(array $remaining, float $usable, CuttingParams $p): array
    {
        $capacity = (int) floor($usable + $p->kerf + self::EPS);
        $types = [];

        foreach ($remaining as $index => $piece) {
            $weight = (int) ceil($piece->length + $p->kerf - self::EPS);

            if ($weight <= $capacity) {
                $types[$weight.'|'.$piece->length][] = $index;
            }
        }

        if ($types === []) {
            return [];
        }

        $items = [];

        foreach ($types as $key => $indexes) {
            [$weight, $length] = explode('|', (string) $key);
            $count = count($indexes);
            $chunk = 1;

            while ($count > 0) {
                $take = min($chunk, $count);
                $items[] = ['type' => $key, 'count' => $take, 'weight' => (int) $weight * $take, 'value' => (float) $length * $take];
                $count -= $take;
                $chunk *= 2;
            }
        }

        $dp = array_fill(0, $capacity + 1, 0.0);
        $took = [];

        foreach ($items as $i => $item) {
            $flags = str_repeat("\0", $capacity + 1);
            $weight = $item['weight'];

            for ($c = $capacity; $c >= $weight; $c--) {
                $candidate = $dp[$c - $weight] + $item['value'];

                if ($candidate > $dp[$c] + self::EPS) {
                    $dp[$c] = $candidate;
                    $flags[$c] = "\1";
                }
            }

            $took[$i] = $flags;
        }

        $counts = [];
        $c = $capacity;

        for ($i = count($items) - 1; $i >= 0; $i--) {
            if ($took[$i][$c] === "\1") {
                $counts[$items[$i]['type']] = ($counts[$items[$i]['type']] ?? 0) + $items[$i]['count'];
                $c -= $items[$i]['weight'];
            }
        }

        $selected = [];

        foreach ($counts as $key => $count) {
            foreach (array_slice($types[$key], 0, $count) as $index) {
                $selected[] = $index;
            }
        }

        sort($selected);

        return $selected;
    }

    /**
     * Order the pieces of a bar so that matching mitre angles meet (a piece is flipped when its other end matches).
     *
     * @param  list<Piece>  $pieces
     * @return list<Piece>
     */
    public function order(array $pieces): array
    {
        $rest = $pieces;

        if (count($rest) < 2) {
            return $rest;
        }

        usort($rest, static fn (Piece $a, Piece $b): int => $b->length <=> $a->length ?: $a->index <=> $b->index);
        $ordered = [array_shift($rest)];

        while ($rest !== []) {
            $tail = $ordered[count($ordered) - 1]->rightAngle;
            $pick = null;
            $flip = false;

            if (abs($tail - 90.0) > 0.001) {
                foreach ($rest as $k => $candidate) {
                    if (abs($candidate->leftAngle - $tail) < 0.001) {
                        $pick = $k;
                        break;
                    }
                }

                if ($pick === null) {
                    foreach ($rest as $k => $candidate) {
                        if (abs($candidate->rightAngle - $tail) < 0.001) {
                            $pick = $k;
                            $flip = true;
                            break;
                        }
                    }
                }
            }

            $pick ??= 0;
            $next = $rest[$pick];
            array_splice($rest, $pick, 1);
            $ordered[] = $flip ? $next->flipped() : $next;
        }

        return $ordered;
    }

    /**
     * @param  list<Piece>  $ordered
     * @return list<float> start X of every piece along the bar
     */
    private function positions(array $ordered, CuttingParams $p, float $start): array
    {
        $xs = [];
        $cursor = $start;

        foreach ($ordered as $i => $piece) {
            $xs[] = $cursor;
            $next = $ordered[$i + 1] ?? null;
            $end = $cursor + $piece->length;
            $cursor = $next === null ? $end : $end + $this->junctionKerf($piece, $next, $p) - $this->junctionSaving($piece, $next);
        }

        return $xs;
    }

    /**
     * @param  list<Piece>  $ordered
     */
    private function endOf(array $ordered, CuttingParams $p, float $start): float
    {
        if ($ordered === []) {
            return $start;
        }

        $xs = $this->positions($ordered, $p, $start);
        $last = count($ordered) - 1;

        return $xs[$last] + $ordered[$last]->length;
    }

    private function matched(Piece $a, Piece $b): bool
    {
        return abs($a->rightAngle - 90.0) > 0.001 && abs($a->rightAngle - $b->leftAngle) < 0.001;
    }

    /**
     * Material that two complementary mitres share: nothing is lost in the wedge.
     */
    private function junctionSaving(Piece $a, Piece $b): float
    {
        if (! $this->matched($a, $b) || $a->width <= 0) {
            return 0.0;
        }

        return abs($a->width / tan(deg2rad($a->rightAngle)));
    }

    private function junctionKerf(Piece $a, Piece $b, CuttingParams $p): float
    {
        if (! $this->matched($a, $b)) {
            return $p->kerf;
        }

        return $p->kerf / max(sin(deg2rad($a->rightAngle)), 0.05);
    }

    /**
     * @param  list<Piece>  $chosen
     * @return array<string, mixed>
     */
    private function pattern(StockUnit $stock, array $chosen, CuttingParams $p): array
    {
        $ordered = $this->order($chosen);
        $xs = $this->positions($ordered, $p, $p->headTrim);
        $usableEnd = $stock->length - $p->tailTrim - $p->clampGrip;
        $placements = [];
        $cuts = [];
        $usedLength = 0.0;
        $inverted = false;

        foreach ($ordered as $i => $piece) {
            $inverted = $i > 0 && $this->matched($ordered[$i - 1], $piece) && ! $inverted;
            $usedLength += $piece->length;
            $placements[] = [
                'piece' => $piece, 'x' => round($xs[$i], 3), 'y' => 0.0, 'width' => $piece->width, 'height' => $stock->thickness, 'length' => $piece->length,
                'rotation' => 0.0, 'left_angle' => $piece->leftAngle, 'right_angle' => $piece->rightAngle, 'step' => $i + 1, 'stage' => 1, 'outline' => $this->outline($piece, $xs[$i], $inverted),
            ];
            $cuts[] = [
                'sequence' => $i + 1, 'stage' => 1, 'orientation' => 'V', 'position' => round($xs[$i] + $piece->length, 3),
                'from' => 0.0, 'to' => $stock->width, 'angle' => $piece->rightAngle,
            ];
        }

        $endX = $ordered === [] ? $p->headTrim : $xs[count($xs) - 1] + $ordered[count($ordered) - 1]->length;
        $remainder = max(0.0, $usableEnd - $endX);
        $remnants = [];
        $leftover = $remainder - $p->kerf;

        if ($leftover >= $p->minRemnantLength - self::EPS && $leftover > 0) {
            $remnants[] = ['x' => round($endX + $p->kerf, 3), 'y' => 0.0, 'length' => round($leftover, 3), 'width' => $stock->width, 'reusable' => true, 'defects' => []];
        } elseif ($remainder > self::EPS) {
            $remnants[] = ['x' => round($endX, 3), 'y' => 0.0, 'length' => round($remainder, 3), 'width' => $stock->width, 'reusable' => false, 'defects' => []];
        }

        $reusable = array_sum(array_map(static fn (array $r): float => $r['reusable'] ? $r['length'] : 0.0, $remnants));
        $yield = $stock->length > 0 ? $usedLength / $stock->length * 100 : 0.0;
        $reusablePercent = $stock->length > 0 ? $reusable / $stock->length * 100 : 0.0;

        return [
            'stock' => $stock, 'placements' => $placements, 'cuts' => $cuts, 'remnants' => $remnants,
            'yield' => round($yield, 3), 'reusable' => round($reusablePercent, 3), 'scrap' => round(max(0.0, 100.0 - $yield - $reusablePercent), 3),
        ];
    }

    /**
     * Contour of a (possibly mitred) bar piece. The long side lies on the bottom edge, or on the top edge when the piece is inverted to nest
     * against its neighbour.
     *
     * @return list<array{0: float, 1: float}>
     */
    private function outline(Piece $piece, float $x, bool $inverted): array
    {
        $left = $piece->width > 0 && abs($piece->leftAngle - 90.0) > 0.001 ? abs($piece->width / tan(deg2rad($piece->leftAngle))) : 0.0;
        $right = $piece->width > 0 && abs($piece->rightAngle - 90.0) > 0.001 ? abs($piece->width / tan(deg2rad($piece->rightAngle))) : 0.0;
        $x0 = round($x, 3);
        $x1 = round($x + $piece->length, 3);

        if ($inverted) {
            return [[round($x + $left, 3), 0.0], [round($x + $piece->length - $right, 3), 0.0], [$x1, $piece->width], [$x0, $piece->width]];
        }

        return [[$x0, 0.0], [$x1, 0.0], [round($x + $piece->length - $right, 3), $piece->width], [round($x + $left, 3), $piece->width]];
    }
}
