<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\Enums;

use Modules\WorkshopTireShop\Domain\Enums\Concerns\HasValues;

/**
 * Kind of work a workshop bay is equipped for (also the service kind of a work order).
 */
enum BayType: string
{
    use HasValues;

    case MECHANIC = 'mechanic';
    case ALIGNMENT = 'alignment';
    case TIRE_CHANGE = 'tire_change';
}
