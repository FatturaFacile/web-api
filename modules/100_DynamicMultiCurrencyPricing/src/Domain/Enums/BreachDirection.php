<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Domain\Enums;

use Modules\DynamicMultiCurrencyPricing\Domain\Enums\Concerns\HasValues;

/**
 * Side of the FX corridor the spot rate left.
 */
enum BreachDirection: string
{
    use HasValues;

    case ABOVE_UPPER = 'ABOVE_UPPER';
    case BELOW_LOWER = 'BELOW_LOWER';
}
