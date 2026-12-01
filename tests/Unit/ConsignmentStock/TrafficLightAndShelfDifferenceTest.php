<?php

declare(strict_types=1);

use Modules\ConsignmentStock\Domain\Enums\TrafficLight;
use Modules\ConsignmentStock\Domain\Exceptions\ConsignmentRuleViolation;
use Modules\ConsignmentStock\Domain\Services\ShelfDifferenceCalculator;
use Modules\ConsignmentStock\Domain\Services\TrafficLightClassifier;

test('the traffic light is green above 30 days, amber up to 30, red up to 7 and once expired', function (int $days, TrafficLight $expected): void {
    expect((new TrafficLightClassifier)->classify($days))->toBe($expected);
})->with([
    'a year left' => [365, TrafficLight::Green],
    '31 days' => [31, TrafficLight::Green],
    '30 days' => [30, TrafficLight::Amber],
    '8 days' => [8, TrafficLight::Amber],
    '7 days' => [7, TrafficLight::Red],
    'today' => [0, TrafficLight::Red],
    'overdue' => [-12, TrafficLight::Red],
]);

test('the days remaining are whole calendar days and negative once the deadline passed', function (): void {
    $classifier = new TrafficLightClassifier;
    $today = new DateTimeImmutable('2027-06-10 15:30:00');

    expect($classifier->daysRemaining($today, new DateTimeImmutable('2027-06-10')))->toBe(0)
        ->and($classifier->daysRemaining($today, new DateTimeImmutable('2027-07-10 23:59:00')))->toBe(30)
        ->and($classifier->daysRemaining($today, new DateTimeImmutable('2027-06-01')))->toBe(-9);
});

test('the consumed quantity is the open quantity minus the counted remainder', function (): void {
    $calculator = new ShelfDifferenceCalculator;

    expect($calculator->consumed(20, 12))->toBe(8.0)
        ->and($calculator->consumed(20, 20))->toBe(0.0)
        ->and($calculator->consumed(20, 0))->toBe(20.0)
        ->and($calculator->consumed(7.5, 2.25))->toBe(5.25);
});

test('a count above the book balance or below zero is refused', function (): void {
    $calculator = new ShelfDifferenceCalculator;

    expect(fn () => $calculator->consumed(10, 11))->toThrow(ConsignmentRuleViolation::class)
        ->and(fn () => $calculator->consumed(10, -1))->toThrow(ConsignmentRuleViolation::class);
});
