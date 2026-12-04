<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Domain\ValueObjects;

/**
 * The commercial terms that apply to a counterparty and a container type on a given day: the free period, the grace days after it, the daily rate, the
 * threshold after which the item is billed as bought out and the replacement price.
 */
final readonly class DemurrageTerms
{
    public function __construct(
        public int $freeDays,
        public float $dailyRate,
        public int $graceDays,
        public ?int $buyoutThresholdDays,
        public float $replacementPrice,
        public string $currency,
        public string $source,
    ) {}

    /** Days of custody that cost nothing: the free period plus the grace days. */
    public function exemptDays(): int
    {
        return $this->freeDays + $this->graceDays;
    }
}
