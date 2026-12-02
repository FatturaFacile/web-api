<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Domain\Enums;

use Modules\DynamicMultiCurrencyPricing\Domain\Enums\Concerns\HasValues;

/**
 * Publisher of the reference FX rate of a price list: Swiss National Bank, European Central Bank, Swiss Federal Tax Administration or a manual rate.
 */
enum FxSource: string
{
    use HasValues;

    case SNB_BNS = 'SNB_BNS';
    case ECB_BCE = 'ECB_BCE';
    case ESTV_AFC = 'ESTV_AFC';
    case MANUAL = 'MANUAL';
}
