<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Domain\Enums;

use Modules\PoolWellness\Domain\Enums\Concerns\HasValues;

/**
 * Entry type of the sanitary self-control register.
 */
enum RegisterEntryType: string
{
    use HasValues;

    case WATER_TEST = 'WATER_TEST';
    case FILTER_BACKWASH = 'FILTER_BACKWASH';
    case WATER_MAKEUP = 'WATER_MAKEUP';
    case BALANCE_TANK_SANITIZATION = 'BALANCE_TANK_SANITIZATION';
    case CORRECTIVE_ACTION = 'CORRECTIVE_ACTION';
    case INSPECTION = 'INSPECTION';
}
