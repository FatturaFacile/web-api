<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Domain\Enums;

use Modules\DynamicMultiCurrencyPricing\Domain\Enums\Concerns\HasValues;

/**
 * Currencies the dynamic price lists support.
 */
enum PricingCurrency: string
{
    use HasValues;

    case CHF = 'CHF';
    case EUR = 'EUR';
    case USD = 'USD';
    case GBP = 'GBP';
}
