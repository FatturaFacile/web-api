<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Domain\ValueObjects;

use Carbon\CarbonImmutable;

/**
 * One calendar period of the MPS grid, both ends included.
 */
final readonly class BucketPeriod
{
    public function __construct(public int $index, public CarbonImmutable $start, public CarbonImmutable $end) {}

    public function days(): int
    {
        return (int) $this->start->diffInDays($this->end) + 1;
    }

    /**
     * Calendar days shared with another period (both ends included).
     */
    public function overlapDays(CarbonImmutable $from, CarbonImmutable $to): int
    {
        $start = $this->start->max($from->startOfDay());
        $end = $this->end->min($to->startOfDay());

        return $end < $start ? 0 : (int) $start->diffInDays($end) + 1;
    }
}
