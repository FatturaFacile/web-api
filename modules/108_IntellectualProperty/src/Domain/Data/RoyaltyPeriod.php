<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Domain\Data;

/**
 * Sales of one statement period and what the agreement already accumulated before it (same calendar year, confirmed statements only).
 */
final readonly class RoyaltyPeriod
{
    public function __construct(
        public float $grossSales,
        public float $returns,
        public float $unconditionalDiscounts,
        public float $freight,
        public float $units,
        public int $months,
        public float $cumulativeBaseBefore = 0.0,
        public float $cumulativeUnitsBefore = 0.0,
        public float $cumulativeEarnedBefore = 0.0,
        public bool $guaranteeSettlementPeriod = true,
    ) {}
}
