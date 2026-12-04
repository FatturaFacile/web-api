<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Domain\Enums;

use Modules\ReturnableTransportItems\Domain\Enums\Concerns\HasValues;

enum ContainerCategory: string
{
    use HasValues;

    case IbcTank = 'ibc_tank';
    case CableReel = 'cable_reel';
    case GlassRack = 'glass_rack';
    case KltBox = 'klt_box';
    case Gitterbox = 'gitterbox';
    case IsothermalBox = 'isothermal_box';
    case PalletPool = 'pallet_pool';
    case EpalEur1 = 'epal_eur1';
    case EpalEur2 = 'epal_eur2';
    case EpalEur3 = 'epal_eur3';
    case EpalEur6 = 'epal_eur6';
    case Stillage = 'stillage';
    case SpeedBox = 'speed_box';
    case Other = 'other';
}
