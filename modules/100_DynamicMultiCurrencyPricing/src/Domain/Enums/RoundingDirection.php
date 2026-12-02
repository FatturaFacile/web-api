<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Domain\Enums;

use Modules\DynamicMultiCurrencyPricing\Domain\Enums\Concerns\HasValues;

/**
 * Which way a price moves to the commercial grid: to the nearest grid point (half up), always up (protects the margin) or always down.
 */
enum RoundingDirection: string
{
    use HasValues;

    case NEAREST = 'NEAREST';
    case UP = 'UP';
    case DOWN = 'DOWN';
}
