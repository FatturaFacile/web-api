<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Domain\Data;

/**
 * Scheduled capital expenditure: paid in the purchase month, depreciated straight line from the depreciation start month.
 */
final readonly class CapexItem
{
    public function __construct(
        public string $category,
        public float $amount,
        public int $month,
        public int $usefulLifeMonths,
        public int $depreciationStartMonth,
    ) {}
}
