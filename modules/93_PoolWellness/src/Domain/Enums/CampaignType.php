<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Domain\Enums;

use Modules\PoolWellness\Domain\Enums\Concerns\HasValues;

/**
 * Mass scheduling campaign.
 */
enum CampaignType: string
{
    use HasValues;

    case OPENING = 'OPENING';
    case WINTERIZING = 'WINTERIZING';
    case WEEKLY_ROUTE = 'WEEKLY_ROUTE';
}
