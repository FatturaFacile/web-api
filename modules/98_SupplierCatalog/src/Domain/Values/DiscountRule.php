<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Domain\Values;

/**
 * The commercial terms found for an article: up to three cascading percentages, or a fixed net price, and an optional price unit override.
 */
final readonly class DiscountRule
{
    public function __construct(
        public float $discount1 = 0.0,
        public float $discount2 = 0.0,
        public float $discount3 = 0.0,
        public ?float $netOverridePrice = null,
        public ?int $multiplierOverride = null,
    ) {}

    /**
     * @return array{0: float, 1: float, 2: float}
     */
    public function chain(): array
    {
        return [$this->discount1, $this->discount2, $this->discount3];
    }
}
