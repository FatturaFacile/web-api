<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\Enums;

use Modules\WorkshopTireShop\Domain\Enums\Concerns\HasValues;

/**
 * Kind of entry of the digital service book.
 */
enum ServiceEntryType: string
{
    use HasValues;

    case SERVICE = 'service';
    case TIRE_CHANGE = 'tire_change';
    case INSPECTION = 'inspection';
    case REPAIR = 'repair';
    case RECALL = 'recall';
    case OTHER = 'other';
}
