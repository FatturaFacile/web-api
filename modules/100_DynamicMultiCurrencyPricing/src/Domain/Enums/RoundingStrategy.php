<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Domain\Enums;

use Modules\DynamicMultiCurrencyPricing\Domain\Enums\Concerns\HasValues;

/**
 * How a calculated price is turned into a commercial price (Swiss 5 Rappen, psychological endings, industrial precision, custom step).
 */
enum RoundingStrategy: string
{
    use HasValues;

    case SWISS_5_RAPPEN = 'SWISS_5_RAPPEN';
    case PSYCHOLOGICAL_90 = 'PSYCHOLOGICAL_90';
    case PSYCHOLOGICAL_95 = 'PSYCHOLOGICAL_95';
    case PSYCHOLOGICAL_99 = 'PSYCHOLOGICAL_99';
    case HALF_UP_2_DECIMALS = 'HALF_UP_2_DECIMALS';
    case INDUSTRIAL_4_DECIMALS = 'INDUSTRIAL_4_DECIMALS';
    case CUSTOM_STEP = 'CUSTOM_STEP';
}
