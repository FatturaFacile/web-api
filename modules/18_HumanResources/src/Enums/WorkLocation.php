<?php

declare(strict_types=1);

namespace Modules\HumanResources\Enums;

/**
 * Where the work of a clock event or of a day is done. Remote and smart working are the home based locations: they
 * count as remote work days in the reports and never store a GPS position (it would reveal the private home).
 */
enum WorkLocation: string
{
    case Office = 'office';
    case Remote = 'remote';
    case SmartWorking = 'smart_working';
    case ClientSite = 'client_site';
    case Field = 'field';

    public function isHomeBased(): bool
    {
        return $this === self::Remote || $this === self::SmartWorking;
    }

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
