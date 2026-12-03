<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Domain\ValueObjects;

use Modules\PackagingCompliance\Domain\Enums\TariffBasis;
use Modules\PackagingCompliance\Domain\Enums\TariffScheme;
use Modules\PackagingCompliance\Domain\Support\Dec;

/**
 * A tariff version valid on the date of a document.
 */
final readonly class TariffRate
{
    public function __construct(
        public ?string $id,
        public TariffScheme $scheme,
        public string $code,
        public TariffBasis $basis,
        public ?string $ratePerTon,
        public ?string $ratePerKg,
        public ?string $ratePerUnit,
        public string $currency,
    ) {}

    /** Rate per kg at full precision (the rate per ton divided by 1,000 when only the ton rate is stated). */
    public function weightRate(): string
    {
        if ($this->ratePerKg !== null && Dec::isPositive($this->ratePerKg)) {
            return $this->ratePerKg;
        }

        return $this->ratePerTon === null ? '0' : Dec::div($this->ratePerTon, '1000');
    }

    public function unitRate(): string
    {
        return $this->ratePerUnit ?? '0';
    }
}
