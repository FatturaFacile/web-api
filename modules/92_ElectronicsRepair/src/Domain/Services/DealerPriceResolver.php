<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Domain\Services;

use Modules\ElectronicsRepair\Domain\Enums\DealerServiceType;
use Modules\ElectronicsRepair\Domain\Enums\PriceTier;

/**
 * B2B price list of the Level 3 board repairs: the list price of the service, the discount of the tier and the extra discount agreed with the
 * partner shop. Amounts are rounded to cents.
 */
final readonly class DealerPriceResolver
{
    /**
     * @param  array<string, float|int>  $list  price of each service type
     * @param  array<string, float|int>  $tierDiscount  percent per tier
     */
    public function __construct(private array $list, private array $tierDiscount) {}

    public function listPrice(DealerServiceType $service): float
    {
        return round((float) ($this->list[$service->value] ?? 0), 2);
    }

    public function price(DealerServiceType $service, PriceTier $tier, float $extraDiscountPercent): float
    {
        $percent = min(100.0, max(0.0, (float) ($this->tierDiscount[$tier->value] ?? 0) + max(0.0, $extraDiscountPercent)));

        return round($this->listPrice($service) * (1 - $percent / 100), 2);
    }
}
