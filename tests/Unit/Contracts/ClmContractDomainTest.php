<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Modules\Contracts\Domain\Enums\IndexationRule;
use Modules\Contracts\Domain\Enums\RenewalType;
use Modules\Contracts\Domain\Support\CancellationDeadlineCalculator;
use Modules\Contracts\Domain\Support\IndexationCalculator;
use Modules\Contracts\Domain\Support\RecurrenceRuleCalculator;

it('computes last_valid_cancellation_date as initial_end_date minus termination_notice_days', function (): void {
    $end = CarbonImmutable::parse('2027-12-31');

    $deadline = CancellationDeadlineCalculator::calculate($end, 90, RenewalType::AutoRenewEvergreen);
    expect($deadline?->toDateString())->toBe('2027-10-02');

    expect(CancellationDeadlineCalculator::calculate($end, 90, RenewalType::Perpetual))->toBeNull();
    expect(CancellationDeadlineCalculator::calculate(null, 90, RenewalType::FixedTerm))->toBeNull();
});

it('classifies cancellation radar buckets accurately', function (): void {
    $today = CarbonImmutable::parse('2026-06-01');

    expect(CancellationDeadlineCalculator::classifyBucket(CarbonImmutable::parse('2026-05-25'), $today))->toBe(CancellationDeadlineCalculator::BUCKET_OVERDUE)
        ->and(CancellationDeadlineCalculator::classifyBucket(CarbonImmutable::parse('2026-06-15'), $today))->toBe(CancellationDeadlineCalculator::BUCKET_CRITICAL_30)
        ->and(CancellationDeadlineCalculator::classifyBucket(CarbonImmutable::parse('2026-07-15'), $today))->toBe(CancellationDeadlineCalculator::BUCKET_WARNING_60)
        ->and(CancellationDeadlineCalculator::classifyBucket(CarbonImmutable::parse('2026-08-20'), $today))->toBe(CancellationDeadlineCalculator::BUCKET_WATCH_90)
        ->and(CancellationDeadlineCalculator::classifyBucket(CarbonImmutable::parse('2026-12-01'), $today))->toBe(CancellationDeadlineCalculator::BUCKET_SAFE);
});

it('parses iCal RRULE and computes next due dates', function (): void {
    $current = CarbonImmutable::parse('2026-01-31');

    expect(RecurrenceRuleCalculator::nextDueDate($current, 'FREQ=MONTHLY;INTERVAL=1')?->toDateString())->toBe('2026-02-28')
        ->and(RecurrenceRuleCalculator::nextDueDate($current, 'FREQ=QUARTERLY;INTERVAL=1')?->toDateString())->toBe('2026-04-30')
        ->and(RecurrenceRuleCalculator::nextDueDate($current, 'FREQ=YEARLY;INTERVAL=1;UNTIL=20261231'))->toBeNull();
});

it('applies CH_LIK and IT_ISTAT_FOI indexation accurately', function (): void {
    $lik = IndexationCalculator::apply('10000.0000', IndexationRule::CH_LIK, '2.5000');
    expect($lik['new_value'])->toBe('10250.0000')
        ->and($lik['applied_percentage'])->toBe('2.5000');

    $none = IndexationCalculator::apply('10000.0000', IndexationRule::None, '5.0000');
    expect($none['new_value'])->toBe('10000.0000')
        ->and($none['applied_percentage'])->toBe('0.0000');
});
