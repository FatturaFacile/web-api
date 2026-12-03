<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Domain\Enums;

/**
 * Category of a marketplace plugin (filter tabs of the catalog).
 */
enum PluginCategory: string
{
    case Banking = 'banking';
    case Logistics = 'logistics';
    case Payroll = 'payroll';
    case Fiscal = 'fiscal';
    case Pos = 'pos';
    case Analytics = 'analytics';
    case Productivity = 'productivity';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
