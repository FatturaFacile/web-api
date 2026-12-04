<?php

declare(strict_types=1);

use Modules\IntellectualProperty\Domain\Services\DossierIntegrity;
use Modules\IntellectualProperty\Domain\Services\PatentBoxCalculator;

it('computes the OECD nexus ratio with the 30 percent uplift', function (): void {
    $calculator = PatentBoxCalculator::fromConfig();

    // (180000 + 40000) x 1.30 / (180000 + 40000 + 20000 + 0) = 286000 / 240000, capped at 1.
    expect($calculator->nexusRatio(180000, 40000, 20000, 0))->toBe(1.0)
        ->and($calculator->nexusRatio(100000, 0, 100000, 100000))->toBe(0.4333)
        ->and($calculator->nexusRatio(0, 0, 50000, 50000))->toBe(0.0)
        ->and($calculator->nexusRatio(0, 0, 0, 0))->toBe(0.0);
});

it('never lifts the nexus ratio above one and ignores negative costs', function (): void {
    $calculator = PatentBoxCalculator::fromConfig();

    expect($calculator->nexusRatio(100, 0, 0, 0))->toBe(1.0)
        ->and($calculator->nexusRatio(-500, 100, 0, 0))->toBe(1.0);
});

it('relieves the nexus share of the net IP profit by the cantonal percentage, capped at 90', function (): void {
    $result = PatentBoxCalculator::fromConfig()->swiss(120000, 0.8, 95, 220000);

    expect($result['nexus_qualifying_profit'])->toBe(96000.0)
        ->and($result['relief_pct'])->toBe(90.0)
        ->and($result['tax_exempt_ip_income'])->toBe(86400.0)
        ->and($result['estimated_tax_saving'])->toBe(12096.0)
        ->and($result['rd_super_deduction_total'])->toBe(330000.0)
        ->and($result['rd_super_deduction_extra'])->toBe(110000.0);
});

it('uses the default cantonal relief when none is given', function (): void {
    expect(PatentBoxCalculator::fromConfig()->swiss(100000, 1.0, null, 0)['relief_pct'])->toBe(90.0);
});

it('unlocks the Italian 110 percent super deduction of the earlier years in the year the right is granted', function (): void {
    $calculator = PatentBoxCalculator::fromConfig();

    $before = $calculator->italian([2023 => 100000.0, 2024 => 150000.0, 2025 => 50000.0], 2025, null);
    $granted = $calculator->italian([2023 => 100000.0, 2024 => 150000.0, 2025 => 50000.0], 2025, 2025);

    expect($before['super_deduction_amount'])->toBe(0.0)
        ->and($before['accumulating_costs'])->toBe(300000.0)
        ->and(array_column($before['tracking'], 'status'))->toBe(['ACCUMULATING', 'ACCUMULATING', 'ACCUMULATING'])
        ->and($granted['unlocked_costs'])->toBe(300000.0)
        ->and($granted['super_deduction_amount'])->toBe(330000.0)
        ->and($granted['estimated_tax_saving'])->toBe(round(330000 * 27.9 / 100, 2))
        ->and(array_column($granted['tracking'], 'unlock_year'))->toBe([2025, 2025, 2025]);
});

it('unlocks only the costs of the current year once the right was granted earlier', function (): void {
    $result = PatentBoxCalculator::fromConfig()->italian([2024 => 150000.0, 2025 => 50000.0, 2026 => 70000.0], 2026, 2025);

    expect($result['unlocked_costs'])->toBe(70000.0)
        ->and($result['super_deduction_amount'])->toBe(77000.0)
        ->and($result['tracking'][0])->toMatchArray(['fiscal_year' => 2024, 'status' => 'UNLOCKED', 'unlock_year' => 2025]);
});

it('expires the costs that fall outside the eight year recapture window', function (): void {
    $calculator = PatentBoxCalculator::fromConfig();

    // Costs of 2016 are older than the window of fiscal year 2025 and are not tracked; those of 2017 expire without a grant.
    $result = $calculator->italian([2016 => 10000.0, 2017 => 20000.0, 2025 => 30000.0], 2025, null);

    expect(array_column($result['tracking'], 'fiscal_year'))->toBe([2017, 2025])
        ->and($result['expired_costs'])->toBe(20000.0)
        ->and($result['accumulating_costs'])->toBe(30000.0);

    // A grant in the eighth year after the costs still unlocks them; costs of the ninth year back are outside the window.
    $late = $calculator->italian([2017 => 5000.0, 2018 => 20000.0, 2026 => 30000.0], 2026, 2026);

    expect(array_column($late['tracking'], 'fiscal_year'))->toBe([2018, 2026])
        ->and($late['tracking'][0]['status'])->toBe('UNLOCKED')
        ->and($late['unlocked_costs'])->toBe(50000.0)
        ->and($late['super_deduction_amount'])->toBe(55000.0);
});

it('hashes the dossier with the same SHA-256 whatever the order of the object keys', function (): void {
    $integrity = new DossierIntegrity;
    $first = ['b' => 1, 'a' => ['y' => 2.0, 'x' => [3, 1, 2]], 'c' => 'è'];
    $second = ['c' => 'è', 'a' => ['x' => [3, 1, 2], 'y' => 2.0], 'b' => 1];

    expect($integrity->hash($first))->toBe($integrity->hash($second))
        ->and(strlen($integrity->hash($first)))->toBe(64)
        ->and($integrity->verify($first, $integrity->hash($second)))->toBeTrue()
        ->and($integrity->verify(['a' => 1], $integrity->hash($first)))->toBeFalse()
        ->and($integrity->hash(['list' => [1, 2]]))->not->toBe($integrity->hash(['list' => [2, 1]]));
});
