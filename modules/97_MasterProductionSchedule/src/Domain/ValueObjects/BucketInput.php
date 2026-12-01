<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Domain\ValueObjects;

/**
 * What the projection needs to know about one bucket: the net demand after forecast consumption, the firm orders for the ATP,
 * whether the bucket is frozen and the planner's confirmed receipt (null when none was set).
 */
final readonly class BucketInput
{
    public function __construct(
        public float $netDemand,
        public float $firmOrders,
        public bool $frozen,
        public ?float $confirmedReceipt,
        public bool $confirmedIsManual,
    ) {}
}
