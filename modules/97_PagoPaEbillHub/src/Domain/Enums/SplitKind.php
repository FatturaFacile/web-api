<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Domain\Enums;

enum SplitKind: string
{
    case Primary = 'primary';
    case Secondary = 'secondary';
    case Tefa = 'tefa';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
