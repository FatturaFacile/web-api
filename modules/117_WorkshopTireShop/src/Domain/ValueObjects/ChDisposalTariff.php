<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\ValueObjects;

use Modules\WorkshopTireShop\Domain\Enums\TireCategory;
use Modules\WorkshopTireShop\Domain\Enums\VatRegime;

/**
 * Swiss advance disposal fee (vRG, tassa anticipata di smaltimento) per tire of a category.
 */
final readonly class ChDisposalTariff
{
    public function __construct(
        public string $code,
        public TireCategory $category,
        public string $amountPerUnit,
        public VatRegime $vatRegime = VatRegime::STANDARD,
        public string $currency = 'CHF',
    ) {}
}
