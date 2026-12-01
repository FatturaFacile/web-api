<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Domain\Enums;

enum AuxDigit: string
{
    case Aux0 = '0';
    case Aux1 = '1';
    case Aux2 = '2';
    case Aux3 = '3';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
