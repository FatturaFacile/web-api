<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Modules\MasterProductionSchedule\Domain\Enums\BucketGranularity;
use Modules\MasterProductionSchedule\Domain\Enums\TimeFenceZone;
use Modules\MasterProductionSchedule\Domain\Exceptions\MpsException;
use Modules\MasterProductionSchedule\Domain\Exceptions\TimeFenceViolationException;
use Modules\MasterProductionSchedule\Domain\Services\BucketPlanner;
use Modules\MasterProductionSchedule\Domain\Services\TimeFenceClassifier;
use Modules\MasterProductionSchedule\Domain\Services\TimeFenceGovernance;

it('classifies buckets into consecutive frozen, slushy and liquid zones from the anchor date', function (): void {
    $anchor = CarbonImmutable::parse('2028-02-01');
    $classifier = new TimeFenceClassifier;

    $zones = array_map(
        static fn (int $offset): string => $classifier->classify($anchor, $anchor->addDays($offset), 7, 21)->value,
        [-3, 0, 6, 7, 27, 28, 400],
    );

    expect($zones)->toBe(['Frozen', 'Frozen', 'Frozen', 'Slushy', 'Slushy', 'Liquid', 'Liquid']);
});

it('has no frozen zone when the frozen fence is zero and no slushy zone when it is zero too', function (): void {
    $anchor = CarbonImmutable::parse('2028-02-01');
    $classifier = new TimeFenceClassifier;

    expect($classifier->classify($anchor, $anchor, 0, 0))->toBe(TimeFenceZone::Liquid)
        ->and($classifier->classify($anchor, $anchor, 0, 14))->toBe(TimeFenceZone::Slushy);
});

it('ends the planning window after the three fences', function (): void {
    expect((new TimeFenceClassifier)->windowEnd(CarbonImmutable::parse('2028-02-01'), 7, 21, 72)->toDateString())->toBe('2028-05-10');
});

it('cuts a horizon into weekly buckets that start on Monday and clip at both ends', function (): void {
    $periods = (new BucketPlanner)->plan(CarbonImmutable::parse('2028-02-02'), CarbonImmutable::parse('2028-02-20'), BucketGranularity::Weekly);

    expect(array_map(static fn ($period): string => $period->start->toDateString().'/'.$period->end->toDateString(), $periods))
        ->toBe(['2028-02-02/2028-02-06', '2028-02-07/2028-02-13', '2028-02-14/2028-02-20'])
        ->and($periods[0]->days())->toBe(5)
        ->and(array_map(static fn ($period): int => $period->index, $periods))->toBe([0, 1, 2]);
});

it('cuts daily and monthly buckets', function (): void {
    $planner = new BucketPlanner;

    expect($planner->plan(CarbonImmutable::parse('2028-02-27'), CarbonImmutable::parse('2028-03-01'), BucketGranularity::Daily))->toHaveCount(4);

    $months = $planner->plan(CarbonImmutable::parse('2028-01-15'), CarbonImmutable::parse('2028-03-10'), BucketGranularity::Monthly);
    expect(array_map(static fn ($period): string => $period->start->toDateString().'/'.$period->end->toDateString(), $months))
        ->toBe(['2028-01-15/2028-01-31', '2028-02-01/2028-02-29', '2028-03-01/2028-03-10']);
});

it('rejects an inverted horizon and one with too many buckets', function (): void {
    $planner = new BucketPlanner;

    expect(fn () => $planner->plan(CarbonImmutable::parse('2028-02-10'), CarbonImmutable::parse('2028-02-01'), BucketGranularity::Daily))->toThrow(MpsException::class)
        ->and(fn () => $planner->plan(CarbonImmutable::parse('2028-01-01'), CarbonImmutable::parse('2030-01-01'), BucketGranularity::Daily))->toThrow(MpsException::class);
});

it('counts the days a period shares with a window', function (): void {
    $period = (new BucketPlanner)->plan(CarbonImmutable::parse('2028-02-07'), CarbonImmutable::parse('2028-02-13'), BucketGranularity::Weekly)[0];

    expect($period->overlapDays(CarbonImmutable::parse('2028-02-01'), CarbonImmutable::parse('2028-02-09')))->toBe(3)
        ->and($period->overlapDays(CarbonImmutable::parse('2028-02-14'), CarbonImmutable::parse('2028-02-20')))->toBe(0)
        ->and($period->overlapDays(CarbonImmutable::parse('2028-01-01'), CarbonImmutable::parse('2028-12-31')))->toBe(7);
});

it('lets a liquid edit through and warns on a slushy one', function (): void {
    $governance = new TimeFenceGovernance;

    expect($governance->assertEditable(TimeFenceZone::Liquid, false, false, false, null))->toBe([])
        ->and($governance->assertEditable(TimeFenceZone::Slushy, false, false, false, null))->toBe([TimeFenceGovernance::WarningSlushyZone]);
});

it('refuses a frozen, locked or released edit without the management override and an audit note', function (): void {
    $governance = new TimeFenceGovernance;

    expect(fn () => $governance->assertEditable(TimeFenceZone::Frozen, false, false, false, 'note'))->toThrow(TimeFenceViolationException::class)
        ->and(fn () => $governance->assertEditable(TimeFenceZone::Liquid, true, false, false, 'note'))->toThrow(TimeFenceViolationException::class)
        ->and(fn () => $governance->assertEditable(TimeFenceZone::Liquid, false, true, false, 'note'))->toThrow(TimeFenceViolationException::class)
        ->and(fn () => $governance->assertEditable(TimeFenceZone::Frozen, false, false, true, null))->toThrow(TimeFenceViolationException::class)
        ->and(fn () => $governance->assertEditable(TimeFenceZone::Frozen, false, false, true, '   '))->toThrow(TimeFenceViolationException::class);
});

it('accepts a frozen edit with the override and a note and reports it', function (): void {
    expect((new TimeFenceGovernance)->assertEditable(TimeFenceZone::Frozen, false, false, true, 'Customer escalation'))->toBe([TimeFenceGovernance::WarningManagementOverride]);
});
