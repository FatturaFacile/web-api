<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\Enums;

use Modules\WorkshopTireShop\Domain\Enums\Concerns\HasValues;

/**
 * Vehicle class, which selects the periodic inspection schedule.
 */
enum VehicleClass: string
{
    use HasValues;

    case PASSENGER = 'passenger';
    case COMMERCIAL = 'commercial';
    case SPECIAL = 'special';
}
