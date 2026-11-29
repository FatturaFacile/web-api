<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Domain\Enums;

use Modules\EquineVertical\Domain\Enums\Concerns\HasValues;

/**
 * Zone of the stable.
 */
enum BoxZone: string
{
    use HasValues;

    case MAIN_BARN = 'MAIN_BARN';
    case ISOLATION = 'ISOLATION';
    case FOALING_BOX = 'FOALING_BOX';
    case PADDOCK = 'PADDOCK';
}
