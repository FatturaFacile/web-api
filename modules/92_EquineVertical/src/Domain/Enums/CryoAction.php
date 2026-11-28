<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Domain\Enums;

use Modules\EquineVertical\Domain\Enums\Concerns\HasValues;

/**
 * Operation on the straws of the cryo tank inventory.
 */
enum CryoAction: string
{
    use HasValues;

    case ADD = 'ADD';
    case ADJUST = 'ADJUST';
    case RESERVE = 'RESERVE';
    case RELEASE = 'RELEASE';
    case CONSUME = 'CONSUME';
}
