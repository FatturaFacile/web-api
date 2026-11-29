<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Domain\Enums;

use Modules\PoolWellness\Domain\Enums\Concerns\HasValues;

/**
 * Filter medium of the filtration group.
 */
enum FilterMedia: string
{
    use HasValues;

    case QUARTZ_SAND = 'QUARTZ_SAND';
    case ACTIVATED_GLASS_AFM = 'ACTIVATED_GLASS_AFM';
    case CARTRIDGE = 'CARTRIDGE';
    case DIATOMACEOUS_EARTH = 'DIATOMACEOUS_EARTH';
}
