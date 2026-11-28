<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Domain\Enums;

use Modules\ElectronicsRepair\Domain\Enums\Concerns\ListsValues;

/**
 * Main fault reported by the customer.
 */
enum DamageType: string
{
    use ListsValues;

    case SCREEN = 'SCREEN';
    case BATTERY = 'BATTERY';
    case CHARGING_PORT = 'CHARGING_PORT';
    case LIQUID = 'LIQUID';
    case BOARD = 'BOARD';
    case CAMERA = 'CAMERA';
    case SOFTWARE = 'SOFTWARE';
    case OTHER = 'OTHER';
}
