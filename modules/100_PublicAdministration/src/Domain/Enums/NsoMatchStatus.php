<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Domain\Enums;

/**
 * How far an NSO order or line is matched to the internal customers and catalogue.
 */
enum NsoMatchStatus: string
{
    case Matched = 'matched';
    case Partial = 'partial';
    case Unmatched = 'unmatched';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
