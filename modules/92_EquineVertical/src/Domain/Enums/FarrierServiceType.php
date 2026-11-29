<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Domain\Enums;

use Modules\EquineVertical\Domain\Enums\Concerns\HasValues;

/**
 * Kind of farrier service.
 */
enum FarrierServiceType: string
{
    use HasValues;

    case TRIMMING = 'TRIMMING';
    case STANDARD_FRONT_SHOEING = 'STANDARD_FRONT_SHOEING';
    case FULL_4_SHOEING = 'FULL_4_SHOEING';
    case ORTHOPEDIC_HEART_BAR = 'ORTHOPEDIC_HEART_BAR';
    case ORTHOPEDIC_EGG_BAR = 'ORTHOPEDIC_EGG_BAR';
    case SILICONE_PADS_THERAPEUTIC = 'SILICONE_PADS_THERAPEUTIC';
}
