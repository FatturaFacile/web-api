<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Domain\ValueObjects;

use Modules\TaxPaymentCompliance\Domain\Enums\RavvedimentoTier;

/**
 * One reduced sanction band of the ravvedimento operoso: applies when the delay in days is within [minDays, maxDays]
 * (maxDays null = open ended). The sprint band uses a percentage per day of delay, every other band a fixed percentage.
 */
final readonly class SanctionTierRule
{
    public function __construct(
        public string $code,
        public RavvedimentoTier $tier,
        public int $minDays,
        public ?int $maxDays,
        public ?float $percentPerDay,
        public ?float $fixedPercent,
    ) {}

    public function covers(int $delayDays): bool
    {
        return $delayDays >= $this->minDays && ($this->maxDays === null || $delayDays <= $this->maxDays);
    }

    public function percentFor(int $delayDays): float
    {
        if ($this->percentPerDay !== null) {
            return round($this->percentPerDay * $delayDays, 4);
        }

        return (float) $this->fixedPercent;
    }
}
