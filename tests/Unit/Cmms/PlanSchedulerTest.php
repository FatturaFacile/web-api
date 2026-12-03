<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Modules\Cmms\Domain\Enums\TimeUnit;
use Modules\Cmms\Domain\Enums\TriggerType;
use Modules\Cmms\Domain\Services\PlanScheduler;

it('adds the interval in the unit of the plan without overflowing the month', function (): void {
    $scheduler = new PlanScheduler;
    $anchor = CarbonImmutable::parse('2028-01-31');

    expect($scheduler->nextDueDate($anchor, 10, TimeUnit::Days)->toDateString())->toBe('2028-02-10')
        ->and($scheduler->nextDueDate($anchor, 2, TimeUnit::Weeks)->toDateString())->toBe('2028-02-14')
        ->and($scheduler->nextDueDate($anchor, 1, TimeUnit::Months)->toDateString())->toBe('2028-02-29')
        ->and($scheduler->nextDueDate($anchor, 1, TimeUnit::Years)->toDateString())->toBe('2029-01-31')
        ->and($scheduler->nextDueDate(CarbonImmutable::parse('2028-02-29'), 1, TimeUnit::Years)->toDateString())->toBe('2029-02-28');
});

it('derives the due reading from the anchor', function (): void {
    expect((new PlanScheduler)->nextDueReading(120.0, 500.0))->toBe(620.0);
});

it('is due from the advance notice before the due date', function (): void {
    $scheduler = new PlanScheduler;
    $due = CarbonImmutable::parse('2028-03-10');

    expect($scheduler->evaluate(TriggerType::Time, $due, null, 0.0, CarbonImmutable::parse('2028-03-04'), 5, 0)['due'])->toBeFalse()
        ->and($scheduler->evaluate(TriggerType::Time, $due, null, 0.0, CarbonImmutable::parse('2028-03-05'), 5, 0))->toBe(['due' => true, 'reason' => 'time', 'overdue' => false])
        ->and($scheduler->evaluate(TriggerType::Time, $due, null, 0.0, CarbonImmutable::parse('2028-03-11'), 5, 0)['overdue'])->toBeTrue();
});

it('allows the tolerance window before a plan is overdue', function (): void {
    $scheduler = new PlanScheduler;
    $due = CarbonImmutable::parse('2028-03-10');

    expect($scheduler->evaluate(TriggerType::Time, $due, null, 0.0, CarbonImmutable::parse('2028-03-12'), 0, 3)['overdue'])->toBeFalse()
        ->and($scheduler->evaluate(TriggerType::Time, $due, null, 0.0, CarbonImmutable::parse('2028-03-14'), 0, 3)['overdue'])->toBeTrue();
});

it('is due once the meter reaches the due reading', function (): void {
    $scheduler = new PlanScheduler;
    $today = CarbonImmutable::parse('2028-03-01');

    expect($scheduler->evaluate(TriggerType::Usage, null, 500.0, 499.9, $today, 0, 0)['due'])->toBeFalse()
        ->and($scheduler->evaluate(TriggerType::Usage, null, 500.0, 500.0, $today, 0, 0))->toBe(['due' => true, 'reason' => 'usage', 'overdue' => true]);
});

it('ignores the dates of a usage plan and the meter of a time plan', function (): void {
    $scheduler = new PlanScheduler;
    $today = CarbonImmutable::parse('2028-03-20');

    expect($scheduler->evaluate(TriggerType::Usage, CarbonImmutable::parse('2028-03-01'), 500.0, 10.0, $today, 0, 0)['due'])->toBeFalse()
        ->and($scheduler->evaluate(TriggerType::Time, CarbonImmutable::parse('2028-04-01'), 5.0, 10.0, $today, 0, 0)['due'])->toBeFalse();
});

it('fires a hybrid plan on whichever threshold comes first', function (): void {
    $scheduler = new PlanScheduler;
    $today = CarbonImmutable::parse('2028-03-01');
    $due = CarbonImmutable::parse('2028-06-01');

    expect($scheduler->evaluate(TriggerType::Hybrid, $due, 500.0, 100.0, $today, 0, 0)['due'])->toBeFalse()
        ->and($scheduler->evaluate(TriggerType::Hybrid, $due, 500.0, 600.0, $today, 0, 0)['reason'])->toBe('usage')
        ->and($scheduler->evaluate(TriggerType::Hybrid, $due, 500.0, 100.0, CarbonImmutable::parse('2028-06-02'), 0, 0)['reason'])->toBe('time')
        ->and($scheduler->evaluate(TriggerType::Hybrid, $due, 500.0, 600.0, CarbonImmutable::parse('2028-06-02'), 0, 0)['reason'])->toBe('time_and_usage');
});
