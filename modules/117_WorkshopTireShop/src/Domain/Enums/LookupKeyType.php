<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\Enums;

use Modules\WorkshopTireShop\Domain\Enums\Concerns\HasValues;

/**
 * Kind of key a vehicle registry lookup is made with.
 */
enum LookupKeyType: string
{
    use HasValues;

    case PLATE = 'plate';
    case VIN = 'vin';
    case TYPE_APPROVAL = 'type_approval';
}
