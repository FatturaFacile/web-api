<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Domain\Enums;

use Modules\DynamicMultiCurrencyPricing\Domain\Enums\Concerns\HasValues;

/**
 * Sales documents the margin protection guard watches.
 */
enum MarginDocumentType: string
{
    use HasValues;

    case QUOTE = 'QUOTE';
    case SALES_ORDER = 'SALES_ORDER';
}
