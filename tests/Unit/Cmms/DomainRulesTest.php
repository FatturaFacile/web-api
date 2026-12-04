<?php

declare(strict_types=1);

use Modules\Cmms\Domain\Enums\AssetLevel;
use Modules\Cmms\Domain\Enums\StockHealth;
use Modules\Cmms\Domain\Enums\WorkOrderStatus;
use Modules\Cmms\Domain\Services\StockHealthClassifier;

it('ranks the asset levels from the plant down to the component', function (): void {
    $ranks = array_map(static fn (AssetLevel $level): int => $level->rank(), AssetLevel::cases());

    expect($ranks)->toBe([1, 2, 3, 4, 5])
        ->and(AssetLevel::values())->toBe(['plant', 'production_line', 'machine', 'sub_assembly', 'component']);
});

it('lets a work order move only along the lifecycle', function (): void {
    expect(WorkOrderStatus::Draft->canMoveTo(WorkOrderStatus::Open))->toBeTrue()
        ->and(WorkOrderStatus::Draft->canMoveTo(WorkOrderStatus::Completed))->toBeFalse()
        ->and(WorkOrderStatus::InProgress->canMoveTo(WorkOrderStatus::WaitingParts))->toBeTrue()
        ->and(WorkOrderStatus::WaitingParts->canMoveTo(WorkOrderStatus::Completed))->toBeFalse()
        ->and(WorkOrderStatus::Completed->canMoveTo(WorkOrderStatus::Closed))->toBeTrue()
        ->and(WorkOrderStatus::Closed->next())->toBe([])
        ->and(WorkOrderStatus::Cancelled->next())->toBe([]);
});

it('keeps the cancelled and the closed orders out of the open ones', function (): void {
    expect(WorkOrderStatus::openValues())->toBe(['draft', 'open', 'scheduled', 'in_progress', 'waiting_parts']);
});

it('classifies the stock health of a spare part', function (): void {
    $classifier = new StockHealthClassifier;

    expect($classifier->classify(20, 10, 8, 3))->toBe(StockHealth::Ok)
        ->and($classifier->classify(10, 10, 8, 3))->toBe(StockHealth::Low)
        ->and($classifier->classify(7, 0, 8, 0))->toBe(StockHealth::Low)
        ->and($classifier->classify(3, 10, 8, 3))->toBe(StockHealth::Critical)
        ->and($classifier->classify(0, 0, 0, 0))->toBe(StockHealth::Critical)
        ->and($classifier->classify(5, 0, 0, 0))->toBe(StockHealth::Ok);
});

it('asks for a reorder when the stock is not ok', function (): void {
    $classifier = new StockHealthClassifier;

    expect($classifier->needsReorder(20, 10, 8, 3))->toBeFalse()->and($classifier->needsReorder(9, 10, 8, 3))->toBeTrue();
});
