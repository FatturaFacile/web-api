<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Domain\Services;

use Modules\CuttingOptimizer\Domain\Values\CuttingParams;
use Modules\CuttingOptimizer\Domain\Values\StockUnit;

/**
 * Remnant-first ordering of the stock candidates shared by the 2D solvers: reusable remnants are offered before virgin sheets (when the priority
 * is on) and the unavailable stock is left out.
 */
final class StockSelector
{
    /**
     * @param  list<StockUnit>  $stocks
     * @param  array<string, int|null>  $available  stock key => remaining quantity (null = unlimited)
     * @return list<list<StockUnit>> pools in priority order; the first pool that can host a piece wins
     */
    public static function pools(array $stocks, array $available, CuttingParams $params): array
    {
        $usable = array_values(array_filter($stocks, static fn (StockUnit $s): bool => ($available[$s->key] ?? null) === null || $available[$s->key] > 0));

        if (! $params->remnantFirst) {
            return [$usable];
        }

        return [
            array_values(array_filter($usable, static fn (StockUnit $s): bool => $s->isRemnant())),
            array_values(array_filter($usable, static fn (StockUnit $s): bool => ! $s->isRemnant())),
        ];
    }

    /**
     * Lower is better: cost per used square millimetre (remnants are free), then the fullest sheet, then the smallest one.
     *
     * @return list<float>
     */
    public static function score(StockUnit $stock, float $usedArea): array
    {
        $cost = $stock->isRemnant() ? 0.0 : $stock->unitCost;

        return [round($cost / max($usedArea, 1.0), 10), -round($usedArea / max($stock->area(), 1.0), 6), $stock->area()];
    }

    /**
     * @param  array<string, int|null>  $available
     */
    public static function consume(StockUnit $stock, array &$available): void
    {
        if (($available[$stock->key] ?? null) !== null) {
            $available[$stock->key]--;
        }
    }
}
