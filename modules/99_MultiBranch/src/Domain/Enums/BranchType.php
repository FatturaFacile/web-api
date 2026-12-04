<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Domain\Enums;

use Modules\MultiBranch\Domain\Enums\Concerns\HasValues;

enum BranchType: string
{
    use HasValues;

    case Headquarters = 'Headquarters_SedeLegale';
    case RegisteredBranch = 'RegisteredBranch_SuccursaleZEFIX_UnitaLocaleREA';
    case RetailStore = 'RetailStore';
    case WarehouseHub = 'WarehouseHub';

    /** A registered branch is the one that is entered in the commercial register (ZEFIX / REA). */
    public function isRegistered(): bool
    {
        return $this === self::Headquarters || $this === self::RegisteredBranch;
    }
}
