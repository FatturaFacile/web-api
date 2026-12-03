<?php

declare(strict_types=1);

use Modules\MasterProductionSchedule\Domain\Enums\LotSizingPolicy;
use Modules\MasterProductionSchedule\Domain\Services\MpsProjectionCalculator;
use Modules\MasterProductionSchedule\Domain\ValueObjects\BucketInput;
use Modules\MasterProductionSchedule\Domain\ValueObjects\ScheduleParameters;

function mpsBucket(float $net, float $firm = 0.0, bool $frozen = false, ?float $confirmed = null, bool $manual = false): BucketInput
{
    return new BucketInput($net, $firm, $frozen, $confirmed, $manual);
}

it('suggests a lot-for-lot receipt that keeps the balance at the safety stock', function (): void {
    $result = (new MpsProjectionCalculator)->project(
        [mpsBucket(50, 40), mpsBucket(60, 10), mpsBucket(20), mpsBucket(80)],
        new ScheduleParameters(LotSizingPolicy::LotForLot, 30, 10),
    );

    // PAB(t) = PAB(t-1) + receipt - net demand, never below the safety stock of 10.
    expect(array_map(static fn ($bucket): float => $bucket->suggested, $result))->toBe([30.0, 60.0, 20.0, 80.0])
        ->and(array_map(static fn ($bucket): float => $bucket->pab, $result))->toBe([10.0, 10.0, 10.0, 10.0]);
});

it('rounds the suggestion up to the fixed order quantity and carries the surplus', function (): void {
    $result = (new MpsProjectionCalculator)->project(
        [mpsBucket(50), mpsBucket(60), mpsBucket(20), mpsBucket(80)],
        new ScheduleParameters(LotSizingPolicy::FixedOrderQty, 30, 10, fixedOrderQty: 100),
    );

    expect(array_map(static fn ($bucket): float => $bucket->suggested, $result))->toBe([100.0, 0.0, 100.0, 0.0])
        ->and(array_map(static fn ($bucket): float => $bucket->pab, $result))->toBe([80.0, 20.0, 100.0, 20.0]);
});

it('covers several buckets with one period order', function (): void {
    $result = (new MpsProjectionCalculator)->project(
        [mpsBucket(50), mpsBucket(60), mpsBucket(20), mpsBucket(80)],
        new ScheduleParameters(LotSizingPolicy::PeriodOrderQty, 30, 10, periodOrderBuckets: 2),
    );

    // Bucket 0 needs 30 for itself plus the next bucket's 60; bucket 2 covers buckets 2 and 3.
    expect($result[0]->suggested)->toBe(90.0)
        ->and($result[1]->suggested)->toBe(0.0)
        ->and($result[2]->suggested)->toBe(100.0)
        ->and($result[3]->suggested)->toBe(0.0)
        ->and($result[3]->pab)->toBe(10.0);
});

it('computes the discrete available to promise per receipt', function (): void {
    $result = (new MpsProjectionCalculator)->project(
        [mpsBucket(50, 40), mpsBucket(60, 10), mpsBucket(20, 0), mpsBucket(80, 0)],
        new ScheduleParameters(LotSizingPolicy::LotForLot, 30, 10),
    );

    // Bucket 0: on hand 30 + receipt 30 - firm orders until the next receipt (40) = 20.
    expect($result[0]->atp)->toBe(20.0)
        ->and($result[1]->atp)->toBe(50.0)
        ->and($result[2]->atp)->toBe(20.0)
        ->and($result[3]->atp)->toBe(80.0);
});

it('shows no ATP for buckets without a receipt and accumulates the firm orders up to the next one', function (): void {
    $result = (new MpsProjectionCalculator)->project(
        [mpsBucket(10, 5), mpsBucket(10, 8), mpsBucket(10, 4)],
        new ScheduleParameters(LotSizingPolicy::LotForLot, 100, 0),
    );

    // No receipt is needed: only the first bucket owns an ATP (on hand 100 minus all firm orders 17), the others have none.
    expect($result[0]->atp)->toBe(83.0)->and($result[1]->atp)->toBeNull()->and($result[2]->atp)->toBeNull();
});

it('floors the ATP at zero when firm orders exceed the supply', function (): void {
    $result = (new MpsProjectionCalculator)->project([mpsBucket(50, 90)], new ScheduleParameters(LotSizingPolicy::LotForLot, 0, 0, minimumOrderQty: 0));

    expect($result[0]->atp)->toBe(0.0);
});

it('keeps the confirmed receipt of a frozen bucket and counts none as zero', function (): void {
    $result = (new MpsProjectionCalculator)->project(
        [mpsBucket(50, 40, true, 60, true), mpsBucket(60, 10, true, null)],
        new ScheduleParameters(LotSizingPolicy::LotForLot, 30, 10),
    );

    expect($result[0]->receipt)->toBe(60.0)->and($result[0]->confirmed)->toBe(60.0)->and($result[0]->pab)->toBe(40.0)
        ->and($result[1]->receipt)->toBe(0.0)->and($result[1]->confirmed)->toBeNull()->and($result[1]->suggested)->toBe(30.0)
        ->and($result[1]->pab)->toBe(-20.0);
});

it('keeps a quantity the planner edited and fills the others with the suggestion', function (): void {
    $result = (new MpsProjectionCalculator)->project(
        [mpsBucket(50, 0, false, 80, true), mpsBucket(60, 0, false, 5, false)],
        new ScheduleParameters(LotSizingPolicy::LotForLot, 30, 10),
    );

    // Bucket 0 keeps the manual 80; bucket 1 ignores its stale 5 and takes the suggestion.
    expect($result[0]->receipt)->toBe(80.0)->and($result[0]->confirmed)->toBe(80.0)
        ->and($result[1]->confirmed)->toBe($result[1]->suggested)
        ->and($result[1]->pab)->toBe(10.0);
});

it('suggests nothing while the stock covers the demand and the safety stock', function (): void {
    $result = (new MpsProjectionCalculator)->project([mpsBucket(20), mpsBucket(20)], new ScheduleParameters(LotSizingPolicy::LotForLot, 100, 10));

    expect($result[0]->suggested)->toBe(0.0)->and($result[1]->suggested)->toBe(0.0)->and($result[1]->pab)->toBe(60.0);
});
