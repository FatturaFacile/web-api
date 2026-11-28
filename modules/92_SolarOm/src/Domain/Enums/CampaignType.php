<?php

declare(strict_types=1);

namespace Modules\SolarOm\Domain\Enums;

enum CampaignType: string
{
    case PanelWashing = 'panel_washing';
    case VegetationMowing = 'vegetation_mowing';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
