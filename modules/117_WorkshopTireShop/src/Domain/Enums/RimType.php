<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\Enums;

use Modules\WorkshopTireShop\Domain\Enums\Concerns\HasValues;

/**
 * Type of the rims stored with a tire set.
 */
enum RimType: string
{
    use HasValues;

    case ALLOY = 'alloy';
    case STEEL = 'steel';
    case NONE = 'none';
}
