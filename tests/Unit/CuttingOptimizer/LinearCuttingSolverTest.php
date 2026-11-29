<?php

declare(strict_types=1);

use Modules\CuttingOptimizer\Domain\Services\LinearCuttingSolver;
use Modules\CuttingOptimizer\Domain\Values\CuttingParams;
use Modules\CuttingOptimizer\Domain\Values\Piece;
use Modules\CuttingOptimizer\Domain\Values\StockUnit;

/**
 * @param  list<array{0: float, 1: int}>  $demand  [length, quantity]
 * @return list<Piece>
 */
function cutPieces(array $demand, float $width = 40.0, float $left = 90.0, float $right = 90.0): array
{
    $pieces = [];
    $index = 0;

    foreach ($demand as [$length, $quantity]) {
        for ($i = 0; $i < $quantity; $i++) {
            $pieces[] = new Piece('item-'.$length, $index++, $length, $width, $left, $right);
        }
    }

    return $pieces;
}

function bar(string $key, float $length, float $cost, ?int $available = null, bool $remnant = false): StockUnit
{
    return new StockUnit($key, $remnant ? StockUnit::REMNANT : StockUnit::PROFILE, $key, $length, 40.0, 3.0, $cost, $available);
}

test('every piece is placed once and no bar exceeds its usable length', function (): void {
    $params = new CuttingParams(kerf: 3, headTrim: 5, tailTrim: 5, clampGrip: 20);
    $result = (new LinearCuttingSolver)->solve(cutPieces([[2400.0, 5], [1800.0, 4], [1200.0, 6], [950.0, 3]]), [bar('a', 6000, 60), bar('b', 6500, 66)], $params);

    expect($result->unplaced)->toBe([]);

    $placed = 0;

    foreach ($result->patterns as $pattern) {
        $placed += count($pattern['placements']);
        $usable = $pattern['stock']->length - 5 - 5 - 20;
        $end = 0.0;

        foreach ($pattern['placements'] as $placement) {
            $end = max($end, $placement['x'] + $placement['length']);
        }

        expect($end - 5)->toBeLessThanOrEqual($usable + 0.01)
            ->and($pattern['yield'] + $pattern['reusable'] + $pattern['scrap'])->toBeGreaterThan(99.9)->toBeLessThan(100.1);
    }

    expect($placed)->toBe(18);
});

test('pieces are separated by exactly one kerf', function (): void {
    $result = (new LinearCuttingSolver)->solve(cutPieces([[1000.0, 3]]), [bar('a', 6000, 60)], new CuttingParams(kerf: 4));
    $xs = array_column($result->patterns[0]['placements'], 'x');
    sort($xs);

    expect(round($xs[1] - $xs[0], 3))->toBe(1004.0)->and(round($xs[2] - $xs[1], 3))->toBe(1004.0);
});

test('an exact fit uses a single bar and the knapsack pattern beats first fit order', function (): void {
    // 3 x 2000 + 3 x 1000 = 9000 in two bars of 6000 only when mixed (2000+2000+1000+1000 = 6000 with kerf 0)
    $result = (new LinearCuttingSolver)->solve(cutPieces([[2000.0, 3], [1000.0, 3]]), [bar('a', 6000, 60)], new CuttingParams(kerf: 0, minRemnantLength: 100000));

    expect($result->stockCount())->toBe(2)->and($result->unplaced)->toBe([]);
});

test('a piece longer than every stock is reported unplaced', function (): void {
    $result = (new LinearCuttingSolver)->solve(cutPieces([[7000.0, 1], [500.0, 1]]), [bar('a', 6000, 60)], new CuttingParams);

    expect($result->unplaced)->toHaveCount(1)->and($result->unplaced[0]->length)->toBe(7000.0)->and($result->stockCount())->toBe(1);
});

test('reusable remnants are consumed before virgin stock', function (): void {
    $stocks = [bar('virgin', 6000, 60), bar('R:1', 2500, 0, 1, true)];
    $result = (new LinearCuttingSolver)->solve(cutPieces([[2400.0, 1], [1000.0, 2]]), $stocks, new CuttingParams(kerf: 3, remnantFirst: true));

    $sources = array_map(static fn (array $p): string => $p['stock']->source, $result->patterns);

    expect($sources)->toContain(StockUnit::REMNANT)
        ->and($result->virginCount())->toBe(1)
        ->and($result->patterns[0]['stock']->key)->toBe('R:1');
});

test('with the remnant priority off the stock list is used as given', function (): void {
    $result = (new LinearCuttingSolver)->solve(cutPieces([[2400.0, 1]]), [bar('virgin', 6000, 60)], new CuttingParams(remnantFirst: false));

    expect($result->virginCount())->toBe(1);
});

test('a leftover above the minimum length becomes a reusable remnant, a shorter one is scrap', function (): void {
    $params = new CuttingParams(kerf: 3, minRemnantLength: 800);
    $big = (new LinearCuttingSolver)->solve(cutPieces([[1000.0, 1]]), [bar('a', 6000, 60)], $params);
    $small = (new LinearCuttingSolver)->solve(cutPieces([[5500.0, 1]]), [bar('a', 6000, 60)], $params);

    expect($big->patterns[0]['remnants'][0]['reusable'])->toBeTrue()
        ->and($big->patterns[0]['remnants'][0]['length'])->toBe(4997.0)
        ->and($big->patterns[0]['reusable'])->toBeGreaterThan(80.0)
        ->and($small->patterns[0]['remnants'][0]['reusable'])->toBeFalse()
        ->and($small->patterns[0]['reusable'])->toBe(0.0);
});

test('complementary 45 degree miters nest back to back and save the wedge', function (): void {
    $params = new CuttingParams(kerf: 3);
    $mitred = (new LinearCuttingSolver)->solve(cutPieces([[1000.0, 6]], 50.0, 45.0, 45.0), [bar('a', 6000, 60)], $params);
    $square = (new LinearCuttingSolver)->solve(cutPieces([[1000.0, 6]], 50.0), [bar('a', 6000, 60)], $params);
    $xs = array_column($mitred->patterns[0]['placements'], 'x');
    sort($xs);

    // 1000 + kerf / sin(45deg) - width / tan(45deg) = 954.24
    expect($mitred->stockCount())->toBe(1)
        ->and(round($xs[1] - $xs[0], 2))->toBe(954.24)
        ->and($square->stockCount())->toBe(2);
});

test('mitred pieces carry a trapezoid outline that alternates to nest', function (): void {
    $result = (new LinearCuttingSolver)->solve(cutPieces([[1000.0, 2]], 50.0, 45.0, 45.0), [bar('a', 6000, 60)], new CuttingParams(kerf: 3));
    $placements = $result->patterns[0]['placements'];

    expect($placements[0]['outline'])->toHaveCount(4)
        ->and($placements[0]['outline'][0][0])->toBe(0.0)
        ->and($placements[0]['outline'][3][0])->toBe(50.0)
        ->and($placements[1]['outline'][0][0])->toBeGreaterThan($placements[1]['x']);
});

test('the cuts are numbered one per piece in bar order', function (): void {
    $result = (new LinearCuttingSolver)->solve(cutPieces([[1000.0, 3]]), [bar('a', 6000, 60)], new CuttingParams);
    $cuts = $result->patterns[0]['cuts'];

    expect(array_column($cuts, 'sequence'))->toBe([1, 2, 3])
        ->and(array_column($result->patterns[0]['placements'], 'step'))->toBe([1, 2, 3]);
});

test('limited stock is respected', function (): void {
    $result = (new LinearCuttingSolver)->solve(cutPieces([[5000.0, 3]]), [bar('a', 6000, 60, 2)], new CuttingParams);

    expect($result->stockCount())->toBe(2)->and($result->unplaced)->toHaveCount(1);
});
