<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Domain\Enums;

use Modules\ElectronicsRepair\Domain\Enums\Concerns\ListsValues;

/**
 * Price list tier of a B2B partner shop.
 */
enum PriceTier: string
{
    use ListsValues;

    case STANDARD = 'STANDARD';
    case SILVER = 'SILVER';
    case GOLD = 'GOLD';
}
