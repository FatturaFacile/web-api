<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Domain\Enums;

use Modules\DynamicMultiCurrencyPricing\Domain\Enums\Concerns\HasValues;

/**
 * Margin status of a document line: within the minimum, below it, or not computable (no cost or no FX rate).
 */
enum MarginLineStatus: string
{
    use HasValues;

    case OK = 'OK';
    case BREACHED = 'BREACHED';
    case UNAVAILABLE = 'UNAVAILABLE';
}
