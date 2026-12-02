<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Domain\Data;

/**
 * Planned hires (positive headcount) or exits (negative headcount) of a role, with the gross annual salary per head.
 */
final readonly class HeadcountLine
{
    public function __construct(
        public string $role,
        public float $headcount,
        public float $grossAnnualSalary,
        public int $startMonth,
        public ?int $endMonth = null,
    ) {}

    public function activeIn(int $month): bool
    {
        return $month >= $this->startMonth && ($this->endMonth === null || $month <= $this->endMonth);
    }
}
