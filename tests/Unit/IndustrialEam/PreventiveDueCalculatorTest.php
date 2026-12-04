<?php

declare(strict_types=1);

use Modules\IndustrialEam\Domain\Enums\TriggerType;
use Modules\IndustrialEam\Domain\Services\PreventiveDueCalculator;

function eamDue(TriggerType $trigger, array $overrides = []): bool
{
    $values = array_merge([
        'date' => null, 'hours' => null, 'strokes' => null, 'now' => new DateTimeImmutable('2028-03-10 10:00:00'),
        'currentHours' => 0.0, 'currentStrokes' => 0, 'iot' => null, 'threshold' => null,
    ], $overrides);

    return (new PreventiveDueCalculator)->isDue($trigger, $values['date'], $values['hours'], $values['strokes'], $values['now'], $values['currentHours'], $values['currentStrokes'], $values['iot'], $values['threshold']);
}

it('is due on the calendar date and after it, not before', function (): void {
    expect(eamDue(TriggerType::CalendarDays, ['date' => new DateTimeImmutable('2028-03-10')]))->toBeTrue()
        ->and(eamDue(TriggerType::CalendarDays, ['date' => new DateTimeImmutable('2028-03-01')]))->toBeTrue()
        ->and(eamDue(TriggerType::CalendarDays, ['date' => new DateTimeImmutable('2028-03-11')]))->toBeFalse()
        ->and(eamDue(TriggerType::CalendarDays))->toBeFalse();
});

it('is due when the running hours reach the next due value', function (): void {
    expect(eamDue(TriggerType::RunningHoursInterval, ['hours' => 500.0, 'currentHours' => 499.99]))->toBeFalse()
        ->and(eamDue(TriggerType::RunningHoursInterval, ['hours' => 500.0, 'currentHours' => 500.0]))->toBeTrue()
        ->and(eamDue(TriggerType::RunningHoursInterval, ['hours' => 500.0, 'currentHours' => 720.0]))->toBeTrue();
});

it('is due when the production strokes reach the next due value', function (): void {
    expect(eamDue(TriggerType::ProductionStrokesInterval, ['strokes' => 1_000_000, 'currentStrokes' => 999_999]))->toBeFalse()
        ->and(eamDue(TriggerType::ProductionStrokesInterval, ['strokes' => 1_000_000, 'currentStrokes' => 1_000_000]))->toBeTrue();
});

it('is due when the IoT reading reaches the threshold, and never without a reading', function (): void {
    expect(eamDue(TriggerType::IotThreshold, ['iot' => 7.0, 'threshold' => 7.1]))->toBeFalse()
        ->and(eamDue(TriggerType::IotThreshold, ['iot' => 7.1, 'threshold' => 7.1]))->toBeTrue()
        ->and(eamDue(TriggerType::IotThreshold, ['iot' => null, 'threshold' => 7.1]))->toBeFalse();
});

it('moves the next due value one interval past the counter at the moment of the trigger', function (): void {
    $calculator = new PreventiveDueCalculator;
    $from = new DateTimeImmutable('2028-03-10 10:00:00');

    expect($calculator->nextDue(TriggerType::CalendarDays, $from, 100.0, 5, 30, null, null))
        ->toBe(['next_due_date' => '2028-04-09', 'next_due_hours' => null, 'next_due_strokes' => null])
        ->and($calculator->nextDue(TriggerType::RunningHoursInterval, $from, 15340.0, 5, null, 500.0, null))
        ->toBe(['next_due_date' => null, 'next_due_hours' => 15840.0, 'next_due_strokes' => null])
        ->and($calculator->nextDue(TriggerType::ProductionStrokesInterval, $from, 100.0, 4_550_000, null, null, 1_000_000))
        ->toBe(['next_due_date' => null, 'next_due_hours' => null, 'next_due_strokes' => 5_550_000])
        ->and($calculator->nextDue(TriggerType::IotThreshold, $from, 100.0, 5, null, null, null))
        ->toBe(['next_due_date' => null, 'next_due_hours' => null, 'next_due_strokes' => null]);
});
