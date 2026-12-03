<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Application\Commands;

use Modules\ManufacturingCosting\Domain\Enums\CostValuationMethod;

/**
 * Settles the WIP of a completed production order: allocates it to the main product, co-products and by-products, computes the actual unit cost and the
 * variances, receives the finished goods at actual or standard cost and closes the order. With `preview` nothing is written.
 */
final readonly class SettleAndCloseProductionOrderCostingCommand
{
    public function __construct(
        public string $productionOrderId,
        public ?CostValuationMethod $valuationMethod = null,
        public ?string $postingDate = null,
        public bool $preview = false,
        public ?string $actorUserId = null,
    ) {}
}
