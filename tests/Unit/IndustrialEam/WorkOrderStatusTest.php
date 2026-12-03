<?php

declare(strict_types=1);

use Modules\IndustrialEam\Domain\Enums\AssetStatus;
use Modules\IndustrialEam\Domain\Enums\HierarchyLevel;
use Modules\IndustrialEam\Domain\Enums\SpareHealth;
use Modules\IndustrialEam\Domain\Enums\WorkOrderStatus;

it('follows the work order lifecycle', function (): void {
    expect(WorkOrderStatus::Open->canMoveTo(WorkOrderStatus::Assigned))->toBeTrue()
        ->and(WorkOrderStatus::Open->canMoveTo(WorkOrderStatus::LotoLocked))->toBeTrue()
        ->and(WorkOrderStatus::Open->canMoveTo(WorkOrderStatus::Completed))->toBeFalse()
        ->and(WorkOrderStatus::Assigned->canMoveTo(WorkOrderStatus::InProgress))->toBeTrue()
        ->and(WorkOrderStatus::LotoLocked->canMoveTo(WorkOrderStatus::InProgress))->toBeTrue()
        ->and(WorkOrderStatus::InProgress->canMoveTo(WorkOrderStatus::PendingParts))->toBeTrue()
        ->and(WorkOrderStatus::PendingParts->canMoveTo(WorkOrderStatus::InProgress))->toBeTrue()
        ->and(WorkOrderStatus::InProgress->canMoveTo(WorkOrderStatus::Completed))->toBeTrue()
        ->and(WorkOrderStatus::Completed->canMoveTo(WorkOrderStatus::VerifiedClosed))->toBeTrue()
        ->and(WorkOrderStatus::Completed->canMoveTo(WorkOrderStatus::Cancelled))->toBeFalse();
});

it('has no way out of the final statuses', function (): void {
    expect(WorkOrderStatus::VerifiedClosed->allowedNext())->toBe([])
        ->and(WorkOrderStatus::Cancelled->allowedNext())->toBe([])
        ->and(WorkOrderStatus::VerifiedClosed->isFinal())->toBeTrue()
        ->and(WorkOrderStatus::Cancelled->isFinal())->toBeTrue()
        ->and(WorkOrderStatus::Completed->isFinal())->toBeFalse();
});

it('counts a work order as open until it is completed', function (): void {
    $open = array_filter(WorkOrderStatus::cases(), static fn (WorkOrderStatus $status): bool => $status->isOpen());

    expect(array_map(static fn (WorkOrderStatus $status): string => $status->value, array_values($open)))
        ->toBe(['Open', 'Assigned', 'LotoLocked', 'InProgress', 'PendingParts']);
});

it('lets every status that is not final be cancelled except a completed one', function (): void {
    foreach (WorkOrderStatus::cases() as $status) {
        $expected = $status->isOpen();

        expect($status->canMoveTo(WorkOrderStatus::Cancelled))->toBe($expected, $status->value);
    }
});

it('orders the hierarchy levels from the plant down to the sub-assembly', function (): void {
    expect(array_map(static fn (HierarchyLevel $level): int => $level->depth(), HierarchyLevel::cases()))->toBe([0, 1, 2, 3, 4]);
});

it('classifies the spare part stock against its minimum', function (): void {
    expect(SpareHealth::classify(10.0, 2.0))->toBe(SpareHealth::Ok)
        ->and(SpareHealth::classify(2.0, 2.0))->toBe(SpareHealth::Low)
        ->and(SpareHealth::classify(1.0, 2.0))->toBe(SpareHealth::Low)
        ->and(SpareHealth::classify(0.0, 2.0))->toBe(SpareHealth::Out)
        ->and(SpareHealth::classify(-3.0, 2.0))->toBe(SpareHealth::Out);
});

it('uses the string values of the asset statuses of the specification', function (): void {
    expect(AssetStatus::values())->toBe(['operational', 'under_maintenance', 'breakdown_stopped', 'decommissioned']);
});
