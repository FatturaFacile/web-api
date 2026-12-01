<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Domain\ValueObjects;

/**
 * Outcome of a rounding: the raw amount, the commercial amount, the distance between them and the strategy that produced it
 * (the tier strategy when a tier matched).
 */
final readonly class RoundingResult
{
    public function __construct(
        public string $raw,
        public string $rounded,
        public string $delta,
        public string $deltaPercent,
        public string $appliedStrategy,
        public bool $tierApplied,
    ) {}

    /**
     * @return array{raw: string, rounded: string, delta: string, delta_percent: string, applied_strategy: string, tier_applied: bool}
     */
    public function toArray(): array
    {
        return [
            'raw' => $this->raw,
            'rounded' => $this->rounded,
            'delta' => $this->delta,
            'delta_percent' => $this->deltaPercent,
            'applied_strategy' => $this->appliedStrategy,
            'tier_applied' => $this->tierApplied,
        ];
    }
}
