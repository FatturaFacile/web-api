<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Domain\Enums;

use Modules\PoolWellness\Domain\Enums\Concerns\HasValues;

/**
 * Wellness or water-treatment feature of an installation.
 */
enum SpaFeature: string
{
    use HasValues;

    case SAUNA = 'SAUNA';
    case STEAM_ROOM = 'STEAM_ROOM';
    case WHIRLPOOL = 'WHIRLPOOL';
    case WATER_SOFTENER = 'WATER_SOFTENER';
    case REVERSE_OSMOSIS = 'REVERSE_OSMOSIS';
    case POTABILIZATION = 'POTABILIZATION';
}
