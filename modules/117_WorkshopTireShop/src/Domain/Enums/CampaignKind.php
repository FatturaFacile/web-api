<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\Enums;

use Modules\WorkshopTireShop\Domain\Enums\Concerns\HasValues;

/**
 * Kind of customer campaign.
 */
enum CampaignKind: string
{
    use HasValues;

    case SEASON = 'season';
    case INSPECTION = 'inspection';
}
