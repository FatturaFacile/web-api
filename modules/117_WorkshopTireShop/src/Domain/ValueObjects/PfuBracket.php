<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\ValueObjects;

use Modules\WorkshopTireShop\Domain\Enums\VatRegime;

/**
 * Weight bracket of the PFU environmental contribution (D.M. 82/2011): the contribution is due for each tire whose weight is in (min, max] kilograms
 * (the first bracket also includes its minimum).
 */
final readonly class PfuBracket
{
    public function __construct(
        public string $code,
        public float $minWeightKg,
        public float $maxWeightKg,
        public string $contributionAmount,
        public VatRegime $vatRegime = VatRegime::STANDARD,
        public string $currency = 'EUR',
    ) {}

    public function contains(float $weightKg): bool
    {
        $aboveMin = $weightKg > $this->minWeightKg || ($this->minWeightKg <= 0.0 && $weightKg >= 0.0);

        return $aboveMin && $weightKg <= $this->maxWeightKg;
    }
}
