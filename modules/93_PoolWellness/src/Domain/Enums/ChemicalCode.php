<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Domain\Enums;

use Modules\PoolWellness\Domain\Enums\Concerns\HasValues;

/**
 * Catalogue of the water treatment chemicals.
 */
enum ChemicalCode: string
{
    use HasValues;

    case PH_MINUS_GRANULES = 'PH_MINUS_GRANULES';
    case PH_MINUS_LIQUID_ACID = 'PH_MINUS_LIQUID_ACID';
    case PH_PLUS = 'PH_PLUS';
    case SODIUM_HYPOCHLORITE_12 = 'SODIUM_HYPOCHLORITE_12';
    case SODIUM_HYPOCHLORITE_14 = 'SODIUM_HYPOCHLORITE_14';
    case CALCIUM_HYPOCHLORITE_70 = 'CALCIUM_HYPOCHLORITE_70';
    case DICHLOR = 'DICHLOR';
    case TRICHLOR = 'TRICHLOR';
    case SODIUM_BICARBONATE = 'SODIUM_BICARBONATE';
    case CALCIUM_CHLORIDE = 'CALCIUM_CHLORIDE';
    case FLOCCULANT = 'FLOCCULANT';
    case ALGAECIDE = 'ALGAECIDE';
}
