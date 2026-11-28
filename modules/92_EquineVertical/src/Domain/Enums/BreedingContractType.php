<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Domain\Enums;

use Modules\EquineVertical\Domain\Enums\Concerns\HasValues;

/**
 * Breeding contract of a mare.
 */
enum BreedingContractType: string
{
    use HasValues;

    case LIVE_FOAL_GUARANTEE_LFG_48H = 'LIVE_FOAL_GUARANTEE_LFG_48H';
    case PER_DOSE = 'PER_DOSE';
    case SEASON_CONTRACT = 'SEASON_CONTRACT';
}
