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
    case SpeedBox = 'speed_box';
    case Other = 'other';
}
