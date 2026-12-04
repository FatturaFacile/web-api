<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Domain\ValueObjects;

use Carbon\CarbonImmutable;

/**
 * Daily pro-rata of a mid-period quantity change: the days the new quantity is active over the days of the billing period.
 */
final readonly class ProRataResult
{
    public function __construct(
        public CarbonImmutable $periodStart,
        public CarbonImmutable $periodEnd,
        public CarbonImmutable $effectiveDate,
        public int $periodDays,
        public int $activeDays,
        public string $ratio,
        public string $deltaQuantity,
        public string $unitPrice,
        public string $amount,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function toArray(): array
    {
        return [
            'period_start' => $this->periodStart->toDateString(),
            'period_end' => $this->periodEnd->toDateString(),
            'effective_date' => $this->effectiveDate->toDateString(),
            'period_days' => $this->periodDays,
            'active_days' => $this->activeDays,
            'ratio' => (float) $this->ratio,
            'delta_quantity' => (float) $this->deltaQuantity,
            'unit_price' => (float) $this->unitPrice,
            'amount' => (float) $this->amount,
        ];
    }
}
