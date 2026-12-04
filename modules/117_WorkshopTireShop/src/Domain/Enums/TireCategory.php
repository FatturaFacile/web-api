<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\Enums;

use Modules\WorkshopTireShop\Domain\Enums\Concerns\HasValues;

/**
 * Tire category: selects the vRG tariff (CH); the weight selects the PFU bracket (IT).
 */
enum TireCategory: string
{
    use HasValues;

    case PASSENGER = 'passenger';
    case LIGHT_TRUCK = 'light_truck';
    case TRUCK = 'truck';
    case MOTORCYCLE = 'motorcycle';
}
