<?php

declare(strict_types=1);

use Modules\CuttingOptimizer\Domain\Services\GuillotineCuttingSolver;
use Modules\CuttingOptimizer\Domain\Values\CuttingParams;
use Modules\CuttingOptimizer\Domain\Values\Piece;
use Modules\CuttingOptimizer\Domain\Values\StockUnit;

/**
 * @param  list<array{0: float, 1: float, 2: int, 3?: string}>  $demand  [length, width, quantity, grain]
 * @return list<Piece>
 */
function panels(array $demand): array
{
    $pieces = [];
    $index = 0;

    foreach ($demand as $row) {
        for ($i = 0; $i < $row[2]; $i++) {
            $pieces[] = new Piece('p-'.$row[0].'x'.$row[1], $index++, $row[0], $row[1], 90.0, 90.0, $row[3] ?? 'None');
        }
    }

    return $pieces;
}

function sheet(string $key = 'S', float $length = 2800.0, float $width = 2070.0, array $defects = [], bool $remnant = false, ?int $available = null): StockUnit
{
    return new StockUnit($key, $remnant ? StockUnit::REMNANT : StockUnit::PROFILE, $key, $length, $width, 18.0, 100.0, $available, $defects);
}

/**
 * @param  array<string, mixed>  $a
 * @param  array<string, mixed>  $b
 */
function overlaps(array $a, array $b): bool
{
    return $a['x'] < $b['x'] + $b['width'] - 0.001 && $a['x'] + $a['width'] > $b['x'] + 0.001 && $a['y'] < $b['y'] + $b['height'] - 0.001 && $a['y'] + $a['height'] > $b['y'] + 0.001;
}

test('parts are placed inside the sheet without overlapping and separated by the kerf', function (): void {
    $result = (new GuillotineCuttingSolver)->solve(panels([[800.0, 600.0, 6], [500.0, 400.0, 10], [1200.0, 300.0, 4]]), [sheet()], new CuttingParams(kerf: 4, headTrim: 5, tailTrim: 5, minRemnantLength: 500, minRemnantWidth: 400));

    expect($result->unplaced)->toBe([]);

    $count = 0;

    foreach ($result->patterns as $pattern) {
        $placements = $pattern['placements'];
        $count += count($placements);

        foreach ($placements as $i => $a) {
            expect($a['x'])->toBeGreaterThanOrEqual(5.0)->and($a['y'])->toBeGreaterThanOrEqual(5.0)
                ->and($a['x'] + $a['width'])->toBeLessThanOrEqual(2795.001)->and($a['y'] + $a['height'])->toBeLessThanOrEqual(2065.001);

            foreach (array_slice($placements, $i + 1) as $b) {
                expect(overlaps($a, $b))->toBeFalse();
            }
        }
    }

    expect($count)->toBe(20);
});

test('cuts are numbered in machine order with stage 1 rips, stage 2 cross cuts and stage 3 trims', function (): void {
    $result = (new GuillotineCuttingSolver)->solve(panels([[1000.0, 500.0, 2], [900.0, 400.0, 1]]), [sheet()], new CuttingParams(kerf: 3));
    $cuts = $result->patterns[0]['cuts'];

    expect(array_column($cuts, 'sequence'))->toBe(range(1, count($cuts)))
        ->and($cuts[0]['stage'])->toBe(1)
        ->and(array_unique(array_column($cuts, 'stage')))->toContain(2)->toContain(3);

    $stages = array_column($result->patterns[0]['placements'], 'guillotine_stage');
    expect($stages)->toContain(2)->toContain(3);
});

test('a part rotates by 90 degrees to fit when rotation is allowed and stays put when it is not', function (): void {
    $stock = sheet('S', 1000.0, 600.0);
    $tall = panels([[500.0, 900.0, 1]]);

    $allowed = (new GuillotineCuttingSolver)->solve($tall, [$stock], new CuttingParams(allow90: true));
    $forbidden = (new GuillotineCuttingSolver)->solve($tall, [$stock], new CuttingParams(allow90: false));

    expect($allowed->unplaced)->toBe([])->and($allowed->patterns[0]['placements'][0]['rotation'])->toBe(90.0)
        ->and($forbidden->unplaced)->toHaveCount(1);
});

test('grain direction is enforced when requested', function (): void {
    $stock = sheet('S', 3000.0, 1500.0);
    $horizontal = (new GuillotineCuttingSolver)->solve(panels([[800.0, 400.0, 2, 'Horizontal']]), [$stock], new CuttingParams(enforceGrain: true, allow90: true));
    $vertical = (new GuillotineCuttingSolver)->solve(panels([[800.0, 400.0, 2, 'Vertical']]), [$stock], new CuttingParams(enforceGrain: true, allow90: true));

    expect(array_unique(array_column($horizontal->patterns[0]['placements'], 'rotation')))->toBe([0.0])
        ->and(array_unique(array_column($vertical->patterns[0]['placements'], 'rotation')))->toBe([90.0]);
});

test('parts avoid the mapped surface defect zones', function (): void {
    $defect = ['x' => 0.0, 'y' => 0.0, 'width' => 1000.0, 'height' => 2070.0, 'type' => 'crack'];
    $result = (new GuillotineCuttingSolver)->solve(panels([[500.0, 400.0, 4]]), [sheet('S', 2800.0, 2070.0, [$defect])], new CuttingParams(kerf: 3));

    expect($result->unplaced)->toBe([]);

    foreach ($result->patterns[0]['placements'] as $placement) {
        expect($placement['x'])->toBeGreaterThanOrEqual(1000.0);
    }
});

test('leftover rectangles are classified against the minimum remnant size', function (): void {
    $result = (new GuillotineCuttingSolver)->solve(panels([[800.0, 600.0, 1]]), [sheet('S', 2800.0, 2070.0)], new CuttingParams(kerf: 3, minRemnantLength: 500, minRemnantWidth: 400));
    $pattern = $result->patterns[0];
    $reusable = array_filter($pattern['remnants'], static fn (array $r): bool => $r['reusable']);

    expect($reusable)->not->toBe([])->and($pattern['reusable'])->toBeGreaterThan(50.0)
        ->and(round($pattern['yield'] + $pattern['reusable'] + $pattern['scrap'], 1))->toBe(100.0);

    $strict = (new GuillotineCuttingSolver)->solve(panels([[800.0, 600.0, 1]]), [sheet('S', 2800.0, 2070.0)], new CuttingParams(kerf: 3, minRemnantLength: 5000, minRemnantWidth: 4000));
    expect($strict->patterns[0]['reusable'])->toBe(0.0);
});

test('a remnant sheet is used before a virgin one and a part that fits nowhere is unplaced', function (): void {
    $remnant = sheet('R:1', 1200.0, 800.0, [], true, 1);
    $result = (new GuillotineCuttingSolver)->solve(panels([[1000.0, 700.0, 1], [900.0, 600.0, 1]]), [sheet('V'), $remnant], new CuttingParams(remnantFirst: true));

    expect($result->patterns[0]['stock']->key)->toBe('R:1')->and($result->virginCount())->toBe(1);

    $tooBig = (new GuillotineCuttingSolver)->solve(panels([[5000.0, 5000.0, 1]]), [sheet('V')], new CuttingParams);
    expect($tooBig->unplaced)->toHaveCount(1)->and($tooBig->patterns)->toBe([]);
});

test('parts without a width are rejected as unplaced', function (): void {
    $result = (new GuillotineCuttingSolver)->solve([new Piece('x', 0, 500.0, 0.0)], [sheet()], new CuttingParams);

    expect($result->unplaced)->toHaveCount(1);
});
