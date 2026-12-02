<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Modules\Inventory\DTOs\ShelfLifeRequirement;
use Modules\Inventory\Enums\ShelfLifeEnforcementMode;
use Modules\Inventory\Enums\ShelfLifeReferenceDate;
use Modules\Inventory\Enums\ShelfLifeTrackingMode;
use Modules\Inventory\Enums\ShelfLifeTrafficLight;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\StockLot;
use Modules\Inventory\Services\ShelfLifeCalculatorService;

beforeEach(function (): void {
    $this->calculator = new ShelfLifeCalculatorService;
    $this->today = CarbonImmutable::parse('2027-06-15');
});

test('the traffic light follows the 90 / 30 day thresholds and turns black once expired', function (int $days, ShelfLifeTrafficLight $expected): void {
    expect(ShelfLifeTrafficLight::fromRemainingDays($days))->toBe($expected);
})->with([
    'a year left' => [365, ShelfLifeTrafficLight::Green],
    'ninety-one days' => [91, ShelfLifeTrafficLight::Green],
    'exactly ninety days' => [90, ShelfLifeTrafficLight::Yellow],
    'exactly thirty days' => [30, ShelfLifeTrafficLight::Yellow],
    'twenty-nine days' => [29, ShelfLifeTrafficLight::Red],
    'expires today' => [0, ShelfLifeTrafficLight::Red],
    'expired yesterday' => [-1, ShelfLifeTrafficLight::Black],
]);

test('remaining days and residual percentage use the production date as the start of the life', function (): void {
    $assessment = $this->calculator->assess(
        CarbonImmutable::parse('2027-07-15'),
        CarbonImmutable::parse('2027-04-16'),
        null,
        $this->today,
    );

    expect($assessment->remainingDays)->toBe(30)
        ->and($assessment->totalDays)->toBe(90)
        ->and($assessment->residualPercent)->toBe(33.33)
        ->and($assessment->trafficLight)->toBe(ShelfLifeTrafficLight::Yellow);
});

test('without a production date the item shelf life is the total life', function (): void {
    $assessment = $this->calculator->assess(CarbonImmutable::parse('2027-07-15'), null, 120, $this->today);

    expect($assessment->totalDays)->toBe(120)
        ->and($assessment->residualPercent)->toBe(25.0);
});

test('a lot with no governing date has nothing to measure', function (): void {
    $assessment = $this->calculator->assess(null, null, 120, $this->today);

    expect($assessment->remainingDays)->toBeNull()
        ->and($assessment->residualPercent)->toBeNull()
        ->and($assessment->trafficLight)->toBeNull();
});

test('an expired lot has negative remaining days and is black', function (): void {
    $assessment = $this->calculator->assess(CarbonImmutable::parse('2027-06-10'), CarbonImmutable::parse('2027-01-01'), null, $this->today);

    expect($assessment->remainingDays)->toBe(-5)
        ->and($assessment->isExpired())->toBeTrue()
        ->and($assessment->trafficLight)->toBe(ShelfLifeTrafficLight::Black);
});

test('the governing date follows the item basis and falls back to the other date', function (): void {
    $lot = new StockLot(['expiration_date' => '2027-09-01', 'best_before_date' => '2027-08-01']);
    $expiryItem = new StockItem(['expiry_basis' => 'expiry_date']);
    $bestBeforeItem = new StockItem(['expiry_basis' => 'best_before_date']);

    expect($this->calculator->governingDate($lot, $expiryItem)?->toDateString())->toBe('2027-09-01')
        ->and($this->calculator->governingDate($lot, $bestBeforeItem)?->toDateString())->toBe('2027-08-01')
        ->and($this->calculator->governingDate(new StockLot(['best_before_date' => '2027-08-01']), $expiryItem)?->toDateString())->toBe('2027-08-01')
        ->and($this->calculator->governingDate(new StockLot, $expiryItem))->toBeNull();
});

test('compliance fails on the days or on the percentage of the requirement', function (): void {
    $requirement = new ShelfLifeRequirement(60, 70.0, ShelfLifeEnforcementMode::HardBlock, ShelfLifeReferenceDate::ShipmentDate, 'rule', 'r1');

    $enoughOfBoth = $this->calculator->assess(CarbonImmutable::parse('2027-09-13'), CarbonImmutable::parse('2027-06-05'), null, $this->today);
    $tooFewDays = $this->calculator->assess(CarbonImmutable::parse('2027-07-25'), CarbonImmutable::parse('2027-06-15'), null, $this->today);
    $tooLowPercent = $this->calculator->assess(CarbonImmutable::parse('2027-08-30'), CarbonImmutable::parse('2026-08-30'), null, $this->today);

    expect($this->calculator->compliance($enoughOfBoth, $requirement))->toBe(['compliant' => true, 'failed_on' => null])
        ->and($this->calculator->compliance($tooFewDays, $requirement))->toBe(['compliant' => false, 'failed_on' => 'days'])
        ->and($this->calculator->compliance($tooLowPercent, $requirement))->toBe(['compliant' => false, 'failed_on' => 'percent']);
});

test('a percentage rule cannot fail a lot whose total life is unknown', function (): void {
    $requirement = new ShelfLifeRequirement(null, 70.0, ShelfLifeEnforcementMode::WarnWithOverride, ShelfLifeReferenceDate::ShipmentDate, 'rule');
    $assessment = $this->calculator->assess(CarbonImmutable::parse('2027-06-20'), null, null, $this->today);

    expect($this->calculator->compliance($assessment, $requirement)['compliant'])->toBeTrue()
        ->and($this->calculator->compliance($assessment, ShelfLifeRequirement::none())['compliant'])->toBeTrue();
});

test('only the fefo modes pick by expiry and strict fefo is the only one that maps to a hard sequence', function (): void {
    expect(ShelfLifeTrackingMode::None->pickingStrategy())->toBeNull()
        ->and(ShelfLifeTrackingMode::Fifo->pickingStrategy()?->value)->toBe('fifo')
        ->and(ShelfLifeTrackingMode::Fefo->pickingStrategy()?->value)->toBe('fefo')
        ->and(ShelfLifeTrackingMode::FefoStrict->pickingStrategy()?->value)->toBe('fefo')
        ->and(ShelfLifeTrackingMode::FefoStrict->isFefo())->toBeTrue()
        ->and(ShelfLifeTrackingMode::Fifo->isFefo())->toBeFalse();
});
