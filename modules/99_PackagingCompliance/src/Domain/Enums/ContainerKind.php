<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Domain\Enums;

use Modules\PackagingCompliance\Domain\Enums\Concerns\HasValues;

/**
 * Kind of returnable container (vuoti a rendere / Leergut).
 */
enum ContainerKind: string
{
    use HasValues;

    case EpalPallet = 'EPAL_PALLET';
    case Keg = 'KEG_FUSTO';
    case PlasticCrate = 'PLASTIC_CRATE';
    case CableDrum = 'CABLE_DRUM_BOBINA';
    case Custom = 'CUSTOM';
}
