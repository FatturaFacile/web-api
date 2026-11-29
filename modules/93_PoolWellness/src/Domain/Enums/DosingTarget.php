<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Domain\Enums;

use Modules\PoolWellness\Domain\Enums\Concerns\HasValues;

/**
 * What a dosing rule corrects.
 */
enum DosingTarget: string
{
    use HasValues;

    case PH_DOWN = 'PH_DOWN';
    case PH_UP = 'PH_UP';
    case FREE_CHLORINE_UP = 'FREE_CHLORINE_UP';
    case SHOCK_CHLORINATION = 'SHOCK_CHLORINATION';
    case TAC_UP = 'TAC_UP';
    case CALCIUM_UP = 'CALCIUM_UP';
    case FLOCCULANT = 'FLOCCULANT';
    case ALGAECIDE = 'ALGAECIDE';
}
