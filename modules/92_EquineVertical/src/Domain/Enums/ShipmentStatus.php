<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Domain\Enums;

use Modules\EquineVertical\Domain\Enums\Concerns\HasValues;

/**
 * State of a cooled semen shipment.
 */
enum ShipmentStatus: string
{
    use HasValues;

    case PREPARED = 'PREPARED';
    case DISPATCHED = 'DISPATCHED';
    case DELIVERED = 'DELIVERED';
}
