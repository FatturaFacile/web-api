<?php

declare(strict_types=1);

namespace Modules\SolarOm\Domain\Enums;

enum CampaignStatus: string
{
    case Proposed = 'proposed';
    case Scheduled = 'scheduled';
    case Executed = 'executed';
    case Certified = 'certified';
    case Cancelled = 'cancelled';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
