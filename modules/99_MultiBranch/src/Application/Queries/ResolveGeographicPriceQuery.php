<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Application\Queries;

/**
 * Price of a product for a destination and an emitting branch.
 */
final readonly class ResolveGeographicPriceQuery
{
    public function __construct(
        public string $productId,
        public float $quantity,
        public string $date,
        public ?string $country = null,
        public ?string $canton = null,
        public ?string $region = null,
        public ?string $province = null,
        public ?string $branchId = null,
        public ?string $currency = null,
        public ?float $weightKg = null,
        public ?string $priceListId = null,
    ) {}
}
