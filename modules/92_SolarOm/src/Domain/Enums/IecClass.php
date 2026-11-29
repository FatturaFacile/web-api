<?php

declare(strict_types=1);

namespace Modules\SolarOm\Domain\Enums;

enum IecClass: string
{
    case IecClass1 = 'iec_class_1';
    case IecClass2 = 'iec_class_2';
    case IecClass3 = 'iec_class_3';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
