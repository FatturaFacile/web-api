<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Domain\Enums;

use Modules\IntellectualProperty\Domain\Enums\Concerns\HasValues;

enum RoyaltyBasis: string
{
    use HasValues;

    case NET_SALES_PERCENTAGE = 'NET_SALES_PERCENTAGE';
    case TIERED_VOLUME_REVENUE = 'TIERED_VOLUME_REVENUE';
    case FIXED_PER_UNIT = 'FIXED_PER_UNIT';
}
