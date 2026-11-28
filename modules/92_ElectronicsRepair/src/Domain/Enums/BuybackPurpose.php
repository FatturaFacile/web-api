<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Domain\Enums;

use Modules\ElectronicsRepair\Domain\Enums\Concerns\ListsValues;

/**
 * What the shop does with a bought-in device.
 */
enum BuybackPurpose: string
{
    use ListsValues;

    case REFURBISH = 'REFURBISH';
    case PARTS_HARVEST = 'PARTS_HARVEST';
}
