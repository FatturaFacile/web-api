<?php

declare(strict_types=1);

use Modules\PackagingCompliance\Domain\Services\PackagingWeightCalculator;
use Modules\PackagingCompliance\Domain\Support\Dec;
use Modules\PackagingCompliance\Domain\ValueObjects\PackagingProfile;

require_once __DIR__.'/PackagingUnitSupport.php';

test('the packages of every level chain from the units sold up to the pallet', function (): void {
    $levels = (new PackagingWeightCalculator)->breakdown(pkgItalianProfile(), '120');

    expect(array_map(static fn ($level): string => $level->level->value, $levels))->toBe(['PRIMARY', 'SECONDARY', 'TERTIARY'])
        ->and(array_map(static fn ($level): string => $level->packages, $levels))->toBe(['120', '10', '1'])
        ->and(Dec::cmp($levels[0]->weightKg, '42'))->toBe(0)
        ->and(Dec::cmp($levels[1]->weightKg, '4'))->toBe(0)
        ->and(Dec::cmp($levels[2]->weightKg, '25'))->toBe(0);
});

test('a partly filled package counts as a whole one', function (): void {
    $levels = (new PackagingWeightCalculator)->breakdown(pkgItalianProfile(), '130');

    // 130 bottles: 11 cartons (one partly filled) and still one pallet.
    expect(array_map(static fn ($level): string => $level->packages, $levels))->toBe(['130', '11', '1']);

    $many = (new PackagingWeightCalculator)->breakdown(pkgItalianProfile(), '5000');

    // 5000 bottles: 417 cartons, 11 pallets.
    expect(array_map(static fn ($level): string => $level->packages, $many))->toBe(['5000', '417', '11']);
});

test('the weight is summed by material', function (): void {
    $weights = (new PackagingWeightCalculator)->weightByMaterial(pkgItalianProfile(), '120');

    expect(Dec::cmp($weights['GLASS'], '42'))->toBe(0)
        ->and(Dec::cmp($weights['PAPER'], '4'))->toBe(0)
        ->and(Dec::cmp($weights['WOOD'], '25'))->toBe(0);
});

test('a product without packaging and a zero quantity weigh nothing', function (): void {
    $calculator = new PackagingWeightCalculator;

    expect($calculator->breakdown(new PackagingProfile([]), '10'))->toBe([])
        ->and(Dec::isZero($calculator->breakdown(pkgItalianProfile(), '0')[0]->weightKg))->toBeTrue();
});

test('the decimal helper rounds half up and keeps the precision of bcmath', function (): void {
    expect(Dec::round('1.005', 2))->toBe('1.01')
        ->and(Dec::round('-1.005', 2))->toBe('-1.01')
        ->and(Dec::round('1.004', 2))->toBe('1.00')
        ->and(Dec::ceil('2.0000000001'))->toBe('3')
        ->and(Dec::ceil('2'))->toBe('2')
        ->and(Dec::percent('200', '12.5'))->toBe('25.0000000000')
        ->and(Dec::of(0.1 + 0.2))->toBe('0.3')
        ->and(Dec::min('2', '3'))->toBe('2');
});
