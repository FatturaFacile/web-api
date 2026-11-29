<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Domain\Enums;

use Modules\NotaryVertical\Domain\Enums\Concerns\HasValues;

/**
 * Kind of asset a deed refers to.
 */
enum AssetType: string
{
    use HasValues;

    case REAL_ESTATE = 'real_estate';
    case COMPANY_SHARE = 'company_share';
}
