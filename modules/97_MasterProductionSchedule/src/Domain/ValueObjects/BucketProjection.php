<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Domain\ValueObjects;

/**
 * Result of the projection for one bucket. `receipt` is the quantity the projected balance counts; `confirmed` is what the
 * bucket stores as confirmed receipt (unchanged in a frozen bucket, the suggestion in a bucket the planner did not edit).
 */
final readonly class BucketProjection
{
    public function __construct(
        public float $suggested,
        public float $receipt,
        public ?float $confirmed,
        public float $pab,
        public ?float $atp,
    ) {}
}
