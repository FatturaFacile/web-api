<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Domain\ValueObjects;

/**
 * Rough-cut load of one work centre in one bucket.
 */
final readonly class WorkCenterLoad
{
    public function __construct(
        public string $workCenterId,
        public int $bucketIndex,
        public float $availableHours,
        public float $requiredHours,
        public float $loadPct,
        public bool $overloaded,
    ) {}
}
