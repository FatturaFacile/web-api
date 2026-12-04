<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Domain\Enums;

use Modules\DynamicMultiCurrencyPricing\Domain\Enums\Concerns\HasValues;

/**
 * What the price of a currency price list is derived from.
 */
enum PegSourceType: string
{
    use HasValues;

    case BASE_PRICE_LIST = 'BASE_PRICE_LIST';
    case LAST_PURCHASE_COST = 'LAST_PURCHASE_COST';
    case STANDARD_COST = 'STANDARD_COST';
}
