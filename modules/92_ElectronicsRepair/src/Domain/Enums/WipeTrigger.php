<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Domain\Enums;

use Modules\ElectronicsRepair\Domain\Enums\Concerns\ListsValues;

/**
 * What caused a credential wipe or reveal.
 */
enum WipeTrigger: string
{
    use ListsValues;

    case DELIVERY = 'DELIVERY';
    case INVOICE = 'INVOICE';
    case MANUAL = 'MANUAL';
    case TECHNICIAN = 'TECHNICIAN';
}
