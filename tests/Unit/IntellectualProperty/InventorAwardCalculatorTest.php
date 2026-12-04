<?php

declare(strict_types=1);

use Modules\IntellectualProperty\Domain\Enums\AwardRegime;
use Modules\IntellectualProperty\Domain\Enums\InventionCategory;
use Modules\IntellectualProperty\Domain\Services\InventorAwardCalculator;

it('awards a company invention the inventor share of the patent value after the company contribution (Art. 64 CPI)', function (): void {
    $result = InventorAwardCalculator::fromConfig()->calculate(AwardRegime::IT_ART_64_CPI, InventionCategory::COMPANY_INVENTION, 200000, 60000, 40, 50);

    // 200000 x 50% x (1 - 40%) = 60000
    expect($result['award_amount'])->toBe(60000.0)
        ->and($result['basis'])->toMatchArray(['fair_value' => 60000.0, 'salary_offset' => 0.0, 'capped' => false]);
});

it('treats a service invention as paid by the salary unless the salary share is lowered', function (): void {
    $calculator = InventorAwardCalculator::fromConfig();

    $included = $calculator->calculate(AwardRegime::IT_ART_64_CPI, InventionCategory::SERVICE_INVENTION, 200000, 60000, 40, 50);
    $partial = $calculator->calculate(AwardRegime::IT_ART_64_CPI, InventionCategory::SERVICE_INVENTION, 200000, 60000, 40, 50, 25);

    expect($included['award_amount'])->toBe(0.0)
        ->and($included['basis']['salary_offset'])->toBe(60000.0)
        ->and($partial['award_amount'])->toBe(45000.0);
});

it('caps a Swiss special compensation (Art. 332 CO) as a multiple of the annual salary', function (): void {
    $result = InventorAwardCalculator::fromConfig()->calculate(AwardRegime::CH_ART_332_CO, InventionCategory::OCCASIONAL_INVENTION, 500000, 100000, 20, 100);

    // fair value 400000, cap 2 x 100000
    expect($result['basis']['fair_value'])->toBe(400000.0)
        ->and($result['award_amount'])->toBe(200000.0)
        ->and($result['basis']['capped'])->toBeTrue();
});

it('keeps the contractual regime free of presumptions and caps', function (): void {
    $result = InventorAwardCalculator::fromConfig()->calculate(AwardRegime::CONTRACTUAL, InventionCategory::SERVICE_INVENTION, 100000, 50000, 0, 25);

    expect($result['award_amount'])->toBe(25000.0);
});

it('clamps percentages and a negative patent value', function (): void {
    $calculator = InventorAwardCalculator::fromConfig();

    expect($calculator->calculate(AwardRegime::IT_ART_64_CPI, InventionCategory::COMPANY_INVENTION, -100, 0, 150, 50)['award_amount'])->toBe(0.0)
        ->and($calculator->calculate(AwardRegime::IT_ART_64_CPI, InventionCategory::COMPANY_INVENTION, 1000, 0, -20, 150)['award_amount'])->toBe(1000.0);
});
