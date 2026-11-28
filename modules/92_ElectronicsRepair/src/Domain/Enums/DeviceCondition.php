<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Domain\Enums;

use Modules\ElectronicsRepair\Domain\Enums\Concerns\ListsValues;

/**
 * Physical condition of a loaner or bought-in device.
 */
enum DeviceCondition: string
{
    use ListsValues;

    case NEW = 'NEW';
    case GOOD = 'GOOD';
    case FAIR = 'FAIR';
    case BROKEN = 'BROKEN';
}
