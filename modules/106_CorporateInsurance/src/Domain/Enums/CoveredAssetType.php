<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Domain\Enums;

use Modules\CorporateInsurance\Domain\Enums\Concerns\HasValues;

enum CoveredAssetType: string
{
    use HasValues;

    case FixedAsset = 'fixed_asset';
    case Vehicle = 'vehicle';
    case Site = 'site';
}
