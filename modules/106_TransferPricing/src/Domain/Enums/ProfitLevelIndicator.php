<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Domain\Enums;

use Modules\TransferPricing\Domain\Enums\Concerns\HasValues;

/**
 * Profit level indicator (OECD TNMM) tested against the arm's length corridor.
 */
enum ProfitLevelIndicator: string
{
    use HasValues;

    case ROS = 'ROS';
    case NET_COST_PLUS = 'NET_COST_PLUS';
    case BERRY_RATIO = 'BERRY_RATIO';
    case ROCE = 'ROCE';
}
