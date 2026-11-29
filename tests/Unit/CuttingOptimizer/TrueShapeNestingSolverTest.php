<?php

declare(strict_types=1);

use Modules\CuttingOptimizer\Domain\Services\PolygonGeometry;
use Modules\CuttingOptimizer\Domain\Services\TrueShapeNestingSolver;
use Modules\CuttingOptimizer\Domain\Values\CuttingParams;
use Modules\CuttingOptimizer\Domain\Values\Piece;
use Modules\CuttingOptimizer\Domain\Values\StockUnit;

test('polygon helpers: area, rotation, containment and spacing', function (): void {
    $square = PolygonGeometry::rectangle(0.0, 0.0, 10.0, 10.0);
    $rotated = PolygonGeometry::normalize(PolygonGeometry::rotate($square, 90.0));

    expect(PolygonGeometry::area($square))->toBe(100.0)
        ->and(round(PolygonGeometry::area($rotated), 6))->toBe(100.0)
        ->and(PolygonGeometry::contains($square, 5.0, 5.0))->toBeTrue()
        ->and(PolygonGeometry::contains($square, 15.0, 5.0))->toBeFalse();

    $near = PolygonGeometry::rectangle(12.0, 0.0, 10.0, 10.0);
    $touching = PolygonGeometry::rectangle(10.0, 0.0, 10.0, 10.0);
    $overlap = PolygonGeometry::rectangle(5.0, 5.0, 10.0, 10.0);

    expect(PolygonGeometry::conflict($square, $near, 0.0))->toBeFalse()
        ->and(PolygonGeometry::conflict($square, $near, 5.0))->toBeTrue()
        ->and(PolygonGeometry::conflict($square, $touching, 0.0))->toBeFalse()
        ->and(PolygonGeometry::conflict($square, $overlap, 0.0))->toBeTrue();
});

test('triangle contours are nested without overlapping and respect the part spacing', function (): void {
    $triangle = [[0.0, 0.0], [300.0, 0.0], [0.0, 200.0]];
    $pieces = [];

    for ($i = 0; $i < 6; $i++) {
        $pieces[] = new Piece('t', $i, 300.0, 200.0, 90.0, 90.0, 'None', $triangle);
    }

    $params = new CuttingParams(partSpacing: 5, iterations: 5, timeBudgetSeconds: 2);
    $result = (new TrueShapeNestingSolver)->solve($pieces, [new StockUnit('S', StockUnit::PROFILE, 'S', 1000.0, 600.0, 2.0, 50.0)], $params);

    expect($result->unplaced)->toBe([])->and($result->patterns)->toHaveCount(1);

    $outlines = array_map(static fn (array $pl): array => $pl['outline'], $result->patterns[0]['placements']);

    foreach ($outlines as $i => $a) {
        [$x0, $y0, $x1, $y1] = PolygonGeometry::bbox($a);
        expect($x0)->toBeGreaterThanOrEqual(-0.001)->and($y0)->toBeGreaterThanOrEqual(-0.001)->and($x1)->toBeLessThanOrEqual(1000.001)->and($y1)->toBeLessThanOrEqual(600.001);

        foreach (array_slice($outlines, $i + 1) as $b) {
            expect(PolygonGeometry::conflict($a, $b, 4.9))->toBeFalse();
        }
    }

    // Two triangles interlock into a rectangle: better than six bounding boxes (300 x 200 each = 360000 mm2 of 600000).
    expect($result->patterns[0]['yield'])->toBeGreaterThan(14.0);
});

test('the nesting is deterministic for a seed', function (): void {
    $pieces = [];

    foreach ([[400.0, 300.0], [250.0, 250.0], [600.0, 150.0], [300.0, 300.0]] as $i => [$w, $h]) {
        $pieces[] = new Piece('r'.$i, $i, $w, $h);
    }

    $stock = [new StockUnit('S', StockUnit::PROFILE, 'S', 1000.0, 600.0, 2.0, 50.0)];
    $params = new CuttingParams(partSpacing: 3, iterations: 8, seed: 42, timeBudgetSeconds: 5);
    $a = (new TrueShapeNestingSolver)->solve($pieces, $stock, $params);
    $b = (new TrueShapeNestingSolver)->solve($pieces, $stock, $params);

    expect(array_map(static fn (array $pl): array => [$pl['x'], $pl['y'], $pl['rotation']], $a->patterns[0]['placements']))
        ->toBe(array_map(static fn (array $pl): array => [$pl['x'], $pl['y'], $pl['rotation']], $b->patterns[0]['placements']));
});

test('defect zones are obstacles and an oversized part is unplaced', function (): void {
    $defect = ['x' => 0.0, 'y' => 0.0, 'width' => 500.0, 'height' => 600.0, 'type' => 'knot'];
    $stock = [new StockUnit('S', StockUnit::PROFILE, 'S', 1000.0, 600.0, 2.0, 50.0, null, [$defect])];
    $result = (new TrueShapeNestingSolver)->solve(
        [new Piece('a', 0, 400.0, 300.0), new Piece('big', 1, 2000.0, 2000.0)],
        $stock,
        new CuttingParams(iterations: 0),
    );

    expect($result->unplaced)->toHaveCount(1)->and($result->unplaced[0]->itemId)->toBe('big')
        ->and($result->patterns[0]['placements'][0]['x'])->toBeGreaterThanOrEqual(500.0);
});

test('a remnant sheet is nested before a virgin sheet and the free area is classified', function (): void {
    $remnant = new StockUnit('R:1', StockUnit::REMNANT, 'R:1', 800.0, 500.0, 2.0, 0.0, 1);
    $virgin = new StockUnit('V', StockUnit::PROFILE, 'V', 3000.0, 1500.0, 2.0, 80.0);
    $result = (new TrueShapeNestingSolver)->solve([new Piece('a', 0, 300.0, 200.0)], [$virgin, $remnant], new CuttingParams(iterations: 0, minRemnantLength: 300, minRemnantWidth: 200));

    expect($result->patterns[0]['stock']->key)->toBe('R:1')->and($result->virginCount())->toBe(0)
        ->and($result->patterns[0]['remnants'])->not->toBe([]);
});
