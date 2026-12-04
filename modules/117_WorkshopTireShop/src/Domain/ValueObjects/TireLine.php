<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\ValueObjects;

use Modules\WorkshopTireShop\Domain\Enums\TireCategory;

/**
 * A tire sold on a work order, as the regulatory strategies see it.
 */
final readonly class TireLine
{
    public function __construct(
        public int $quantity,
        public float $weightKg,
        public TireCategory $category,
        public bool $isNew = true,
        public string $description = '',
    ) {}
}
