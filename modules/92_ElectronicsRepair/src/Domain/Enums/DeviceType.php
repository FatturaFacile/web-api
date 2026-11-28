<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Domain\Enums;

use Modules\ElectronicsRepair\Domain\Enums\Concerns\ListsValues;

/**
 * Kind of device brought to the counter.
 */
enum DeviceType: string
{
    use ListsValues;

    case SMARTPHONE = 'SMARTPHONE';
    case TABLET = 'TABLET';
    case LAPTOP = 'LAPTOP';
    case DESKTOP = 'DESKTOP';
    case CONSOLE = 'CONSOLE';
    case OTHER = 'OTHER';
}
