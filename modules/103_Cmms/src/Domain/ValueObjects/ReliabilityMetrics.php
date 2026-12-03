<?php

declare(strict_types=1);

namespace Modules\Cmms\Domain\ValueObjects;

/**
 * Reliability figures of an asset (or of a subtree) over a period.
 */
final readonly class ReliabilityMetrics
{
    public function __construct(
        public int $failuresCount,
        public int $downtimeMinutes,
        public float $operatingHours,
        public ?float $mttrHours,
        public ?float $mtbfHours,
        public float $availabilityPercentage,
        public ?float $activeRepairMttrHours = null,
    ) {}

    /**
     * @return array<string, int|float|null>
     */
    public function toArray(): array
    {
        return [
            'failures_count' => $this->failuresCount,
            'downtime_minutes' => $this->downtimeMinutes,
            'operating_hours' => $this->operatingHours,
            'mttr_hours' => $this->mttrHours,
            'mtbf_hours' => $this->mtbfHours,
            'availability_percentage' => $this->availabilityPercentage,
            'active_repair_mttr_hours' => $this->activeRepairMttrHours,
        ];
    }
}
