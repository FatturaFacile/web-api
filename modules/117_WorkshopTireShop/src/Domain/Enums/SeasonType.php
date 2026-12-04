<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\Enums;

use Modules\WorkshopTireShop\Domain\Enums\Concerns\HasValues;

/**
 * Season a tire set is made for.
 */
enum SeasonType: string
{
    use HasValues;

    case WINTER = 'winter';
    case SUMMER = 'summer';
    case ALL_SEASON = 'all_season';

    /**
     * Whether the set is rated for winter use (the 4.0 mm recommendation applies to it).
     */
    public function isWinterRated(): bool
    {
        return $this !== self::SUMMER;
    }
}
