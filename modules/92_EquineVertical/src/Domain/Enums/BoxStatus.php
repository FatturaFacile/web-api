<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Domain\Enums;

use Modules\EquineVertical\Domain\Enums\Concerns\HasValues;

/**
 * Occupancy state of a box or paddock.
 */
enum BoxStatus: string
{
    use HasValues;

    case OCCUPIED = 'OCCUPIED';
    case AVAILABLE = 'AVAILABLE';
    case QUARANTINE = 'QUARANTINE';
    case MAINTENANCE = 'MAINTENANCE';
}
