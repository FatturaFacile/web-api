<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Domain\Enums;

/**
 * Traffic light of a compliance pillar.
 */
enum Light: string
{
    case Green = 'green';
    case Amber = 'amber';
    case Red = 'red';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
