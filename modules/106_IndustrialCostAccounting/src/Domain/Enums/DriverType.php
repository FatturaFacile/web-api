<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Domain\Enums;

use Modules\IndustrialCostAccounting\Domain\Enums\Concerns\HasValues;

/**
 * Behaviour of the driver.
 */
enum DriverType: string
{
    use HasValues;

    case FIXED = 'FIXED';
    case VARIABLE = 'VARIABLE';
    case STATISTICAL = 'STATISTICAL';
}
