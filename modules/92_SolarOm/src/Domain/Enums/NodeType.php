<?php

declare(strict_types=1);

namespace Modules\SolarOm\Domain\Enums;

enum NodeType: string
{
    case Subfield = 'subfield';
    case Cabin = 'cabin';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
