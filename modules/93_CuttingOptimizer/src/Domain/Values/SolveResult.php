<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Domain\Values;

/**
 * Output of a solver. A pattern is an associative array:
 * stock (StockUnit), placements (list), cuts (list), remnants (list), yield, scrap, reusable (percentages 0..100).
 *
 * placement: piece (Piece), x, y, width, height, length, rotation, left_angle, right_angle, step, stage, outline
 * cut: sequence, stage, orientation (H|V|X|C), position, from, to, [points]
 * remnant: x, y, length, width, reusable (bool), defects
 */
final readonly class SolveResult
{
    /**
     * @param  list<array<string, mixed>>  $patterns
     * @param  list<Piece>  $unplaced
     */
    public function __construct(public array $patterns, public array $unplaced = []) {}

    public function stockCount(): int
    {
        return count($this->patterns);
    }

    public function virginCost(): float
    {
        $cost = 0.0;

        foreach ($this->patterns as $pattern) {
            /** @var StockUnit $stock */
            $stock = $pattern['stock'];
            $cost += $stock->isRemnant() ? 0.0 : $stock->unitCost;
        }

        return $cost;
    }

    public function virginCount(): int
    {
        return count(array_filter($this->patterns, static fn (array $p): bool => ! $p['stock']->isRemnant()));
    }

    public function averageYield(): float
    {
        if ($this->patterns === []) {
            return 0.0;
        }

        return array_sum(array_map(static fn (array $p): float => (float) $p['yield'], $this->patterns)) / count($this->patterns);
    }
}
