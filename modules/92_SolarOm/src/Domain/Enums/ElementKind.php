<?php

declare(strict_types=1);

namespace Modules\SolarOm\Domain\Enums;

enum ElementKind: string
{
    case Inverter = 'inverter';
    case Mppt = 'mppt';
    case String = 'string';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
