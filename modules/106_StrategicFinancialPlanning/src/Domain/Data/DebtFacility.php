<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Domain\Data;

use Modules\StrategicFinancialPlanning\Domain\Enums\AmortizationType;
use Modules\StrategicFinancialPlanning\Domain\Enums\RateBenchmark;

/**
 * New debt or leasing facility: drawn in the start month, repaid over the duration, interest = fixed rate or benchmark plus spread.
 */
final readonly class DebtFacility
{
    public function __construct(
        public string $name,
        public float $principal,
        public int $startMonth,
        public int $durationMonths,
        public AmortizationType $amortization,
        public RateBenchmark $benchmark,
        public float $fixedRatePct,
        public float $spreadBps,
    ) {}
}
